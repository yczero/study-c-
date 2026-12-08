using System.Drawing.Printing;

namespace WinFormsStudy.Projects
{
    // 11. 미니 프로젝트: 카페 키오스크
    //
    //   [카테고리 버튼]  →  메뉴 버튼들을 코드로 새로 만들기 (ShowMenu)
    //   [메뉴 버튼]      →  옵션 창(KioskOptionDialog) → 장바구니에 담기 (MenuButton_Click)
    //   [표의 − / +]     →  수량 바꾸기 (dgvCart_CellContentClick)
    //   [결제하기]       →  확인 → 영수증 미리보기(PrintDocument) → 장바구니 비우기 (btnPay_Click)
    //
    // 계산(합계, 같은 메뉴 합치기)은 KioskModels.cs의 Cart 클래스가 하고, 이 파일은 화면만 다룬다.
    public partial class KioskForm : Form
    {
        // 메뉴판. 실제 가게라면 파일이나 DB에서 읽어 오겠지만, 여기서는 코드에 적어 둠
        static readonly MenuEntry[] MenuBoard =
        [
            new("커피", "아메리카노", 4000, "☕", true),
            new("커피", "카페라떼", 4500, "🥛", true),
            new("커피", "바닐라라떼", 5000, "🍦", true),
            new("커피", "카푸치노", 4500, "☕", true),
            new("커피", "콜드브루", 4800, "🧊", true),
            new("차 · 에이드", "녹차", 4000, "🍵", true),
            new("차 · 에이드", "레몬티", 4500, "🍋", true),
            new("차 · 에이드", "캐모마일", 4200, "🌼", true),
            new("차 · 에이드", "자몽에이드", 5500, "🍊", true),
            new("디저트", "치즈케이크", 5500, "🍰", false),
            new("디저트", "크루아상", 3500, "🥐", false),
            new("디저트", "초코쿠키", 2500, "🍪", false),
            new("디저트", "마카롱", 2800, "🍬", false),
        ];

        readonly Cart _cart = new();
        int _orderNo = 1;

        // 영수증에 찍을 내용 (결제 순간의 장바구니를 복사해 둠)
        List<CartLine> _receiptLines = [];
        int _receiptOrderNo;

        public KioskForm()
        {
            InitializeComponent();
            ShowMenu("커피");
            RefreshCart();
        }

        // 카테고리 라디오버튼 3개가 같이 쓰는 이벤트. Appearance = Button이라 버튼처럼 보이지만 라디오버튼이다.
        // (선택이 바뀌면 꺼지는 버튼, 켜지는 버튼 둘 다 이벤트가 오므로 켜진 쪽만 처리)
        private void Category_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton { Checked: true } radio)
                ShowMenu((string)radio.Tag!);   // Tag(속성 창) = "커피" 같은 카테고리 이름
        }

        // 메뉴 버튼은 개수가 바뀌니까 디자이너가 아니라 코드로 만든다
        void ShowMenu(string category)
        {
            flpMenu.SuspendLayout();
            foreach (Control old in flpMenu.Controls.Cast<Control>().ToList())
                old.Dispose();   // Dispose하면 Controls 목록에서도 빠짐

            foreach (var item in MenuBoard.Where(m => m.Category == category))
            {
                var button = new Button
                {
                    Text = $"{item.Emoji}\n{item.Name}\n{item.Price:N0}원",
                    Font = new Font("Segoe UI Emoji", 11F),
                    Size = new Size(140, 118),
                    Margin = new Padding(6),
                    BackColor = Color.FromArgb(250, 246, 240),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Tag = item,   // 버튼에 메뉴를 붙여 둠 → 클릭할 때 꺼내 씀
                };
                button.FlatAppearance.BorderColor = Color.Tan;
                button.Click += MenuButton_Click;
                flpMenu.Controls.Add(button);
            }
            flpMenu.ResumeLayout();
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            var item = (MenuEntry)((Button)sender!).Tag!;
            var options = CartOptions.None;

            if (item.HasOptions)
            {
                using var dialog = new KioskOptionDialog(item);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;   // 취소하면 안 담음
                options = dialog.Options;
            }

            _cart.Add(item, options);
            RefreshCart();
        }

        // 장바구니(Cart) 내용을 표에 다시 그리기. 표는 바인딩 없이 줄을 직접 넣는다.
        void RefreshCart()
        {
            dgvCart.Rows.Clear();
            foreach (var line in _cart.Lines)
            {
                int row = dgvCart.Rows.Add(line.DisplayName, line.Quantity, "", "", $"{line.Amount:N0}");
                dgvCart.Rows[row].Tag = line;   // 줄마다 CartLine을 붙여 둠 → −/+ 누를 때 꺼내 씀
            }
            lblTotal.Text = $"합계 {_cart.Total:N0}원";
            btnPay.Enabled = btnClear.Enabled = _cart.Lines.Count > 0;
            btnPay.BackColor = btnPay.Enabled ? Color.DarkOrange : Color.Silver;
        }

        // 표 안의 버튼(DataGridViewButtonColumn)을 누르면 CellContentClick이 온다
        private void dgvCart_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // 머리글 클릭
            var line = (CartLine)dgvCart.Rows[e.RowIndex].Tag!;

            if (e.ColumnIndex == colPlus.Index) _cart.Change(line, +1);
            else if (e.ColumnIndex == colMinus.Index) _cart.Change(line, -1);
            else return;

            RefreshCart();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show(this, "장바구니를 모두 비울까요?", "전체 삭제",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _cart.Clear();
                RefreshCart();
            }
        }

        private void btnPay_Click(object? sender, EventArgs e)
        {
            var answer = MessageBox.Show(this, $"총 {_cart.Total:N0}원을 결제할까요?", "결제",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            _receiptLines = _cart.Lines.ToList();
            _receiptOrderNo = _orderNo;
            printPreviewDialog1.ShowDialog(this);   // 미리보기 창이 printDocument1_PrintPage를 불러서 영수증을 그림

            MessageBox.Show(this, $"주문번호 {_orderNo}번\n음료가 준비되면 불러 드릴게요.", "결제 완료");
            _orderNo++;
            lblOrderNo.Text = $"다음 주문번호 {_orderNo}번";
            _cart.Clear();
            RefreshCart();
        }

        // 인쇄(미리보기 포함)할 때 한 쪽마다 불림. 종이에 그리는 것도 화면에 그리는 것과 같은 Graphics 사용
        private void printDocument1_PrintPage(object? sender, PrintPageEventArgs e)
        {
            DrawReceipt(e.Graphics!, e.MarginBounds.Left, e.MarginBounds.Top);
            e.HasMorePages = false;   // 한 장으로 끝
        }

        void DrawReceipt(Graphics g, float x, float y)
        {
            using var title = new Font("맑은 고딕", 16F, FontStyle.Bold);
            using var body = new Font("맑은 고딕", 11F);
            using var bold = new Font("맑은 고딕", 12F, FontStyle.Bold);
            const float width = 320;
            using var right = new StringFormat { Alignment = StringAlignment.Far };

            g.DrawString("카페 키오스크 영수증", title, Brushes.Black, x, y);
            y += 40;
            g.DrawString($"주문번호 {_receiptOrderNo}번", bold, Brushes.Black, x, y);
            y += 26;
            g.DrawString(DateTime.Now.ToString("yyyy-MM-dd HH:mm"), body, Brushes.Gray, x, y);
            y += 30;
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 10;

            foreach (var line in _receiptLines)
            {
                g.DrawString($"{line.DisplayName} × {line.Quantity}", body, Brushes.Black, x, y);
                g.DrawString($"{line.Amount:N0}원", body, Brushes.Black, new RectangleF(x, y, width, 24), right);
                y += 26;
            }

            y += 6;
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 10;
            g.DrawString("합계", bold, Brushes.Black, x, y);
            g.DrawString($"{_receiptLines.Sum(l => l.Amount):N0}원", bold, Brushes.Black, new RectangleF(x, y, width, 26), right);
            y += 44;
            g.DrawString("이용해 주셔서 감사합니다", body, Brushes.Gray, x, y);
        }
    }
}
