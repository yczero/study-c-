using System.ComponentModel;
using System.Globalization;

namespace WinFormsStudy.Projects
{
    // 접수 탭: 환자 정보 쓰기 · 고치기, 접수하기, 환자 목록, 오늘 접수 목록
    public partial class ReceptionView : UserControl
    {
        readonly HospitalStore _store;
        Patient? _patient;           // 고치는 중인 환자. null이면 새 환자
        string _filter = "";
        int _sortColumn;
        bool _descending;
        bool _filling;               // 코드가 목록을 채우는 동안에는 "골랐다" 이벤트를 무시

        public event Action<string>? Message;
        public event Action<string>? PatientRegistered;   // 의사 이름

        public ReceptionView(HospitalStore store)
        {
            InitializeComponent();
            _store = store;
            clbSymptoms.Items.AddRange(HospitalStore.Symptoms);
            cboDoctor.Items.AddRange(HospitalStore.Doctors);
            cboDoctor.SelectedIndex = 0;
            foreach (var state in new[] { (VisitState.InRoom, "진료 중"), (VisitState.Waiting, "기다리는 중"), (VisitState.Done, "진료 끝"), (VisitState.Cancelled, "취소") })
                lvToday.Groups.Add(state.Item1.ToString(), state.Item2);
            store.Changed += Reload;
            Disposed += (_, _) => store.Changed -= Reload;
            Reload();
        }

        void Reload()
        {
            FillPatients();
            FillToday();
        }

        // ---- 환자 목록 (ListView) ----

        public void Filter(string text)
        {
            _filter = text.Trim();
            FillPatients();
        }

        void FillPatients()
        {
            var last = _store.Data.Visits.Where(v => v.State == VisitState.Done).GroupBy(v => v.PatientId).ToDictionary(g => g.Key, g => g.Max(v => v.Time));
            var today = DateOnly.FromDateTime(DateTime.Today);
            string digits = _filter.Replace("-", "");
            var list = _store.Data.Patients.Where(p => _filter == "" || p.Name.Contains(_filter, StringComparison.CurrentCultureIgnoreCase)
                                                       || digits != "" && p.Phone.Replace("-", "").Contains(digits));
            Func<Patient, IComparable> key = _sortColumn switch
            {
                1 => p => p.Name, 2 => p => p.Birth, 3 => p => p.AgeOn(today), 4 => p => p.Gender, 5 => p => p.Phone,
                6 => p => last.GetValueOrDefault(p.Id), _ => p => p.Id,
            };
            var rows = (_descending ? list.OrderByDescending(key) : list.OrderBy(key)).ToList();

            _filling = true;
            lvPatients.BeginUpdate();
            lvPatients.Items.Clear();
            foreach (var p in rows)
                lvPatients.Items.Add(new ListViewItem([p.Id.ToString(), p.Name, p.Birth.ToString("yyyy-MM-dd"), p.AgeOn(today).ToString(), p.Gender, p.Phone,
                    last.TryGetValue(p.Id, out var t) ? t.ToString("MM-dd") : "-"]) { Tag = p, Selected = p == _patient });
            lvPatients.EndUpdate();
            _filling = false;
            lblPatients.Text = _filter == "" ? $"환자 목록  ({rows.Count}명)" : $"환자 목록  ('{_filter}' 찾기: {rows.Count}명)";
        }

        private void lvPatients_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            _descending = e.Column == _sortColumn && !_descending;   // 같은 제목을 또 누르면 거꾸로
            _sortColumn = e.Column;
            FillPatients();
        }

        private void lvPatients_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_filling && lvPatients.SelectedItems.Count > 0) Edit((Patient)lvPatients.SelectedItems[0].Tag!);
        }

        // ---- 환자 정보 칸 ----

        public void StartNew()
        {
            _patient = null;
            _filling = true;
            lvPatients.SelectedItems.Clear();
            _filling = false;
            lblNoValue.Text = "새 환자";
            txtName.Clear();
            mtbBirth.Clear();
            mtbPhone.Clear();
            txtMemo.Clear();
            rdoFemale.Checked = true;
            errorProvider1.Clear();
            ShowTarget();
            txtName.Focus();
        }

        void Edit(Patient p)
        {
            _patient = p;
            lblNoValue.Text = p.Id.ToString();
            txtName.Text = p.Name;
            mtbBirth.Text = p.Birth.ToString("yyyyMMdd");   // - 는 Mask가 넣어 줌
            mtbPhone.Text = p.Phone.Replace("-", "");
            txtMemo.Text = p.Memo;
            (p.Gender == "남" ? rdoMale : rdoFemale).Checked = true;
            errorProvider1.Clear();
            ShowTarget();
        }

        void ShowTarget()
        {
            btnRegister.Enabled = _patient != null;
            lblTarget.Text = _patient is null ? "오른쪽에서 환자를 고르세요" : $"{_patient.Name} 님 접수";
            for (int i = 0; i < clbSymptoms.Items.Count; i++) clbSymptoms.SetItemChecked(i, false);
            chkFirst.Checked = _patient != null && _store.History(_patient.Id).Count == 0;
        }

        private void btnClear_Click(object? sender, EventArgs e) => StartNew();

        private void btnSave_Click(object? sender, EventArgs e)
        {
            // 틀린 칸마다 옆에 빨간 느낌표. 메시지 상자를 여러 번 띄우지 않아도 어디가 틀렸는지 한눈에 보인다
            errorProvider1.Clear();
            string name = txtName.Text.Trim();
            if (name == "") errorProvider1.SetError(txtName, "이름을 적어 주세요.");
            bool birthOk = DateOnly.TryParseExact(mtbBirth.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birth)
                           && birth.Year >= 1900 && birth <= DateOnly.FromDateTime(DateTime.Today);
            if (!birthOk) errorProvider1.SetError(mtbBirth, "없는 날짜예요. 예: 1990-03-15");
            if (!mtbPhone.MaskCompleted) errorProvider1.SetError(mtbPhone, "숫자 11개를 모두 적어 주세요.");
            if (errorProvider1.HasErrors) return;

            Patient? saved = null;
            if (!HospitalUi.Try(this, () => saved = _store.SavePatient(_patient?.Id ?? 0, name, birth, rdoMale.Checked ? "남" : "여", mtbPhone.Text, txtMemo.Text.Trim()))) return;
            Edit(saved!);
            FillPatients();
            Message?.Invoke($"{saved!.Name} 님 정보를 저장했어요. (차트 번호 {saved.Id})");
        }

        // ---- 접수 ----

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            if (_patient is not { } p || cboDoctor.SelectedItem is not Doctor doctor) return;
            Visit? visit = null;
            if (!HospitalUi.Try(this, () => visit = _store.Register(p.Id, doctor.Name, clbSymptoms.CheckedItems.Cast<string>(), chkFirst.Checked))) return;
            Message?.Invoke($"{p.Name} 님 접수했어요. 대기 번호 {visit!.No}번 · {doctor}");
            PatientRegistered?.Invoke(doctor.Name);
            ShowTarget();
        }

        // ---- 오늘 접수 (ListView 그룹 + 오른쪽 클릭 메뉴) ----

        void FillToday()
        {
            lvToday.BeginUpdate();
            lvToday.Items.Clear();
            foreach (var v in _store.Today.OrderBy(v => v.No))
                lvToday.Items.Add(new ListViewItem([$"{v.No}번", _store.PatientOf(v.PatientId).Name + (v.First ? " (초진)" : ""), v.Doctor, v.Time.ToString("HH:mm"), string.Join(", ", v.Symptoms)],
                    lvToday.Groups[v.State.ToString()]) { Tag = v, ForeColor = v.State is VisitState.Done or VisitState.Cancelled ? Color.Gray : Color.Black });
            lvToday.EndUpdate();
        }

        Visit? SelectedVisit => lvToday.SelectedItems.Count > 0 ? (Visit)lvToday.SelectedItems[0].Tag! : null;

        private void cmsToday_Opening(object? sender, CancelEventArgs e)   // 메뉴가 열리기 직전
        {
            if (SelectedVisit is not { } v) { e.Cancel = true; return; }   // 고른 줄이 없으면 메뉴를 열지 않음
            mniCancelVisit.Enabled = v.State == VisitState.Waiting;
        }

        private void mniCancelVisit_Click(object? sender, EventArgs e)
        {
            if (SelectedVisit is not { } v) return;
            string name = _store.PatientOf(v.PatientId).Name;
            if (MessageBox.Show(this, $"{v.No}번 {name} 님 접수를 취소할까요?", "접수 취소", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (HospitalUi.Try(this, () => _store.CancelVisit(v))) Message?.Invoke($"{name} 님 접수를 취소했어요.");
        }

        private void mniShowPatient_Click(object? sender, EventArgs e)
        {
            if (SelectedVisit is not { } v) return;
            Edit(_store.PatientOf(v.PatientId));
            FillPatients();
        }
    }
}
