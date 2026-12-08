using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsStudy.Projects
{
    // 책 한 권. 표(DataGridView)의 칸은 이 속성 이름(DataPropertyName)으로 연결된다.
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Category { get; set; } = "";
        public string? Borrower { get; set; }      // null이면 대여 가능
        public DateTime? BorrowedOn { get; set; }   // DateTime? = 날짜가 없을 수도 있음
        public DateTime? DueOn { get; set; }

        [JsonIgnore] public bool IsBorrowed => Borrower != null;

        // 표의 "상태" 칸. 저장할 필요 없는 계산 값이라 [JsonIgnore]
        [JsonIgnore]
        public string StatusText
        {
            get
            {
                if (!IsBorrowed) return "대여 가능";
                int late = LibraryService.OverdueDays(this, DateTime.Today);
                return late > 0 ? $"연체 {late}일" : "대여 중";
            }
        }
    }

    // 도서관 규칙(대여 기간, 연체료)과 검색·저장. 화면 코드가 없어서 따로 확인하기 쉽다.
    public static class LibraryService
    {
        public const int LoanDays = 14;     // 대여 기간
        public const int FeePerDay = 100;   // 하루 연체료

        public static readonly string[] Categories = ["소설", "에세이", "IT", "과학", "역사"];

        // 검색어(제목·저자), 분류, "대여 가능만" 조건으로 거르기 (LINQ)
        public static IEnumerable<Book> Search(IEnumerable<Book> books, string text, string category, bool availableOnly)
        {
            text = text.Trim();
            return books
                .Where(b => text.Length == 0
                         || b.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                         || b.Author.Contains(text, StringComparison.OrdinalIgnoreCase))
                .Where(b => category == "전체" || b.Category == category)
                .Where(b => !availableOnly || !b.IsBorrowed)
                .OrderBy(b => b.Id);
        }

        public static void Borrow(Book book, string member, DateTime today)
        {
            if (book.IsBorrowed) throw new InvalidOperationException("이미 대여 중인 책이에요.");
            book.Borrower = member;
            book.BorrowedOn = today;
            book.DueOn = today.AddDays(LoanDays);
        }

        // 반납 예정일이 지난 날 수 (안 지났으면 0)
        public static int OverdueDays(Book book, DateTime today) =>
            book.DueOn is DateTime due && today > due ? (today - due).Days : 0;

        // 반납하고 연체료를 돌려줌
        public static int Return(Book book, DateTime today)
        {
            int fee = OverdueDays(book, today) * FeePerDay;
            book.Borrower = null;
            book.BorrowedOn = null;
            book.DueOn = null;
            return fee;
        }

        // 처음 실행할 때 넣어 둘 책 (도서관이 텅 비어 있으면 연습할 게 없어서)
        public static List<Book> SampleBooks(DateTime today)
        {
            var books = new List<Book>
            {
                new() { Id = 1, Title = "어린 왕자", Author = "생텍쥐페리", Category = "소설" },
                new() { Id = 2, Title = "데미안", Author = "헤르만 헤세", Category = "소설" },
                new() { Id = 3, Title = "노인과 바다", Author = "헤밍웨이", Category = "소설" },
                new() { Id = 4, Title = "C# 프로그래밍 입문", Author = "김코딩", Category = "IT" },
                new() { Id = 5, Title = "윈폼으로 만드는 업무 프로그램", Author = "박개발", Category = "IT" },
                new() { Id = 6, Title = "클린 코드 이야기", Author = "이리팩", Category = "IT" },
                new() { Id = 7, Title = "코스모스", Author = "칼 세이건", Category = "과학" },
                new() { Id = 8, Title = "이기적 유전자", Author = "리처드 도킨스", Category = "과학" },
                new() { Id = 9, Title = "총, 균, 쇠", Author = "재레드 다이아몬드", Category = "역사" },
                new() { Id = 10, Title = "사피엔스", Author = "유발 하라리", Category = "역사" },
                new() { Id = 11, Title = "하루 10분 산책", Author = "최걷기", Category = "에세이" },
                new() { Id = 12, Title = "퇴근 후 공부법", Author = "정성실", Category = "에세이" },
            };
            Borrow(books[3], "홍길동", today.AddDays(-3));
            Borrow(books[6], "김철수", today.AddDays(-20));   // 6일 연체 상태로 시작
            Borrow(books[9], "이영희", today.AddDays(-10));
            return books;
        }

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   // 한글 그대로 저장
        };

        public static List<Book> Load(string path) =>
            File.Exists(path)
                ? JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(path)) ?? []
                : SampleBooks(DateTime.Today);

        public static void Save(string path, List<Book> books)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(books, JsonOptions));
        }
    }
}
