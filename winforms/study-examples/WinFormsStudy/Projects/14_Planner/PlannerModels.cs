using System.Text.Encodings.Web;
using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 일정 하나
    public class Schedule
    {
        public DateTime At { get; set; }              // 날짜 + 시간
        public string Title { get; set; } = "";
        public string Memo { get; set; } = "";
        public int RemindMinutes { get; set; } = -1;   // 몇 분 전에 알릴지 (-1 = 알림 없음)
        public bool Done { get; set; }
        public bool Notified { get; set; }             // 이미 알렸으면 또 안 알림

        // CheckedListBox에 보이는 글자
        public override string ToString() => $"{At:HH:mm}   {Title}{(RemindMinutes >= 0 ? "   🔔" : "")}";
    }

    public static class PlannerService
    {
        // 콤보박스에 보일 글자와 실제 값(분)
        public static readonly (string Text, int Minutes)[] RemindChoices =
        [
            ("알림 없음", -1), ("정각", 0), ("10분 전", 10), ("30분 전", 30), ("1시간 전", 60), ("하루 전", 1440),
        ];

        public static IEnumerable<Schedule> ForDay(IEnumerable<Schedule> all, DateTime day) =>
            all.Where(s => s.At.Date == day.Date).OrderBy(s => s.At);

        // 지금 알려야 할 일정: 알림 시각이 지났고, 아직 안 알렸고, 일정 시각에서 1시간 넘게 지나지 않은 것
        // (앱을 며칠 만에 켰을 때 지난 알림이 한꺼번에 쏟아지지 않게)
        public static List<Schedule> DueReminders(IEnumerable<Schedule> all, DateTime now) =>
            all.Where(s => s.RemindMinutes >= 0 && !s.Done && !s.Notified
                        && now >= s.At.AddMinutes(-s.RemindMinutes)
                        && now <= s.At.AddHours(1))
               .ToList();

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        public static List<Schedule> Load(string path) =>
            File.Exists(path) ? JsonSerializer.Deserialize<List<Schedule>>(File.ReadAllText(path)) ?? [] : [];

        public static void Save(string path, List<Schedule> schedules)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(schedules, JsonOptions));
        }
    }
}
