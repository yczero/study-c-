namespace WinFormsStudy.Projects
{
    // 21. 카드 만들기 · 고치기 창.
    // 저장을 눌러야만 카드에 반영한다 (Apply). 취소하면 카드는 그대로.
    public partial class CardEditDialog : Form
    {
        readonly KanbanItem _item;

        public CardEditDialog(KanbanItem item, bool isNew)
        {
            InitializeComponent();
            _item = item;
            Text = isNew ? "새 카드" : "카드 수정";

            txtTitle.Text = item.Title;
            txtNote.Text = item.Note;
            cboPriority.SelectedIndex = (int)item.Priority;   // 항목 순서 = enum 순서 (낮음, 보통, 높음)
            cboStatus.SelectedIndex = (int)item.Status;       // (할 일, 하는 중, 완료)
            chkDue.Checked = item.Due.HasValue;
            dtpDue.Value = item.Due ?? DateTime.Today.AddDays(1);
            dtpDue.Enabled = chkDue.Checked;
            txtTags.Text = string.Join(", ", item.Tags);
            foreach (var c in item.Checklist) clbChecklist.Items.Add(c.Text, c.Done);
            UpdateChecklistButtons();
        }

        // 고른 칸. 칸을 옮기는 건 KanbanBoard.Move가 해야 해서(완료 날짜 기록) 여기서 바로 안 바꾼다.
        public CardStatus ChosenStatus => (CardStatus)cboStatus.SelectedIndex;

        private void chkDue_CheckedChanged(object? sender, EventArgs e) => dtpDue.Enabled = chkDue.Checked;

        // ---- 체크리스트 ----

        // 이 창은 AcceptButton을 일부러 안 정했다. 정하면 여기서 Enter를 칠 때 "저장"이 눌려 버림.
        private void txtNewItem_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            AddChecklistItem();
            e.SuppressKeyPress = true;   // "띵" 소리 안 나게
        }

        private void btnAddItem_Click(object? sender, EventArgs e) => AddChecklistItem();

        void AddChecklistItem()
        {
            string text = txtNewItem.Text.Trim();
            if (text.Length == 0) return;
            clbChecklist.Items.Add(text, false);
            txtNewItem.Clear();
            txtNewItem.Focus();
            UpdateChecklistButtons();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            int i = clbChecklist.SelectedIndex;
            if (i < 0) return;
            clbChecklist.Items.RemoveAt(i);
            if (clbChecklist.Items.Count > 0) clbChecklist.SelectedIndex = Math.Min(i, clbChecklist.Items.Count - 1);
            UpdateChecklistButtons();
        }

        private void btnUp_Click(object? sender, EventArgs e) => MoveChecklistItem(-1);

        private void btnDown_Click(object? sender, EventArgs e) => MoveChecklistItem(+1);

        // 위아래 바꾸기. 체크 상태도 같이 옮겨야 해서 글자와 체크를 따로 기억했다가 다시 넣는다.
        void MoveChecklistItem(int direction)
        {
            int i = clbChecklist.SelectedIndex, j = i + direction;
            if (i < 0 || j < 0 || j >= clbChecklist.Items.Count) return;

            object text = clbChecklist.Items[i];
            bool done = clbChecklist.GetItemChecked(i);
            clbChecklist.Items.RemoveAt(i);
            clbChecklist.Items.Insert(j, text);
            clbChecklist.SetItemChecked(j, done);
            clbChecklist.SelectedIndex = j;
        }

        private void clbChecklist_SelectedIndexChanged(object? sender, EventArgs e) => UpdateChecklistButtons();

        void UpdateChecklistButtons()
        {
            int i = clbChecklist.SelectedIndex;
            btnRemoveItem.Enabled = i >= 0;
            btnUp.Enabled = i > 0;
            btnDown.Enabled = i >= 0 && i < clbChecklist.Items.Count - 1;
        }

        // ---- 저장 ----

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (txtTitle.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(txtTitle, "제목을 적어 주세요.");
                txtTitle.Focus();
                return;   // 창을 안 닫음 (btnOk.DialogResult = None)
            }
            errorProvider1.SetError(txtTitle, "");

            Apply();
            DialogResult = DialogResult.OK;   // 이 줄에서 창이 닫힌다
        }

        void Apply()
        {
            _item.Title = txtTitle.Text.Trim();
            _item.Note = txtNote.Text.Trim();
            _item.Priority = (CardPriority)cboPriority.SelectedIndex;
            _item.Due = chkDue.Checked ? dtpDue.Value.Date : null;
            _item.Tags = txtTags.Text
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.TrimStart('#'))
                .Where(t => t.Length > 0)
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .ToList();
            _item.Checklist = Enumerable.Range(0, clbChecklist.Items.Count)
                .Select(i => new ChecklistItem { Text = clbChecklist.Items[i].ToString() ?? "", Done = clbChecklist.GetItemChecked(i) })
                .ToList();
        }
    }
}
