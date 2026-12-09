using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 16. 미니 프로젝트: 회의실 예약 시간표
    //
    //   위 도구 막대  : ◀ 이전 주 · 이번 주 · 다음 주 ▶ (ShowWeek) · + 새 예약
    //   요일 버튼 5개 : RadioButton(Appearance = Button). 글자 = 요일 · 날짜 · 예약 수 (UpdateDayButtons)
    //   가운데 grid   : BookingGrid (직접 그린 시간표, BookingGrid.cs)
    //                   빈 칸을 끌어서 놓으면 → grid_BookingRequested → 예약 창
    //                   예약을 고르면     → grid_SelectedBookingChanged → 오른쪽 목록·상세 맞추기
    //   오른쪽        : 그날 예약 목록(lstDay) + 상세 + 수정/삭제 (Delete 키도)
    //
    // 규칙(운영 시간, 겹침 검사)과 저장은 RoomModels.cs의 RoomService가 맡는다.
    public partial class RoomBookingForm : Form
    {
        static readonly string DefaultFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "room-bookings.json");

        readonly string _file;
        readonly DateTime _today;
        readonly RadioButton[] _dayButtons;
        List<Booking> _bookings = [];
        DateTime _weekStart;
        bool _syncing;   // 표 ↔ 목록 선택을 맞추는 중 (서로 이벤트를 부르며 계속 도는 것 막기)

        public RoomBookingForm() : this(DefaultFile, DateTime.Today) { }

        public RoomBookingForm(string file, DateTime today)
        {
            InitializeComponent();
            _file = file;
            _today = today.Date;
            _dayButtons = [rdoMon, rdoTue, rdoWed, rdoThu, rdoFri];

            try
            {
                _bookings = RoomService.Load(_file, _today);
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"예약 파일을 읽지 못했어요. 예시 예약으로 시작해요.\n{ex.Message}", "불러오기 실패");
                _bookings = RoomService.SampleBookings(RoomService.WeekStart(_today));
            }
            grid.Bookings = _bookings;

            // 주말이면 월요일, 평일이면 오늘 요일을 고름
            int todayIndex = ((int)_today.DayOfWeek + 6) % 7;
            ShowWeek(RoomService.WeekStart(_today), todayIndex < 5 ? todayIndex : 0);
        }

        DateTime SelectedDay => _weekStart.AddDays(Array.FindIndex(_dayButtons, b => b.Checked));

        // ---- 주 · 요일 ----

        void ShowWeek(DateTime weekStart, int dayIndex)
        {
            _weekStart = weekStart;
            lblWeek.Text = $"{weekStart:yyyy년 M월 d일} ~ {weekStart.AddDays(4):M월 d일}";
            UpdateDayButtons();
            if (_dayButtons[dayIndex].Checked) ShowDay();       // 이미 눌려 있으면 CheckedChanged가 안 오니까 직접
            else _dayButtons[dayIndex].Checked = true;          // → Day_CheckedChanged → ShowDay
        }

        void UpdateDayButtons()
        {
            for (int i = 0; i < _dayButtons.Length; i++)
            {
                DateTime day = _weekStart.AddDays(i);
                int count = RoomService.ForDay(_bookings, day).Count();
                // 서식의 '/'는 "이 나라 날짜 구분 기호"라서 한국 설정에서는 12-9가 됨 → '/'처럼 따옴표로 감싸면 글자 그대로
                _dayButtons[i].Text = $"{"월화수목금"[i]}  {day:M'/'d}{(day == _today ? "  (오늘)" : "")}\n예약 {count}건";
            }
            int week = _bookings.Count(b => b.Start >= _weekStart && b.Start < _weekStart.AddDays(7));
            lblWeekCount.Text = $"이번 주 예약 {week}건";
        }

        // 요일 버튼 5개가 같이 쓰는 이벤트 (꺼지는 버튼에서도 오니까 켜진 쪽에서만)
        private void Day_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton { Checked: true }) ShowDay();
        }

        void ShowDay()
        {
            DateTime day = SelectedDay;
            grid.Day = day;
            grid.SelectedBooking = null;
            lblDayTitle.Text = $"{day:M월 d일 (ddd)} 예약";

            lstDay.BeginUpdate();
            lstDay.Items.Clear();
            lstDay.Items.AddRange([.. RoomService.ForDay(_bookings, day)]);   // ListBox에는 Booking.ToString()이 보임
            lstDay.EndUpdate();
            ShowDetail();
        }

        private void btnPrevWeek_Click(object? sender, EventArgs e) => ShowWeek(_weekStart.AddDays(-7), 0);
        private void btnNextWeek_Click(object? sender, EventArgs e) => ShowWeek(_weekStart.AddDays(7), 0);
        private void btnThisWeek_Click(object? sender, EventArgs e) => ShowWeek(RoomService.WeekStart(_today), Math.Min(((int)_today.DayOfWeek + 6) % 7, 4));

        // ---- 선택: 표와 목록 맞추기 ----

        private void grid_SelectedBookingChanged(object? sender, EventArgs e)
        {
            if (!_syncing)
            {
                _syncing = true;
                lstDay.SelectedItem = grid.SelectedBooking;   // null이면 선택 해제
                _syncing = false;
            }
            ShowDetail();
        }

        private void lstDay_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_syncing) return;
            _syncing = true;
            grid.SelectedBooking = lstDay.SelectedItem as Booking;
            _syncing = false;
            ShowDetail();
        }

        void ShowDetail()
        {
            Booking? b = grid.SelectedBooking;
            btnEdit.Enabled = btnDelete.Enabled = b is not null;
            lblDetail.Text = b is null
                ? "예약을 고르세요.\n\n빈 칸을 마우스로 위아래로 끌면\n새 예약을 만들 수 있어요."
                : $"{b.Title}\n\n회의실   {b.Room}\n시간       {b.Start:M'/'d (ddd)} {b.TimeText}\n예약자   {b.Owner}";
        }

        // ---- 예약 만들기 · 고치기 · 지우기 ----

        // 시간표에서 빈 칸을 끌었다 놓음 → 그 칸으로 새 예약 창
        private void grid_BookingRequested(object? sender, BookingRequestEventArgs e) =>
            OpenDialog(new Booking { Room = e.Room, Start = e.Start, End = e.End });

        private void btnNew_Click(object? sender, EventArgs e)
        {
            DateTime day = SelectedDay;
            OpenDialog(new Booking { Room = RoomService.Rooms[0], Start = day.AddHours(10), End = day.AddHours(11) });
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (grid.SelectedBooking is { } b) OpenDialog(b.Copy());
        }

        private void grid_BookingDoubleClicked(object? sender, EventArgs e) => btnEdit_Click(sender, e);

        void OpenDialog(Booking draft)
        {
            var owners = _bookings.Select(b => b.Owner).Distinct().Order().ToList();
            using var dialog = new BookingDialog(draft, _bookings, owners);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            Booking result = dialog.Result!;
            if (result.Id == 0)
            {
                result.Id = RoomService.NextId(_bookings);
                _bookings.Add(result);
                SaveAndShow(result, $"'{result.Title}' 예약했어요.");
            }
            else
            {
                int index = _bookings.FindIndex(b => b.Id == result.Id);
                _bookings[index] = result;
                SaveAndShow(result, $"'{result.Title}' 예약을 고쳤어요.");
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (grid.SelectedBooking is not { } b) return;
            if (MessageBox.Show(this, $"이 예약을 지울까요?\n\n{b.Title}\n{b.Room} · {b.Start:M'/'d} {b.TimeText}", "예약 삭제",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            _bookings.Remove(b);
            SaveAndShow(null, $"'{b.Title}' 예약을 지웠어요.");
        }

        // Delete 키 = 삭제 (폼 KeyPreview = True라서 시간표·목록 어디에 있든 폼이 먼저 받음)
        private void RoomBookingForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && grid.SelectedBooking is not null)
            {
                btnDelete_Click(sender, e);
                e.Handled = true;
            }
        }

        void SaveAndShow(Booking? select, string message)
        {
            try
            {
                RoomService.Save(_file, _bookings);
                lblStatus.Text = message;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패");
            }

            // 다른 주·요일로 옮긴 예약이면 그 날짜로 이동해서 보여 줌
            DateTime day = select?.Start.Date ?? SelectedDay;
            ShowWeek(RoomService.WeekStart(day), ((int)day.DayOfWeek + 6) % 7);
            grid.SelectedBooking = select;
        }
    }
}
