using System.Media;

namespace WinFormsStudy.Projects
{
    // 24. 카페 주문 시스템 — 주방 화면
    //
    //   flpOrders : 접수 · 조리 중 주문 카드 (코드로 만든 Panel). 버튼: 조리 시작 → 완료
    //   pnlDone   : 완료된 주문 = 손님을 기다리는 "픽업 대기". 손님이 가져가면 픽업 완료
    //
    // 키오스크가 주문하면 서버가 "order_new" 알림을 보내 주고, 이 화면은 소리를 내고 목록을 다시 읽어요.
    public partial class CafeKitchenForm : Form
    {
        static readonly TimeSpan LateAfter = TimeSpan.FromMinutes(10);   // 이보다 오래 기다린 주문은 빨간 카드

        readonly CafeApi _api;
        readonly bool _ownsApi;
        readonly CancellationTokenSource _closing = new();
        List<CafeOrder> _orders = [];

        public CafeKitchenForm(CafeApi? api = null)
        {
            InitializeComponent();
            _api = api ?? new CafeApi();
            _ownsApi = api is null;
        }

        private async void CafeKitchenForm_Load(object? sender, EventArgs e)
        {
            await ReloadAsync();
            _ = _api.ListenAsync(OnServerEvent, OnConnectionChanged, _closing.Token);
        }

        void OnServerEvent(CafeEvent e)
        {
            if (e.Type == "order_new")
            {
                SystemSounds.Asterisk.Play();   // 새 주문 소리
                lblMessage.Text = $"새 주문 {e.OrderNo}번";
            }
            if (e.Type is "order_new" or "order_status") _ = ReloadAsync();
        }

        void OnConnectionChanged(bool connected)
        {
            if (IsDisposed) return;
            lblConn.Text = connected ? "● 서버 연결됨" : "● 서버 연결 끊김 — 다시 연결하는 중…";
            lblConn.ForeColor = connected ? Color.SeaGreen : Color.Firebrick;
            if (connected) _ = ReloadAsync();
        }

        async Task ReloadAsync()
        {
            try
            {
                var orders = await _api.GetOrdersAsync("new", "cooking", "done");
                if (IsDisposed) return;
                _orders = orders;
                Render();
            }
            catch (CafeApiException ex)
            {
                if (!IsDisposed) lblMessage.Text = ex.Message;
            }
        }

        // 30초마다 "몇 분 전"과 빨간 카드를 다시 그린다 (서버에 묻지 않고 가진 목록으로)
        private void timer1_Tick(object? sender, EventArgs e) => Render();

        // ---- 화면 그리기 ----

        void Render()
        {
            var active = _orders.Where(o => o.Status is "new" or "cooking").ToList();
            var done = _orders.Where(o => o.Status == "done").ToList();

            flpOrders.SuspendLayout();
            foreach (Control old in flpOrders.Controls.Cast<Control>().ToList()) old.Dispose();
            foreach (var order in active) flpOrders.Controls.Add(MakeCard(order));
            flpOrders.ResumeLayout();
            lblEmpty.Visible = active.Count == 0;

            int keep = lstDone.SelectedItem is CafeOrder sel ? sel.Id : -1;
            lstDone.BeginUpdate();
            lstDone.Items.Clear();
            foreach (var order in done)
            {
                lstDone.Items.Add(order);
                if (order.Id == keep) lstDone.SelectedItem = order;
            }
            lstDone.EndUpdate();
            btnPicked.Enabled = lstDone.SelectedItem != null;

            lblCounts.Text = $"접수 {active.Count(o => o.Status == "new")} · 조리 중 {active.Count(o => o.Status == "cooking")} · 픽업 대기 {done.Count}";
        }

        // 주문 카드 하나: 번호 · 몇 분 전 · 항목 · 버튼. 디자이너로는 개수를 미리 알 수 없어서 코드로 만든다.
        Control MakeCard(CafeOrder order)
        {
            TimeSpan waited = DateTime.Now - order.CreatedAt;
            bool cooking = order.Status == "cooking";
            bool late = waited >= LateAfter;

            var card = new Panel
            {
                Width = 230,
                Margin = new Padding(8),
                Padding = new Padding(10),
                BackColor = late ? Color.FromArgb(255, 228, 225) : cooking ? Color.FromArgb(255, 248, 210) : Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = order,
            };
            var title = new Label
            {
                Text = $"{order.OrderNo}번",
                Font = new Font("맑은 고딕", 16F, FontStyle.Bold),
                ForeColor = late ? Color.Firebrick : Color.FromArgb(60, 40, 20),
                Location = new Point(10, 8),
                AutoSize = true,
            };
            var info = new Label
            {
                Text = $"{(int)waited.TotalMinutes}분 전 · {(cooking ? "조리 중" : "접수")}",
                ForeColor = late ? Color.Firebrick : Color.DimGray,
                Location = new Point(110, 16),
                AutoSize = true,
            };
            var items = new Label
            {
                Text = string.Join("\n", order.Items.Select(ItemText)),
                Location = new Point(10, 48),
                Size = new Size(208, 22 * order.Items.Count + 4),
            };
            var button = new Button
            {
                Text = cooking ? "완료" : "조리 시작",
                Location = new Point(10, items.Bottom + 8),
                Size = new Size(208, 36),
                BackColor = cooking ? Color.SeaGreen : Color.FromArgb(150, 80, 20),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Tag = order,
            };
            button.Click += CardButton_Click;
            card.Height = button.Bottom + 12;
            card.Controls.AddRange([title, info, items, button]);
            return card;
        }

        static string ItemText(CafeOrderItem i)
        {
            string option = i.Size is null ? "" : $" ({(i.Size == "L" ? "큰" : "보통")}{(i.Shots > 0 ? $", 샷+{i.Shots}" : "")})";
            return $"{i.Name}{option} × {i.Qty}";
        }

        // ---- 상태 바꾸기 ----

        private async void CardButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: CafeOrder order } button) return;
            button.Enabled = false;
            await ChangeStatusAsync(order, order.Status == "new" ? "cooking" : "done");
        }

        private void lstDone_SelectedIndexChanged(object? sender, EventArgs e) => btnPicked.Enabled = lstDone.SelectedItem != null;

        private async void btnPicked_Click(object? sender, EventArgs e)
        {
            if (lstDone.SelectedItem is CafeOrder order) await ChangeStatusAsync(order, "picked");
        }

        async Task ChangeStatusAsync(CafeOrder order, string status)
        {
            try
            {
                await _api.SetStatusAsync(order.Id, status);
                lblMessage.Text = $"{order.OrderNo}번 → {StatusText(status)}";
            }
            catch (CafeApiException ex)
            {
                // 409 = 다른 주방 화면에서 이미 바꿨음 등. 이유를 보여 주고 다시 읽는다
                MessageBox.Show(this, ex.Message, "바꾸지 못했어요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            await ReloadAsync();
        }

        static string StatusText(string status) => status switch
        {
            "cooking" => "조리 중",
            "done" => "완료 (픽업 대기)",
            "picked" => "픽업 완료",
            _ => status,
        };

        // 픽업 대기 목록에 "12번  아메리카노 외 1"처럼 보이게
        private void lstDone_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is CafeOrder o)
                e.Value = $"{o.OrderNo}번   {o.Items[0].Name}{(o.Items.Count > 1 ? $" 외 {o.Items.Count - 1}" : "")}";
        }

        private void CafeKitchenForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _closing.Cancel();
            if (_ownsApi) _api.Dispose();
        }
    }
}
