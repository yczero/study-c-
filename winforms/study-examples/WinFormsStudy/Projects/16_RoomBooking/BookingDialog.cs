namespace WinFormsStudy.Projects
{
    // 예약 만들기 · 고치기 창
    //
    //   칸을 하나 바꿀 때마다(Input_Changed) 바로 검사해서 아래에 결과를 보여 줌
    //     ✔ 초록 "예약할 수 있어요"  → 저장 버튼 켜짐
    //     ✖ 빨강 "같은 시간에 '주간 회의' (…) 예약이 있어요" → 저장 버튼 꺼짐
    //   (07·12·15번은 저장을 눌렀을 때 ErrorProvider로 알려 줬고, 여기서는 입력하는 동안 알려 주는 방식)
    public partial class BookingDialog : Form
    {
        readonly int _id;                        // 0 = 새 예약
        readonly IReadOnlyList<Booking> _all;    // 겹침 검사용 (자기 자신은 Id로 빼고 검사함)

        public Booking? Result { get; private set; }

        public BookingDialog(Booking draft, IReadOnlyList<Booking> all, IEnumerable<string> owners)
        {
            InitializeComponent();
            _id = draft.Id;
            _all = all;
            Text = draft.Id == 0 ? "새 예약" : "예약 수정";

            cboRoom.Items.AddRange(RoomService.Rooms);
            string[] times = RoomService.TimeChoices();
            cboStart.Items.AddRange(times[..^1]);   // 시작은 18:00 빼고
            cboEnd.Items.AddRange(times[1..]);      // 끝은 09:00 빼고
            cboOwner.Items.AddRange([.. owners]);

            txtTitle.Text = draft.Title;
            cboOwner.Text = draft.Owner;
            cboRoom.SelectedItem = draft.Room;
            dtpDate.Value = draft.Start.Date;
            cboStart.SelectedItem = draft.Start.ToString("HH:mm");
            cboEnd.SelectedItem = draft.End.ToString("HH:mm");
            CheckInput();
        }

        // 화면 값으로 예약 만들기 (날짜 + "10:30" 글자를 시간으로)
        Booking BuildBooking() => new()
        {
            Id = _id,
            Title = txtTitle.Text.Trim(),
            Owner = cboOwner.Text.Trim(),
            Room = cboRoom.Text,
            Start = dtpDate.Value.Date + TimeOnly.Parse(cboStart.Text).ToTimeSpan(),
            End = dtpDate.Value.Date + TimeOnly.Parse(cboEnd.Text).ToTimeSpan(),
        };

        // 제목 · 예약자 · 회의실 · 날짜 · 시작 · 끝, 6칸이 같이 쓰는 이벤트
        private void Input_Changed(object? sender, EventArgs e) => CheckInput();

        void CheckInput()
        {
            if (cboRoom.SelectedIndex < 0 || cboStart.SelectedIndex < 0 || cboEnd.SelectedIndex < 0) return;   // 생성자에서 채우는 중

            string? error = RoomService.Validate(BuildBooking(), _all);
            lblCheck.Text = error is null ? "✔ 예약할 수 있어요" : "✖ " + error;
            lblCheck.ForeColor = error is null ? Color.FromArgb(40, 150, 90) : Color.FromArgb(210, 60, 60);
            btnOk.Enabled = error is null;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            Result = BuildBooking();
            DialogResult = DialogResult.OK;
        }
    }
}
