namespace WinFormsStudy.Projects
{
    // 예약 탭: 달력에서 날짜 고르기 → 예약 넣기 · 취소 · 접수로 넘기기
    public partial class ReservationView : UserControl
    {
        readonly HospitalStore _store;
        public event Action<string>? Message;

        public ReservationView(HospitalStore store)
        {
            InitializeComponent();
            _store = store;
            cboDoctor.Items.AddRange(HospitalStore.Doctors);
            cboDoctor.SelectedIndex = 0;
            dudLength.SelectedIndex = 2;                    // 20분
            dtpTime.Value = DateTime.Today.AddHours(10);
            foreach (var d in HospitalStore.Doctors) lvReservations.Groups.Add(d.Name, d.ToString());
            store.Changed += Reload;
            Disposed += (_, _) => store.Changed -= Reload;
            Reload();
        }

        DateTime Day => calDays.SelectionStart.Date;

        void Reload()
        {
            calDays.BoldedDates = _store.Data.Reservations.Select(r => r.Start.Date).Distinct().ToArray();   // 예약 있는 날은 굵게

            object? keep = cboPatient.SelectedItem;
            cboPatient.BeginUpdate();
            cboPatient.Items.Clear();
            cboPatient.Items.AddRange(_store.Data.Patients.OrderBy(p => p.Name).ToArray());
            cboPatient.SelectedItem = keep;
            cboPatient.EndUpdate();

            lblDay.Text = Day.ToString("yyyy년 M월 d일 (ddd)");
            var list = _store.Data.Reservations.Where(r => r.Start.Date == Day).OrderBy(r => r.Start).ToList();
            lblList.Text = $"{Day:M월 d일 (ddd)} 예약 {list.Count}건";
            lvReservations.BeginUpdate();
            lvReservations.Items.Clear();
            foreach (var r in list)
            {
                var p = _store.PatientOf(r.PatientId);
                lvReservations.Items.Add(new ListViewItem([$"{r.Start:HH:mm} ~ {r.End:HH:mm}", p.Name, p.Phone], lvReservations.Groups[r.Doctor]) { Tag = r });
            }
            lvReservations.EndUpdate();
            UpdateButtons();
        }

        private void calDays_DateChanged(object? sender, DateRangeEventArgs e) => Reload();

        // 같은 목록을 보기 방법(View)만 바꿔서
        private void rdoView_CheckedChanged(object? sender, EventArgs e) => lvReservations.View = rdoTile.Checked ? View.Tile : View.Details;

        private void lvReservations_SelectedIndexChanged(object? sender, EventArgs e) => UpdateButtons();

        Reservation? Selected => lvReservations.SelectedItems.Count > 0 ? (Reservation)lvReservations.SelectedItems[0].Tag! : null;

        void UpdateButtons()
        {
            btnCancel.Enabled = Selected != null;
            btnArrive.Enabled = Selected?.Start.Date == DateTime.Today;   // 오늘 예약만
        }

        private void btnReserve_Click(object? sender, EventArgs e)
        {
            // 글자를 직접 쳤다가 목록에서 고르지 않았으면 SelectedItem이 null
            if (cboPatient.SelectedItem is not Patient p || cboDoctor.SelectedItem is not Doctor d)
            {
                MessageBox.Show(this, "환자를 목록에서 골라 주세요. 이름 첫 글자를 치면 찾아져요.", "예약", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboPatient.Focus();
                return;
            }
            var start = Day.AddHours(dtpTime.Value.Hour).AddMinutes(dtpTime.Value.Minute);
            int minutes = int.Parse(dudLength.Text.Replace("분", ""));
            if (HospitalUi.Try(this, () => _store.Reserve(p.Id, d.Name, start, minutes))) Message?.Invoke($"{p.Name} 님 {start:M월 d일 HH:mm} 예약했어요.");
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            if (Selected is not { } r) return;
            string name = _store.PatientOf(r.PatientId).Name;
            if (MessageBox.Show(this, $"{r.Start:M월 d일 HH:mm} {name} 님 예약을 취소할까요?", "예약 취소", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (HospitalUi.Try(this, () => _store.RemoveReservation(r))) Message?.Invoke($"{name} 님 예약을 취소했어요.");
        }

        private void btnArrive_Click(object? sender, EventArgs e)
        {
            if (Selected is not { } r) return;
            Visit? visit = null;
            if (HospitalUi.Try(this, () => visit = _store.ReservationToVisit(r))) Message?.Invoke($"접수했어요. 대기 번호 {visit!.No}번 · {visit.Doctor} 선생님");
        }
    }
}
