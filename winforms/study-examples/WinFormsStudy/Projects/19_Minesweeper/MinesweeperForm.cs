using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 19. 미니 프로젝트: 지뢰찾기
    //
    //   위 도구 막대 : 난이도(cboLevel) · 최고 기록(btnRecords)
    //   pnlTop       : 남은 지뢰(lblMines) · 얼굴 버튼 = 새 게임(btnFace) · 시간(lblTime)
    //   pnlBoard     : 칸 버튼 81~480개. 디자이너가 아니라 코드(BuildButtons)로 만든다.
    //                  모든 칸이 이벤트 하나 Cell_MouseUp을 같이 쓰고, Tag에 (줄, 칸)을 넣어서 구분한다.
    //
    // 규칙(지뢰 놓기, 열기, 깃발)은 MineModels.cs의 MineBoard가 맡는다. 이 파일은 "보여 주기"만 한다.
    public partial class MinesweeperForm : Form
    {
        const int CellSize = 28;      // 칸 한 변 (px)
        const int BoardMargin = 12;   // 판 둘레 여백
        const int MinWidth = 380;     // 초급 판이 작아도 도구 막대가 잘리지 않게

        // 숫자 색: 1 파랑, 2 초록, 3 빨강, 4 남색, 5 갈색, 6 청록, 7 검정, 8 회색 (0번은 안 씀)
        static readonly Color[] NumberColors =
        [
            Color.Empty, Color.Blue, Color.Green, Color.Red, Color.Navy,
            Color.Maroon, Color.Teal, Color.Black, Color.Gray,
        ];
        static readonly Color OpenBack = Color.FromArgb(250, 250, 250);
        static readonly Color OpenBorder = Color.FromArgb(210, 210, 210);
        static readonly Color ExplodedBack = Color.FromArgb(240, 80, 80);

        readonly string _recordFile;
        readonly Font _cellFont = new("맑은 고딕", 11F, FontStyle.Bold);
        Dictionary<string, int> _records = new();
        MineBoard _board = new(MineLevel.All[0]);
        Button[,] _buttons = new Button[0, 0];
        int _seconds;

        public MinesweeperForm() : this(MineRecords.DefaultFile) { }

        public MinesweeperForm(string recordFile)
        {
            InitializeComponent();
            _recordFile = recordFile;

            try
            {
                _records = MineRecords.Load(_recordFile);
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"기록 파일을 읽지 못했어요. 기록 없이 시작해요.\n{ex.Message}", "불러오기 실패");
            }

            cboLevel.Items.AddRange(MineLevel.All);   // 콤보박스에는 MineLevel.ToString()이 보임
            cboLevel.SelectedIndex = 0;                // → cboLevel_SelectedIndexChanged → NewGame
        }

        MineLevel SelectedLevel => (MineLevel)cboLevel.SelectedItem!;

        // ---- 새 게임 ----

        void NewGame()
        {
            timer1.Stop();
            _seconds = 0;
            _board = new MineBoard(SelectedLevel);
            BuildButtons();
            UpdateTop();
            ShowBest();
            lblStatus.Text = "아무 칸이나 눌러 시작하세요. 오른쪽 클릭 = 깃발";
        }

        // 칸 버튼을 코드로 만든다. 고급은 480개라서 SuspendLayout으로 다 놓은 뒤 한 번에 배치한다.
        void BuildButtons()
        {
            int rows = _board.Rows, cols = _board.Cols;
            int width = Math.Max(cols * CellSize + BoardMargin * 2, MinWidth);
            int left = (width - cols * CellSize) / 2;   // 판이 창보다 좁으면 가운데로

            pnlBoard.SuspendLayout();

            // 전 판의 버튼 지우기. Controls.Clear()만 하면 버튼이 메모리에 남아서 Dispose까지 해 준다.
            var old = pnlBoard.Controls.Cast<Control>().ToArray();
            pnlBoard.Controls.Clear();
            foreach (var control in old) control.Dispose();

            _buttons = new Button[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var button = new Button
                    {
                        Location = new Point(left + c * CellSize, BoardMargin + r * CellSize),
                        Size = new Size(CellSize, CellSize),
                        Font = _cellFont,
                        Tag = (r, c),            // 어느 칸인지 기억 (이벤트에서 꺼내 씀)
                        TabStop = false,         // Tab 키로 480칸을 돌지 않게
                        UseVisualStyleBackColor = true,
                    };
                    button.MouseUp += Cell_MouseUp;   // 480개 모두 같은 이벤트
                    _buttons[r, c] = button;
                    pnlBoard.Controls.Add(button);
                }
            }

            pnlBoard.ResumeLayout();

            // 창 크기를 판에 맞추기 (FormBorderStyle = FixedSingle이라 사용자가 크기를 못 바꿈)
            ClientSize = new Size(width,
                toolStrip1.Height + pnlTop.Height + rows * CellSize + BoardMargin * 2 + statusStrip1.Height);
            lblMines.Left = BoardMargin;
            lblTime.Left = width - BoardMargin - lblTime.Width;
            btnFace.Left = (width - btnFace.Width) / 2;
        }

        private void cboLevel_SelectedIndexChanged(object? sender, EventArgs e) => NewGame();

        private void btnFace_Click(object? sender, EventArgs e) => NewGame();

        // F2 = 새 게임 (폼 KeyPreview = True라서 어느 칸에 있든 폼이 먼저 받음)
        private void MinesweeperForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                NewGame();
                e.Handled = true;
            }
        }

        // ---- 칸 누르기 ----

        // Click 이벤트는 왼쪽 버튼에서만 온다. 오른쪽 클릭도 받으려고 MouseUp을 쓰고 e.Button으로 나눈다.
        private void Cell_MouseUp(object? sender, MouseEventArgs e)
        {
            if (sender is not Button button || button.Tag is not ValueTuple<int, int> pos) return;
            if (!button.ClientRectangle.Contains(e.Location)) return;   // 누른 채로 칸 밖에서 뗐으면 취소
            if (_board.IsOver) return;

            var (r, c) = pos;
            bool wasStarted = _board.Started;
            List<(int R, int C)> changed;

            if (e.Button == MouseButtons.Right)
            {
                _board.ToggleMark(r, c);
                changed = [(r, c)];
            }
            else if (e.Button == MouseButtons.Left)
            {
                // 열린 숫자 칸을 누르면 주변 한꺼번에 열기, 덮인 칸이면 열기
                changed = _board.State(r, c) == MineCell.Open ? _board.Chord(r, c) : _board.Open(r, c);
            }
            else if (e.Button == MouseButtons.Middle)
            {
                changed = _board.Chord(r, c);
            }
            else return;

            if (!wasStarted && _board.Started)
            {
                _seconds = 1;   // 윈도우 지뢰찾기처럼 첫 칸을 열면 1초부터
                timer1.Start();
            }

            foreach (var (cr, cc) in changed) PaintCell(cr, cc);
            UpdateTop();

            if (_board.IsLost) EndGame(won: false);
            else if (_board.IsWon) EndGame(won: true);
            else if (changed.Count > 1) lblStatus.Text = $"{changed.Count}칸이 한꺼번에 열렸어요.";
            else if (e.Button == MouseButtons.Right) lblStatus.Text = $"깃발 {_board.FlagCount}개 · 남은 지뢰 {_board.MinesLeft}개";
        }

        // ---- 칸 모양 ----

        void PaintCell(int r, int c)
        {
            Button b = _buttons[r, c];
            MineCell state = _board.State(r, c);
            bool mine = _board.IsMine(r, c);

            if (state == MineCell.Open && !mine)
            {
                int n = _board.Adjacent(r, c);
                ShowOpen(b, n == 0 ? "" : n.ToString(), NumberColors[n], OpenBack);
            }
            else if (_board.IsLost && mine && state != MineCell.Flagged)
            {
                bool exploded = _board.Exploded == (r, c);
                ShowOpen(b, "●", Color.Black, exploded ? ExplodedBack : OpenBack);   // 밟은 지뢰만 빨간 바탕
            }
            else if (_board.IsLost && state == MineCell.Flagged && !mine)
            {
                ShowHidden(b, "✕", Color.Red);   // 깃발을 잘못 꽂은 칸
            }
            else if (state == MineCell.Flagged || (_board.IsWon && mine))
            {
                ShowHidden(b, "⚑", Color.Red);   // 이기면 남은 지뢰에 깃발을 자동으로
            }
            else if (state == MineCell.Question)
            {
                ShowHidden(b, "?", Color.DarkBlue);
            }
            else
            {
                ShowHidden(b, "", Color.Black);
            }
        }

        static void ShowHidden(Button b, string text, Color fore)
        {
            b.FlatStyle = FlatStyle.Standard;   // 볼록한 보통 버튼 = 아직 안 연 칸
            b.UseVisualStyleBackColor = true;
            b.Text = text;
            b.ForeColor = fore;
        }

        static void ShowOpen(Button b, string text, Color fore, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;       // 납작한 버튼 = 연 칸
            b.FlatAppearance.BorderColor = OpenBorder;
            b.FlatAppearance.MouseOverBackColor = back;   // 연 칸은 마우스를 올려도 색이 안 바뀌게
            b.FlatAppearance.MouseDownBackColor = back;
            b.BackColor = back;
            b.Text = text;
            b.ForeColor = fore;
        }

        void PaintAll()
        {
            for (int r = 0; r < _board.Rows; r++)
                for (int c = 0; c < _board.Cols; c++)
                    PaintCell(r, c);
        }

        void UpdateTop()
        {
            lblMines.Text = $"{(_board.IsWon ? 0 : _board.MinesLeft):000}";   // 이기면 깃발이 자동으로 다 꽂히니까 0
            lblTime.Text = $"{_seconds:000}";
            btnFace.Text = _board.IsLost ? "😵" : _board.IsWon ? "😎" : "🙂";
        }

        // ---- 시간 · 끝 · 기록 ----

        private void timer1_Tick(object? sender, EventArgs e)
        {
            if (_seconds < 999) _seconds++;
            lblTime.Text = $"{_seconds:000}";
        }

        void EndGame(bool won)
        {
            timer1.Stop();
            PaintAll();   // 지뢰 위치, 틀린 깃발, 자동 깃발을 한 번에 보여 주기
            UpdateTop();

            if (!won)
            {
                lblStatus.Text = "펑! 지뢰를 밟았어요. 얼굴을 누르면 다시 시작해요.";
                return;
            }

            string name = _board.Level.Name;
            bool newRecord = !_records.TryGetValue(name, out int best) || _seconds < best;
            if (newRecord)
            {
                _records[name] = _seconds;
                try
                {
                    MineRecords.Save(_recordFile, _records);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    MessageBox.Show(this, $"기록을 저장하지 못했어요.\n{ex.Message}", "저장 실패");
                }
            }
            ShowBest();
            lblStatus.Text = newRecord ? $"성공! {_seconds}초 · 새 기록이에요!" : $"성공! {_seconds}초";
        }

        void ShowBest() =>
            lblBest.Text = _records.TryGetValue(SelectedLevel.Name, out int best) ? $"최고 기록 {best}초" : "최고 기록 없음";

        private void btnRecords_Click(object? sender, EventArgs e)
        {
            var lines = MineLevel.All.Select(level =>
                $"{level.Name}    {(_records.TryGetValue(level.Name, out int best) ? $"{best}초" : "-")}");
            MessageBox.Show(this, string.Join("\n", lines), "최고 기록");
        }

        // 폼이 닫힐 때 칸 글꼴도 정리 (디자이너가 만든 컨트롤은 Designer.cs의 Dispose가 정리함)
        private void MinesweeperForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            timer1.Stop();
            _cellFont.Dispose();
        }
    }
}
