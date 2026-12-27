using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 병원의 규칙은 전부 여기. 화면들은 이 클래스에 부탁하고, Changed 이벤트가 오면 자기 화면을 다시 그린다.
    // → 접수 화면에서 접수하면 진료 · 통계 · 전광판이 서로를 몰라도 같이 바뀐다.
    public class HospitalStore
    {
        public static readonly Doctor[] Doctors =
        [
            new("내과", "김하늘"), new("내과", "박도윤"), new("소아과", "최유나"), new("정형외과", "이서준"), new("이비인후과", "정민재"),
        ];
        public static readonly string[] Symptoms = ["기침", "콧물", "발열", "두통", "복통", "어지러움", "허리 통증", "무릎 통증", "귀 통증", "피부 발진"];
        public static readonly string[] Drugs = ["해열진통제", "기침약", "콧물약", "소화제", "항생제", "근육이완제", "위장보호제", "알레르기약"];

        public static readonly string DefaultPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "hospital.json");

        static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

        readonly string _path;
        public HospitalData Data { get; private set; } = new();
        public string? LoadWarning { get; private set; }

        public event Action? Changed;           // 무언가 바뀜 → 화면 다시 그리기
        public event Action<Visit>? Called;     // 환자를 부름 → 전광판 · 음성

        public HospitalStore(string? path = null)
        {
            _path = path ?? DefaultPath;
            if (!File.Exists(_path)) { HospitalSample.Fill(this); return; }
            try
            {
                Data = Read(_path);
            }
            catch (Exception ex) when (ex is JsonException or HospitalException)
            {
                // 망가진 파일을 덮어쓰지 않게 이름을 바꿔 남겨 둔다
                string bad = $"{_path}.{DateTime.Now:yyyyMMddHHmmss}.bad";
                File.Move(_path, bad);
                LoadWarning = $"저장 파일을 읽을 수 없어서 새로 시작했어요. 원래 파일은 여기 남겨 뒀어요.\n{bad}";
                HospitalSample.Fill(this);
            }
        }

        // ---- 저장 · 백업 ----

        static HospitalData Read(string path)
        {
            var data = JsonSerializer.Deserialize<HospitalData>(File.ReadAllText(path), Json);
            if (data is null || data.Patients is null || data.Visits is null || data.Reservations is null || data.Settings is null)
                throw new HospitalException("병원 백업 파일이 아니에요.");
            var ids = data.Patients.Select(p => p.Id).ToHashSet();
            if (data.Visits.Any(v => !ids.Contains(v.PatientId)) || data.Reservations.Any(r => !ids.Contains(r.PatientId)))
                throw new HospitalException("환자 정보가 빠진 파일이에요.");
            return data;
        }

        public void SaveTo(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            // 임시 파일에 다 쓴 다음 이름을 바꾼다. 쓰는 도중에 꺼져도 원래 파일은 그대로
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(Data, Json));
            File.Move(path + ".tmp", path, overwrite: true);
        }

        public void Save() => SaveTo(_path);

        public void Restore(string path)
        {
            try { Data = Read(path); }
            catch (JsonException) { throw new HospitalException("병원 백업 파일이 아니에요."); }
            Commit();
        }

        void Commit()   // 바뀐 것을 저장하고 모든 화면에 알리기
        {
            Save();
            Changed?.Invoke();
        }

        // ---- 찾기 ----

        public Patient PatientOf(int id) => Data.Patients.First(p => p.Id == id);
        public IEnumerable<Visit> Today => Data.Visits.Where(v => v.Time.Date == DateTime.Today);
        public IEnumerable<Visit> Waiting(string doctor) => Today.Where(v => v.Doctor == doctor && v.State == VisitState.Waiting).OrderBy(v => v.No);
        public Visit? InRoom(string doctor) => Today.FirstOrDefault(v => v.Doctor == doctor && v.State == VisitState.InRoom);
        public List<Visit> History(int patientId) =>
            Data.Visits.Where(v => v.PatientId == patientId && v.State == VisitState.Done).OrderByDescending(v => v.Time).ToList();

        static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

        // ---- 접수 ----

        // id가 0이면 새 환자, 아니면 고치기
        public Patient SavePatient(int id, string name, DateOnly birth, string gender, string phone, string memo)
        {
            var same = Data.Patients.FirstOrDefault(p => p.Id != id && p.Name == name && p.Birth == birth);
            if (same != null) throw new HospitalException($"이름과 생년월일이 같은 환자가 있어요. (차트 번호 {same.Id})");
            var patient = Data.Patients.FirstOrDefault(p => p.Id == id);
            if (patient is null)
            {
                patient = new Patient { Id = NextId(Data.Patients.Select(p => p.Id)) };
                Data.Patients.Add(patient);
            }
            (patient.Name, patient.Birth, patient.Gender, patient.Phone, patient.Memo) = (name, birth, gender, phone, memo);
            Commit();
            return patient;
        }

        public Visit Register(int patientId, string doctor, IEnumerable<string> symptoms, bool first)
        {
            if (Today.Any(v => v.PatientId == patientId && v.Doctor == doctor && v.State is VisitState.Waiting or VisitState.InRoom))
                throw new HospitalException($"{PatientOf(patientId).Name} 님은 이미 {doctor} 선생님께 접수되어 있어요.");
            var visit = new Visit
            {
                Id = NextId(Data.Visits.Select(v => v.Id)), PatientId = patientId, Doctor = doctor, Time = DateTime.Now,
                No = NextId(Today.Select(v => v.No)), First = first, Symptoms = symptoms.ToList(),
            };
            Data.Visits.Add(visit);
            Commit();
            return visit;
        }

        public void CancelVisit(Visit visit)
        {
            if (visit.State != VisitState.Waiting) throw new HospitalException("기다리는 중인 접수만 취소할 수 있어요.");
            visit.State = VisitState.Cancelled;
            Commit();
        }

        // ---- 진료 ----

        public Visit CallNext(string doctor)
        {
            if (InRoom(doctor) is { } now) throw new HospitalException($"{PatientOf(now.PatientId).Name} 님 진료를 먼저 끝내 주세요.");
            var next = Waiting(doctor).FirstOrDefault() ?? throw new HospitalException("기다리는 환자가 없어요.");
            next.State = VisitState.InRoom;
            Commit();
            Called?.Invoke(next);
            return next;
        }

        public void Recall(Visit visit) => Called?.Invoke(visit);

        public void Finish(Visit visit)
        {
            if (visit.State != VisitState.InRoom) throw new HospitalException("진료 중인 환자가 아니에요.");
            visit.State = VisitState.Done;
            Commit();
        }

        // ---- 예약 ----

        public Reservation Reserve(int patientId, string doctor, DateTime start, int minutes)
        {
            var r = new Reservation { Id = NextId(Data.Reservations.Select(x => x.Id)), PatientId = patientId, Doctor = doctor, Start = start, Minutes = minutes };
            var s = Data.Settings;
            if (start <= DateTime.Now) throw new HospitalException("이미 지난 시각이에요.");
            if (start < start.Date.AddHours(s.OpenHour) || r.End > start.Date.AddHours(s.CloseHour))
                throw new HospitalException($"예약은 {s.OpenHour}시부터 {s.CloseHour}시 사이만 돼요.");
            // 두 시간이 겹친다 = 서로 상대가 끝나기 전에 시작한다
            var clash = Data.Reservations.FirstOrDefault(x => x.Doctor == doctor && x.Start < r.End && r.Start < x.End);
            if (clash != null) throw new HospitalException($"{doctor} 선생님은 {clash.Start:HH:mm} ~ {clash.End:HH:mm}에 예약이 있어요.");
            Data.Reservations.Add(r);
            Commit();
            return r;
        }

        public void RemoveReservation(Reservation r)
        {
            Data.Reservations.Remove(r);
            Commit();
        }

        public Visit ReservationToVisit(Reservation r)   // 예약한 분이 왔을 때
        {
            if (r.Start.Date != DateTime.Today) throw new HospitalException("오늘 예약만 접수할 수 있어요.");
            var visit = Register(r.PatientId, r.Doctor, [], first: History(r.PatientId).Count == 0);
            RemoveReservation(r);
            return visit;
        }

        public void ApplySettings(HospitalSettings s)
        {
            if (string.IsNullOrWhiteSpace(s.HospitalName)) throw new HospitalException("병원 이름을 적어 주세요.");
            if (s.OpenHour < 0 || s.CloseHour > 23 || s.OpenHour >= s.CloseHour) throw new HospitalException("여는 시각은 닫는 시각보다 빨라야 해요. (0~23)");
            Data.Settings = s;
            Commit();
        }

        // ---- 통계 ----

        public List<(string Name, int Count)> Stats(string kind, int days)
        {
            var visits = Data.Visits.Where(v => v.State != VisitState.Cancelled && v.Time.Date > DateTime.Today.AddDays(-days) && v.Time.Date <= DateTime.Today).ToList();
            return kind switch
            {
                "의사별" => Doctors.Select(d => (d.Name, visits.Count(v => v.Doctor == d.Name))).ToList(),
                "시간대별" => Enumerable.Range(9, 9).Select(h => ($"{h}시", visits.Count(v => v.Time.Hour == h))).ToList(),
                "증상별" => Symptoms.Select(s => (s, visits.Count(v => v.Symptoms.Contains(s)))).OrderByDescending(x => x.Item2).ToList(),
                _ => throw new ArgumentException(kind),
            };
        }
    }

    // 처음 실행할 때 넣는 예시 자료. 이름 · 전화번호는 모두 지어낸 것
    static class HospitalSample
    {
        public static void Fill(HospitalStore store)
        {
            var rnd = new Random(26);
            var d = store.Data;
            string[] names = ["강서연", "고준혁", "남지우", "류태민", "문가람", "백시온", "서다인", "송예준", "안소율", "오지훈", "유나래", "임건우", "조아라", "한결"];
            for (int i = 0; i < names.Length; i++)
                d.Patients.Add(new Patient
                {
                    Id = i + 1, Name = names[i], Gender = i % 2 == 0 ? "여" : "남", Phone = $"010-0000-{1001 + i * 37}",
                    Birth = new DateOnly(1950 + rnd.Next(70), 1 + rnd.Next(12), 1 + rnd.Next(28)),
                    Memo = i == 2 ? "페니실린 알레르기" : i == 7 ? "혈압약 드시는 중" : "",
                });

            // 오늘 접수에서 초진으로 나올 3 · 6 · 9번은 지난 진료에 넣지 않는다
            int[] regulars = [1, 2, 4, 5, 7, 8, 10, 11, 12, 13, 14];
            int id = 0;
            for (int ago = 13; ago >= 1; ago--)
                for (int no = 1, n = 6 + rnd.Next(8); no <= n; no++)
                {
                    var doctor = HospitalStore.Doctors[rnd.Next(5)].Name;
                    d.Visits.Add(new Visit
                    {
                        Id = ++id, No = no, PatientId = regulars[rnd.Next(regulars.Length)], Doctor = doctor, State = VisitState.Done,
                        Time = DateTime.Today.AddDays(-ago).AddHours(9 + rnd.NextDouble() * 8.9), Pain = rnd.Next(8), Temp = 36.2m + rnd.Next(20) / 10m,
                        Symptoms = HospitalStore.Symptoms.OrderBy(_ => rnd.Next()).Take(1 + rnd.Next(3)).ToList(),
                        NoteRtf = @"{\rtf1\ansi\deff0{\fonttbl{\f0 Malgun Gothic;}}\f0\fs20 " + Rtf("이틀 뒤에도 아프면 다시 오시라고 안내함.") + "}",
                        Rx = [new RxLine { Drug = HospitalStore.Drugs[rnd.Next(HospitalStore.Drugs.Length)] }],
                    });
                }

            // 오늘 접수: 앞의 둘은 진료 끝, 나머지는 기다리는 중
            for (int no = 1; no <= 9; no++)
                d.Visits.Add(new Visit
                {
                    Id = ++id, No = no, PatientId = no, Doctor = HospitalStore.Doctors[(no - 1) % 4].Name, First = no % 3 == 0,
                    State = no <= 2 ? VisitState.Done : VisitState.Waiting, Time = DateTime.Today.AddHours(9).AddMinutes(no * 7),
                    Symptoms = HospitalStore.Symptoms.OrderBy(_ => rnd.Next()).Take(1 + rnd.Next(2)).ToList(),
                });

            for (int i = 0; i < 5; i++)
                d.Reservations.Add(new Reservation
                {
                    Id = i + 1, PatientId = 10 + i, Doctor = HospitalStore.Doctors[i % 3].Name, Minutes = 20,
                    Start = DateTime.Today.AddDays(1 + i / 3).AddHours(10 + i),
                });
        }

        // RTF는 한글을 \u숫자? 모양으로 적는다
        static string Rtf(string text) => string.Concat(text.Select(c => c < 128 ? c.ToString() : $"\\u{(short)c}?"));
    }
}
