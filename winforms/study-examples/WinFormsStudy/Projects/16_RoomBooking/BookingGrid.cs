using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace WinFormsStudy.Projects
{
    // 회의실 시간표를 직접 그리는 컨트롤.
    //
    //   Control을 물려받아 OnPaint에서 전부 그린다 (버튼·라벨 같은 자식 컨트롤이 하나도 없음).
    //   가로 = 회의실, 세로 = 09:00~18:00 (30분 칸)
    //
    //   마우스:
    //     예약 막대 클릭        → SelectedBooking 바뀜 → SelectedBookingChanged 이벤트
    //     예약 막대 더블클릭     → BookingDoubleClicked 이벤트 (폼이 수정 창을 띄움)
    //     빈 칸을 위아래로 끌기  → 끄는 동안 파란 선택 상자(겹치면 빨강) → 놓으면 BookingRequested 이벤트
    //
    //   폼은 이 컨트롤이 "어떻게 그리는지" 모르고, Day · Bookings를 넣어 주고 이벤트만 받는다.
    //   (빌드하면 도구 상자에 BookingGrid가 생겨서 디자이너에서 끌어다 놓을 수 있음)
    public class BookingGrid : Control
    {
        const int HeaderHeight = 34;   // 위쪽 회의실 이름 줄
        const int TimeWidth = 58;      // 왼쪽 시간 글자 칸

        static readonly Color[] RoomColors =
        [
            Color.FromArgb(91, 141, 239), Color.FromArgb(76, 175, 120), Color.FromArgb(240, 160, 60), Color.FromArgb(170, 110, 220),
        ];

        DateTime _day = DateTime.Today;
        List<Booking> _bookings = [];
        Booking? _selected;
        (int Room, int From, int To)? _drag;   // 끄는 중인 칸 범위 (null = 안 끄는 중)

        public BookingGrid()
        {
            DoubleBuffered = true;   // 그릴 때 깜빡이지 않게 (메모리에 다 그린 뒤 한 번에 화면에)
            ResizeRedraw = true;     // 크기가 바뀌면 다시 그리기
            BackColor = Color.White;
        }

        // ---- 폼이 쓰는 속성과 이벤트 ----

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Day
        {
            get => _day;
            set { _day = value.Date; _drag = null; Invalidate(); }   // Invalidate = "다시 그려 주세요" → OnPaint
        }

        // 전체 예약 목록 (그리는 건 Day 날짜 것만)
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Booking> Bookings
        {
            get => _bookings;
            set { _bookings = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Booking? SelectedBooking
        {
            get => _selected;
            set
            {
                if (_selected == value) return;
                _selected = value;
                Invalidate();
                SelectedBookingChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public event EventHandler? SelectedBookingChanged;
        public event EventHandler? BookingDoubleClicked;
        public event EventHandler<BookingRequestEventArgs>? BookingRequested;

        // ---- 위치 계산 (칸 ↔ 화면 좌표) ----

        float ColumnWidth => (ClientSize.Width - TimeWidth) / (float)RoomService.Rooms.Length;
        float RowHeight => (ClientSize.Height - HeaderHeight) / (float)RoomService.SlotCount;

        // room번째 회의실의 from칸부터 to칸 앞까지 (to는 포함 안 함)
        RectangleF SlotRect(int room, double from, double to) =>
            new(TimeWidth + room * ColumnWidth, HeaderHeight + (float)from * RowHeight, ColumnWidth, (float)(to - from) * RowHeight);

        RectangleF BookingRect(Booking b)
        {
            double from = (b.Start - RoomService.SlotTime(_day, 0)).TotalMinutes / RoomService.SlotMinutes;
            double to = (b.End - RoomService.SlotTime(_day, 0)).TotalMinutes / RoomService.SlotMinutes;
            var r = SlotRect(Array.IndexOf(RoomService.Rooms, b.Room), from, to);
            r.Inflate(-4, -2);   // 칸 선과 조금 띄워서 막대처럼 보이게
            return r;
        }

        IEnumerable<Booking> DayBookings => RoomService.ForDay(_bookings, _day).Where(b => RoomService.Rooms.Contains(b.Room));

        // 마우스 위치 → (회의실 번호, 칸 번호). 표 밖이면 null
        (int Room, int Slot)? HitSlot(Point p)
        {
            if (p.X < TimeWidth || p.Y < HeaderHeight) return null;
            int room = (int)((p.X - TimeWidth) / ColumnWidth);
            int slot = (int)((p.Y - HeaderHeight) / RowHeight);
            if (room >= RoomService.Rooms.Length || slot >= RoomService.SlotCount) return null;
            return (room, slot);
        }

        Booking? HitBooking(Point p) => DayBookings.FirstOrDefault(b => BookingRect(b).Contains(p));

        // ---- 그리기 ----

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int rooms = RoomService.Rooms.Length, slots = RoomService.SlotCount;

            using var boldFont = new Font(Font, FontStyle.Bold);
            using var smallFont = new Font(Font.FontFamily, Font.Size - 1.5f);
            using var hourPen = new Pen(Color.FromArgb(215, 220, 228));
            using var halfPen = new Pen(Color.FromArgb(238, 241, 245));
            using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            // 1) 위쪽 회의실 이름 줄
            using (var headerBrush = new SolidBrush(Color.FromArgb(240, 244, 250)))
                g.FillRectangle(headerBrush, 0, 0, ClientSize.Width, HeaderHeight);
            for (int r = 0; r < rooms; r++)
            {
                var header = new RectangleF(TimeWidth + r * ColumnWidth, 0, ColumnWidth, HeaderHeight);
                using var colorBrush = new SolidBrush(RoomColors[r]);
                g.FillRectangle(colorBrush, header.X, header.Bottom - 3, header.Width, 3);   // 회의실 색 띠
                g.DrawString(RoomService.Rooms[r], boldFont, Brushes.Black, header, center);
            }

            // 2) 가로줄(정시는 진하게, 30분은 연하게) + 왼쪽 시간 글자
            for (int s = 0; s <= slots; s++)
            {
                float y = HeaderHeight + s * RowHeight;
                bool hour = s % 2 == 0;
                g.DrawLine(hour ? hourPen : halfPen, TimeWidth, y, ClientSize.Width, y);
                if (hour && s < slots)
                    g.DrawString(RoomService.SlotTime(_day, s).ToString("HH:mm"), smallFont, Brushes.Gray, 8, y + 2);
            }

            // 3) 세로줄
            for (int r = 0; r <= rooms; r++)
            {
                float x = TimeWidth + r * ColumnWidth;
                g.DrawLine(hourPen, x, 0, x, ClientSize.Height);
            }

            // 4) 예약 막대
            foreach (Booking b in DayBookings)
            {
                RectangleF rect = BookingRect(b);
                Color color = RoomColors[Array.IndexOf(RoomService.Rooms, b.Room)];
                using (var path = RoundRect(rect, 6))
                {
                    using var fill = new SolidBrush(Color.FromArgb(b == _selected ? 255 : 210, color));
                    g.FillPath(fill, path);
                    if (b == _selected)
                    {
                        using var border = new Pen(Color.FromArgb(30, 40, 60), 2.5f);
                        g.DrawPath(border, path);
                    }
                }
                var textRect = RectangleF.Inflate(rect, -6, -3);
                g.DrawString($"{b.Title}\n{b.Owner} · {b.TimeText}", Font, Brushes.White, textRect);
            }

            // 5) 끄는 중인 선택 상자 (겹치면 빨강)
            if (_drag is { } d)
            {
                var (from, to) = (Math.Min(d.From, d.To), Math.Max(d.From, d.To) + 1);
                bool conflict = RoomService.FindConflict(_bookings, DragBooking(d.Room, from, to)) is not null;
                Color c = conflict ? Color.FromArgb(220, 60, 60) : Color.FromArgb(52, 120, 200);
                RectangleF rect = RectangleF.Inflate(SlotRect(d.Room, from, to), -2, -1);
                using var fill = new SolidBrush(Color.FromArgb(60, c));
                using var pen = new Pen(c, 2) { DashStyle = DashStyle.Dash };
                g.FillRectangle(fill, rect);
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                using var textBrush = new SolidBrush(c);
                g.DrawString($"{RoomService.SlotTime(_day, from):HH:mm}~{RoomService.SlotTime(_day, to):HH:mm}" + (conflict ? "\n겹쳐요!" : ""),
                             boldFont, textBrush, rect, center);
            }

            // 6) 오늘이면 지금 시각에 빨간 줄
            DateTime now = DateTime.Now;
            if (_day == now.Date && now >= RoomService.SlotTime(_day, 0) && now <= RoomService.SlotTime(_day, slots))
            {
                float y = HeaderHeight + (float)((now - RoomService.SlotTime(_day, 0)).TotalMinutes / RoomService.SlotMinutes) * RowHeight;
                using var nowPen = new Pen(Color.Red, 2);
                g.DrawLine(nowPen, TimeWidth, y, ClientSize.Width, y);
            }
        }

        static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        Booking DragBooking(int room, int from, int to) => new()
        {
            Room = RoomService.Rooms[room], Start = RoomService.SlotTime(_day, from), End = RoomService.SlotTime(_day, to),
        };

        // ---- 마우스 ----

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();   // 키보드(Delete) 입력을 받으려고
            if (e.Button != MouseButtons.Left) return;

            if (HitBooking(e.Location) is { } booking)
            {
                SelectedBooking = booking;
                return;
            }
            SelectedBooking = null;
            if (HitSlot(e.Location) is { } s) _drag = (s.Room, s.Slot, s.Slot);   // 빈 칸 → 끌기 시작
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_drag is { } d)
            {
                // 같은 회의실 줄 안에서 위아래로만. 표 밖으로 나가도 끝 칸으로 맞춤
                int slot = Math.Clamp((int)((e.Y - HeaderHeight) / RowHeight), 0, RoomService.SlotCount - 1);
                if (slot != d.To) { _drag = d with { To = slot }; Invalidate(); }
                return;
            }
            Cursor = HitBooking(e.Location) is not null ? Cursors.Hand : HitSlot(e.Location) is not null ? Cursors.Cross : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_drag is not { } d) return;
            _drag = null;
            Invalidate();

            int from = Math.Min(d.From, d.To), to = Math.Max(d.From, d.To) + 1;
            BookingRequested?.Invoke(this, new BookingRequestEventArgs(
                RoomService.Rooms[d.Room], RoomService.SlotTime(_day, from), RoomService.SlotTime(_day, to)));
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (HitBooking(e.Location) is { } booking)
            {
                SelectedBooking = booking;
                BookingDoubleClicked?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    // BookingRequested 이벤트가 같이 보내는 값 (어느 회의실, 몇 시부터 몇 시까지)
    public class BookingRequestEventArgs(string room, DateTime start, DateTime end) : EventArgs
    {
        public string Room { get; } = room;
        public DateTime Start { get; } = start;
        public DateTime End { get; } = end;
    }
}
