namespace WinFormsStudy.Projects
{
    partial class PaintForm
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
            menuStrip1 = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuNew = new ToolStripMenuItem();
            mnuOpen = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            mnuSaveAs = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuEdit = new ToolStripMenuItem();
            mnuUndo = new ToolStripMenuItem();
            mnuRedo = new ToolStripMenuItem();
            mnuSep2 = new ToolStripSeparator();
            mnuClear = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            btnPen = new ToolStripButton();
            btnLine = new ToolStripButton();
            btnRect = new ToolStripButton();
            btnEllipse = new ToolStripButton();
            btnEraser = new ToolStripButton();
            btnFill = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            btnUndo = new ToolStripButton();
            btnRedo = new ToolStripButton();
            pnlSide = new Panel();
            grpColor = new GroupBox();
            flpPalette = new FlowLayoutPanel();
            pnlCurrentColor = new Panel();
            btnMoreColors = new Button();
            grpSize = new GroupBox();
            trbSize = new TrackBar();
            lblSize = new Label();
            chkFill = new CheckBox();
            pnlHost = new Panel();
            picCanvas = new PictureBox();
            statusStrip1 = new StatusStrip();
            lblPos = new ToolStripStatusLabel();
            lblImageSize = new ToolStripStatusLabel();
            lblStatus = new ToolStripStatusLabel();
            colorDialog1 = new ColorDialog();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            toolTip1 = new ToolTip(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            pnlSide.SuspendLayout();
            grpColor.SuspendLayout();
            grpSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbSize).BeginInit();
            pnlHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuEdit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1020, 28);
            menuStrip1.TabIndex = 0;
            //
            // mnuFile
            //
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuOpen, mnuSave, mnuSaveAs, mnuSep1, mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(70, 24);
            mnuFile.Text = "파일(&F)";
            //
            // mnuNew
            //
            mnuNew.Name = "mnuNew";
            mnuNew.ShortcutKeys = Keys.Control | Keys.N;
            mnuNew.Size = new Size(250, 26);
            mnuNew.Text = "새로 만들기(&N)";
            mnuNew.Click += mnuNew_Click;
            //
            // mnuOpen
            //
            mnuOpen.Name = "mnuOpen";
            mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpen.Size = new Size(250, 26);
            mnuOpen.Text = "열기(&O)…";
            mnuOpen.Click += mnuOpen_Click;
            //
            // mnuSave
            //
            mnuSave.Name = "mnuSave";
            mnuSave.ShortcutKeys = Keys.Control | Keys.S;
            mnuSave.Size = new Size(250, 26);
            mnuSave.Text = "저장(&S)";
            mnuSave.Click += mnuSave_Click;
            //
            // mnuSaveAs
            //
            mnuSaveAs.Name = "mnuSaveAs";
            mnuSaveAs.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            mnuSaveAs.Size = new Size(250, 26);
            mnuSaveAs.Text = "다른 이름으로 저장(&A)…";
            mnuSaveAs.Click += mnuSaveAs_Click;
            //
            // mnuSep1
            //
            mnuSep1.Name = "mnuSep1";
            mnuSep1.Size = new Size(247, 6);
            //
            // mnuExit
            //
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(250, 26);
            mnuExit.Text = "끝내기(&X)";
            mnuExit.Click += mnuExit_Click;
            //
            // mnuEdit
            //
            mnuEdit.DropDownItems.AddRange(new ToolStripItem[] { mnuUndo, mnuRedo, mnuSep2, mnuClear });
            mnuEdit.Name = "mnuEdit";
            mnuEdit.Size = new Size(70, 24);
            mnuEdit.Text = "편집(&E)";
            //
            // mnuUndo
            //
            mnuUndo.Name = "mnuUndo";
            mnuUndo.ShortcutKeys = Keys.Control | Keys.Z;
            mnuUndo.Size = new Size(220, 26);
            mnuUndo.Text = "실행 취소(&U)";
            mnuUndo.Click += Undo_Click;
            //
            // mnuRedo
            //
            mnuRedo.Name = "mnuRedo";
            mnuRedo.ShortcutKeys = Keys.Control | Keys.Y;
            mnuRedo.Size = new Size(220, 26);
            mnuRedo.Text = "다시 실행(&R)";
            mnuRedo.Click += Redo_Click;
            //
            // mnuSep2
            //
            mnuSep2.Name = "mnuSep2";
            mnuSep2.Size = new Size(217, 6);
            //
            // mnuClear
            //
            mnuClear.Name = "mnuClear";
            mnuClear.Size = new Size(220, 26);
            mnuClear.Text = "모두 지우기(&C)";
            mnuClear.Click += mnuClear_Click;
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnPen, btnLine, btnRect, btnEllipse, btnEraser, btnFill, toolStripSeparator1, btnUndo, btnRedo });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(8, 4, 8, 4);
            toolStrip1.Size = new Size(1020, 36);
            toolStrip1.TabIndex = 1;
            //
            // btnPen
            //
            btnPen.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPen.Name = "btnPen";
            btnPen.Size = new Size(56, 25);
            btnPen.Text = "✏ 펜";
            btnPen.Click += Tool_Click;
            //
            // btnLine
            //
            btnLine.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(66, 25);
            btnLine.Text = "╱ 직선";
            btnLine.Click += Tool_Click;
            //
            // btnRect
            //
            btnRect.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRect.Name = "btnRect";
            btnRect.Size = new Size(80, 25);
            btnRect.Text = "▭ 사각형";
            btnRect.Click += Tool_Click;
            //
            // btnEllipse
            //
            btnEllipse.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnEllipse.Name = "btnEllipse";
            btnEllipse.Size = new Size(52, 25);
            btnEllipse.Text = "◯ 원";
            btnEllipse.Click += Tool_Click;
            //
            // btnEraser
            //
            btnEraser.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnEraser.Name = "btnEraser";
            btnEraser.Size = new Size(80, 25);
            btnEraser.Text = "⌫ 지우개";
            btnEraser.Click += Tool_Click;
            //
            // btnFill
            //
            btnFill.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnFill.Name = "btnFill";
            btnFill.Size = new Size(80, 25);
            btnFill.Text = "◪ 채우기";
            btnFill.Click += Tool_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 28);
            //
            // btnUndo
            //
            btnUndo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(84, 25);
            btnUndo.Text = "↶ 실행 취소";
            btnUndo.Click += Undo_Click;
            //
            // btnRedo
            //
            btnRedo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRedo.Name = "btnRedo";
            btnRedo.Size = new Size(84, 25);
            btnRedo.Text = "↷ 다시 실행";
            btnRedo.Click += Redo_Click;
            //
            // pnlSide
            //
            pnlSide.Controls.Add(grpColor);
            pnlSide.Controls.Add(grpSize);
            pnlSide.Controls.Add(chkFill);
            pnlSide.Dock = DockStyle.Left;
            pnlSide.Location = new Point(0, 64);
            pnlSide.Name = "pnlSide";
            pnlSide.Size = new Size(190, 532);
            pnlSide.TabIndex = 2;
            //
            // grpColor
            //
            grpColor.Controls.Add(flpPalette);
            grpColor.Controls.Add(pnlCurrentColor);
            grpColor.Controls.Add(btnMoreColors);
            grpColor.Location = new Point(10, 8);
            grpColor.Name = "grpColor";
            grpColor.Size = new Size(170, 232);
            grpColor.TabIndex = 0;
            grpColor.TabStop = false;
            grpColor.Text = "색";
            //
            // flpPalette
            //
            flpPalette.Location = new Point(10, 26);
            flpPalette.Name = "flpPalette";
            flpPalette.Size = new Size(150, 136);
            flpPalette.TabIndex = 0;
            //
            // pnlCurrentColor
            //
            pnlCurrentColor.BackColor = Color.Black;
            pnlCurrentColor.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentColor.Cursor = Cursors.Hand;
            pnlCurrentColor.Location = new Point(12, 172);
            pnlCurrentColor.Name = "pnlCurrentColor";
            pnlCurrentColor.Size = new Size(46, 46);
            pnlCurrentColor.TabIndex = 1;
            toolTip1.SetToolTip(pnlCurrentColor, "지금 색 (누르면 색 고르기)");
            pnlCurrentColor.Click += PickColor_Click;
            //
            // btnMoreColors
            //
            btnMoreColors.Location = new Point(68, 179);
            btnMoreColors.Name = "btnMoreColors";
            btnMoreColors.Size = new Size(90, 32);
            btnMoreColors.TabIndex = 2;
            btnMoreColors.Text = "다른 색…";
            btnMoreColors.UseVisualStyleBackColor = true;
            btnMoreColors.Click += PickColor_Click;
            //
            // grpSize
            //
            grpSize.Controls.Add(trbSize);
            grpSize.Controls.Add(lblSize);
            grpSize.Location = new Point(10, 250);
            grpSize.Name = "grpSize";
            grpSize.Size = new Size(170, 84);
            grpSize.TabIndex = 1;
            grpSize.TabStop = false;
            grpSize.Text = "굵기";
            //
            // trbSize
            //
            trbSize.Location = new Point(6, 26);
            trbSize.Maximum = 40;
            trbSize.Minimum = 1;
            trbSize.Name = "trbSize";
            trbSize.Size = new Size(110, 45);
            trbSize.TabIndex = 0;
            trbSize.TickFrequency = 5;
            trbSize.Value = 4;
            trbSize.ValueChanged += trbSize_ValueChanged;
            //
            // lblSize
            //
            lblSize.Location = new Point(116, 32);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(48, 20);
            lblSize.TabIndex = 1;
            lblSize.Text = "4 px";
            //
            // chkFill
            //
            chkFill.AutoSize = true;
            chkFill.Location = new Point(16, 346);
            chkFill.Name = "chkFill";
            chkFill.Size = new Size(121, 23);
            chkFill.TabIndex = 2;
            chkFill.Text = "도형 속 채우기";
            chkFill.UseVisualStyleBackColor = true;
            //
            // pnlHost
            //
            pnlHost.AutoScroll = true;
            pnlHost.BackColor = Color.FromArgb(205, 210, 220);
            pnlHost.Controls.Add(picCanvas);
            pnlHost.Dock = DockStyle.Fill;
            pnlHost.Location = new Point(190, 64);
            pnlHost.Name = "pnlHost";
            pnlHost.Size = new Size(830, 532);
            pnlHost.TabIndex = 3;
            //
            // picCanvas
            //
            picCanvas.BackColor = Color.White;
            picCanvas.Location = new Point(12, 12);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(800, 500);
            picCanvas.TabIndex = 0;
            picCanvas.TabStop = false;
            picCanvas.Paint += picCanvas_Paint;
            picCanvas.MouseDown += picCanvas_MouseDown;
            picCanvas.MouseMove += picCanvas_MouseMove;
            picCanvas.MouseUp += picCanvas_MouseUp;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblPos, lblImageSize, lblStatus });
            statusStrip1.Location = new Point(0, 596);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1020, 24);
            statusStrip1.TabIndex = 4;
            //
            // lblPos
            //
            lblPos.AutoSize = false;
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(90, 19);
            lblPos.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblImageSize
            //
            lblImageSize.AutoSize = false;
            lblImageSize.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblImageSize.Name = "lblImageSize";
            lblImageSize.Size = new Size(100, 19);
            lblImageSize.Text = "800 × 500";
            //
            // lblStatus
            //
            lblStatus.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(815, 19);
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // colorDialog1
            //
            colorDialog1.FullOpen = true;
            //
            // openFileDialog1
            //
            openFileDialog1.Filter = "그림 파일|*.png;*.jpg;*.jpeg;*.bmp;*.gif|모든 파일|*.*";
            openFileDialog1.Title = "그림 열기";
            //
            // saveFileDialog1
            //
            saveFileDialog1.DefaultExt = "png";
            saveFileDialog1.Filter = "PNG 그림|*.png|JPEG 그림|*.jpg|비트맵|*.bmp";
            saveFileDialog1.Title = "그림 저장";
            //
            // PaintForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1020, 620);
            Controls.Add(pnlHost);
            Controls.Add(pnlSide);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(640, 480);
            Name = "PaintForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "20 미니 그림판";
            FormClosing += PaintForm_FormClosing;
            FormClosed += PaintForm_FormClosed;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            pnlSide.ResumeLayout(false);
            pnlSide.PerformLayout();
            grpColor.ResumeLayout(false);
            grpSize.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trbSize).EndInit();
            pnlHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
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
        private ToolStripSeparator mnuSep1;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuEdit;
        private ToolStripMenuItem mnuUndo;
        private ToolStripMenuItem mnuRedo;
        private ToolStripSeparator mnuSep2;
        private ToolStripMenuItem mnuClear;
        private ToolStrip toolStrip1;
        private ToolStripButton btnPen;
        private ToolStripButton btnLine;
        private ToolStripButton btnRect;
        private ToolStripButton btnEllipse;
        private ToolStripButton btnEraser;
        private ToolStripButton btnFill;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnUndo;
        private ToolStripButton btnRedo;
        private Panel pnlSide;
        private GroupBox grpColor;
        private FlowLayoutPanel flpPalette;
        private Panel pnlCurrentColor;
        private Button btnMoreColors;
        private GroupBox grpSize;
        private TrackBar trbSize;
        private Label lblSize;
        private CheckBox chkFill;
        private Panel pnlHost;
        private PictureBox picCanvas;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblPos;
        private ToolStripStatusLabel lblImageSize;
        private ToolStripStatusLabel lblStatus;
        private ColorDialog colorDialog1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private ToolTip toolTip1;
    }
}
