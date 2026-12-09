using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WinFormsStudy.Projects
{
    public enum QuestionType
    {
        Choice,     // 객관식 (하나 고르기)
        Multi,      // 여러 개 고르기
        OX,         // O / X
        Short,      // 단답형 (글자로 쓰기)
    }

    // 문제 하나
    public class Question
    {
        public int Id { get; set; }
        public string Subject { get; set; } = "";
        public QuestionType Type { get; set; }
        public string Text { get; set; } = "";
        public List<string> Choices { get; set; } = [];   // 객관식·여러 개 고르기의 보기
        public List<string> Answers { get; set; } = [];   // 정답 글자들 (OX는 "O" 또는 "X", 단답은 인정하는 답 여러 개)
        public string Explain { get; set; } = "";         // 해설

        // 표(DataGridView)에 보일 글자
        [JsonIgnore] public string TypeText => QuizService.TypeName(Type);
        [JsonIgnore] public string AnswerText => string.Join(", ", Answers);
    }

    // 시험 한 번 본 기록 (최근 기록 표에 보임)
    public class ExamRecord
    {
        public DateTime At { get; set; }
        public string Name { get; set; } = "";
        public string Subject { get; set; } = "";
        public int Correct { get; set; }
        public int Total { get; set; }
        public int Seconds { get; set; }

        [JsonIgnore] public int Score => Total == 0 ? 0 : Correct * 100 / Total;
        [JsonIgnore] public string ScoreText => $"{Score}점 ({Correct}/{Total})";
    }

    // 시험이 끝난 뒤 결과 화면에 넘겨줄 것
    public class ExamResult
    {
        public required string Name { get; init; }
        public required string Subject { get; init; }
        public required List<Question> Questions { get; init; }
        public required List<string>[] Given { get; init; }   // 문제마다 내가 고른 답
        public required TimeSpan Elapsed { get; init; }

        public bool IsCorrect(int index) => QuizService.Grade(Questions[index], Given[index]);
        public int Correct => Enumerable.Range(0, Questions.Count).Count(IsCorrect);

        public ExamRecord ToRecord(DateTime at) => new()
        {
            At = at, Name = Name, Subject = Subject,
            Correct = Correct, Total = Questions.Count, Seconds = (int)Elapsed.TotalSeconds,
        };
    }

    public static class QuizService
    {
        public const string AllSubjects = "전체 섞기";

        public static string TypeName(QuestionType type) => type switch
        {
            QuestionType.Choice => "객관식",
            QuestionType.Multi => "여러 개 고르기",
            QuestionType.OX => "O/X",
            _ => "단답형",
        };

        public static List<string> Subjects(IEnumerable<Question> bank) =>
            bank.Select(q => q.Subject).Distinct().Order().ToList();

        // 과목에서 count개를 뽑아 순서를 섞음. 보기 순서도 섞을 수 있음 (원본은 그대로 두고 복사본을 섞음)
        public static List<Question> Pick(IEnumerable<Question> bank, string subject, int count, bool shuffleChoices, Random random)
        {
            var picked = bank.Where(q => subject == AllSubjects || q.Subject == subject)
                             .OrderBy(_ => random.Next())
                             .Take(count)
                             .ToList();
            if (!shuffleChoices) return picked;

            return picked.Select(q => new Question
            {
                Id = q.Id, Subject = q.Subject, Type = q.Type, Text = q.Text, Explain = q.Explain,
                Answers = [.. q.Answers],
                Choices = [.. q.Choices.OrderBy(_ => random.Next())],
            }).ToList();
        }

        // 채점: 단답은 띄어쓰기·대소문자를 무시하고 인정 답 중 하나와 같으면 정답,
        //       나머지는 고른 것과 정답이 "똑같은 묶음"이어야 정답 (여러 개 고르기에서 하나라도 빠지면 틀림)
        public static bool Grade(Question q, IReadOnlyCollection<string> given)
        {
            if (q.Type == QuestionType.Short)
            {
                string mine = Normalize(given.FirstOrDefault() ?? "");
                return mine != "" && q.Answers.Any(a => Normalize(a) == mine);
            }
            return given.Count > 0 && given.ToHashSet().SetEquals(q.Answers);
        }

        static string Normalize(string s) => string.Concat(s.Where(c => !char.IsWhiteSpace(c))).ToLowerInvariant();

        // 문제 편집 창에서 저장 전에 검사. 문제가 없으면 null
        public static string? Validate(Question q)
        {
            if (string.IsNullOrWhiteSpace(q.Subject)) return "과목을 입력하세요.";
            if (string.IsNullOrWhiteSpace(q.Text)) return "문제를 입력하세요.";
            switch (q.Type)
            {
                case QuestionType.Choice or QuestionType.Multi:
                    if (q.Choices.Count < 2) return "보기를 2개 이상 넣으세요.";
                    if (q.Choices.Distinct().Count() != q.Choices.Count) return "같은 보기가 두 번 있어요.";
                    if (q.Answers.Count == 0) return "정답 보기를 체크하세요.";
                    if (q.Type == QuestionType.Choice && q.Answers.Count != 1) return "객관식은 정답이 하나여야 해요. (여러 개면 유형을 '여러 개 고르기'로)";
                    if (!q.Answers.All(q.Choices.Contains)) return "정답이 보기에 없어요.";
                    break;
                case QuestionType.OX:
                    if (q.Answers is not ["O"] and not ["X"]) return "O 또는 X를 고르세요.";
                    break;
                case QuestionType.Short:
                    if (q.Answers.Count == 0) return "인정할 정답을 하나 이상 넣으세요.";
                    break;
            }
            return null;
        }

        public static int NextId(IEnumerable<Question> bank) => bank.Select(q => q.Id).DefaultIfEmpty(0).Max() + 1;

        // ---- 저장 ----

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() },   // 파일에 "Choice"처럼 글자로 저장 (숫자보다 읽기 쉬움)
        };

        public static List<T> Load<T>(string path, Func<List<T>> whenMissing) =>
            File.Exists(path) ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), JsonOptions) ?? [] : whenMissing();

        public static void Save<T>(string path, List<T> items)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(items, JsonOptions));
        }

        // 처음 실행할 때 쓰는 예시 문제
        public static List<Question> SampleBank()
        {
            int id = 0;
            Question Q(string subject, QuestionType type, string text, string[] choices, string[] answers, string explain) =>
                new() { Id = ++id, Subject = subject, Type = type, Text = text, Choices = [.. choices], Answers = [.. answers], Explain = explain };

            const string Cs = "C# 기초", Wf = "WinForms", Gk = "일반 상식";
            var C = QuestionType.Choice; var M = QuestionType.Multi; var O = QuestionType.OX; var S = QuestionType.Short;
            return
            [
                Q(Cs, C, "정수를 담는 C# 자료형은?", ["string", "int", "bool", "char"], ["int"], "int는 32비트 정수예요."),
                Q(Cs, C, "int x = 7 / 2; 의 값은?", ["3", "3.5", "4", "오류"], ["3"], "정수끼리 나누면 소수점 아래를 버려요."),
                Q(Cs, M, "참조 형식(reference type)을 모두 고르세요.", ["string", "int", "List<int>", "DateTime"], ["string", "List<int>"], "int와 DateTime은 값 형식(struct)이에요."),
                Q(Cs, O, "C#에서 string은 한 번 만든 뒤 글자를 바꿀 수 없다.", [], ["O"], "string은 불변이에요. 바꾸는 것처럼 보이는 메서드는 새 string을 돌려줘요."),
                Q(Cs, O, "List<T>의 첫 번째 항목 번호(인덱스)는 1이다.", [], ["X"], "0부터 시작해요."),
                Q(Cs, S, "조건이 참인 동안 반복하는 키워드는? (영어 소문자)", [], ["while"], "for, foreach, do-while도 반복문이에요."),
                Q(Cs, S, "값이 없음을 나타내는 키워드는?", [], ["null"], "string? 처럼 ?를 붙이면 null을 담을 수 있다고 표시해요."),
                Q(Cs, C, "목록에서 조건에 맞는 것만 거르는 LINQ 메서드는?", ["Select", "Where", "OrderBy", "Count"], ["Where"], "Select는 모양을 바꾸고, Where는 거르고, OrderBy는 정렬해요."),

                Q(Wf, C, "버튼을 눌렀을 때 실행되는 이벤트는?", ["Load", "Click", "Paint", "Resize"], ["Click"], "디자이너에서 버튼을 더블클릭하면 Click 이벤트 메서드가 생겨요."),
                Q(Wf, C, "같은 GroupBox 안에서 하나만 선택되는 컨트롤은?", ["CheckBox", "RadioButton", "ComboBox", "ListBox"], ["RadioButton"], "CheckBox는 여러 개를 동시에 켤 수 있어요."),
                Q(Wf, M, "목록에서 고르는 컨트롤을 모두 고르세요.", ["ListBox", "ComboBox", "Label", "CheckedListBox"], ["ListBox", "ComboBox", "CheckedListBox"], "Label은 글자를 보여 주기만 해요."),
                Q(Wf, O, "Timer의 Interval 단위는 초(second)다.", [], ["X"], "밀리초예요. 1000 = 1초."),
                Q(Wf, O, "ShowDialog()로 연 창이 닫힐 때까지 다음 줄은 실행되지 않는다.", [], ["O"], "Show()는 바로 다음 줄로 넘어가요."),
                Q(Wf, S, "컨트롤을 부모 영역에 가득 채우는 Dock 값은?", [], ["Fill", "DockStyle.Fill"], "Top, Bottom, Left, Right, Fill, None이 있어요."),
                Q(Wf, S, "입력 칸 옆에 빨간 느낌표를 띄우는 컴포넌트는?", [], ["ErrorProvider"], "SetError(컨트롤, \"메시지\")로 띄우고 \"\"로 지워요."),
                Q(Wf, C, "디자이너가 만든 코드가 들어 있는 파일은?", ["Form1.cs", "Form1.Designer.cs", "Program.cs", "Form1.resx"], ["Form1.Designer.cs"], "InitializeComponent()가 이 파일에 있어요."),

                Q(Gk, C, "대한민국의 수도는?", ["부산", "서울", "인천", "대전"], ["서울"], ""),
                Q(Gk, M, "짝수를 모두 고르세요.", ["2", "3", "8", "11"], ["2", "8"], "2로 나누어떨어지면 짝수예요."),
                Q(Gk, O, "1시간은 3600초다.", [], ["O"], "60분 × 60초"),
                Q(Gk, S, "물이 어는 온도는 섭씨 몇 도? (숫자만)", [], ["0"], ""),
                Q(Gk, C, "1KB는 몇 바이트? (컴퓨터에서 흔히 쓰는 값)", ["100", "1000", "1024", "2048"], ["1024"], "2의 10제곱이에요. 1000으로 쓰기도 해요."),
                Q(Gk, O, "일주일은 8일이다.", [], ["X"], ""),
            ];
        }
    }
}
