using System.Drawing.Drawing2D;

namespace WinFormsStudy.Projects
{
    // 진료 탭: 다음 환자 부르기 → 상태 · 아픈 곳 · 진료 기록 · 처방 쓰기 → 진료 끝
    public partial class ExamView : UserControl
    {
        static readonly string[] Phrases = ["푹 쉬고 물 많이 드세요.", "3일 뒤 다시 오세요.", "목이 부어 있음.", "약을 드시면 졸릴 수 있어요.", "검사 결과 이상 없음."];

        readonly HospitalStore _store;
        Doctor _doctor = HospitalStore.Doctors[0];
        Visit? _visit;       // 지금 진료 중인 접수
        bool _loading;       // 코드가 칸을 채우는 동안에는 "바뀌었다" 이벤트를 무시

        public event Action<string>? Message;

        public ExamView(HospitalStore store)
        {
            InitializeComponent();
            _store = store;
            colDrug.Items.AddRange(HospitalStore.Drugs);
            foreach (var phrase in Phrases)   // 자주 쓰는 말 버튼: 누르면 커서 자리에 들어감
            {
                var button = new Button { Text = phrase, AutoSize = true, Margin = new Padding(2), FlatStyle = FlatStyle.Popup };
                button.Click += (_, _) => { rtbNote.SelectedText = phrase + "\n"; rtbNote.Focus(); };
                flpPhrases.Controls.Add(button);
            }
            store.Changed += Reload;
            Disposed += (_, _) => store.Changed -= Reload;
            Reload();
        }

        public void SetDoctor(Doctor doctor)
        {
            if (doctor == _doctor) return;
            SaveDraft();   // 앞 의사의 기록을 먼저 넣어 두고
            _doctor = doctor;
            Reload();
        }

        // ---- 화면 ↔ 데이터 ----

        void Reload()
        {
            lstWaiting.BeginUpdate();
            lstWaiting.Items.Clear();
            foreach (var v in _store.Waiting(_doctor.Name)) lstWaiting.Items.Add(v);
            lstWaiting.EndUpdate();
            lblWaiting.Text = $"{_doctor.Name} 선생님 · 대기 {lstWaiting.Items.Count}명";

            var now = _store.InRoom(_doctor.Name);
            if (now != _visit) LoadVisit(now);   // 같은 환자면 쓰던 글을 건드리지 않는다
            btnCall.Enabled = _visit is null && lstWaiting.Items.Count > 0;
            btnRecall.Enabled = btnFinish.Enabled = _visit != null;
        }

        void LoadVisit(Visit? visit)
        {
            _loading = true;
            _visit = visit;
            foreach (var box in new Control[] { grpBody, grpVital, grpNote, grpRx }) box.Enabled = visit != null;

            var v = visit ?? new Visit();   // 환자가 없으면 빈 값으로
            trkPain.Value = v.Pain;
            numTemp.Value = Math.Clamp(v.Temp, numTemp.Minimum, numTemp.Maximum);
            numHigh.Value = Math.Clamp(v.BpHigh, numHigh.Minimum, numHigh.Maximum);
            numLow.Value = Math.Clamp(v.BpLow, numLow.Minimum, numLow.Maximum);
            LoadRtf(rtbNote, v.NoteRtf);
            dgvRx.Rows.Clear();
            foreach (var line in v.Rx)
            {
                if (!colDrug.Items.Contains(line.Drug)) colDrug.Items.Add(line.Drug);   // 목록에 없는 약이면 DataError가 나므로 추가
                dgvRx.Rows.Add(line.Drug, line.Dose, line.Times, line.Days, line.Total);
            }

            if (visit is null)
            {
                lblPatient.Text = "진료 중인 환자가 없어요";
                lblPatientInfo.Text = "[다음 환자]를 누르면 전광판과 음성으로 불러요.";
                lblSymptoms.Text = lnkHistory.Text = "";
            }
            else
            {
                var p = _store.PatientOf(visit.PatientId);
                lblPatient.Text = $"{visit.No}번  {p.Name} 님";
                lblPatientInfo.Text = $"{p.Gender} · 만 {p.AgeOn(DateOnly.FromDateTime(DateTime.Today))}세 · 차트 {p.Id}{(visit.First ? " · 초진" : "")}{(p.Memo == "" ? "" : $"   ※ {p.Memo.ReplaceLineEndings(" ")}")}";
                lblSymptoms.Text = "접수 때 증상: " + (visit.Symptoms.Count == 0 ? "없음" : string.Join(", ", visit.Symptoms));
                int count = _store.History(p.Id).Count;
                lnkHistory.Text = count == 0 ? "지난 진료 없음" : $"지난 진료 {count}건 보기";
                lnkHistory.Enabled = count > 0;
            }
            _loading = false;
            ShowVital();
            ShowRxTotal();
            picBody.Invalidate();
        }

        public static void LoadRtf(RichTextBox box, string rtf)
        {
            box.Clear();
            if (rtf == "") return;
            try { box.Rtf = rtf; }
            catch (ArgumentException) { box.Text = rtf; }   // RTF가 아니면 그냥 글자로
        }

        // 화면에 쓴 것을 데이터에 넣기
        void Collect()
        {
            if (_visit is not { } v) return;
            dgvRx.EndEdit();
            v.Pain = trkPain.Value;
            v.Temp = numTemp.Value;
            v.BpHigh = (int)numHigh.Value;
            v.BpLow = (int)numLow.Value;
            v.NoteRtf = rtbNote.TextLength == 0 ? "" : rtbNote.Rtf!;
            v.Rx = RxLines();
        }

        public void SaveDraft()   // 탭을 옮기거나 창을 닫을 때
        {
            if (_visit is null) return;
            Collect();
            HospitalUi.Try(this, _store.Save);
        }

        // ---- 부르기 · 끝내기 ----

        public void CallNext()
        {
            if (HospitalUi.Try(this, () => _store.CallNext(_doctor.Name))) rtbNote.Focus();
        }

        private void btnCall_Click(object? sender, EventArgs e) => CallNext();

        private void btnRecall_Click(object? sender, EventArgs e)
        {
            if (_visit != null) _store.Recall(_visit);
        }

        private void btnFinish_Click(object? sender, EventArgs e)
        {
            if (_visit is not { } v) return;
            Collect();
            if (v.NoteRtf == "" && MessageBox.Show(this, "진료 기록이 비어 있어요. 그래도 끝낼까요?", "진료 끝", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string name = _store.PatientOf(v.PatientId).Name;
            if (HospitalUi.Try(this, () => _store.Finish(v))) Message?.Invoke($"{name} 님 진료를 끝냈어요.");
        }

        // ---- 기다리는 환자 (ListBox 직접 그리기) ----

        private void lstWaiting_DrawItem(object? sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0) return;   // 빈 목록일 때도 불린다
            var v = (Visit)lstWaiting.Items[e.Index];
            bool selected = e.State.HasFlag(DrawItemState.Selected);
            using var bold = new Font(e.Font!, FontStyle.Bold);
            using var small = new Font(e.Font!.FontFamily, 8.5F);
            var badge = new Rectangle(e.Bounds.X + 6, e.Bounds.Y + 8, 30, 28);
            e.Graphics.FillRectangle(Brushes.Teal, badge);
            TextRenderer.DrawText(e.Graphics, v.No.ToString(), bold, badge, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(e.Graphics, _store.PatientOf(v.PatientId).Name + (v.First ? "  초진" : ""), bold, new Point(e.Bounds.X + 42, e.Bounds.Y + 4), e.ForeColor);
            TextRenderer.DrawText(e.Graphics, string.Join(", ", v.Symptoms), small, new Rectangle(e.Bounds.X + 42, e.Bounds.Y + 24, e.Bounds.Width - 46, 18),
                selected ? e.ForeColor : Color.Gray, TextFormatFlags.EndEllipsis);   // 길면 … 으로 줄임
        }

        // ---- 상태 (TrackBar, NumericUpDown) ----

        private void trkPain_ValueChanged(object? sender, EventArgs e) => ShowVital();
        private void Vital_ValueChanged(object? sender, EventArgs e) => ShowVital();

        void ShowVital()
        {
            if (_loading) return;
            int pain = trkPain.Value;
            lblPain.Text = $"통증  {pain} / 10   {(pain == 0 ? "없음" : pain <= 3 ? "약함" : pain <= 6 ? "보통" : "심함")}";
            var notes = new List<string>();
            if (numTemp.Value >= 38) notes.Add("열이 있어요");
            if (numHigh.Value >= 140 || numLow.Value >= 90) notes.Add("혈압이 높아요");
            if (numHigh.Value <= numLow.Value) notes.Add("혈압 위 · 아래를 확인하세요");
            lblVitalNote.Text = string.Join("\n", notes);
        }

        // ---- 아픈 곳 (PictureBox) ----

        RectangleF BodyArea()   // 그림칸 가운데에 1:2 비율로
        {
            float h = Math.Min(picBody.Height - 10, (picBody.Width - 10) * 2);
            return new RectangleF((picBody.Width - h / 2) / 2, (picBody.Height - h) / 2, h / 2, h);
        }

        private void picBody_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var a = BodyArea();
            RectangleF R(float x, float y, float w, float h) => new(a.X + a.Width * x, a.Y + a.Height * y, a.Width * w, a.Height * h);
            var skin = grpBody.Enabled ? Color.FromArgb(255, 224, 196) : Color.Gainsboro;
            using (var brush = new SolidBrush(skin))
            {
                g.FillEllipse(brush, R(0.36f, 0.00f, 0.28f, 0.14f));   // 머리
                g.FillRectangle(brush, R(0.45f, 0.12f, 0.10f, 0.05f)); // 목
                g.FillRectangle(brush, R(0.28f, 0.16f, 0.44f, 0.36f)); // 몸통
                g.FillRectangle(brush, R(0.12f, 0.17f, 0.13f, 0.36f)); // 팔
                g.FillRectangle(brush, R(0.75f, 0.17f, 0.13f, 0.36f));
                g.FillRectangle(brush, R(0.29f, 0.53f, 0.19f, 0.46f)); // 다리
                g.FillRectangle(brush, R(0.52f, 0.53f, 0.19f, 0.46f));
            }
            if (_visit is null) return;
            using var mark = new SolidBrush(Color.FromArgb(170, 220, 20, 60));
            foreach (var s in _visit.Spots) g.FillEllipse(mark, a.X + a.Width * s.X - 8, a.Y + a.Height * s.Y - 8, 16, 16);
        }

        private void picBody_MouseClick(object? sender, MouseEventArgs e)
        {
            if (_visit is not { } v) return;
            var a = BodyArea();
            if (!a.Contains(e.Location)) return;
            // 이미 찍은 점을 다시 누르면 지우기. 거리는 화면 픽셀로 비교
            int old = v.Spots.FindIndex(s => Math.Abs(a.X + a.Width * s.X - e.X) <= 9 && Math.Abs(a.Y + a.Height * s.Y - e.Y) <= 9);
            if (old >= 0) v.Spots.RemoveAt(old);
            else v.Spots.Add(new Spot((e.X - a.X) / a.Width, (e.Y - a.Y) / a.Height));
            picBody.Invalidate();
        }

        private void picBody_Resize(object? sender, EventArgs e) => picBody.Invalidate();

        // ---- 진료 기록 (RichTextBox) ----

        private void tsbBold_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Bold);
        private void tsbUnder_Click(object? sender, EventArgs e) => ToggleStyle(FontStyle.Underline);

        void ToggleStyle(FontStyle style)
        {
            // 글꼴이 섞인 곳을 고르면 SelectionFont가 null
            var font = rtbNote.SelectionFont ?? rtbNote.Font;
            rtbNote.SelectionFont = new Font(font, font.Style ^ style);   // ^ : 있으면 빼고 없으면 넣기
            rtbNote_SelectionChanged(null, EventArgs.Empty);              // 모양만 바뀌면 이벤트가 안 오므로 버튼을 직접 맞춤
            rtbNote.Focus();
        }

        private void rtbNote_SelectionChanged(object? sender, EventArgs e)   // 커서가 굵은 글자 위에 있으면 버튼이 눌린 모양
        {
            tsbBold.Checked = rtbNote.SelectionFont?.Bold ?? false;
            tsbUnder.Checked = rtbNote.SelectionFont?.Underline ?? false;
        }

        private void tsbColor_Click(object? sender, EventArgs e)
        {
            dlgColor.Color = rtbNote.SelectionColor;
            if (dlgColor.ShowDialog(this) == DialogResult.OK) rtbNote.SelectionColor = dlgColor.Color;
        }

        private void tsbFont_Click(object? sender, EventArgs e)
        {
            dlgFont.Font = rtbNote.SelectionFont ?? rtbNote.Font;
            if (dlgFont.ShowDialog(this) == DialogResult.OK) rtbNote.SelectionFont = dlgFont.Font;
        }

        private void tsbUndo_Click(object? sender, EventArgs e) => rtbNote.Undo();

        private void lnkHistory_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_visit is null) return;
            using var dialog = new HistoryDialog(_store, _store.PatientOf(_visit.PatientId));
            dialog.ShowDialog(this);
        }

        // ---- 처방 (DataGridView) ----

        const int MaxCount = 10, MaxDays = 90;   // 한 번 · 하루는 10까지, 날짜는 90일까지

        static int IntOf(object? value) => int.TryParse(value?.ToString(), out int n) ? n : 0;

        // 칸을 떠나지 않고 단축키로 탭을 옮기면 CellValidating이 안 불린다 → 꺼낼 때 한 번 더 범위에 맞춤
        static int Limit(object? value, int max) => Math.Clamp(IntOf(value), 1, max);

        List<RxLine> RxLines() => dgvRx.Rows.Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow && r.Cells[colDrug.Index].Value is string)   // 약을 안 고른 줄은 빼기
            .Select(r => new RxLine
            {
                Drug = (string)r.Cells[colDrug.Index].Value!,
                Dose = Limit(r.Cells[colDose.Index].Value, MaxCount), Times = Limit(r.Cells[colTimes.Index].Value, MaxCount), Days = Limit(r.Cells[colDays.Index].Value, MaxDays),
            }).ToList();

        private void dgvRx_DefaultValuesNeeded(object? sender, DataGridViewRowEventArgs e)   // 맨 아래 새 줄에 들어갈 때
        {
            (e.Row.Cells[colDose.Index].Value, e.Row.Cells[colTimes.Index].Value, e.Row.Cells[colDays.Index].Value) = (1, 3, 3);
        }

        private void dgvRx_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)   // 칸을 떠나기 직전
        {
            if (dgvRx.Rows[e.RowIndex].IsNewRow || e.ColumnIndex != colDose.Index && e.ColumnIndex != colTimes.Index && e.ColumnIndex != colDays.Index) return;
            int max = e.ColumnIndex == colDays.Index ? MaxDays : MaxCount;
            bool ok = int.TryParse(e.FormattedValue?.ToString(), out int n) && n >= 1 && n <= max;
            dgvRx.Rows[e.RowIndex].ErrorText = ok ? "" : $"1부터 {max}까지 숫자로 적어 주세요. (Esc = 원래대로)";
            e.Cancel = !ok;   // 고칠 때까지 못 떠나게
        }

        private void dgvRx_CellEndEdit(object? sender, DataGridViewCellEventArgs e) => dgvRx.Rows[e.RowIndex].ErrorText = "";   // Esc로 되돌렸을 때

        // 콤보박스 칸은 칸을 떠나야 값이 정해진다 → 고르자마자 정해지게
        private void dgvRx_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvRx.CurrentCell is DataGridViewComboBoxCell && dgvRx.IsCurrentCellDirty) dgvRx.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvRx_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (_loading || e.RowIndex < 0 || e.ColumnIndex == colTotal.Index) return;   // colTotal을 바꾸면 또 불리므로 거르기
            var c = dgvRx.Rows[e.RowIndex].Cells;
            c[colTotal.Index].Value = Limit(c[colDose.Index].Value, MaxCount) * Limit(c[colTimes.Index].Value, MaxCount) * Limit(c[colDays.Index].Value, MaxDays);
            ShowRxTotal();
        }

        private void dgvRx_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colDelete.Index && !dgvRx.Rows[e.RowIndex].IsNewRow) dgvRx.Rows.RemoveAt(e.RowIndex);
        }

        private void dgvRx_RowsRemoved(object? sender, DataGridViewRowsRemovedEventArgs e) => ShowRxTotal();
        private void dgvRx_DataError(object? sender, DataGridViewDataErrorEventArgs e) => e.ThrowException = false;

        void ShowRxTotal()
        {
            if (_loading) return;
            var lines = RxLines();
            lblRx.Text = lines.Count == 0 ? "맨 아래 줄에서 약을 고르면 처방이 한 줄 늘어요." : $"약 {lines.Count}가지 · 모두 {lines.Sum(l => l.Total)}알 · 가장 긴 약 {lines.Max(l => l.Days)}일";
            btnPrescription.Enabled = lines.Count > 0;
        }

        private void btnPrescription_Click(object? sender, EventArgs e)
        {
            if (_visit is null) return;
            Collect();
            using var dialog = new PrescriptionDialog(new PrescriptionDocument(_store, _visit));
            dialog.ShowDialog(this);
        }
    }
}
