using System.Runtime.InteropServices;

namespace WinFormsStudy.Projects
{
    // 26. 동네 병원 프로그램 — 메인 창
    //
    //   treeDoctors : 진료과 → 의사. 여기서 고른 의사가 진료 탭의 주인공
    //   tabMain     : 접수 · 진료 · 예약 · 통계. 탭마다 UserControl 하나 (파일을 나눠서 읽기 쉽게)
    //   전광판       : 따로 뜨는 창 (BoardForm)
    //
    // 화면끼리는 서로를 몰라요. 모두 HospitalStore 하나를 보고, Changed 이벤트가 오면 자기 것만 다시 그려요.
    public partial class HospitalForm : Form
    {
        readonly HospitalStore _store;
        readonly ReceptionView _reception;
        readonly ExamView _exam;
        readonly ReservationView _reservation;
        readonly StatsView _stats;
        readonly HashSet<int> _reminded = [];   // 이미 알려 준 예약
        BoardForm? _board;
        dynamic? _voice;                        // 윈도우 음성 (SAPI)

        public HospitalForm() : this(new HospitalStore()) { }

        public HospitalForm(HospitalStore store)
        {
            InitializeComponent();
            _store = store;
            // 탭에 UserControl 끼우기
            pageReception.Controls.Add(_reception = new ReceptionView(store) { Dock = DockStyle.Fill });
            pageExam.Controls.Add(_exam = new ExamView(store) { Dock = DockStyle.Fill });
            pageReservation.Controls.Add(_reservation = new ReservationView(store) { Dock = DockStyle.Fill });
            pageStats.Controls.Add(_stats = new StatsView(store) { Dock = DockStyle.Fill });
            _reception.Message += ShowMessage;
            _exam.Message += ShowMessage;
            _reservation.Message += ShowMessage;
            _stats.Message += ShowMessage;
            _reception.PatientRegistered += SelectDoctor;

            foreach (var color in new[] { Color.SteelBlue, Color.Silver, Color.Orange, Color.SeaGreen }) imageList1.Images.Add(Dot(color));
            notifyIcon1.Icon = SystemIcons.Application;
            BuildTree();
            _store.Changed += RefreshAll;
            _store.Called += OnCalled;
            RefreshAll();
        }

        private void HospitalForm_Load(object? sender, EventArgs e)
        {
            timer1_Tick(null, EventArgs.Empty);
            if (_store.LoadWarning is { } warning) MessageBox.Show(this, warning, "저장 파일", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ---- 왼쪽 의사 목록 (TreeView) ----

        static Bitmap Dot(Color color)   // 그림 파일 없이 동그라미 아이콘 만들기
        {
            var bmp = new Bitmap(16, 16);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, 3, 3, 10, 10);
            return bmp;
        }

        void BuildTree()
        {
            foreach (var dept in HospitalStore.Doctors.GroupBy(d => d.Dept))
            {
                var parent = treeDoctors.Nodes.Add(dept.Key);
                foreach (var doctor in dept) parent.Nodes.Add(new TreeNode(doctor.Name) { Tag = doctor });
            }
            treeDoctors.ExpandAll();
            treeDoctors.SelectedNode = treeDoctors.Nodes[0].Nodes[0];
        }

        IEnumerable<TreeNode> DoctorNodes => treeDoctors.Nodes.Cast<TreeNode>().SelectMany(n => n.Nodes.Cast<TreeNode>());

        void SelectDoctor(string doctor) => treeDoctors.SelectedNode = DoctorNodes.First(n => ((Doctor)n.Tag!).Name == doctor);

        private void treeDoctors_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is Doctor doctor) _exam.SetDoctor(doctor);
            else if (e.Node?.FirstNode is { } first) treeDoctors.SelectedNode = first;   // 진료과를 누르면 그 과의 첫 의사
        }

        // ---- 다시 그리기 ----

        void RefreshAll()
        {
            Text = $"26 동네 병원 프로그램 — {_store.Data.Settings.HospitalName}";
            foreach (var node in DoctorNodes)
            {
                string name = ((Doctor)node.Tag!).Name;
                int waiting = _store.Waiting(name).Count();
                node.Text = waiting == 0 ? name : $"{name}  (대기 {waiting})";
                // 그림: 진료 중 초록 / 기다리는 분 있음 주황 / 없음 회색
                node.ImageIndex = node.SelectedImageIndex = _store.InRoom(name) != null ? 3 : waiting > 0 ? 2 : 1;
            }
            var today = _store.Today.Where(v => v.State != VisitState.Cancelled).ToList();
            int done = today.Count(v => v.State == VisitState.Done);
            lblProgress.Text = $"오늘 진료 {done} / {today.Count}";
            prgToday.Maximum = Math.Max(1, today.Count);   // Maximum이 0이면 막대가 이상해지므로 최소 1
            prgToday.Value = done;
        }

        void ShowMessage(string text) => lblMessage.Text = text;

        // ---- 메뉴 · 도구 모음 ----

        private void tsbNew_Click(object? sender, EventArgs e)
        {
            tabMain.SelectedTab = pageReception;
            _reception.StartNew();
        }

        private void tsbCall_Click(object? sender, EventArgs e)
        {
            tabMain.SelectedTab = pageExam;
            _exam.CallNext();
        }

        private void tstFind_TextChanged(object? sender, EventArgs e)
        {
            tabMain.SelectedTab = pageReception;
            _reception.Filter(tstFind.Text);
            tstFind.Focus();   // 탭을 바꾸면 커서가 옮겨 가므로 다시 가져오기
        }

        private void mniTab_Click(object? sender, EventArgs e) =>   // 메뉴 네 개가 이벤트 하나를 같이 쓴다
            tabMain.SelectedIndex = mnuView.DropDownItems.IndexOf((ToolStripItem)sender!);

        private void tabMain_SelectedIndexChanged(object? sender, EventArgs e) => _exam.SaveDraft();

        private void mniTree_Click(object? sender, EventArgs e) => splitMain.Panel1Collapsed = !splitMain.Panel1Collapsed;

        private void mniBackup_Click(object? sender, EventArgs e)
        {
            _exam.SaveDraft();
            dlgSave.FileName = $"병원백업_{DateTime.Now:yyyyMMdd_HHmm}.json";
            if (dlgSave.ShowDialog(this) != DialogResult.OK) return;
            if (HospitalUi.Try(this, () => _store.SaveTo(dlgSave.FileName))) ShowMessage($"백업했어요: {dlgSave.FileName}");
        }

        private void mniRestore_Click(object? sender, EventArgs e)
        {
            if (dlgOpen.ShowDialog(this) != DialogResult.OK) return;
            if (MessageBox.Show(this, "지금 자료를 지우고 백업 파일의 자료로 바꿔요. 계속할까요?", "백업 불러오기",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            if (HospitalUi.Try(this, () => _store.Restore(dlgOpen.FileName))) ShowMessage("백업을 불러왔어요.");
        }

        private void mniSettings_Click(object? sender, EventArgs e)
        {
            using var dialog = new SettingsDialog(_store);
            if (dialog.ShowDialog(this) == DialogResult.OK) ShowMessage("설정을 저장했어요.");
        }

        private void mniExit_Click(object? sender, EventArgs e) => Close();

        // ---- 전광판 ----

        private void mniBoardWindow_Click(object? sender, EventArgs e) => ShowBoard(false);
        private void mniBoardFull_Click(object? sender, EventArgs e) => ShowBoard(true);
        private void mniBoardClose_Click(object? sender, EventArgs e) => _board?.Close();

        void ShowBoard(bool full)
        {
            if (_board is null || _board.IsDisposed)
            {
                _board = new BoardForm(_store);
                _board.Show();   // Show(this)로 하면 메인 창을 줄일 때 같이 줄어듦 → 주인 없이 띄움
            }
            _board.SetFullScreen(full, Screen.FromControl(this));
            _board.Activate();
        }

        // ---- 환자 부르기: 음성 ----

        void OnCalled(Visit visit)
        {
            var doctor = HospitalStore.Doctors.First(d => d.Name == visit.Doctor);
            string text = $"{visit.No}번 {_store.PatientOf(visit.PatientId).Name} 님, {doctor.Dept} {doctor.Name} 선생님 진료실로 들어오세요.";
            ShowMessage(text);
            if (!_store.Data.Settings.Voice) return;
            try
            {
                // 윈도우에 들어 있는 음성 기능(COM). 패키지를 더 깔지 않아도 된다. dynamic = 실행할 때 메서드를 찾음
                _voice ??= Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice", throwOnError: true)!);
                _voice!.Speak(text, 1 | 2);   // 1 = 기다리지 않기, 2 = 읽던 것 멈추고 새로 읽기
            }
            catch (COMException)
            {
                ShowMessage(text + "  (이 컴퓨터에서는 음성을 쓸 수 없어요)");
            }
        }

        // ---- 시계 · 예약 알림 ----

        private void timer1_Tick(object? sender, EventArgs e)
        {
            var now = DateTime.Now;
            lblClock.Text = now.ToString("M월 d일 (ddd) HH:mm:ss");
            var soon = _store.Data.Reservations.FirstOrDefault(r => r.Start > now && r.Start <= now.AddMinutes(10) && !_reminded.Contains(r.Id));
            if (soon is null) return;
            _reminded.Add(soon.Id);
            notifyIcon1.ShowBalloonTip(5000, "곧 예약이 있어요", $"{soon.Start:HH:mm}  {_store.PatientOf(soon.PatientId).Name} 님 · {soon.Doctor} 선생님", ToolTipIcon.Info);
        }

        private void notifyIcon1_BalloonTipClicked(object? sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
            tabMain.SelectedTab = pageReservation;
        }

        private void HospitalForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _exam.SaveDraft();              // 쓰던 진료 기록을 잃지 않게
            notifyIcon1.Visible = false;    // 안 하면 트레이에 아이콘이 남아 있는 일이 있음
            _board?.Close();
        }
    }

    static class HospitalUi
    {
        // "안 돼요"(규칙)와 파일 오류를 메시지 상자로. 성공하면 true
        public static bool Try(IWin32Window owner, Action action)
        {
            try { action(); return true; }
            catch (Exception ex) when (ex is HospitalException or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(owner, ex.Message, "확인해 주세요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}
