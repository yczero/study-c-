namespace WinFormsStudy.Examples
{
    partial class Ex06Notepad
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
            menuStrip1 = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuNew = new ToolStripMenuItem();
            mnuOpen = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            mnuSaveAs = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuFormat = new ToolStripMenuItem();
            mnuFont = new ToolStripMenuItem();
            mnuWordWrap = new ToolStripMenuItem();
            txtBody = new TextBox();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblCount = new ToolStripStatusLabel();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            fontDialog1 = new FontDialog();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuFormat });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(640, 24);
            menuStrip1.TabIndex = 0;
            //
            // mnuFile
            //
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuOpen, mnuSave, mnuSaveAs, toolStripSeparator1, mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Text = "파일(&F)";
            //
            // mnuNew
            //
            mnuNew.Name = "mnuNew";
            mnuNew.ShortcutKeys = Keys.Control | Keys.N;
            mnuNew.Text = "새로 만들기(&N)";
            mnuNew.Click += mnuNew_Click;
            //
            // mnuOpen
            //
            mnuOpen.Name = "mnuOpen";
            mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpen.Text = "열기(&O)...";
            mnuOpen.Click += mnuOpen_Click;
            //
            // mnuSave
            //
            mnuSave.Name = "mnuSave";
            mnuSave.ShortcutKeys = Keys.Control | Keys.S;
            mnuSave.Text = "저장(&S)";
            mnuSave.Click += mnuSave_Click;
            //
            // mnuSaveAs
            //
            mnuSaveAs.Name = "mnuSaveAs";
            mnuSaveAs.Text = "다른 이름으로 저장(&A)...";
            mnuSaveAs.Click += mnuSaveAs_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            //
            // mnuExit
            //
            mnuExit.Name = "mnuExit";
            mnuExit.Text = "끝내기(&X)";
            mnuExit.Click += mnuExit_Click;
            //
            // mnuFormat
            //
            mnuFormat.DropDownItems.AddRange(new ToolStripItem[] { mnuFont, mnuWordWrap });
            mnuFormat.Name = "mnuFormat";
            mnuFormat.Text = "서식(&O)";
            //
            // mnuFont
            //
            mnuFont.Name = "mnuFont";
            mnuFont.Text = "글꼴(&F)...";
            mnuFont.Click += mnuFont_Click;
            //
            // mnuWordWrap
            //
            mnuWordWrap.Checked = true;
            mnuWordWrap.CheckOnClick = true;
            mnuWordWrap.CheckState = CheckState.Checked;
            mnuWordWrap.Name = "mnuWordWrap";
            mnuWordWrap.Text = "자동 줄 바꿈(&W)";
            mnuWordWrap.CheckedChanged += mnuWordWrap_CheckedChanged;
            //
            // txtBody
            //
            txtBody.AcceptsTab = true;
            txtBody.BorderStyle = BorderStyle.None;
            txtBody.Dock = DockStyle.Fill;
            txtBody.Font = new Font("맑은 고딕", 11F);
            txtBody.Location = new Point(0, 24);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(640, 414);
            txtBody.TabIndex = 1;
            txtBody.TextChanged += txtBody_TextChanged;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblCount });
            statusStrip1.Location = new Point(0, 438);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(640, 22);
            statusStrip1.TabIndex = 2;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Spring = true;
            lblStatus.Text = "새 문서";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblCount
            //
            lblCount.Name = "lblCount";
            lblCount.Text = "0자";
            //
            // openFileDialog1
            //
            openFileDialog1.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";
            openFileDialog1.Title = "열기";
            //
            // saveFileDialog1
            //
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";
            saveFileDialog1.Title = "저장";
            //
            // Ex06Notepad
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(640, 460);
            Controls.Add(txtBody);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            Font = new Font("맑은 고딕", 10F);
            MainMenuStrip = menuStrip1;
            Name = "Ex06Notepad";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "06 미니 메모장";
            FormClosing += Ex06Notepad_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuNew;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuSave;
        private ToolStripMenuItem mnuSaveAs;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuFormat;
        private ToolStripMenuItem mnuFont;
        private ToolStripMenuItem mnuWordWrap;
        private TextBox txtBody;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblCount;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private FontDialog fontDialog1;
    }
}
