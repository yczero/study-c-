using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsStudy.Projects
{
    // 예약 하나
    public class Booking
    {
        public int Id { get; set; }
        public string Room { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Title { get; set; } = "";
        public string Owner { get; set; } = "";   // 예약한 사람

        [JsonIgnore] public string TimeText => $"{Start:HH:mm}~{End:HH:mm}";

        // ListBox에 보이는 글자
        public override string ToString() => $"{TimeText}   {Room} · {Title}";

        public Booking Copy() => (Booking)MemberwiseClone();   // 수정 창에는 복사본을 넘김 (취소하면 원본 그대로)
    }

    public static class RoomService
    {
        public static readonly string[] Rooms = ["대회의실", "소회의실 A", "소회의실 B", "화상회의실"];
        public const int OpenHour = 9, CloseHour = 18, SlotMinutes = 30;

        // 하루 칸 수: 9시~18시를 30분씩 = 18칸
        public static int SlotCount => (CloseHour - OpenHour) * 60 / SlotMinutes;

        // 몇 번째 칸이 몇 시인지 (slot = SlotCount면 18:00)
        public static DateTime SlotTime(DateTime day, int slot) => day.Date.AddHours(OpenHour).AddMinutes(slot * SlotMinutes);

        // 시간 콤보박스 항목: "09:00", "09:30", ... "18:00"
        public static string[] TimeChoices() =>
            [.. Enumerable.Range(0, SlotCount + 1).Select(i => SlotTime(DateTime.Today, i).ToString("HH:mm"))];

        // 그 주의 월요일 (DayOfWeek는 일요일이 0이라 +6 하고 7로 나눈 나머지 = 월요일부터 며칠 지났나)
        public static DateTime WeekStart(DateTime day) => day.Date.AddDays(-(((int)day.DayOfWeek + 6) % 7));

        public static IEnumerable<Booking> ForDay(IEnumerable<Booking> all, DateTime day) =>
            all.Where(b => b.Start.Date == day.Date).OrderBy(b => b.Start).ThenBy(b => Array.IndexOf(Rooms, b.Room));

        // 같은 회의실에서 시간이 겹치는 다른 예약 (끝 시간 = 다음 시작 시간은 안 겹침)
        public static Booking? FindConflict(IEnumerable<Booking> all, Booking b) =>
            all.FirstOrDefault(o => o.Id != b.Id && o.Room == b.Room && o.Start < b.End && b.Start < o.End);

        // 저장해도 되는지 검사. 문제가 없으면 null
        public static string? Validate(Booking b, IEnumerable<Booking> all)
        {
            if (string.IsNullOrWhiteSpace(b.Title)) return "회의 제목을 입력하세요.";
            if (string.IsNullOrWhiteSpace(b.Owner)) return "예약하는 사람을 입력하세요.";
            if (b.End <= b.Start) return "끝 시간이 시작 시간보다 늦어야 해요.";
            if (b.Start.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) return "주말은 예약할 수 없어요.";
            if (b.Start < SlotTime(b.Start, 0) || b.End > SlotTime(b.Start, SlotCount) || b.End.Date != b.Start.Date)
                return $"예약은 {OpenHour}시~{CloseHour}시 사이만 돼요.";
            if (FindConflict(all, b) is { } c) return $"같은 시간에 '{c.Title}' ({c.Owner}, {c.TimeText}) 예약이 있어요.";
            return null;
        }

        public static int NextId(IEnumerable<Booking> all) => all.Select(b => b.Id).DefaultIfEmpty(0).Max() + 1;

        // ---- 저장 ----

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        public static List<Booking> Load(string path, DateTime today) =>
            File.Exists(path) ? JsonSerializer.Deserialize<List<Booking>>(File.ReadAllText(path), JsonOptions) ?? [] : SampleBookings(WeekStart(today));

        public static void Save(string path, List<Booking> bookings)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(bookings, JsonOptions));
        }

        // 처음 실행할 때: 이번 주에 예시 예약
        public static List<Booking> SampleBookings(DateTime monday)
        {
            int id = 0;
            Booking B(int day, string room, double from, double to, string title, string owner) => new()
            {
                Id = ++id, Room = room, Title = title, Owner = owner,
                Start = monday.AddDays(day).AddHours(from), End = monday.AddDays(day).AddHours(to),
            };
            return
            [
                B(0, "대회의실", 10, 11.5, "주간 회의", "김팀장"),
                B(0, "소회의실 A", 14, 15, "코드 리뷰", "이개발"),
                B(1, "화상회의실", 9.5, 10.5, "협력사 화상 미팅", "박과장"),
                B(1, "대회의실", 13, 15, "신입 교육", "최대리"),
                B(2, "소회의실 A", 10, 10.5, "스탠드업", "이개발"),
                B(2, "소회의실 B", 11, 12, "1:1 면담", "김팀장"),
                B(2, "대회의실", 15, 16.5, "분기 계획", "정부장"),
                B(2, "화상회의실", 13.5, 14.5, "고객 지원 회의", "박과장"),
                B(3, "소회의실 A", 16, 17.5, "디자인 검토", "한디자인"),
                B(4, "대회의실", 16, 17, "주간 회고", "김팀장"),
            ];
        }
    }
}
