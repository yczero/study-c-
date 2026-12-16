using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsStudy.Projects
{
    // 22. 뽀모도로 타이머의 규칙과 저장. 화면 코드는 하나도 없다.
    //
    //   뽀모도로: 25분 집중 → 5분 쉬기를 되풀이하고, 집중을 4번 하면 15분 길게 쉰다.
    //
    //   PomodoroSettings : 분 설정과 선택 사항
    //   PomodoroEngine   : 지금 모드, 남은 시간, 시작 · 일시정지 · 처음부터 · 건너뛰기 (시계를 직접 안 읽고 now를 받음)
    //   PomodoroSession  : 끝낸 집중 한 번의 기록
    //   PomodoroStore    : 설정 + 기록을 JSON 하나로 저장, 날짜별 합계

    public enum PomodoroMode { Focus, ShortBreak, LongBreak }

    public class PomodoroSettings
    {
        public int FocusMinutes { get; set; } = 25;
        public int ShortBreakMinutes { get; set; } = 5;
        public int LongBreakMinutes { get; set; } = 15;
        public int LongBreakEvery { get; set; } = 4;      // 집중을 몇 번 하면 길게 쉬나
        public bool AutoStartNext { get; set; }           // 끝나면 다음 것을 바로 시작
        public bool PlaySound { get; set; } = true;
        public bool MinimizeToTray { get; set; } = true;  // 최소화하면 작업 표시줄 대신 트레이로
        public bool TopMost { get; set; }

        public PomodoroSettings Copy() => (PomodoroSettings)MemberwiseClone();   // 값만 있는 클래스라 얕은 복사로 충분
    }

    public record PomodoroSession(DateTime Start, DateTime End, string Task, int Minutes);

    // 막 끝난 것: 무슨 모드였고 언제 시작했나 (집중이면 기록에 넣으려고)
    public record PomodoroFinished(PomodoroMode Mode, DateTime StartedAt);

    public class PomodoroEngine
    {
        PomodoroSettings _settings;
        TimeSpan _remaining;   // 멈춰 있을 때 남은 시간
        DateTime _endsAt;      // 돌아갈 때 끝나는 시각

        public PomodoroEngine(PomodoroSettings settings)
        {
            _settings = settings;
            _remaining = Total;
        }

        public PomodoroMode Mode { get; private set; } = PomodoroMode.Focus;
        public bool Running { get; private set; }
        public int FocusDoneInCycle { get; private set; }   // 이번 묶음에서 끝낸 집중 수 (0 ~ LongBreakEvery)
        public DateTime? StartedAt { get; private set; }    // 이번 모드를 처음 시작한 시각 (일시정지해도 그대로)
        public int CycleLength => _settings.LongBreakEvery;

        public TimeSpan Total => TimeSpan.FromMinutes(Mode switch
        {
            PomodoroMode.Focus => _settings.FocusMinutes,
            PomodoroMode.ShortBreak => _settings.ShortBreakMinutes,
            _ => _settings.LongBreakMinutes,
        });

        // 남은 시간. 돌아가는 중이면 "끝나는 시각 - 지금"으로 계산한다.
        // Timer 틱마다 1초씩 빼는 방식은 틱이 늦게 오면(창을 끌 때 등) 시간이 점점 느려진다.
        public TimeSpan Remaining(DateTime now)
        {
            if (!Running) return _remaining;
            TimeSpan left = _endsAt - now;
            return left > TimeSpan.Zero ? left : TimeSpan.Zero;
        }

        // 0 (막 시작) ~ 1 (끝)
        public double Progress(DateTime now) => 1 - Remaining(now).TotalSeconds / Total.TotalSeconds;

        public bool IsFresh => !Running && StartedAt is null;   // 아직 한 번도 시작 안 함

        public void Start(DateTime now)
        {
            if (Running) return;
            Running = true;
            _endsAt = now + _remaining;
            StartedAt ??= now;
        }

        public void Pause(DateTime now)
        {
            if (!Running) return;
            _remaining = Remaining(now);
            Running = false;
        }

        // 지금 모드를 처음부터
        public void Reset()
        {
            Running = false;
            _remaining = Total;
            StartedAt = null;
        }

        // 다음 모드로 (끝낸 걸로 치지 않음)
        public void Skip() => Advance(completed: false);

        // 시간이 다 됐으면 다음 모드로 넘기고, 막 끝난 것을 돌려준다. 아니면 null.
        public PomodoroFinished? Tick(DateTime now)
        {
            if (!Running || now < _endsAt) return null;
            var finished = new PomodoroFinished(Mode, StartedAt ?? now);
            Advance(completed: true);
            return finished;
        }

        // 설정이 바뀌면: 시작 안 한 상태일 때만 남은 시간을 새 길이로
        public void ApplySettings(PomodoroSettings settings)
        {
            _settings = settings;
            if (FocusDoneInCycle >= CycleLength) FocusDoneInCycle = 0;
            if (IsFresh) _remaining = Total;
        }

        // 집중 → (N번째면 긴) 쉬기 → 집중 → …
        void Advance(bool completed)
        {
            if (Mode == PomodoroMode.Focus)
            {
                if (completed) FocusDoneInCycle++;
                Mode = FocusDoneInCycle >= CycleLength ? PomodoroMode.LongBreak : PomodoroMode.ShortBreak;
            }
            else
            {
                if (Mode == PomodoroMode.LongBreak) FocusDoneInCycle = 0;   // 긴 휴식이 끝나면 새 묶음
                Mode = PomodoroMode.Focus;
            }
            Running = false;
            _remaining = Total;
            StartedAt = null;
        }
    }

    public class PomodoroData
    {
        public PomodoroSettings Settings { get; set; } = new();
        public List<PomodoroSession> History { get; set; } = new();
    }

    public static class PomodoroStore
    {
        public static readonly string DefaultFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "pomodoro.json");

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() },
        };

        public static PomodoroData Load(string path) =>
            File.Exists(path) ? JsonSerializer.Deserialize<PomodoroData>(File.ReadAllText(path), JsonOptions) ?? new() : new();

        public static void Save(string path, PomodoroData data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(data, JsonOptions));
        }

        // 그날 집중한 분 합계
        public static int MinutesOn(IEnumerable<PomodoroSession> history, DateTime day) =>
            history.Where(s => s.Start.Date == day.Date).Sum(s => s.Minutes);

        // 오늘까지 최근 7일 (오래된 날부터)
        public static List<(DateTime Day, int Minutes)> LastWeek(IEnumerable<PomodoroSession> history, DateTime today) =>
            Enumerable.Range(0, 7)
                .Select(i => today.Date.AddDays(i - 6))
                .Select(d => (d, MinutesOn(history, d)))
                .ToList();

        // 75 → "1시간 15분"
        public static string FormatMinutes(int minutes) =>
            minutes >= 60 ? $"{minutes / 60}시간 {minutes % 60}분" : $"{minutes}분";
    }
}
