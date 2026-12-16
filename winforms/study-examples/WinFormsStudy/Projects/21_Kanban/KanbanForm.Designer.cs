namespace WinFormsStudy.Projects
{
    partial class KanbanForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolStrip1 = new ToolStrip();
            btnNew = new ToolStripButton();
            btnEdit = new ToolStripButton();
            btnDelete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            lblSearch = new ToolStripLabel();
            txtSearch = new ToolStripTextBox();
            cboTag = new ToolStripComboBox();
            btnOverdue = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnExport = new ToolStripButton();
            tlpBoard = new TableLayoutPanel();
            pnlTodo = new Panel();
            flpTodo = new FlowLayoutPanel();
            lblTodoHeader = new Label();
            pnlDoing = new Panel();
            flpDoing = new FlowLayoutPanel();
            lblDoingHeader = new Label();
            pnlDone = new Panel();
            flpDone = new FlowLayoutPanel();
            lblDoneHeader = new Label();
            statusStrip1 = new StatusStrip();
            lblSummary = new ToolStripStatusLabel();
            prgDone = new ToolStripProgressBar();
            lblPercent = new ToolStripStatusLabel();
            lblStatus = new ToolStripStatusLabel();
            lblUndo = new ToolStripStatusLabel();
            cmsCard = new ContextMenuStrip(components);
            mnuEdit = new ToolStripMenuItem();
            mnuDuplicate = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuMoveTo = new ToolStripMenuItem();
            mnuMoveTodo = new ToolStripMenuItem();
            mnuMoveDoing = new ToolStripMenuItem();
            mnuMoveDone = new ToolStripMenuItem();
            mnuSep2 = new ToolStripSeparator();
            mnuDelete = new ToolStripMenuItem();
            saveFileDialog1 = new SaveFileDialog();
            toolStrip1.SuspendLayout();
            tlpBoard.SuspendLayout();
            pnlTodo.SuspendLayout();
            pnlDoing.SuspendLayout();
            pnlDone.SuspendLayout();
            statusStrip1.SuspendLayout();
            cmsCard.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnNew, btnEdit, btnDelete, toolStripSeparator1, lblSearch, txtSearch, cboTag, btnOverdue, toolStripSeparator2, btnExport });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(8, 4, 8, 4);
            toolStrip1.Size = new Size(1100, 38);
            toolStrip1.TabIndex = 0;
            //
            // btnNew
            //
            btnNew.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNew.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(80, 27);
            btnNew.Text = "＋ 새 카드";
            btnNew.ToolTipText = "할 일 칸에 새 카드 (Ctrl+N)";
            btnNew.Click += btnNew_Click;
            //
            // btnEdit
            //
            btnEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(56, 27);
            btnEdit.Text = "✎ 수정";
            btnEdit.ToolTipText = "고른 카드 수정 (Enter, 두 번 클릭)";
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(56, 27);
            btnDelete.Text = "✕ 삭제";
            btnDelete.ToolTipText = "고른 카드 삭제 (Delete)";
            btnDelete.Click += btnDelete_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 30);
            //
            // lblSearch
            //
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(37, 27);
            lblSearch.Text = "검색";
            //
            // txtSearch
            //
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 30);
            txtSearch.ToolTipText = "제목 · 메모 · 태그 · 체크리스트에서 찾기 (Ctrl+F, Esc로 지우기)";
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // cboTag
            //
            cboTag.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTag.Name = "cboTag";
            cboTag.Size = new Size(130, 30);
            cboTag.SelectedIndexChanged += cboTag_SelectedIndexChanged;
            //
            // btnOverdue
            //
            btnOverdue.CheckOnClick = true;
            btnOverdue.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnOverdue.Name = "btnOverdue";
            btnOverdue.Size = new Size(110, 27);
            btnOverdue.Text = "⏰ 마감 지난 것만";
            btnOverdue.CheckedChanged += btnOverdue_CheckedChanged;
            //
            // toolStripSeparator2
            //
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 30);
            //
            // btnExport
            //
            btnExport.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(150, 27);
            btnExport.Text = "↓ 마크다운으로 내보내기";
            btnExport.Click += btnExport_Click;
            //
            // tlpBoard
            //
            tlpBoard.ColumnCount = 3;
            tlpBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpBoard.Controls.Add(pnlTodo, 0, 0);
            tlpBoard.Controls.Add(pnlDoing, 1, 0);
            tlpBoard.Controls.Add(pnlDone, 2, 0);
            tlpBoard.Dock = DockStyle.Fill;
            tlpBoard.Location = new Point(0, 38);
            tlpBoard.Name = "tlpBoard";
            tlpBoard.Padding = new Padding(6);
            tlpBoard.RowCount = 1;
            tlpBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBoard.Size = new Size(1100, 618);
            tlpBoard.TabIndex = 1;
            //
            // pnlTodo
            //
            pnlTodo.BackColor = Color.FromArgb(236, 239, 244);
            pnlTodo.Controls.Add(flpTodo);
            pnlTodo.Controls.Add(lblTodoHeader);
            pnlTodo.Dock = DockStyle.Fill;
            pnlTodo.Margin = new Padding(6);
            pnlTodo.Name = "pnlTodo";
            pnlTodo.TabIndex = 0;
            //
            // flpTodo
            //
            flpTodo.AllowDrop = true;
            flpTodo.AutoScroll = true;
            flpTodo.Dock = DockStyle.Fill;
            flpTodo.FlowDirection = FlowDirection.TopDown;
            flpTodo.Name = "flpTodo";
            flpTodo.Padding = new Padding(10, 6, 10, 10);
            flpTodo.TabIndex = 1;
            flpTodo.WrapContents = false;
            flpTodo.DragDrop += Column_DragDrop;
            flpTodo.DragOver += Column_DragOver;
            flpTodo.DragLeave += Column_DragLeave;
            flpTodo.DoubleClick += Column_DoubleClick;
            flpTodo.MouseDown += Column_MouseDown;
            flpTodo.Resize += Column_Resize;
            //
            // lblTodoHeader
            //
            lblTodoHeader.BackColor = Color.FromArgb(219, 228, 242);
            lblTodoHeader.Dock = DockStyle.Top;
            lblTodoHeader.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblTodoHeader.Name = "lblTodoHeader";
            lblTodoHeader.Padding = new Padding(10, 0, 0, 0);
            lblTodoHeader.Size = new Size(350, 40);
            lblTodoHeader.TabIndex = 0;
            lblTodoHeader.Text = "할 일";
            lblTodoHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlDoing
            //
            pnlDoing.BackColor = Color.FromArgb(236, 239, 244);
            pnlDoing.Controls.Add(flpDoing);
            pnlDoing.Controls.Add(lblDoingHeader);
            pnlDoing.Dock = DockStyle.Fill;
            pnlDoing.Margin = new Padding(6);
            pnlDoing.Name = "pnlDoing";
            pnlDoing.TabIndex = 1;
            //
            // flpDoing
            //
            flpDoing.AllowDrop = true;
            flpDoing.AutoScroll = true;
            flpDoing.Dock = DockStyle.Fill;
            flpDoing.FlowDirection = FlowDirection.TopDown;
            flpDoing.Name = "flpDoing";
            flpDoing.Padding = new Padding(10, 6, 10, 10);
            flpDoing.TabIndex = 1;
            flpDoing.WrapContents = false;
            flpDoing.DragDrop += Column_DragDrop;
            flpDoing.DragOver += Column_DragOver;
            flpDoing.DragLeave += Column_DragLeave;
            flpDoing.DoubleClick += Column_DoubleClick;
            flpDoing.MouseDown += Column_MouseDown;
            flpDoing.Resize += Column_Resize;
            //
            // lblDoingHeader
            //
            lblDoingHeader.BackColor = Color.FromArgb(255, 236, 204);
            lblDoingHeader.Dock = DockStyle.Top;
            lblDoingHeader.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblDoingHeader.Name = "lblDoingHeader";
            lblDoingHeader.Padding = new Padding(10, 0, 0, 0);
            lblDoingHeader.Size = new Size(350, 40);
            lblDoingHeader.TabIndex = 0;
            lblDoingHeader.Text = "하는 중";
            lblDoingHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlDone
            //
            pnlDone.BackColor = Color.FromArgb(236, 239, 244);
            pnlDone.Controls.Add(flpDone);
            pnlDone.Controls.Add(lblDoneHeader);
            pnlDone.Dock = DockStyle.Fill;
            pnlDone.Margin = new Padding(6);
            pnlDone.Name = "pnlDone";
            pnlDone.TabIndex = 2;
            //
            // flpDone
            //
            flpDone.AllowDrop = true;
            flpDone.AutoScroll = true;
            flpDone.Dock = DockStyle.Fill;
            flpDone.FlowDirection = FlowDirection.TopDown;
            flpDone.Name = "flpDone";
            flpDone.Padding = new Padding(10, 6, 10, 10);
            flpDone.TabIndex = 1;
            flpDone.WrapContents = false;
            flpDone.DragDrop += Column_DragDrop;
            flpDone.DragOver += Column_DragOver;
            flpDone.DragLeave += Column_DragLeave;
            flpDone.DoubleClick += Column_DoubleClick;
            flpDone.MouseDown += Column_MouseDown;
            flpDone.Resize += Column_Resize;
            //
            // lblDoneHeader
            //
            lblDoneHeader.BackColor = Color.FromArgb(214, 240, 220);
            lblDoneHeader.Dock = DockStyle.Top;
            lblDoneHeader.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblDoneHeader.Name = "lblDoneHeader";
            lblDoneHeader.Padding = new Padding(10, 0, 0, 0);
            lblDoneHeader.Size = new Size(350, 40);
            lblDoneHeader.TabIndex = 0;
            lblDoneHeader.Text = "완료";
            lblDoneHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblSummary, prgDone, lblPercent, lblStatus, lblUndo });
            statusStrip1.Location = new Point(0, 656);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1100, 24);
            statusStrip1.TabIndex = 2;
            //
            // lblSummary
            //
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(200, 19);
            lblSummary.Text = "전체 0 · 완료 0 · 마감 지남 0";
            //
            // prgDone
            //
            prgDone.Name = "prgDone";
            prgDone.Size = new Size(120, 18);
            prgDone.ToolTipText = "완료 비율";
            //
            // lblPercent
            //
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(30, 19);
            lblPercent.Text = "0%";
            //
            // lblStatus
            //
            lblStatus.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(600, 19);
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblUndo
            //
            lblUndo.IsLink = true;
            lblUndo.Name = "lblUndo";
            lblUndo.Size = new Size(100, 19);
            lblUndo.Text = "↶ 되돌리기";
            lblUndo.Visible = false;
            lblUndo.Click += lblUndo_Click;
            //
            // cmsCard
            //
            cmsCard.Items.AddRange(new ToolStripItem[] { mnuEdit, mnuDuplicate, mnuSep1, mnuMoveTo, mnuSep2, mnuDelete });
            cmsCard.Name = "cmsCard";
            cmsCard.Size = new Size(200, 120);
            cmsCard.Opening += cmsCard_Opening;
            //
            // mnuEdit
            //
            mnuEdit.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            mnuEdit.Name = "mnuEdit";
            mnuEdit.ShortcutKeyDisplayString = "Enter";
            mnuEdit.Size = new Size(200, 26);
            mnuEdit.Text = "수정";
            mnuEdit.Click += mnuEdit_Click;
            //
            // mnuDuplicate
            //
            mnuDuplicate.Name = "mnuDuplicate";
            mnuDuplicate.ShortcutKeyDisplayString = "Ctrl+D";
            mnuDuplicate.Size = new Size(200, 26);
            mnuDuplicate.Text = "복제";
            mnuDuplicate.Click += mnuDuplicate_Click;
            //
            // mnuSep1
            //
            mnuSep1.Name = "mnuSep1";
            mnuSep1.Size = new Size(197, 6);
            //
            // mnuMoveTo
            //
            mnuMoveTo.DropDownItems.AddRange(new ToolStripItem[] { mnuMoveTodo, mnuMoveDoing, mnuMoveDone });
            mnuMoveTo.Name = "mnuMoveTo";
            mnuMoveTo.Size = new Size(200, 26);
            mnuMoveTo.Text = "옮기기";
            //
            // mnuMoveTodo
            //
            mnuMoveTodo.Name = "mnuMoveTodo";
            mnuMoveTodo.Size = new Size(150, 26);
            mnuMoveTodo.Text = "할 일";
            mnuMoveTodo.Click += mnuMoveTodo_Click;
            //
            // mnuMoveDoing
            //
            mnuMoveDoing.Name = "mnuMoveDoing";
            mnuMoveDoing.Size = new Size(150, 26);
            mnuMoveDoing.Text = "하는 중";
            mnuMoveDoing.Click += mnuMoveDoing_Click;
            //
            // mnuMoveDone
            //
            mnuMoveDone.Name = "mnuMoveDone";
            mnuMoveDone.Size = new Size(150, 26);
            mnuMoveDone.Text = "완료";
            mnuMoveDone.Click += mnuMoveDone_Click;
            //
            // mnuSep2
            //
            mnuSep2.Name = "mnuSep2";
            mnuSep2.Size = new Size(197, 6);
            //
            // mnuDelete
            //
            mnuDelete.ForeColor = Color.Crimson;
            mnuDelete.Name = "mnuDelete";
            mnuDelete.ShortcutKeyDisplayString = "Delete";
            mnuDelete.Size = new Size(200, 26);
            mnuDelete.Text = "삭제";
            mnuDelete.Click += mnuDelete_Click;
            //
            // saveFileDialog1
            //
            saveFileDialog1.DefaultExt = "md";
            saveFileDialog1.Filter = "마크다운|*.md|텍스트|*.txt";
            saveFileDialog1.Title = "마크다운으로 내보내기";
            //
            // KanbanForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1100, 680);
            Controls.Add(tlpBoard);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(760, 480);
            Name = "KanbanForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "21 칸반 보드";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            tlpBoard.ResumeLayout(false);
            pnlTodo.ResumeLayout(false);
            pnlDoing.ResumeLayout(false);
            pnlDone.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            cmsCard.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnNew;
        private ToolStripButton btnEdit;
        private ToolStripButton btnDelete;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripLabel lblSearch;
        private ToolStripTextBox txtSearch;
        private ToolStripComboBox cboTag;
        private ToolStripButton btnOverdue;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnExport;
        private TableLayoutPanel tlpBoard;
        private Panel pnlTodo;
        private FlowLayoutPanel flpTodo;
        private Label lblTodoHeader;
        private Panel pnlDoing;
        private FlowLayoutPanel flpDoing;
        private Label lblDoingHeader;
        private Panel pnlDone;
        private FlowLayoutPanel flpDone;
        private Label lblDoneHeader;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblSummary;
        private ToolStripProgressBar prgDone;
        private ToolStripStatusLabel lblPercent;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblUndo;
        private ContextMenuStrip cmsCard;
        private ToolStripMenuItem mnuEdit;
        private ToolStripMenuItem mnuDuplicate;
        private ToolStripSeparator mnuSep1;
        private ToolStripMenuItem mnuMoveTo;
        private ToolStripMenuItem mnuMoveTodo;
        private ToolStripMenuItem mnuMoveDoing;
        private ToolStripMenuItem mnuMoveDone;
        private ToolStripSeparator mnuSep2;
        private ToolStripMenuItem mnuDelete;
        private SaveFileDialog saveFileDialog1;
    }
}
