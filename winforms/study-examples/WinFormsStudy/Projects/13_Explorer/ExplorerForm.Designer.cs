namespace WinFormsStudy.Projects
{
    partial class ExplorerForm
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
            btnBack = new ToolStripButton();
            btnUp = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            lblPath = new ToolStripLabel();
            txtPath = new ToolStripTextBox();
            btnGo = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            lblView = new ToolStripLabel();
            cboView = new ToolStripComboBox();
            btnHidden = new ToolStripButton();
            splitContainer1 = new SplitContainer();
            tvFolders = new TreeView();
            imlSmall = new ImageList(components);
            lvFiles = new ListView();
            chName = new ColumnHeader();
            chSize = new ColumnHeader();
            chType = new ColumnHeader();
            chModified = new ColumnHeader();
            cmsFile = new ContextMenuStrip(components);
            mnuOpen = new ToolStripMenuItem();
            mnuCopyPath = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            mnuShowInExplorer = new ToolStripMenuItem();
            imlLarge = new ImageList(components);
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblSelection = new ToolStripStatusLabel();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            cmsFile.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnBack, btnUp, toolStripSeparator1, lblPath, txtPath, btnGo, toolStripSeparator2, lblView, cboView, btnHidden });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(6, 4, 6, 4);
            toolStrip1.Size = new Size(1000, 36);
            toolStrip1.TabIndex = 0;
            //
            // btnBack
            //
            btnBack.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnBack.Enabled = false;
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(50, 25);
            btnBack.Text = "◀ 뒤로";
            btnBack.Click += btnBack_Click;
            //
            // btnUp
            //
            btnUp.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(50, 25);
            btnUp.Text = "▲ 위로";
            btnUp.Click += btnUp_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 28);
            //
            // lblPath
            //
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(34, 25);
            lblPath.Text = "주소";
            //
            // txtPath
            //
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(440, 28);
            txtPath.KeyDown += txtPath_KeyDown;
            //
            // btnGo
            //
            btnGo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(36, 25);
            btnGo.Text = "이동";
            btnGo.Click += btnGo_Click;
            //
            // toolStripSeparator2
            //
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 28);
            //
            // lblView
            //
            lblView.Name = "lblView";
            lblView.Size = new Size(34, 25);
            lblView.Text = "보기";
            //
            // cboView
            //
            cboView.DropDownStyle = ComboBoxStyle.DropDownList;
            cboView.Items.AddRange(new object[] { "자세히", "큰 아이콘", "작은 아이콘", "목록" });
            cboView.Name = "cboView";
            cboView.Size = new Size(110, 28);
            cboView.SelectedIndexChanged += cboView_SelectedIndexChanged;
            //
            // btnHidden
            //
            btnHidden.CheckOnClick = true;
            btnHidden.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnHidden.Name = "btnHidden";
            btnHidden.Size = new Size(70, 25);
            btnHidden.Text = "숨김 파일";
            btnHidden.Click += btnHidden_Click;
            //
            // splitContainer1
            //
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 36);
            splitContainer1.Name = "splitContainer1";
            //
            // splitContainer1.Panel1
            //
            splitContainer1.Panel1.Controls.Add(tvFolders);
            //
            // splitContainer1.Panel2
            //
            splitContainer1.Panel2.Controls.Add(lvFiles);
            splitContainer1.Size = new Size(1000, 562);
            splitContainer1.SplitterDistance = 250;
            splitContainer1.TabIndex = 1;
            //
            // tvFolders
            //
            tvFolders.BorderStyle = BorderStyle.None;
            tvFolders.Dock = DockStyle.Fill;
            tvFolders.HideSelection = false;
            tvFolders.ImageIndex = 0;
            tvFolders.ImageList = imlSmall;
            tvFolders.ItemHeight = 22;
            tvFolders.Location = new Point(0, 0);
            tvFolders.Name = "tvFolders";
            tvFolders.SelectedImageIndex = 0;
            tvFolders.Size = new Size(250, 562);
            tvFolders.TabIndex = 0;
            tvFolders.BeforeExpand += tvFolders_BeforeExpand;
            tvFolders.AfterSelect += tvFolders_AfterSelect;
            //
            // imlSmall
            //
            imlSmall.ColorDepth = ColorDepth.Depth32Bit;
            imlSmall.ImageSize = new Size(16, 16);
            imlSmall.TransparentColor = Color.Transparent;
            //
            // lvFiles
            //
            lvFiles.BorderStyle = BorderStyle.None;
            lvFiles.Columns.AddRange(new ColumnHeader[] { chName, chSize, chType, chModified });
            lvFiles.ContextMenuStrip = cmsFile;
            lvFiles.Dock = DockStyle.Fill;
            lvFiles.FullRowSelect = true;
            lvFiles.LargeImageList = imlLarge;
            lvFiles.Location = new Point(0, 0);
            lvFiles.Name = "lvFiles";
            lvFiles.Size = new Size(746, 562);
            lvFiles.SmallImageList = imlSmall;
            lvFiles.TabIndex = 0;
            lvFiles.UseCompatibleStateImageBehavior = false;
            lvFiles.View = View.Details;
            lvFiles.ColumnClick += lvFiles_ColumnClick;
            lvFiles.ItemActivate += lvFiles_ItemActivate;
            lvFiles.SelectedIndexChanged += lvFiles_SelectedIndexChanged;
            //
            // chName
            //
            chName.Text = "이름";
            chName.Width = 320;
            //
            // chSize
            //
            chSize.Text = "크기";
            chSize.TextAlign = HorizontalAlignment.Right;
            chSize.Width = 100;
            //
            // chType
            //
            chType.Text = "종류";
            chType.Width = 130;
            //
            // chModified
            //
            chModified.Text = "수정한 날짜";
            chModified.Width = 160;
            //
            // cmsFile
            //
            cmsFile.Items.AddRange(new ToolStripItem[] { mnuOpen, mnuCopyPath, toolStripSeparator3, mnuShowInExplorer });
            cmsFile.Name = "cmsFile";
            cmsFile.Size = new Size(230, 82);
            cmsFile.Opening += cmsFile_Opening;
            //
            // mnuOpen
            //
            mnuOpen.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            mnuOpen.Name = "mnuOpen";
            mnuOpen.Size = new Size(229, 24);
            mnuOpen.Text = "열기";
            mnuOpen.Click += mnuOpen_Click;
            //
            // mnuCopyPath
            //
            mnuCopyPath.Name = "mnuCopyPath";
            mnuCopyPath.ShortcutKeys = Keys.Control | Keys.Shift | Keys.C;
            mnuCopyPath.Size = new Size(229, 24);
            mnuCopyPath.Text = "경로 복사";
            mnuCopyPath.Click += mnuCopyPath_Click;
            //
            // toolStripSeparator3
            //
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(226, 6);
            //
            // mnuShowInExplorer
            //
            mnuShowInExplorer.Name = "mnuShowInExplorer";
            mnuShowInExplorer.Size = new Size(229, 24);
            mnuShowInExplorer.Text = "Windows 탐색기에서 보기";
            mnuShowInExplorer.Click += mnuShowInExplorer_Click;
            //
            // imlLarge
            //
            imlLarge.ColorDepth = ColorDepth.Depth32Bit;
            imlLarge.ImageSize = new Size(32, 32);
            imlLarge.TransparentColor = Color.Transparent;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblSelection });
            statusStrip1.Location = new Point(0, 598);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1000, 22);
            statusStrip1.TabIndex = 2;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(850, 17);
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblSelection
            //
            lblSelection.Name = "lblSelection";
            lblSelection.Size = new Size(0, 17);
            //
            // ExplorerForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 620);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(700, 400);
            Name = "ExplorerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "13 파일 탐색기 (미니 프로젝트)";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            cmsFile.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnBack;
        private ToolStripButton btnUp;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripLabel lblPath;
        private ToolStripTextBox txtPath;
        private ToolStripButton btnGo;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripLabel lblView;
        private ToolStripComboBox cboView;
        private ToolStripButton btnHidden;
        private SplitContainer splitContainer1;
        private TreeView tvFolders;
        private ImageList imlSmall;
        private ListView lvFiles;
        private ColumnHeader chName;
        private ColumnHeader chSize;
        private ColumnHeader chType;
        private ColumnHeader chModified;
        private ContextMenuStrip cmsFile;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuCopyPath;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem mnuShowInExplorer;
        private ImageList imlLarge;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblSelection;
    }
}
