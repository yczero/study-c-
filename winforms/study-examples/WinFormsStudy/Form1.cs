using WinFormsStudy.Examples;
using WinFormsStudy.Projects;

namespace WinFormsStudy
{
    // 예제 메뉴. 화면(제목, 빈 FlowLayoutPanel)은 디자이너로 만들고,
    // 버튼은 아래 목록을 보고 코드로 만든다. (목록에 한 줄 추가하면 버튼도 하나 늘어남)
    public partial class Form1 : Form
    {
        readonly (string Title, Func<Form> Create)[] _examples =
        [
            ("01  버튼 · 라벨 · 텍스트박스 — 인사하기", () => new Ex01Hello()),
            ("02  계산기 — 버튼 여러 개를 이벤트 하나로", () => new Ex02Calculator()),
            ("03  선택 컨트롤 — 피자 주문", () => new Ex03Pizza()),
            ("04  날짜 · 숫자 — D-day, BMI, 투명도", () => new Ex04DateNumber()),
            ("05  배치 — Dock, Anchor, 패널 비교", () => new Ex05Layout()),
            ("06  메뉴 · 대화상자 — 미니 메모장", () => new Ex06Notepad()),
            ("07  여러 폼 — 창 사이 데이터 주고받기", () => new Ex07Friends()),
            ("08  DataGridView — 주소록 + 저장", () => new Ex08Contacts()),
            ("09  Timer — 스톱워치", () => new Ex09Stopwatch()),
            ("10  마우스 · 그리기 — 미니 그림판", () => new Ex10Paint()),
            ("11  ★ 미니 프로젝트 — 카페 키오스크", () => new KioskForm()),
            ("12  ★ 미니 프로젝트 — 도서 대여 관리", () => new LibraryForm()),
            ("13  ★ 미니 프로젝트 — 파일 탐색기", () => new ExplorerForm()),
            ("14  ★ 미니 프로젝트 — 일정 관리 + 알림", () => new PlannerForm()),
            ("15  ★ 미니 프로젝트 — 시험 문제 프로그램", () => new QuizStartForm()),
            ("19  ★ 미니 프로젝트 — 지뢰찾기", () => new MinesweeperForm()),
            ("20  ★ 미니 프로젝트 — 미니 그림판", () => new PaintForm()),
            ("21  ★ 미니 프로젝트 — 칸반 보드 (할 일 관리)", () => new KanbanForm()),
            ("22  ★ 미니 프로젝트 — 뽀모도로 타이머", () => new PomodoroForm()),
            ("24  ★ 심화 프로젝트 — 카페 주문 시스템 (키오스크 + 주방 + 웹)", OpenCafe),
            ("25  ★ 심화 프로젝트 — 영화관 좌석 예매 (창 두 개로 동시 예매)", OpenCinema),
            ("26  ★ UI 모음 — 동네 병원 프로그램 (컨트롤 40가지 넘게)", () => new HospitalForm()),
        ];

        public Form1()
        {
            InitializeComponent();

            foreach (var (title, create) in _examples)
            {
                var button = new Button
                {
                    Text = title,
                    Size = new Size(430, 42),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 0, 0, 0),
                    Cursor = Cursors.Hand,
                };
                button.Click += (_, _) => create().Show();   // 버튼마다 자기 예제 창 열기
                flpExamples.Controls.Add(button);
            }
        }

        // 24번은 창 두 개: 주방을 오른쪽에 먼저 띄우고, 키오스크를 돌려준다 (서버는 따로 켜 둬야 해요)
        static Form OpenCafe()
        {
            new CafeKitchenForm { StartPosition = FormStartPosition.Manual, Location = new Point(960, 60) }.Show();
            return new CafeKioskForm { StartPosition = FormStartPosition.Manual, Location = new Point(40, 60) };
        }

        // 25번도 창 두 개: 한쪽에서 좌석을 누르면 다른 쪽이 회색으로 바뀌는 것을 보려고
        static Form OpenCinema()
        {
            new CinemaForm { StartPosition = FormStartPosition.Manual, Location = new Point(960, 40) }.Show();
            return new CinemaForm { StartPosition = FormStartPosition.Manual, Location = new Point(60, 40) };
        }
    }
}
