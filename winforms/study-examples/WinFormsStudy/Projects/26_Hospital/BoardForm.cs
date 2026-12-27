namespace WinFormsStudy.Projects
{
    // 대기실 전광판. 의사마다 한 칸: 지금 진료 중인 분 + 기다리는 분들. 환자를 부르면 6초 동안 크게 띄운다.
    public partial class BoardForm : Form
    {
        readonly HospitalStore _store;
        readonly Dictionary<string, (Label Now, Label Next)> _cells = [];
        DateTime _callUntil;

        public BoardForm(HospitalStore store)
        {
            InitializeComponent();
            _store = store;
            DoubleBuffered = true;
            lblCall.BringToFront();   // 표와 같은 자리에 겹쳐 있어서 맨 앞으로
            BuildCells();
            store.Changed += Reload;
            store.Called += OnCalled;
            Reload();
            lblNotice.Left = Width;
            timerClock_Tick(null, EventArgs.Empty);   // 첫 1초 동안 시계가 비어 있지 않게
        }

        void BuildCells()   // 의사 수만큼 칸을 코드로 (3칸씩)
        {
            const int perRow = 3;
            int rows = (HospitalStore.Doctors.Length + perRow - 1) / perRow;
            tblBoard.ColumnCount = perRow;
            tblBoard.RowCount = rows;
            for (int i = 0; i < perRow; i++) tblBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / perRow));
            for (int i = 0; i < rows; i++) tblBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
            for (int i = 0; i < HospitalStore.Doctors.Length; i++)
            {
                var d = HospitalStore.Doctors[i];
                var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(8), BackColor = Color.White };
                var now = MakeLabel(DockStyle.Fill, 26, Color.FromArgb(0, 121, 107));
                var next = MakeLabel(DockStyle.Bottom, 12, Color.DimGray);
                var title = MakeLabel(DockStyle.Top, 14, Color.Black);
                title.Text = $"{d.Dept}  {d.Name} 선생님";
                panel.Controls.AddRange([now, next, title]);   // Fill을 먼저 넣어야 나머지 자리를 채운다
                tblBoard.Controls.Add(panel, i % perRow, i / perRow);
                _cells[d.Name] = (now, next);
            }
        }

        static Label MakeLabel(DockStyle dock, float size, Color color) => new()
        {
            Dock = dock, Height = 46, TextAlign = ContentAlignment.MiddleCenter, ForeColor = color, Font = new Font("맑은 고딕", size, FontStyle.Bold), AutoEllipsis = true,
        };

        // 전광판은 누구나 보므로 이름 가운데를 가린다: 홍길동 → 홍*동, 한결 → 한*
        public static string Mask(string name) => name.Length <= 1 ? name : name.Length == 2 ? name[0] + "*" : name[0] + new string('*', name.Length - 2) + name[^1];

        string NameOf(Visit v) => $"{v.No}번 {Mask(_store.PatientOf(v.PatientId).Name)}";

        void Reload()
        {
            var s = _store.Data.Settings;
            lblHospital.Text = s.HospitalName;
            BackColor = pnlTop.BackColor = tblBoard.BackColor = s.BoardColor;
            lblNotice.Text = s.Notice;
            foreach (var (doctor, cell) in _cells)
            {
                var waiting = _store.Waiting(doctor).ToList();
                cell.Now.Text = _store.InRoom(doctor) is { } v ? NameOf(v) : "-";
                cell.Next.Text = waiting.Count == 0 ? "기다리는 분 없음" : $"다음  {string.Join("  ", waiting.Take(3).Select(NameOf))}{(waiting.Count > 3 ? $"  외 {waiting.Count - 3}명" : "")}";
            }
        }

        void OnCalled(Visit v)
        {
            var d = HospitalStore.Doctors.First(x => x.Name == v.Doctor);
            lblCall.Text = $"{NameOf(v)} 님\n{d.Dept} {d.Name} 진료실";
            lblCall.Visible = true;
            _callUntil = DateTime.Now.AddSeconds(6);
        }

        private void timerClock_Tick(object? sender, EventArgs e) => lblClock.Text = DateTime.Now.ToString("HH:mm");

        private void timerNotice_Tick(object? sender, EventArgs e)   // 흐르는 글자: 조금씩 왼쪽으로, 다 지나가면 오른쪽 끝에서 다시
        {
            lblNotice.Left -= 2;
            if (lblNotice.Right < 0) lblNotice.Left = pnlNotice.Width;
            // 부르는 글자 지우기도 여기서. 빠른 타이머가 바쁘면 1초 타이머(timerClock)는 늦게 올 수 있다
            if (lblCall.Visible && DateTime.Now >= _callUntil) lblCall.Visible = false;
        }

        // ---- 전체 화면 ----

        public void SetFullScreen(bool full, Screen mainScreen)
        {
            if (full)
            {
                // 모니터가 두 개면 메인 창이 없는 쪽에
                var target = Screen.AllScreens.FirstOrDefault(s => !s.Equals(mainScreen)) ?? mainScreen;
                WindowState = FormWindowState.Normal;   // 최대화된 채로는 다른 모니터로 못 옮김
                FormBorderStyle = FormBorderStyle.None;
                Bounds = target.Bounds;
            }
            else if (FormBorderStyle == FormBorderStyle.None)
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                ClientSize = new Size(1000, 620);
                CenterToScreen();
            }
        }

        private void BoardForm_KeyDown(object? sender, KeyEventArgs e)   // KeyPreview = true라서 폼이 먼저 받는다
        {
            if (e.KeyCode == Keys.Escape) SetFullScreen(false, Screen.FromControl(this));
        }

        private void BoardForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // 안 떼면 닫힌 창에 계속 알림이 와서 오류가 난다
            _store.Changed -= Reload;
            _store.Called -= OnCalled;
        }
    }
}
