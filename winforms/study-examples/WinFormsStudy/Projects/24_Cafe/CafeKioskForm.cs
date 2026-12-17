using System.Media;

namespace WinFormsStudy.Projects
{
    // 24. 카페 주문 시스템 — 손님용 키오스크
    //
    //   pnlReady : 위쪽 "준비된 번호" (주방에서 '완료'를 누른 주문)
    //   tabMenu  : 커피 · 음료 · 디저트 탭. 메뉴 버튼은 서버에서 받은 메뉴로 코드가 만든다.
    //   pnlCart  : 장바구니 + 결제하고 주문
    //
    // 이 화면은 DB를 몰라요. 모든 일은 CafeApi(→ 파이썬 서버)에 부탁하고,
    // 다른 화면이 바꾼 것(재고, 주문 상태)은 서버가 보내 주는 실시간 알림으로 알아요.
    public partial class CafeKioskForm : Form
    {
        readonly CafeApi _api;
        readonly bool _ownsApi;
        readonly CancellationTokenSource _closing = new();
        readonly List<CafeCartLine> _cart = [];
        readonly Dictionary<string, FlowLayoutPanel> _pages;

        public CafeKioskForm(CafeApi? api = null)
        {
            InitializeComponent();
            _api = api ?? new CafeApi();
            _ownsApi = api is null;
            _pages = new() { ["커피"] = flpCoffee, ["음료"] = flpDrink, ["디저트"] = flpDessert };
            RefreshCart();
        }

        private async void CafeKioskForm_Load(object? sender, EventArgs e)
        {
            await ReloadAsync();
            // 창이 열려 있는 동안 계속 알림을 듣는다 (await 하지 않음: 닫힐 때까지 끝나지 않는 작업)
            _ = _api.ListenAsync(OnServerEvent, OnConnectionChanged, _closing.Token);
        }

        async Task ReloadAsync()
        {
            await ReloadMenuAsync();
            await ReloadReadyAsync();
        }

        void OnServerEvent(CafeEvent e)
        {
            if (e.Type == "menu_changed") _ = ReloadMenuAsync();     // 재고 · 품절 · 가격이 바뀜
            else if (e.Type == "order_status") _ = ReloadReadyAsync();
        }

        void OnConnectionChanged(bool connected)
        {
            if (IsDisposed) return;
            lblConn.Text = connected ? "● 서버 연결됨" : "● 서버 연결 끊김 — 다시 연결하는 중…";
            lblConn.ForeColor = connected ? Color.SeaGreen : Color.Firebrick;
            if (connected) _ = ReloadAsync();   // 끊긴 동안 놓친 알림이 있을 수 있어서 다시 읽기
        }

        // ---- 메뉴 버튼 ----

        async Task ReloadMenuAsync()
        {
            List<CafeMenuItem> menu;
            try
            {
                menu = await _api.GetMenuAsync();
            }
            catch (CafeApiException ex)
            {
                lblMessage.Text = ex.Message;
                return;
            }
            if (IsDisposed) return;

            foreach (var page in _pages.Values)
            {
                page.SuspendLayout();
                foreach (Control old in page.Controls.Cast<Control>().ToList()) old.Dispose();   // Clear()만 하면 버튼이 메모리에 남음
            }
            foreach (var item in menu)
            {
                if (!_pages.TryGetValue(item.Category, out var page)) continue;
                var button = new Button
                {
                    Text = item.Available ? $"{item.Name}\n{item.Price:N0}원" : $"{item.Name}\n품절",
                    Size = new Size(150, 84),
                    Margin = new Padding(6),
                    Font = new Font("맑은 고딕", 11F, FontStyle.Bold),
                    BackColor = item.Available ? Color.White : Color.Gainsboro,
                    ForeColor = item.Available ? Color.FromArgb(60, 40, 20) : Color.Gray,
                    FlatStyle = FlatStyle.Flat,
                    Enabled = item.Available,
                    Cursor = Cursors.Hand,
                    Tag = item,
                };
                button.FlatAppearance.BorderColor = Color.FromArgb(200, 170, 130);
                button.Click += MenuButton_Click;
                page.Controls.Add(button);
            }
            foreach (var page in _pages.Values) page.ResumeLayout();
            lblMessage.Text = $"메뉴 {menu.Count}개 · 지금 주문 가능 {menu.Count(m => m.Available)}개";
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: CafeMenuItem item }) return;
            if (item.HasOptions)
            {
                using var dialog = new CafeOptionDialog(item);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                AddToCart(item, dialog.ChosenSize, dialog.Shots, dialog.Qty);
            }
            else
            {
                AddToCart(item, null, 0, 1);
            }
        }

        // ---- 장바구니 ----

        void AddToCart(CafeMenuItem item, string? size, int shots, int qty)
        {
            var same = _cart.FirstOrDefault(l => l.SameAs(item, size, shots));   // 같은 메뉴 + 같은 옵션이면 수량만 늘림
            if (same != null) same.Qty = Math.Min(20, same.Qty + qty);
            else _cart.Add(new CafeCartLine(item, size, shots, qty));
            RefreshCart(_cart.IndexOf(same ?? _cart[^1]));
        }

        void RefreshCart(int select = -1)
        {
            lvCart.BeginUpdate();
            lvCart.Items.Clear();
            foreach (var line in _cart)
                lvCart.Items.Add(new ListViewItem([line.Menu.Name, line.OptionText, line.Qty.ToString(), $"{line.Total:N0}"]));
            if (select >= 0 && select < lvCart.Items.Count) lvCart.Items[select].Selected = true;
            lvCart.EndUpdate();

            lblTotal.Text = $"합계 {_cart.Sum(l => l.Total):N0}원";
            btnOrder.Enabled = btnClear.Enabled = _cart.Count > 0;
            UpdateLineButtons();
        }

        private void lvCart_SelectedIndexChanged(object? sender, EventArgs e) => UpdateLineButtons();

        void UpdateLineButtons() => btnPlus.Enabled = btnMinus.Enabled = btnRemove.Enabled = lvCart.SelectedIndices.Count > 0;

        CafeCartLine? SelectedLine => lvCart.SelectedIndices.Count > 0 ? _cart[lvCart.SelectedIndices[0]] : null;

        private void btnPlus_Click(object? sender, EventArgs e)
        {
            if (SelectedLine is not { } line) return;
            line.Qty = Math.Min(20, line.Qty + 1);
            RefreshCart(_cart.IndexOf(line));
        }

        private void btnMinus_Click(object? sender, EventArgs e)
        {
            if (SelectedLine is not { } line) return;
            line.Qty = Math.Max(1, line.Qty - 1);
            RefreshCart(_cart.IndexOf(line));
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (SelectedLine is not { } line) return;
            _cart.Remove(line);
            RefreshCart();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            _cart.Clear();
            RefreshCart();
        }

        // ---- 주문 ----

        private async void btnOrder_Click(object? sender, EventArgs e)
        {
            btnOrder.Enabled = false;   // 두 번 눌러서 두 번 주문되지 않게
            btnOrder.Text = "주문 보내는 중…";
            try
            {
                var placed = await _api.PlaceOrderAsync(_cart);
                _cart.Clear();
                RefreshCart();
                SystemSounds.Asterisk.Play();
                MessageBox.Show(this, $"주문번호  {placed.OrderNo}번\n결제 금액  {placed.Total:N0}원\n\n준비되면 위 화면에 번호가 떠요.",
                    "주문 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (CafeApiException ex)
            {
                MessageBox.Show(this, ex.Message, "주문하지 못했어요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (ex.Status == 409) await ReloadMenuAsync();   // 재고 · 품절이 바뀐 것 → 메뉴 다시 읽기
            }
            finally
            {
                btnOrder.Text = "결제하고 주문";
                RefreshCart();
            }
        }

        // ---- 준비된 번호 ----

        async Task ReloadReadyAsync()
        {
            try
            {
                var done = await _api.GetOrdersAsync("done");
                if (IsDisposed) return;
                lblReady.Text = done.Count == 0 ? "-" : string.Join("    ", done.Select(o => o.OrderNo));
            }
            catch (CafeApiException ex)
            {
                if (!IsDisposed) lblMessage.Text = ex.Message;
            }
        }

        private void CafeKioskForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _closing.Cancel();   // 알림 듣기 멈춤
            if (_ownsApi) _api.Dispose();
        }
    }
}
