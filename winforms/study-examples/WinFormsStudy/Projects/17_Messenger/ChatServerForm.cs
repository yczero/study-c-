using System.Net.Sockets;

namespace WinFormsStudy.Projects
{
    // 17. 미니 프로젝트: 사내 메신저 — 서버 창 (메뉴에서 이 창이 열림)
    //
    //   [시작]  → ChatServer.Start(포트)   (ChatServer.cs: 접속 받기, 모두에게 보내기)
    //   [대화 창 열기] → ChatClientForm을 새로 띄움 (여러 개 열어서 서로 대화)
    //   왼쪽: 접속자, 오른쪽: 서버 기록
    //
    //   서버의 Log · UsersChanged 이벤트는 화면 스레드가 아닌 곳에서 옴 → OnUi로 화면 스레드에 넘겨서 처리
    public partial class ChatServerForm : Form
    {
        static readonly string[] SampleNames = ["민수", "지영", "현우", "수아", "도윤"];

        readonly ChatServer _server = new();
        readonly List<ChatClientForm> _chatWindows = [];
        int _opened;

        public ChatServerForm()
        {
            InitializeComponent();
            nudPort.Value = ChatProtocol.DefaultPort;
            _server.Log += Server_Log;
            _server.UsersChanged += Server_UsersChanged;
            UpdateState();
        }

        // ★ 다른 스레드에서 온 일을 화면 스레드로 넘기기.
        //   InvokeRequired = "지금 화면 스레드가 아니에요" → BeginInvoke로 화면 스레드에 일을 맡김 (줄 세워 두고 바로 돌아옴)
        void OnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (InvalidOperationException) { }   // 창이 닫히는 중
        }

        private void Server_Log(string text) => OnUi(() =>
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}"));

        private void Server_UsersChanged(string[] names) => OnUi(() =>
        {
            lstUsers.Items.Clear();
            lstUsers.Items.AddRange(names);
            lblUsers.Text = $"접속자 ({names.Length})";
        });

        private void btnStart_Click(object? sender, EventArgs e)
        {
            try
            {
                _server.Start((int)nudPort.Value);
            }
            catch (SocketException ex)
            {
                MessageBox.Show(this, $"서버를 시작하지 못했어요. 다른 프로그램이 {nudPort.Value}번 포트를 쓰고 있을 수 있어요.\n\n{ex.Message}", "시작 실패");
            }
            UpdateState();
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            _server.Stop();
            UpdateState();
        }

        void UpdateState()
        {
            bool on = _server.IsRunning;
            btnStart.Enabled = nudPort.Enabled = !on;
            btnStop.Enabled = btnOpenChat.Enabled = on;
            lblState.Text = on ? $"● 실행 중 (127.0.0.1:{_server.Port})" : "● 멈춤";
            lblState.ForeColor = on ? Color.FromArgb(40, 150, 90) : Color.Gray;
        }

        private void btnOpenChat_Click(object? sender, EventArgs e)
        {
            // 열 때마다 이름을 하나씩 바꿔서 넣어 줌. 창을 조금씩 비켜서 띄움
            string name = SampleNames[_opened % SampleNames.Length];
            var chat = new ChatClientForm(_server.Port, name)
            {
                StartPosition = FormStartPosition.Manual,
                Location = new Point(Right + 10 + _opened % 3 * 40, Top + _opened % 3 * 40),
            };
            _opened++;
            chat.FormClosed += (_, _) => _chatWindows.Remove(chat);
            _chatWindows.Add(chat);
            chat.Show();
        }

        // 서버 창을 닫으면 열어 둔 대화 창도 닫고 서버도 멈춤
        private void ChatServerForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            foreach (var chat in _chatWindows.ToList()) chat.Close();
            _server.Log -= Server_Log;
            _server.UsersChanged -= Server_UsersChanged;
            _server.Dispose();
        }
    }
}
