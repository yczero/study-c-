using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsStudy.Projects
{
    // 21. 칸반 보드의 데이터와 규칙. 화면 코드는 하나도 없다.
    //
    //   KanbanItem   : 카드 한 장 (제목, 메모, 중요도, 마감일, 태그, 체크리스트)
    //   KanbanBoard  : 카드 목록 + 옮기기 · 지우기 · 되돌리기
    //   KanbanFilter : 검색어 · 태그 · 마감 지남
    //   KanbanStore  : JSON 저장 · 읽기, 처음 실행할 때 보여 줄 예시 카드, 마크다운 내보내기

    public enum CardStatus { Todo, Doing, Done }

    public enum CardPriority { Low, Normal, High }

    public static class KanbanText
    {
        public static string Name(CardStatus s) => s switch
        {
            CardStatus.Todo => "할 일",
            CardStatus.Doing => "하는 중",
            _ => "완료",
        };

        public static string Name(CardPriority p) => p switch
        {
            CardPriority.Low => "낮음",
            CardPriority.High => "높음",
            _ => "보통",
        };
    }

    public class ChecklistItem
    {
        public string Text { get; set; } = "";
        public bool Done { get; set; }
    }

    public class KanbanItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public string Note { get; set; } = "";
        public CardStatus Status { get; set; }
        public CardPriority Priority { get; set; } = CardPriority.Normal;
        public DateTime? Due { get; set; }                 // null = 마감일 없음
        public List<string> Tags { get; set; } = new();
        public List<ChecklistItem> Checklist { get; set; } = new();
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime? Completed { get; set; }           // 완료 칸에 들어간 때

        public int ChecklistDone => Checklist.Count(c => c.Done);

        // 마감이 지났나 (완료한 카드는 아니라고 봄)
        public bool IsOverdue(DateTime today) => Due is DateTime d && Status != CardStatus.Done && d.Date < today.Date;

        // 오늘부터 2일 안에 마감
        public bool IsDueSoon(DateTime today) =>
            Due is DateTime d && Status != CardStatus.Done && d.Date >= today.Date && (d.Date - today.Date).TotalDays <= 2;

        // 복제: 새 Id, 체크리스트도 새로 복사 (같은 리스트를 같이 쓰면 한쪽을 고칠 때 둘 다 바뀜)
        public KanbanItem Duplicate() => new()
        {
            Title = Title + " (복사)",
            Note = Note,
            Status = Status,
            Priority = Priority,
            Due = Due,
            Tags = new List<string>(Tags),
            Checklist = Checklist.Select(c => new ChecklistItem { Text = c.Text, Done = c.Done }).ToList(),
        };
    }

    public class KanbanBoard
    {
        // 한 목록에 세 칸의 카드가 섞여 있다. 같은 칸 안의 순서 = 이 목록 안의 순서.
        public List<KanbanItem> Items { get; set; } = new();

        public IEnumerable<KanbanItem> Column(CardStatus status) => Items.Where(i => i.Status == status);

        public IEnumerable<string> AllTags() =>
            Items.SelectMany(i => i.Tags).Distinct(StringComparer.CurrentCultureIgnoreCase).Order(StringComparer.CurrentCulture);

        public void Add(KanbanItem item, CardStatus status)
        {
            item.Status = status;
            Items.Add(item);
        }

        // item을 to 칸의 before 카드 바로 앞에 넣는다. before가 null이면 그 칸의 맨 뒤.
        public void Move(KanbanItem item, CardStatus to, KanbanItem? before)
        {
            if (ReferenceEquals(item, before)) return;   // 자기 자신 앞 = 제자리

            Items.Remove(item);
            SetStatus(item, to);

            int index;
            if (before is not null && Items.Contains(before))
            {
                index = Items.IndexOf(before);
            }
            else
            {
                // 그 칸의 마지막 카드 바로 뒤. 칸이 비어 있으면 목록 맨 뒤.
                int last = Items.FindLastIndex(i => i.Status == to);
                index = last < 0 ? Items.Count : last + 1;
            }
            Items.Insert(index, item);
        }

        // 옆 칸으로 (Ctrl+← / Ctrl+→)
        public bool MoveSideways(KanbanItem item, int direction)
        {
            int next = (int)item.Status + direction;
            if (next < 0 || next > (int)CardStatus.Done) return false;
            Move(item, (CardStatus)next, null);
            return true;
        }

        // 지우고, 되돌릴 때 쓸 원래 위치를 돌려준다
        public int Remove(KanbanItem item)
        {
            int index = Items.IndexOf(item);
            if (index >= 0) Items.RemoveAt(index);
            return index;
        }

        public void Restore(KanbanItem item, int index) => Items.Insert(Math.Clamp(index, 0, Items.Count), item);

        static void SetStatus(KanbanItem item, CardStatus to)
        {
            if (to == CardStatus.Done && item.Status != CardStatus.Done) item.Completed = DateTime.Now;
            if (to != CardStatus.Done) item.Completed = null;
            item.Status = to;
        }
    }

    public class KanbanFilter
    {
        public string Text { get; set; } = "";
        public string? Tag { get; set; }          // null = 모든 태그
        public bool OverdueOnly { get; set; }

        public bool IsEmpty => string.IsNullOrWhiteSpace(Text) && Tag is null && !OverdueOnly;

        public bool Matches(KanbanItem item, DateTime today)
        {
            if (OverdueOnly && !item.IsOverdue(today)) return false;
            if (Tag is not null && !item.Tags.Contains(Tag, StringComparer.CurrentCultureIgnoreCase)) return false;

            string text = Text.Trim();
            if (text.Length == 0) return true;
            return item.Title.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                || item.Note.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                || item.Tags.Any(t => t.Contains(text, StringComparison.CurrentCultureIgnoreCase))
                || item.Checklist.Any(c => c.Text.Contains(text, StringComparison.CurrentCultureIgnoreCase));
        }
    }

    public static class KanbanStore
    {
        public static readonly string DefaultFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "kanban.json");

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() },   // 상태를 0, 1, 2 대신 "Todo", "Doing"으로 저장
        };

        public static KanbanBoard Load(string path) =>
            File.Exists(path)
                ? JsonSerializer.Deserialize<KanbanBoard>(File.ReadAllText(path), JsonOptions) ?? new KanbanBoard()
                : Sample();

        public static void Save(string path, KanbanBoard board)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(board, JsonOptions));
        }

        // 처음 실행하면 빈 보드 대신 예시 카드 몇 장
        public static KanbanBoard Sample()
        {
            DateTime today = DateTime.Today;
            var board = new KanbanBoard();
            board.Add(new KanbanItem
            {
                Title = "WinForms 21번 README 쓰기",
                Priority = CardPriority.High,
                Due = today.AddDays(1),
                Tags = { "공부", "깃허브" },
                Checklist = { new() { Text = "화면 그림", Done = true }, new() { Text = "번호 표" }, new() { Text = "기능 흐름" } },
            }, CardStatus.Todo);
            board.Add(new KanbanItem { Title = "C# LINQ 복습", Tags = { "공부" }, Due = today.AddDays(5) }, CardStatus.Todo);
            board.Add(new KanbanItem { Title = "운동 30분", Priority = CardPriority.Low, Tags = { "생활" } }, CardStatus.Todo);
            board.Add(new KanbanItem
            {
                Title = "드래그 앤 드롭 이해하기",
                Priority = CardPriority.High,
                Due = today.AddDays(-1),
                Tags = { "공부" },
                Checklist = { new() { Text = "DoDragDrop", Done = true }, new() { Text = "DragOver", Done = true }, new() { Text = "DragDrop" } },
            }, CardStatus.Doing);
            board.Add(new KanbanItem { Title = "장보기", Tags = { "생활" }, Due = today }, CardStatus.Doing);
            board.Add(new KanbanItem { Title = "지뢰찾기 만들기", Tags = { "공부", "깃허브" } }, CardStatus.Done);
            board.Add(new KanbanItem { Title = "미니 그림판 만들기", Tags = { "공부", "깃허브" } }, CardStatus.Done);
            foreach (var item in board.Column(CardStatus.Done)) item.Completed = DateTime.Now;
            return board;
        }

        // 마크다운 체크박스 목록으로 내보내기 (깃허브 README에 붙여 넣으면 체크박스로 보임)
        public static string ToMarkdown(KanbanBoard board)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"# 칸반 보드 ({DateTime.Now:yyyy-MM-dd})");
            foreach (CardStatus status in Enum.GetValues<CardStatus>())
            {
                sb.AppendLine();
                sb.AppendLine($"## {KanbanText.Name(status)}");
                sb.AppendLine();
                foreach (var item in board.Column(status))
                {
                    string check = status == CardStatus.Done ? "x" : " ";
                    var extra = new List<string> { KanbanText.Name(item.Priority) };
                    if (item.Due is DateTime d) extra.Add($"마감 {d:M/d}");
                    if (item.Checklist.Count > 0) extra.Add($"체크 {item.ChecklistDone}/{item.Checklist.Count}");
                    string tags = string.Concat(item.Tags.Select(t => $" #{t}"));
                    sb.AppendLine($"- [{check}] **{item.Title}** ({string.Join(", ", extra)}){tags}");
                }
            }
            return sb.ToString();
        }
    }
}
