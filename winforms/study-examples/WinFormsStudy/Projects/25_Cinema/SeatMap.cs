using System.Drawing.Drawing2D;

namespace WinFormsStudy.Projects
{
    // 좌석표 컨트롤. 좌석마다 Button을 만들면 112개나 되어 느리므로, 컨트롤 하나에 전부 직접 그린다.
    //   그리기 : OnPaint에서 줄 × 칸만큼 네모를 그림
    //   클릭   : 마우스 위치가 어느 네모 안인지 거꾸로 계산 (HitTest) → SeatClicked 이벤트
    //   키보드 : 화살표로 이동, 스페이스로 고르기
    public class SeatMap : Control
    {
        int _rows, _cols;
        Dictionary<string, string> _states = [];   // "C7" → mine / held / sold. 없으면 빈 좌석
        Point _hover = new(-1, -1);                // X = 칸, Y = 줄. (-1, -1)이면 없음
        Point _focus = new(0, 0);

        public event Action<string>? SeatClicked;

        public SeatMap()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                     | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
        }

        public void SetHall(int rows, int cols)
        {
            (_rows, _cols) = (rows, cols);
            _states = [];
            _hover = new(-1, -1);
            _focus = new(0, 0);
            Invalidate();
        }

        public void SetSeats(IEnumerable<CinemaSeat> seats)
        {
            _states = seats.ToDictionary(s => s.Seat, s => s.State);
            Invalidate();   // 다시 그려 달라고 부탁 → OnPaint가 불림
        }

        static string NameOf(Point p) => $"{(char)('A' + p.Y)}{p.X + 1}";
        bool CanClick(Point p) => _states.GetValueOrDefault(NameOf(p)) is null or "mine";

        // ---- 좌표 계산: 칸 번호 → 화면 네모 ----

        int Aisle => _cols / 4;                                      // 양쪽 통로 자리: 왼쪽에서 Aisle칸 뒤, 오른쪽도 같게
        float Cell => Math.Min(Width / (_cols + 3f), (Height - 60f) / Math.Max(1, _rows));   // 창 크기에 맞춰 커지고 작아짐

        RectangleF SeatRect(int col, int row)
        {
            float cell = Cell;
            float left = (Width - cell * (_cols + 1)) / 2;           // 통로 두 개(반 칸씩)를 더한 전체를 가운데로
            float x = left + col * cell;
            if (col >= Aisle) x += cell / 2;
            if (col >= _cols - Aisle) x += cell / 2;
            float gap = cell * 0.08f;
            return new RectangleF(x + gap, 50 + row * cell + gap, cell - gap * 2, cell - gap * 2);
        }

        Point HitTest(Point mouse)
        {
            for (int r = 0; r < _rows; r++)
                for (int c = 0; c < _cols; c++)
                    if (SeatRect(c, r).Contains(mouse)) return new Point(c, r);
            return new Point(-1, -1);
        }

        // ---- 그리기 ----

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_rows == 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            var screen = new RectangleF(Width * 0.15f, 10, Width * 0.7f, 24);
            using (var brush = new LinearGradientBrush(screen, Color.White, Color.FromArgb(130, 140, 165), LinearGradientMode.Vertical))
                g.FillRectangle(brush, screen);
            g.DrawString("SCREEN", Font, Brushes.Black, screen, center);

            using var seatFont = new Font(Font.FontFamily, Math.Max(6f, Cell * 0.3f), GraphicsUnit.Pixel);
            using var rowFont = new Font(Font.FontFamily, Math.Max(8f, Cell * 0.4f), FontStyle.Bold, GraphicsUnit.Pixel);
            for (int r = 0; r < _rows; r++)
            {
                var first = SeatRect(0, r);
                g.DrawString(((char)('A' + r)).ToString(), rowFont, Brushes.Gainsboro,
                    new RectangleF(first.X - Cell, first.Y, Cell, first.Height), center);
                for (int c = 0; c < _cols; c++) DrawSeat(g, new Point(c, r), seatFont, center);
            }
        }

        void DrawSeat(Graphics g, Point p, Font font, StringFormat center)
        {
            string? state = _states.GetValueOrDefault(NameOf(p));
            var rect = SeatRect(p.X, p.Y);
            Color back = ColorOf(state);
            if (p == _hover && CanClick(p)) back = ControlPaint.Light(back, 0.4f);
            using var brush = new SolidBrush(back);
            g.FillRectangle(brush, rect);

            // 색만으로 구별하지 않게 글자도 다르게: 팔림 ×, 다른 분이 고르는 중 …, 내 좌석 ✓
            string text = state switch { "sold" => "×", "held" => "…", "mine" => "✓", _ => (p.X + 1).ToString() };
            g.DrawString(text, font, state == "mine" ? Brushes.Black : Brushes.White, rect, center);

            if (Focused && p == _focus)
            {
                using var pen = new Pen(Color.White, 2);
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
            }
        }

        public static Color ColorOf(string? state) => state switch
        {
            "mine" => Color.FromArgb(255, 193, 60),
            "held" => Color.FromArgb(120, 120, 130),
            "sold" => Color.FromArgb(62, 64, 74),
            _ => Color.FromArgb(70, 120, 200),
        };

        // ---- 마우스 ----

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var hit = HitTest(e.Location);
            if (hit == _hover) return;
            _hover = hit;
            Cursor = hit.X >= 0 && CanClick(hit) ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = new(-1, -1);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            var hit = HitTest(e.Location);
            if (e.Button != MouseButtons.Left || hit.X < 0) return;
            _focus = hit;
            SeatClicked?.Invoke(NameOf(hit));
        }

        // ---- 키보드 ----

        protected override bool IsInputKey(Keys keyData) =>   // 화살표를 "다음 컨트롤로 이동"에 뺏기지 않게
            keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (_rows == 0) return;
            if (e.KeyCode == Keys.Space) SeatClicked?.Invoke(NameOf(_focus));
            else if (e.KeyCode == Keys.Left) _focus.X = Math.Max(0, _focus.X - 1);
            else if (e.KeyCode == Keys.Right) _focus.X = Math.Min(_cols - 1, _focus.X + 1);
            else if (e.KeyCode == Keys.Up) _focus.Y = Math.Max(0, _focus.Y - 1);
            else if (e.KeyCode == Keys.Down) _focus.Y = Math.Min(_rows - 1, _focus.Y + 1);
            else return;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    }
}
