using System.Drawing.Drawing2D;
using System.Net.Sockets;

namespace WinFormsStudy.Projects
{
    // 대화 창
    //
    //   [접속]  → ChatClient.ConnectAsync (await: 접속하는 동안에도 창이 멈추지 않음)
    //   받은 편지 → Client_PacketReceived (★ 화면 스레드가 아닌 곳에서 옴 → OnUi로 넘김)
    //   [보내기] / Enter → ChatClient.SendAsync
    //   대화 목록 lstChat: ListBox를 직접 그려서 말풍선으로 (DrawMode = OwnerDrawVariable)
    //     MeasureItem: 줄마다 높이 정하기 (말이 길면 높게)
    //     DrawItem   : 그 줄 그리기 (내 말 = 오른쪽 파랑, 남의 말 = 왼쪽 흰색 + 이름, 알림 = 가운데 회색)
    public partial class ChatClientForm : Form
    {
        const int Margin8 = 10, BubblePad = 8, NameHeight = 18;
        static readonly Color MyBubble = Color.FromArgb(52, 120, 200);

        readonly int _port;
        readonly Font _smallFont;
        ChatClient? _client;
        string _myName = "";
        int _measuredWidth;   // 말풍선 높이를 잴 때 쓴 목록 너비

        public ChatClientForm(int port, string name)
        {
            InitializeComponent();
            _port = port;
            _smallFont = new Font(Font.FontFamily, 8.5F);
            txtName.Text = name;
            SetConnected(false);
            AddNotice($"서버 127.0.0.1:{port} — 이름을 확인하고 [접속]을 누르세요.");
        }

        // ★ 다른 스레드에서 온 일을 화면 스레드로 넘기기 (ChatServerForm에도 같은 것이 있어요)
        //   이걸 안 하고 Client_PacketReceived 안에서 lstChat.Items.Add(...)를 바로 부르면
        //   "크로스 스레드 작업이 잘못되었습니다" 예외가 나요.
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

        // ---- 접속 · 끊기 ----

        private async void btnConnect_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (ChatProtocol.ValidateName(name) is { } error)
            {
                AddNotice(error, isError: true);
                return;
            }

            btnConnect.Enabled = txtName.Enabled = false;
            lblState.Text = "● 접속 중…";
            _myName = name;
            var client = new ChatClient();
            client.PacketReceived += Client_PacketReceived;
            client.Disconnected += Client_Disconnected;
            try
            {
                // await: 접속을 기다리는 동안 이 메서드는 잠깐 빠져나가고, 창은 계속 그려지고 눌림.
                // 접속이 끝나면 여기(화면 스레드)로 돌아와서 다음 줄부터 이어서 실행됨.
                await client.ConnectAsync("127.0.0.1", _port, name);
                _client = client;
                SetConnected(true);
                txtMessage.Focus();
            }
            catch (SocketException)
            {
                client.Dispose();
                AddNotice("서버에 연결하지 못했어요. 서버 창에서 [시작]을 먼저 누르세요.", isError: true);
                SetConnected(false);
            }
        }

        private void btnDisconnect_Click(object? sender, EventArgs e) => _client?.Disconnect();

        // 이름 칸에서 Enter = 접속
        private void txtName_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnConnect.Enabled)
            {
                btnConnect.PerformClick();
                e.SuppressKeyPress = true;   // "띵" 소리 안 나게
            }
        }

        void SetConnected(bool on)
        {
            txtName.Enabled = btnConnect.Enabled = !on;
            btnDisconnect.Enabled = txtMessage.Enabled = btnSend.Enabled = on;
            lblState.Text = on ? "● 접속됨" : "● 연결 안 됨";
            lblState.ForeColor = on ? Color.FromArgb(40, 150, 90) : Color.Gray;
            Text = on ? $"대화 — {_myName}" : "대화 창";
            if (!on)
            {
                lstUsers.Items.Clear();
                lblUsers.Text = "접속자";
            }
        }

        // ---- 받기 (화면 스레드가 아닌 곳에서 옴) ----

        private void Client_PacketReceived(ChatPacket p) => OnUi(() =>
        {
            switch (p.Type)
            {
                case ChatProtocol.Message:
                case ChatProtocol.Notice:
                    AddChat(p);
                    break;
                case ChatProtocol.UserList:
                    lstUsers.Items.Clear();
                    foreach (string user in p.Users ?? [])
                        lstUsers.Items.Add(user == _myName ? $"{user} (나)" : user);
                    lblUsers.Text = $"접속자 ({lstUsers.Items.Count})";
                    break;
                // Error는 곧 연결이 끊기면서 Client_Disconnected가 그 이유를 보여 줌
            }
        });

        private void Client_Disconnected(string reason) => OnUi(() =>
        {
            _client = null;
            AddNotice(reason, isError: reason != "연결을 끊었어요.");
            SetConnected(false);
        });

        // ---- 보내기 ----

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (text == "" || _client is null) return;
            txtMessage.Clear();
            try
            {
                await _client.SendAsync(text);   // 내 말도 서버를 한 바퀴 돌아서 PacketReceived로 들어옴
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException)
            {
                AddNotice("보내지 못했어요. 연결이 끊겼어요.", isError: true);
            }
        }

        // ---- 말풍선 목록 ----

        void AddNotice(string text, bool isError = false) =>
            AddChat(new ChatPacket(isError ? ChatProtocol.Error : ChatProtocol.Notice, Text: text, At: DateTime.Now));

        void AddChat(ChatPacket p)
        {
            lstChat.Items.Add(p);
            lstChat.TopIndex = lstChat.Items.Count - 1;   // 맨 아래로 스크롤
        }

        int MaxTextWidth => (int)(lstChat.ClientSize.Width * 0.62) - BubblePad * 2;

        Size MeasureText(string text, Font font, int maxWidth) =>
            TextRenderer.MeasureText(text, font, new Size(maxWidth, int.MaxValue), TextFormatFlags.WordBreak);

        // 줄 높이 정하기 (ListBox 한 줄 높이는 최대 255px)
        // shortcut: 아주 긴 말은 255px에서 잘림, 길게 보여 주려면 ListBox 대신 FlowLayoutPanel + 말풍선 컨트롤로
        private void lstChat_MeasureItem(object? sender, MeasureItemEventArgs e)
        {
            _measuredWidth = lstChat.ClientSize.Width;
            var p = (ChatPacket)lstChat.Items[e.Index];
            if (p.Type != ChatProtocol.Message)
            {
                e.ItemHeight = MeasureText(p.Text, _smallFont, lstChat.ClientSize.Width - 40).Height + 14;
                return;
            }
            int text = MeasureText(p.Text, lstChat.Font, MaxTextWidth).Height;
            bool mine = p.From == _myName;
            e.ItemHeight = Math.Min(255, text + BubblePad * 2 + (mine ? 0 : NameHeight) + 8);
        }

        // 한 줄 그리기
        private void lstChat_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle row = e.Bounds;
            using (var bg = new SolidBrush(lstChat.BackColor)) g.FillRectangle(bg, row);   // 선택 색 대신 항상 배경색

            var p = (ChatPacket)lstChat.Items[e.Index];

            // 알림: 가운데 작은 글씨 (오류는 빨강)
            if (p.Type != ChatProtocol.Message)
            {
                Color color = p.Type == ChatProtocol.Error ? Color.FromArgb(200, 50, 50) : Color.DimGray;
                TextRenderer.DrawText(g, p.Text, _smallFont, row, color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }

            // 말풍선: 크기 = 글자 크기 + 안쪽 여백
            bool mine = p.From == _myName;
            Size text = MeasureText(p.Text, lstChat.Font, MaxTextWidth);
            int width = text.Width + BubblePad * 2, height = text.Height + BubblePad * 2;
            int x = mine ? row.Right - Margin8 - width : row.Left + Margin8;
            int y = row.Top + 4 + (mine ? 0 : NameHeight);
            var bubble = new Rectangle(x, y, width, height);

            if (!mine) TextRenderer.DrawText(g, p.From, _smallFont, new Point(x + 2, row.Top + 3), Color.FromArgb(70, 80, 95));

            using (var path = RoundRect(bubble, 10))
            using (var fill = new SolidBrush(mine ? MyBubble : Color.White))
                g.FillPath(fill, path);
            TextRenderer.DrawText(g, p.Text, lstChat.Font, Rectangle.Inflate(bubble, -BubblePad, -BubblePad),
                mine ? Color.White : Color.Black, TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

            // 보낸 시각: 내 말은 말풍선 왼쪽 아래, 남의 말은 오른쪽 아래
            string time = p.At.ToString("HH:mm");
            Size timeSize = TextRenderer.MeasureText(time, _smallFont);
            int timeX = mine ? bubble.Left - timeSize.Width - 2 : bubble.Right + 2;
            TextRenderer.DrawText(g, time, _smallFont, new Point(timeX, bubble.Bottom - timeSize.Height), Color.FromArgb(110, 120, 135));
        }

        static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // 창 너비가 바뀌면 말풍선 줄바꿈이 달라지니까 높이를 다시 재야 함 → 항목을 다시 넣기
        // ★ Resize 안에서 바로 다시 넣으면 안 돼요: 목록이 처음 만들어지는 중에도 Resize가 오는데,
        //   그 도중에 항목을 지우고 넣으면 목록이 꼬여서 창이 멈춰요.
        //   BeginInvoke = "지금 하던 일이 다 끝난 뒤에 해 줘" (줄 서기). 여러 번 와도 한 번만.
        bool _remeasureQueued;

        private void lstChat_Resize(object? sender, EventArgs e)
        {
            if (_remeasureQueued || !IsHandleCreated) return;
            _remeasureQueued = true;
            BeginInvoke(Remeasure);
        }

        void Remeasure()
        {
            _remeasureQueued = false;
            if (lstChat.Items.Count == 0 || lstChat.ClientSize.Width == _measuredWidth) return;   // 잰 너비 그대로면 할 일 없음
            var items = lstChat.Items.Cast<object>().ToArray();
            lstChat.BeginUpdate();
            lstChat.Items.Clear();
            lstChat.Items.AddRange(items);
            lstChat.TopIndex = items.Length - 1;
            lstChat.EndUpdate();
        }

        private void ChatClientForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _client?.Dispose();
            _smallFont.Dispose();
        }
    }
}
