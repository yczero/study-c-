using System.ComponentModel;

namespace WinFormsStudy.Projects
{
    // 21. 칸반 카드 한 장을 보여 주는 UserControl.
    //
    //   pnlPriority : 왼쪽 색 띠 (중요도)
    //   lblTitle    : 제목 (완료면 회색 + 가운데 줄)
    //   lblInfo     : 마감일 · 메모 있음 · 완료한 날 (마감 지남 = 빨강, 2일 안 = 주황)
    //   flpTags     : 태그 칩 (코드로 만든 Label)
    //   prgCheck    : 체크리스트 진행 막대 + lblCheck "☑ 2/3"
    //
    // 카드 위의 Label을 눌러도 카드를 누른 것처럼 되게, 안쪽 컨트롤의 마우스 이벤트를 카드로 넘겨준다 (WireChildren).
    public partial class CardView : UserControl
    {
        // 태그 칩 색. 같은 태그는 항상 같은 색이 되게 글자로 번호를 계산한다 (TagColor).
        static readonly Color[] TagColors =
        [
            Color.FromArgb(219, 234, 254), Color.FromArgb(220, 252, 231), Color.FromArgb(254, 243, 199),
            Color.FromArgb(252, 231, 243), Color.FromArgb(237, 233, 254), Color.FromArgb(224, 242, 241),
        ];
        static readonly Color SelectedBack = Color.FromArgb(232, 242, 255);

        readonly Font _titleFont;
        readonly Font _titleDoneFont;   // 완료 카드: 가운데 줄
        readonly Font _tagFont = new("맑은 고딕", 8.5F);
        bool _pressed;
        Point _pressedAt;
        bool _selected;

        public CardView()
        {
            InitializeComponent();
            DoubleBuffered = true;
            _titleFont = lblTitle.Font;
            _titleDoneFont = new Font(lblTitle.Font, FontStyle.Bold | FontStyle.Strikeout);
            WireChildren(this);
            Disposed += (_, _) => { _titleDoneFont.Dispose(); _tagFont.Dispose(); };
        }

        // Browsable/DesignerSerializationVisibility: 디자이너 속성 창과 Designer.cs에 이 속성이 나오지 않게 (15번과 같음)
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public KanbanItem Item { get; private set; } = new();

        // 마우스를 누른 채로 조금 움직이면 발생. 폼이 받아서 DoDragDrop을 시작한다.
        public event EventHandler? DragRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Selected
        {
            get => _selected;
            set
            {
                if (_selected == value) return;
                _selected = value;
                BackColor = value ? SelectedBack : Color.White;
                Invalidate();   // 테두리 다시 그리기 (OnPaint)
            }
        }

        public static Color PriorityColor(CardPriority p) => p switch
        {
            CardPriority.High => Color.FromArgb(220, 38, 38),
            CardPriority.Low => Color.FromArgb(148, 163, 184),
            _ => Color.FromArgb(245, 158, 11),
        };

        public static Color TagColor(string tag)
        {
            int sum = 0;
            foreach (char ch in tag.ToLowerInvariant()) sum += ch;   // string.GetHashCode는 실행할 때마다 달라서 직접 계산
            return TagColors[sum % TagColors.Length];
        }

        // 카드 내용 채우기
        public void Bind(KanbanItem item, DateTime today)
        {
            Item = item;
            bool done = item.Status == CardStatus.Done;

            pnlPriority.BackColor = PriorityColor(item.Priority);
            lblTitle.Text = item.Title;
            lblTitle.Font = done ? _titleDoneFont : _titleFont;
            lblTitle.ForeColor = done ? Color.Gray : Color.Black;

            // 정보 줄
            var parts = new List<string>();
            if (item.Due is DateTime due)
            {
                int days = (int)(due.Date - today.Date).TotalDays;
                string when = item.IsOverdue(today) ? $"{-days}일 지남"
                    : done ? ""
                    : days == 0 ? "오늘" : days == 1 ? "내일" : $"D-{days}";
                parts.Add(when.Length > 0 ? $"📅 {due:M월 d일} · {when}" : $"📅 {due:M월 d일}");
            }
            if (item.Note.Length > 0) parts.Add("📝 메모");
            if (done && item.Completed is DateTime c) parts.Add($"✔ {c:M/d} 완료");
            lblInfo.Text = parts.Count > 0 ? string.Join("   ", parts) : "마감일 없음";
            lblInfo.ForeColor = item.IsOverdue(today) ? Color.Crimson
                : item.IsDueSoon(today) ? Color.DarkOrange
                : Color.DimGray;

            // 태그 칩: 전 칩 지우고 새로
            flpTags.SuspendLayout();
            var oldChips = flpTags.Controls.Cast<Control>().ToArray();
            flpTags.Controls.Clear();
            foreach (var chip in oldChips) chip.Dispose();
            foreach (string tag in item.Tags)
            {
                var chip = new Label
                {
                    Text = "#" + tag,
                    AutoSize = true,
                    BackColor = TagColor(tag),
                    Font = _tagFont,
                    Padding = new Padding(4, 1, 4, 1),
                    Margin = new Padding(0, 0, 4, 0),
                };
                WireChildren(chip);   // 칩을 눌러도 카드를 누른 것처럼
                flpTags.Controls.Add(chip);
            }
            flpTags.ResumeLayout();

            // 체크리스트 진행
            int total = item.Checklist.Count;
            prgCheck.Visible = lblCheck.Visible = total > 0;
            if (total > 0)
            {
                prgCheck.Maximum = total;
                prgCheck.Value = item.ChecklistDone;
                lblCheck.Text = $"☑ {item.ChecklistDone}/{total}";
            }
        }

        // ---- 안쪽 컨트롤의 마우스를 카드로 넘기기 ----

        // control 자신과 그 안의 모든 컨트롤에 연결 (자기 자신인 카드는 빼고)
        void WireChildren(Control control)
        {
            if (control != this)
            {
                control.MouseDown += Child_MouseDown;
                control.MouseMove += Child_MouseMove;
                control.MouseUp += Child_MouseUp;
                control.DoubleClick += Child_DoubleClick;
            }
            foreach (Control child in control.Controls) WireChildren(child);
        }

        // 안쪽 컨트롤 기준 좌표 → 카드 기준 좌표
        MouseEventArgs ToCard(object? sender, MouseEventArgs e)
        {
            Point p = PointToClient(((Control)sender!).PointToScreen(e.Location));
            return new MouseEventArgs(e.Button, e.Clicks, p.X, p.Y, e.Delta);
        }

        void Child_MouseDown(object? sender, MouseEventArgs e) => OnMouseDown(ToCard(sender, e));
        void Child_MouseMove(object? sender, MouseEventArgs e) => OnMouseMove(ToCard(sender, e));
        void Child_MouseUp(object? sender, MouseEventArgs e) => OnMouseUp(ToCard(sender, e));
        void Child_DoubleClick(object? sender, EventArgs e) => OnDoubleClick(e);

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);   // MouseDown 이벤트 → 폼이 이 카드를 선택
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                _pressedAt = e.Location;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_pressed || e.Button != MouseButtons.Left) return;

            // 클릭하다 살짝 흔들린 건 끌기로 안 봄. 윈도우가 정한 거리(보통 4px)보다 움직여야 시작.
            Size drag = SystemInformation.DragSize;
            if (Math.Abs(e.X - _pressedAt.X) > drag.Width / 2 || Math.Abs(e.Y - _pressedAt.Y) > drag.Height / 2)
            {
                _pressed = false;
                DragRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressed = false;
        }

        // 테두리: 보통은 옅은 회색 1px, 선택되면 파란 2px
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var rect = ClientRectangle;
            if (_selected)
            {
                using var pen = new Pen(Color.DodgerBlue, 2);
                e.Graphics.DrawRectangle(pen, 1, 1, rect.Width - 2, rect.Height - 2);
            }
            else
            {
                using var pen = new Pen(Color.FromArgb(210, 214, 220));
                e.Graphics.DrawRectangle(pen, 0, 0, rect.Width - 1, rect.Height - 1);
            }
        }
    }
}
