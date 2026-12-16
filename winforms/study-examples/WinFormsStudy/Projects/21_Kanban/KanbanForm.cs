using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 21. 미니 프로젝트: 칸반 보드 (할 일 관리)
    //
    //   toolStrip1 : 새 카드 · 수정 · 삭제 | 검색 · 태그 · 마감 지난 것만 | 마크다운으로 내보내기
    //   tlpBoard   : 세 칸 (할 일 · 하는 중 · 완료). 칸마다 제목(lblXxxHeader) + 카드 목록(flpXxx)
    //   cmsCard    : 카드 우클릭 메뉴 (수정, 복제, 옮기기 ▶, 삭제)
    //   statusStrip1 : 전체 · 완료 · 마감 지남 수, 완료 비율 막대, 방금 한 일, 되돌리기 링크
    //
    // 카드는 CardView(UserControl). 보드가 바뀔 때마다 RefreshBoard에서 카드를 전부 새로 만든다.
    // 카드를 끌어서 다른 칸이나 같은 칸의 다른 자리에 놓을 수 있다 (드래그 앤 드롭).
    public partial class KanbanForm : Form
    {
        readonly string _file;
        readonly Dictionary<CardStatus, FlowLayoutPanel> _columns;
        readonly Dictionary<CardStatus, Label> _headers;
        readonly KanbanFilter _filter = new();
        readonly Panel _dropMarker = new() { Height = 4, BackColor = Color.DodgerBlue, Margin = new Padding(0, 0, 0, 8) };

        KanbanBoard _board = new();
        Guid? _selectedId;
        CardView? _dragCard;                                  // 끌고 있는 카드 (끄는 중이 아니면 null)
        (KanbanItem Item, int Index)? _lastDeleted;           // 되돌리기용
        bool _updatingTags;                                   // 태그 목록을 다시 채우는 중 (이벤트 무시)

        public KanbanForm() : this(KanbanStore.DefaultFile) { }

        public KanbanForm(string file)
        {
            InitializeComponent();
            _file = file;
            _columns = new()
            {
                [CardStatus.Todo] = flpTodo,
                [CardStatus.Doing] = flpDoing,
                [CardStatus.Done] = flpDone,
            };
            _headers = new()
            {
                [CardStatus.Todo] = lblTodoHeader,
                [CardStatus.Doing] = lblDoingHeader,
                [CardStatus.Done] = lblDoneHeader,
            };

            try
            {
                _board = KanbanStore.Load(_file);
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"저장된 보드를 읽지 못했어요. 예시 카드로 시작해요.\n{ex.Message}", "불러오기 실패");
                _board = KanbanStore.Sample();
            }

            RefreshTagList();
            RefreshBoard();
            lblStatus.Text = "카드를 끌어서 옮기거나, 빈 곳을 두 번 눌러 카드를 만드세요.";
        }

        KanbanItem? SelectedItem => _board.Items.FirstOrDefault(i => i.Id == _selectedId);

        CardStatus StatusOf(FlowLayoutPanel flp) => _columns.First(kv => kv.Value == flp).Key;

        IEnumerable<CardView> AllCards() => _columns.Values.SelectMany(f => f.Controls.OfType<CardView>());

        // ---- 보드 그리기 ----

        void RefreshBoard()
        {
            DateTime today = DateTime.Today;
            RemoveDropMarker();

            foreach (var (status, flp) in _columns)
            {
                flp.SuspendLayout();
                var old = flp.Controls.Cast<Control>().ToArray();
                flp.Controls.Clear();
                foreach (var control in old) control.Dispose();

                var items = _board.Column(status).ToList();
                var shown = items.Where(i => _filter.Matches(i, today)).ToList();
                foreach (var item in shown)
                {
                    var card = new CardView { Width = CardWidth(flp), ContextMenuStrip = cmsCard };
                    card.Bind(item, today);
                    card.Selected = item.Id == _selectedId;
                    card.MouseDown += Card_MouseDown;
                    card.DoubleClick += Card_DoubleClick;
                    card.DragRequested += Card_DragRequested;
                    flp.Controls.Add(card);
                }
                flp.ResumeLayout();

                // 검색 중이면 "보이는 수 / 전체 수"
                string name = KanbanText.Name(status);
                _headers[status].Text = _filter.IsEmpty ? $"{name}  ·  {items.Count}" : $"{name}  ·  {shown.Count} / {items.Count}";
            }

            UpdateSummary();
            UpdateButtons();
        }

        // 카드 너비 = 칸 안쪽 너비 (세로 스크롤바가 생기면 ClientSize가 그만큼 줄어듦)
        static int CardWidth(FlowLayoutPanel flp) => Math.Max(160, flp.ClientSize.Width - flp.Padding.Horizontal);

        private void Column_Resize(object? sender, EventArgs e)
        {
            if (sender is not FlowLayoutPanel flp) return;
            foreach (Control c in flp.Controls) c.Width = CardWidth(flp);
        }

        void UpdateSummary()
        {
            DateTime today = DateTime.Today;
            int total = _board.Items.Count;
            int done = _board.Column(CardStatus.Done).Count();
            int overdue = _board.Items.Count(i => i.IsOverdue(today));
            int percent = total == 0 ? 0 : done * 100 / total;

            lblSummary.Text = $"전체 {total} · 완료 {done} · 마감 지남 {overdue}";
            prgDone.Value = percent;
            lblPercent.Text = $"{percent}%";
        }

        void UpdateButtons()
        {
            bool has = SelectedItem is not null;
            btnEdit.Enabled = btnDelete.Enabled = has;
        }

        // 저장 → 태그 목록 → 카드 다시 만들기. 보드를 바꾼 뒤엔 항상 이걸 부른다.
        //
        // 카드를 다시 만들면 전 카드는 Dispose된다. 그런데 이 함수는 카드의 이벤트(두 번 클릭, 끌어 놓기) 안에서
        // 불릴 때가 많아서, 바로 지우면 아직 이벤트를 처리하던 카드가 사라져 오류가 날 수 있다.
        // 그래서 BeginInvoke로 "지금 하던 일이 다 끝난 다음에" 다시 그리게 미룬다.
        void SaveAndRefresh(string status)
        {
            try
            {
                KanbanStore.Save(_file, _board);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                status = $"저장하지 못했어요: {ex.Message}";
            }
            lblStatus.Text = status;
            BeginInvoke(() =>
            {
                RefreshTagList();
                RefreshBoard();
            });
        }

        // ---- 선택 ----

        void SelectCard(Guid? id)
        {
            _selectedId = id;
            foreach (var card in AllCards()) card.Selected = card.Item.Id == id;
            UpdateButtons();
        }

        private void Card_MouseDown(object? sender, MouseEventArgs e)
        {
            if (sender is CardView card) SelectCard(card.Item.Id);   // 오른쪽 클릭도 선택 → 우클릭 메뉴가 이 카드에 적용
        }

        private void Card_DoubleClick(object? sender, EventArgs e) => EditSelected();

        // 칸의 빈 곳을 누르면 선택 풀기
        private void Column_MouseDown(object? sender, MouseEventArgs e) => SelectCard(null);

        // 칸의 빈 곳을 두 번 누르면 그 칸에 새 카드
        private void Column_DoubleClick(object? sender, EventArgs e)
        {
            if (sender is FlowLayoutPanel flp) AddCard(StatusOf(flp));
        }

        // ---- 드래그 앤 드롭 ----
        //
        //   1. 카드에서 마우스를 누르고 움직임 → CardView가 DragRequested 발생
        //   2. 여기서 DoDragDrop 시작. 이 줄은 마우스를 놓을 때까지 안 끝난다.
        //   3. 끄는 동안 칸(flp)의 DragOver가 계속 불림 → 놓을 자리에 파란 줄(_dropMarker)
        //   4. 놓으면 DragDrop → 보드에서 카드 옮기기

        private void Card_DragRequested(object? sender, EventArgs e)
        {
            if (sender is not CardView card) return;
            _dragCard = card;
            card.DoDragDrop("kanban-card", DragDropEffects.Move);   // 옮기는 건 _dragCard로 알아서, 데이터는 아무 글자나
            _dragCard = null;
            RemoveDropMarker();
        }

        private void Column_DragOver(object? sender, DragEventArgs e)
        {
            if (sender is not FlowLayoutPanel flp || _dragCard is null)
            {
                e.Effect = DragDropEffects.None;   // 다른 프로그램에서 끌어온 파일 같은 건 안 받음
                return;
            }
            e.Effect = DragDropEffects.Move;
            ShowDropMarker(flp, FindCardBelow(flp, e.X, e.Y));
        }

        private void Column_DragLeave(object? sender, EventArgs e) => RemoveDropMarker();

        private void Column_DragDrop(object? sender, DragEventArgs e)
        {
            if (sender is not FlowLayoutPanel flp || _dragCard is null) return;

            KanbanItem item = _dragCard.Item;
            KanbanItem? before = FindCardBelow(flp, e.X, e.Y)?.Item;
            CardStatus to = StatusOf(flp);
            RemoveDropMarker();

            _board.Move(item, to, before);
            _selectedId = item.Id;

            // 지금은 아직 DoDragDrop 안이라서 끌고 있는 카드를 바로 지우면 안 된다. SaveAndRefresh가 다시 그리기를 미뤄 줌.
            SaveAndRefresh($"'{item.Title}' → {KanbanText.Name(to)}");
        }

        // 마우스(화면 좌표) 바로 아래에 오는 카드 = 그 카드 앞에 넣는다. 없으면 null = 맨 뒤.
        CardView? FindCardBelow(FlowLayoutPanel flp, int screenX, int screenY)
        {
            Point p = flp.PointToClient(new Point(screenX, screenY));
            foreach (Control c in flp.Controls)
            {
                if (c is not CardView card || card == _dragCard) continue;
                if (p.Y < card.Top + card.Height / 2) return card;   // 카드의 위쪽 절반 → 그 카드 앞
            }
            return null;
        }

        void ShowDropMarker(FlowLayoutPanel flp, CardView? before)
        {
            if (_dropMarker.Parent != flp)
            {
                RemoveDropMarker();
                _dropMarker.Width = CardWidth(flp);
                flp.Controls.Add(_dropMarker);
            }

            var controls = flp.Controls;
            int current = controls.GetChildIndex(_dropMarker);
            int target;
            if (before is null) target = controls.Count - 1;
            else
            {
                target = controls.GetChildIndex(before);
                if (current < target) target--;   // 줄이 빠지면 뒤의 번호가 하나씩 당겨지니까
            }
            if (target != current) controls.SetChildIndex(_dropMarker, target);   // 바뀔 때만 (DragOver는 계속 불림)
        }

        void RemoveDropMarker() => _dropMarker.Parent?.Controls.Remove(_dropMarker);

        // ---- 카드 만들기 · 고치기 · 지우기 ----

        void AddCard(CardStatus status)
        {
            var item = new KanbanItem { Status = status };
            using var dialog = new CardEditDialog(item, isNew: true);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            _board.Add(item, dialog.ChosenStatus);
            if (item.Status == CardStatus.Done) item.Completed = DateTime.Now;
            _selectedId = item.Id;
            SaveAndRefresh($"'{item.Title}' 카드를 만들었어요.");
        }

        void EditSelected()
        {
            if (SelectedItem is not KanbanItem item) return;
            using var dialog = new CardEditDialog(item, isNew: false);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            if (dialog.ChosenStatus != item.Status) _board.Move(item, dialog.ChosenStatus, null);
            SaveAndRefresh($"'{item.Title}' 카드를 고쳤어요.");
        }

        void DeleteSelected()
        {
            if (SelectedItem is not KanbanItem item) return;
            int index = _board.Remove(item);
            _lastDeleted = (item, index);
            _selectedId = null;
            lblUndo.Text = $"↶ '{item.Title}' 되돌리기";
            lblUndo.Visible = true;
            SaveAndRefresh("카드를 지웠어요. 오른쪽 아래 링크나 Ctrl+Z로 되돌릴 수 있어요.");
        }

        void UndoDelete()
        {
            if (_lastDeleted is not { } last) return;
            var (item, index) = last;
            _board.Restore(item, index);
            _lastDeleted = null;
            lblUndo.Visible = false;
            _selectedId = item.Id;
            SaveAndRefresh($"'{item.Title}' 카드를 되돌렸어요.");
        }

        void DuplicateSelected()
        {
            if (SelectedItem is not KanbanItem item) return;
            KanbanItem copy = item.Duplicate();
            _board.Items.Insert(_board.Items.IndexOf(item) + 1, copy);   // 원래 카드 바로 아래
            _selectedId = copy.Id;
            SaveAndRefresh($"'{item.Title}' 카드를 복제했어요.");
        }

        void MoveSelected(CardStatus to)
        {
            if (SelectedItem is not KanbanItem item || item.Status == to) return;
            _board.Move(item, to, null);
            SaveAndRefresh($"'{item.Title}' → {KanbanText.Name(to)}");
        }

        void MoveSelectedSideways(int direction)
        {
            if (SelectedItem is KanbanItem item && _board.MoveSideways(item, direction))
                SaveAndRefresh($"'{item.Title}' → {KanbanText.Name(item.Status)}");
        }

        private void btnNew_Click(object? sender, EventArgs e) => AddCard(CardStatus.Todo);
        private void btnEdit_Click(object? sender, EventArgs e) => EditSelected();
        private void btnDelete_Click(object? sender, EventArgs e) => DeleteSelected();
        private void lblUndo_Click(object? sender, EventArgs e) => UndoDelete();

        // ---- 우클릭 메뉴 ----

        private void cmsCard_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (SelectedItem is not KanbanItem item)
            {
                e.Cancel = true;   // 고른 카드가 없으면 메뉴 안 띄움
                return;
            }
            // 지금 있는 칸에 체크 표시, 그 칸으로는 못 옮기게
            mnuMoveTodo.Checked = item.Status == CardStatus.Todo;
            mnuMoveDoing.Checked = item.Status == CardStatus.Doing;
            mnuMoveDone.Checked = item.Status == CardStatus.Done;
            mnuMoveTodo.Enabled = !mnuMoveTodo.Checked;
            mnuMoveDoing.Enabled = !mnuMoveDoing.Checked;
            mnuMoveDone.Enabled = !mnuMoveDone.Checked;
        }

        private void mnuEdit_Click(object? sender, EventArgs e) => EditSelected();
        private void mnuDuplicate_Click(object? sender, EventArgs e) => DuplicateSelected();
        private void mnuDelete_Click(object? sender, EventArgs e) => DeleteSelected();
        private void mnuMoveTodo_Click(object? sender, EventArgs e) => MoveSelected(CardStatus.Todo);
        private void mnuMoveDoing_Click(object? sender, EventArgs e) => MoveSelected(CardStatus.Doing);
        private void mnuMoveDone_Click(object? sender, EventArgs e) => MoveSelected(CardStatus.Done);

        // ---- 검색 · 거르기 ----

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            _filter.Text = txtSearch.Text;
            RefreshBoard();
        }

        private void cboTag_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_updatingTags) return;
            _filter.Tag = cboTag.SelectedIndex <= 0 ? null : cboTag.SelectedItem as string;
            RefreshBoard();
        }

        private void btnOverdue_CheckedChanged(object? sender, EventArgs e)
        {
            _filter.OverdueOnly = btnOverdue.Checked;
            RefreshBoard();
        }

        // 태그 목록 다시 채우기. 고른 태그가 아직 있으면 그대로 두고, 없어졌으면 "모든 태그"로.
        void RefreshTagList()
        {
            _updatingTags = true;
            string? keep = _filter.Tag;
            cboTag.Items.Clear();
            cboTag.Items.Add("모든 태그");
            foreach (string tag in _board.AllTags()) cboTag.Items.Add(tag);

            int index = keep is null ? 0 : cboTag.Items.IndexOf(keep);
            cboTag.SelectedIndex = Math.Max(0, index);
            if (index < 0) _filter.Tag = null;
            _updatingTags = false;
        }

        // ---- 내보내기 ----

        private void btnExport_Click(object? sender, EventArgs e)
        {
            saveFileDialog1.FileName = $"칸반-{DateTime.Today:yyyyMMdd}.md";
            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                File.WriteAllText(saveFileDialog1.FileName, KanbanStore.ToMarkdown(_board));
                lblStatus.Text = $"내보냈어요: {saveFileDialog1.FileName}";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"내보내지 못했어요.\n{ex.Message}", "내보내기 실패", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---- 단축키 ----
        // KeyDown 대신 ProcessCmdKey: 어느 컨트롤에 포커스가 있든(없든) 폼이 키를 먼저 받는다.
        // true를 돌려주면 "처리했음" → 그 키는 컨트롤로 안 감.

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 검색 칸에 글자를 치는 중이면 Delete · Enter · Ctrl+← 같은 키는 검색 칸 것. Esc만 검색 지우기로.
            if (txtSearch.Focused)
            {
                if (keyData == Keys.Escape)
                {
                    txtSearch.Clear();
                    return true;
                }
                return base.ProcessCmdKey(ref msg, keyData);
            }

            switch (keyData)
            {
                case Keys.Control | Keys.N: AddCard(CardStatus.Todo); return true;
                case Keys.Control | Keys.F: txtSearch.Focus(); return true;
                case Keys.Control | Keys.D: DuplicateSelected(); return true;
                case Keys.Control | Keys.Z: UndoDelete(); return true;
                case Keys.Control | Keys.Left: MoveSelectedSideways(-1); return true;
                case Keys.Control | Keys.Right: MoveSelectedSideways(+1); return true;
                case Keys.Delete: DeleteSelected(); return true;
                case Keys.Enter: EditSelected(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
