using System.ComponentModel;
using System.Text.Json.Serialization;

namespace WinFormsStudy.Projects
{
    // 병원에서 다루는 것들. 화면(폼)은 모르고 데이터만 있다. 그대로 JSON 파일로 저장돼요.

    public record Doctor(string Dept, string Name)
    {
        public override string ToString() => $"{Dept} · {Name}";   // ComboBox에 보이는 글자
    }

    public class Patient
    {
        public int Id { get; set; }                  // 차트 번호
        public string Name { get; set; } = "";
        public DateOnly Birth { get; set; }
        public string Gender { get; set; } = "여";
        public string Phone { get; set; } = "";
        public string Memo { get; set; } = "";       // 알레르기 등

        // 만 나이: 올해 생일이 아직 안 지났으면 한 살 빼기
        public int AgeOn(DateOnly day) => day.Year - Birth.Year - (day < Birth.AddYears(day.Year - Birth.Year) ? 1 : 0);

        public override string ToString() => $"{Name} ({Birth:yyyy-MM-dd})";
    }

    public enum VisitState { Waiting, InRoom, Done, Cancelled }

    public record struct Spot(float X, float Y);     // 몸 그림에서 아픈 곳. 0~1 비율이라 그림 크기가 바뀌어도 맞음

    public class RxLine                              // 처방 한 줄
    {
        public string Drug { get; set; } = "";
        public int Dose { get; set; } = 1;           // 한 번에 몇 알
        public int Times { get; set; } = 3;          // 하루 몇 번
        public int Days { get; set; } = 3;           // 며칠
        [JsonIgnore] public int Total => Dose * Times * Days;
    }

    public class Visit                               // 접수 한 번 = 진료 한 번
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string Doctor { get; set; } = "";     // 의사 이름
        public DateTime Time { get; set; }           // 접수 시각
        public int No { get; set; }                  // 대기 번호 (날마다 1번부터)
        public VisitState State { get; set; }
        public bool First { get; set; }              // 초진
        public List<string> Symptoms { get; set; } = [];

        // 진료실에서 채우는 것
        public int Pain { get; set; }
        public decimal Temp { get; set; } = 36.5m;
        public int BpHigh { get; set; } = 120;
        public int BpLow { get; set; } = 80;
        public List<Spot> Spots { get; set; } = [];
        public string NoteRtf { get; set; } = "";    // 굵기 · 색이 들어 있는 글 (RTF)
        public List<RxLine> Rx { get; set; } = [];
    }

    public class Reservation
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string Doctor { get; set; } = "";
        public DateTime Start { get; set; }
        public int Minutes { get; set; }
        [JsonIgnore] public DateTime End => Start.AddMinutes(Minutes);
    }

    // 설정. PropertyGrid는 이 클래스의 속성을 읽어서 설정 화면을 "저절로" 만든다.
    //   Category = 묶음 제목, DisplayName = 보이는 이름, Description = 아래쪽 설명
    public class HospitalSettings
    {
        [Category("1. 병원"), DisplayName("병원 이름"), Description("창 제목 · 전광판 · 처방전에 나와요.")]
        public string HospitalName { get; set; } = "푸른숲 의원";

        [Category("1. 병원"), DisplayName("여는 시각"), Description("예약을 받기 시작하는 시각 (0~23)")]
        public int OpenHour { get; set; } = 9;

        [Category("1. 병원"), DisplayName("닫는 시각"), Description("마지막 예약이 끝나야 하는 시각 (1~23)")]
        public int CloseHour { get; set; } = 18;

        [Category("2. 전광판"), DisplayName("안내 문구"), Description("전광판 아래쪽에 흘러가는 글자")]
        public string Notice { get; set; } = "독감 예방접종을 하고 있어요. 접수 창구에 말씀해 주세요.   ·   점심시간은 13:00 ~ 14:00 이에요.";

        [Category("2. 전광판"), DisplayName("배경색"), Description("오른쪽 ▼를 누르면 색 고르는 창이 나와요.")]
        [JsonIgnore] public Color BoardColor { get; set; } = Color.FromArgb(16, 42, 67);

        [Category("2. 전광판"), DisplayName("음성으로 부르기"), Description("다음 환자를 부를 때 윈도우 음성으로 읽어요.")]
        public bool Voice { get; set; } = true;

        [Browsable(false)]   // PropertyGrid에는 안 보이게. Color는 JSON으로 바로 저장되지 않아서 숫자로 바꿔 저장
        public int BoardColorArgb { get => BoardColor.ToArgb(); set => BoardColor = Color.FromArgb(value); }

        public HospitalSettings Copy() => (HospitalSettings)MemberwiseClone();
    }

    public class HospitalData                        // 파일 하나에 통째로 저장되는 것
    {
        public List<Patient> Patients { get; set; } = [];
        public List<Visit> Visits { get; set; } = [];
        public List<Reservation> Reservations { get; set; } = [];
        public HospitalSettings Settings { get; set; } = new();
    }

    // 화면에 그대로 보여 줄 수 있는 "안 돼요" 이유
    public class HospitalException(string message) : Exception(message);
}
