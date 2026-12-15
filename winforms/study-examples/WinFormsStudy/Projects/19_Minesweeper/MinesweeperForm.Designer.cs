namespace WinFormsStudy.Projects
{
    partial class MinesweeperForm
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
            lblLevelTitle = new ToolStripLabel();
            cboLevel = new ToolStripComboBox();
            toolStripSeparator1 = new ToolStripSeparator();
            btnRecords = new ToolStripButton();
            pnlTop = new Panel();
            lblMines = new Label();
            btnFace = new Button();
            lblTime = new Label();
            pnlBoard = new Panel();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblBest = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            toolStrip1.SuspendLayout();
            pnlTop.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { lblLevelTitle, cboLevel, toolStripSeparator1, btnRecords });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(8, 4, 8, 4);
            toolStrip1.Size = new Size(380, 36);
            toolStrip1.TabIndex = 0;
            //
            // lblLevelTitle
            //
            lblLevelTitle.Name = "lblLevelTitle";
            lblLevelTitle.Size = new Size(45, 25);
            lblLevelTitle.Text = "난이도";
            //
            // cboLevel
            //
            cboLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLevel.Name = "cboLevel";
            cboLevel.Size = new Size(170, 28);
            cboLevel.SelectedIndexChanged += cboLevel_SelectedIndexChanged;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 28);
            //
            // btnRecords
            //
            btnRecords.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(74, 25);
            btnRecords.Text = "최고 기록";
            btnRecords.Click += btnRecords_Click;
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.FromArgb(245, 245, 245);
            pnlTop.Controls.Add(lblMines);
            pnlTop.Controls.Add(btnFace);
            pnlTop.Controls.Add(lblTime);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 36);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(380, 64);
            pnlTop.TabIndex = 1;
            //
            // lblMines
            //
            lblMines.BackColor = Color.Black;
            lblMines.Font = new Font("Consolas", 20F, FontStyle.Bold);
            lblMines.ForeColor = Color.Red;
            lblMines.Location = new Point(12, 12);
            lblMines.Name = "lblMines";
            lblMines.Size = new Size(80, 40);
            lblMines.TabIndex = 0;
            lblMines.Text = "010";
            lblMines.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnFace
            //
            btnFace.Font = new Font("Segoe UI Emoji", 16F);
            btnFace.Location = new Point(167, 10);
            btnFace.Name = "btnFace";
            btnFace.Size = new Size(46, 44);
            btnFace.TabIndex = 1;
            btnFace.TabStop = false;
            btnFace.Text = "🙂";
            btnFace.UseVisualStyleBackColor = true;
            btnFace.Click += btnFace_Click;
            //
            // lblTime
            //
            lblTime.BackColor = Color.Black;
            lblTime.Font = new Font("Consolas", 20F, FontStyle.Bold);
            lblTime.ForeColor = Color.Red;
            lblTime.Location = new Point(288, 12);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(80, 40);
            lblTime.TabIndex = 2;
            lblTime.Text = "000";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlBoard
            //
            pnlBoard.BackColor = Color.FromArgb(225, 225, 225);
            pnlBoard.Dock = DockStyle.Fill;
            pnlBoard.Location = new Point(0, 100);
            pnlBoard.Name = "pnlBoard";
            pnlBoard.Size = new Size(380, 276);
            pnlBoard.TabIndex = 2;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblBest });
            statusStrip1.Location = new Point(0, 376);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(380, 24);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 3;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(255, 19);
            lblStatus.Spring = true;
            lblStatus.Text = "아무 칸이나 눌러 시작하세요.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblBest
            //
            lblBest.Name = "lblBest";
            lblBest.Size = new Size(110, 19);
            lblBest.Text = "최고 기록 없음";
            //
            // timer1
            //
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            //
            // MinesweeperForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(380, 400);
            Controls.Add(pnlBoard);
            Controls.Add(pnlTop);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "MinesweeperForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "19 지뢰찾기";
            FormClosed += MinesweeperForm_FormClosed;
            KeyDown += MinesweeperForm_KeyDown;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            pnlTop.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripLabel lblLevelTitle;
        private ToolStripComboBox cboLevel;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnRecords;
        private Panel pnlTop;
        private Label lblMines;
        private Button btnFace;
        private Label lblTime;
        private Panel pnlBoard;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblBest;
        private System.Windows.Forms.Timer timer1;
    }
}
