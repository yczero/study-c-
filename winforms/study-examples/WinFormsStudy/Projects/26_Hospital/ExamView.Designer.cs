namespace WinFormsStudy.Projects
{
    partial class ExamView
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
            pnlHead = new Panel();
            lblPatient = new Label();
            lblPatientInfo = new Label();
            btnCall = new Button();
            btnRecall = new Button();
            btnFinish = new Button();
            lblWaiting = new Label();
            lstWaiting = new ListBox();
            grpBody = new GroupBox();
            picBody = new PictureBox();
            grpVital = new GroupBox();
            lblPain = new Label();
            trkPain = new TrackBar();
            lblTemp = new Label();
            numTemp = new NumericUpDown();
            lblBp = new Label();
            numHigh = new NumericUpDown();
            numLow = new NumericUpDown();
            lblVitalNote = new Label();
            lblSymptoms = new Label();
            lnkHistory = new LinkLabel();
            grpNote = new GroupBox();
            rtbNote = new RichTextBox();
            tsNote = new ToolStrip();
            tsbBold = new ToolStripButton();
            tsbUnder = new ToolStripButton();
            tsn1 = new ToolStripSeparator();
            tsbColor = new ToolStripButton();
            tsbFont = new ToolStripButton();
            tsn2 = new ToolStripSeparator();
            tsbUndo = new ToolStripButton();
            flpPhrases = new FlowLayoutPanel();
            grpRx = new GroupBox();
            dgvRx = new DataGridView();
            colDrug = new DataGridViewComboBoxColumn();
            colDose = new DataGridViewTextBoxColumn();
            colTimes = new DataGridViewTextBoxColumn();
            colDays = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colDelete = new DataGridViewButtonColumn();
            pnlRx = new Panel();
            lblRx = new Label();
            btnPrescription = new Button();
            toolTip1 = new ToolTip(components);
            dlgColor = new ColorDialog();
            dlgFont = new FontDialog();
            ((System.ComponentModel.ISupportInitialize)picBody).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkPain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTemp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHigh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRx).BeginInit();
            pnlHead.SuspendLayout();
            grpBody.SuspendLayout();
            grpVital.SuspendLayout();
            grpNote.SuspendLayout();
            tsNote.SuspendLayout();
            flpPhrases.SuspendLayout();
            grpRx.SuspendLayout();
            pnlRx.SuspendLayout();
            SuspendLayout();
            //
            // pnlHead
            //
            pnlHead.Controls.Add(lblPatient);
            pnlHead.Controls.Add(lblPatientInfo);
            pnlHead.Controls.Add(btnCall);
            pnlHead.Controls.Add(btnRecall);
            pnlHead.Controls.Add(btnFinish);
            pnlHead.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHead.BackColor = Color.FromArgb(224, 242, 241);
            pnlHead.Location = new Point(8, 8);
            pnlHead.Size = new Size(974, 62);
            pnlHead.Name = "pnlHead";
            pnlHead.TabIndex = 0;
            //
            // lblPatient
            //
            lblPatient.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            lblPatient.Location = new Point(12, 4);
            lblPatient.Size = new Size(560, 30);
            lblPatient.Name = "lblPatient";
            lblPatient.TabIndex = 0;
            lblPatient.Text = "진료 중인 환자가 없어요";
            //
            // lblPatientInfo
            //
            lblPatientInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPatientInfo.ForeColor = Color.DimGray;
            lblPatientInfo.Location = new Point(14, 34);
            lblPatientInfo.Size = new Size(560, 24);
            lblPatientInfo.Name = "lblPatientInfo";
            lblPatientInfo.TabIndex = 1;
            lblPatientInfo.Text = "";
            //
            // btnCall
            //
            btnCall.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCall.Location = new Point(590, 10);
            btnCall.Size = new Size(130, 42);
            btnCall.Name = "btnCall";
            btnCall.TabIndex = 2;
            btnCall.Text = "▶ 다음 환자";
            btnCall.Click += btnCall_Click;
            //
            // btnRecall
            //
            btnRecall.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRecall.Location = new Point(726, 10);
            btnRecall.Size = new Size(110, 42);
            btnRecall.Name = "btnRecall";
            btnRecall.TabIndex = 3;
            btnRecall.Text = "다시 부르기";
            btnRecall.Click += btnRecall_Click;
            //
            // btnFinish
            //
            btnFinish.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFinish.BackColor = Color.FromArgb(0, 121, 107);
            btnFinish.FlatStyle = FlatStyle.Flat;
            btnFinish.ForeColor = Color.White;
            btnFinish.UseVisualStyleBackColor = false;
            btnFinish.Location = new Point(842, 10);
            btnFinish.Size = new Size(120, 42);
            btnFinish.Name = "btnFinish";
            btnFinish.TabIndex = 4;
            btnFinish.Text = "진료 끝";
            btnFinish.Click += btnFinish_Click;
            //
            // lblWaiting
            //
            lblWaiting.TextAlign = ContentAlignment.MiddleLeft;
            lblWaiting.Location = new Point(8, 76);
            lblWaiting.Size = new Size(220, 24);
            lblWaiting.Name = "lblWaiting";
            lblWaiting.TabIndex = 1;
            lblWaiting.Text = "기다리는 환자";
            //
            // lstWaiting
            //
            lstWaiting.DrawMode = DrawMode.OwnerDrawFixed;
            lstWaiting.IntegralHeight = false;
            lstWaiting.ItemHeight = 44;
            lstWaiting.Location = new Point(8, 102);
            lstWaiting.Size = new Size(220, 220);
            lstWaiting.Name = "lstWaiting";
            lstWaiting.TabIndex = 2;
            lstWaiting.DrawItem += lstWaiting_DrawItem;
            //
            // grpBody
            //
            grpBody.Controls.Add(picBody);
            grpBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpBody.Enabled = false;
            grpBody.Location = new Point(8, 328);
            grpBody.Size = new Size(220, 364);
            grpBody.Name = "grpBody";
            grpBody.TabIndex = 3;
            grpBody.Text = "아픈 곳 (눌러서 표시)";
            //
            // picBody
            //
            picBody.Dock = DockStyle.Fill;
            picBody.BackColor = Color.White;
            picBody.Cursor = Cursors.Cross;
            picBody.Location = new Point(3, 21);
            picBody.Size = new Size(214, 340);
            picBody.Name = "picBody";
            picBody.TabIndex = 0;
            picBody.MouseClick += picBody_MouseClick;
            picBody.Paint += picBody_Paint;
            picBody.Resize += picBody_Resize;
            //
            // grpVital
            //
            grpVital.Controls.Add(lblPain);
            grpVital.Controls.Add(trkPain);
            grpVital.Controls.Add(lblTemp);
            grpVital.Controls.Add(numTemp);
            grpVital.Controls.Add(lblBp);
            grpVital.Controls.Add(numHigh);
            grpVital.Controls.Add(numLow);
            grpVital.Controls.Add(lblVitalNote);
            grpVital.Controls.Add(lblSymptoms);
            grpVital.Controls.Add(lnkHistory);
            grpVital.Enabled = false;
            grpVital.Location = new Point(236, 76);
            grpVital.Size = new Size(264, 300);
            grpVital.Name = "grpVital";
            grpVital.TabIndex = 4;
            grpVital.Text = "상태";
            //
            // lblPain
            //
            lblPain.TextAlign = ContentAlignment.MiddleLeft;
            lblPain.Location = new Point(12, 24);
            lblPain.Size = new Size(240, 24);
            lblPain.Name = "lblPain";
            lblPain.TabIndex = 0;
            lblPain.Text = "통증  0 / 10";
            //
            // trkPain
            //
            trkPain.LargeChange = 2;
            trkPain.Maximum = 10;
            trkPain.Location = new Point(8, 48);
            trkPain.Size = new Size(248, 45);
            trkPain.Name = "trkPain";
            trkPain.TabIndex = 1;
            trkPain.ValueChanged += trkPain_ValueChanged;
            //
            // lblTemp
            //
            lblTemp.TextAlign = ContentAlignment.MiddleLeft;
            lblTemp.Location = new Point(12, 100);
            lblTemp.Size = new Size(70, 24);
            lblTemp.Name = "lblTemp";
            lblTemp.TabIndex = 2;
            lblTemp.Text = "체온 (℃)";
            //
            // numTemp
            //
            numTemp.DecimalPlaces = 1;
            numTemp.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numTemp.Maximum = new decimal(new int[] { 43, 0, 0, 0 });
            numTemp.Minimum = new decimal(new int[] { 34, 0, 0, 0 });
            numTemp.Value = new decimal(new int[] { 365, 0, 0, 65536 });
            numTemp.Location = new Point(130, 100);
            numTemp.Size = new Size(80, 25);
            numTemp.Name = "numTemp";
            numTemp.TabIndex = 3;
            numTemp.ValueChanged += Vital_ValueChanged;
            //
            // lblBp
            //
            lblBp.TextAlign = ContentAlignment.MiddleLeft;
            lblBp.Location = new Point(12, 134);
            lblBp.Size = new Size(110, 24);
            lblBp.Name = "lblBp";
            lblBp.TabIndex = 4;
            lblBp.Text = "혈압 (위/아래)";
            //
            // numHigh
            //
            numHigh.Maximum = new decimal(new int[] { 260, 0, 0, 0 });
            numHigh.Minimum = new decimal(new int[] { 60, 0, 0, 0 });
            numHigh.Value = new decimal(new int[] { 120, 0, 0, 0 });
            numHigh.Location = new Point(130, 134);
            numHigh.Size = new Size(56, 25);
            numHigh.Name = "numHigh";
            numHigh.TabIndex = 5;
            numHigh.ValueChanged += Vital_ValueChanged;
            //
            // numLow
            //
            numLow.Maximum = new decimal(new int[] { 160, 0, 0, 0 });
            numLow.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            numLow.Value = new decimal(new int[] { 80, 0, 0, 0 });
            numLow.Location = new Point(194, 134);
            numLow.Size = new Size(56, 25);
            numLow.Name = "numLow";
            numLow.TabIndex = 6;
            numLow.ValueChanged += Vital_ValueChanged;
            //
            // lblVitalNote
            //
            lblVitalNote.ForeColor = Color.Firebrick;
            lblVitalNote.Location = new Point(12, 170);
            lblVitalNote.Size = new Size(240, 44);
            lblVitalNote.Name = "lblVitalNote";
            lblVitalNote.TabIndex = 7;
            lblVitalNote.Text = "";
            //
            // lblSymptoms
            //
            lblSymptoms.Location = new Point(12, 216);
            lblSymptoms.Size = new Size(240, 44);
            lblSymptoms.Name = "lblSymptoms";
            lblSymptoms.TabIndex = 8;
            lblSymptoms.Text = "";
            //
            // lnkHistory
            //
            lnkHistory.Location = new Point(12, 266);
            lnkHistory.Size = new Size(240, 24);
            lnkHistory.Name = "lnkHistory";
            lnkHistory.TabIndex = 9;
            lnkHistory.Text = "지난 진료 보기";
            lnkHistory.LinkClicked += lnkHistory_LinkClicked;
            //
            // grpNote
            //
            grpNote.Controls.Add(rtbNote);
            grpNote.Controls.Add(tsNote);
            grpNote.Controls.Add(flpPhrases);
            grpNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpNote.Enabled = false;
            grpNote.Location = new Point(508, 76);
            grpNote.Size = new Size(474, 300);
            grpNote.Name = "grpNote";
            grpNote.TabIndex = 5;
            grpNote.Text = "진료 기록";
            //
            // rtbNote
            //
            rtbNote.Dock = DockStyle.Fill;
            rtbNote.AcceptsTab = true;
            rtbNote.BorderStyle = BorderStyle.None;
            rtbNote.HideSelection = false;
            rtbNote.Location = new Point(3, 46);
            rtbNote.Size = new Size(468, 175);
            rtbNote.Name = "rtbNote";
            rtbNote.TabIndex = 0;
            rtbNote.SelectionChanged += rtbNote_SelectionChanged;
            //
            // tsNote
            //
            tsNote.Items.AddRange(new ToolStripItem[] { tsbBold, tsbUnder, tsn1, tsbColor, tsbFont, tsn2, tsbUndo });
            tsNote.GripStyle = ToolStripGripStyle.Hidden;
            tsNote.Location = new Point(3, 21);
            tsNote.Size = new Size(468, 27);
            tsNote.Name = "tsNote";
            tsNote.TabIndex = 1;
            //
            // tsbBold
            //
            tsbBold.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            tsbBold.ToolTipText = "굵게";
            tsbBold.Name = "tsbBold";
            tsbBold.Text = "가";
            tsbBold.Click += tsbBold_Click;
            //
            // tsbUnder
            //
            tsbUnder.Font = new Font("맑은 고딕", 9F, FontStyle.Underline);
            tsbUnder.ToolTipText = "밑줄";
            tsbUnder.Name = "tsbUnder";
            tsbUnder.Text = "가";
            tsbUnder.Click += tsbUnder_Click;
            //
            // tsn1
            //
            tsn1.Name = "tsn1";
            //
            // tsbColor
            //
            tsbColor.Name = "tsbColor";
            tsbColor.Text = "글자 색…";
            tsbColor.Click += tsbColor_Click;
            //
            // tsbFont
            //
            tsbFont.Name = "tsbFont";
            tsbFont.Text = "글꼴…";
            tsbFont.Click += tsbFont_Click;
            //
            // tsn2
            //
            tsn2.Name = "tsn2";
            //
            // tsbUndo
            //
            tsbUndo.Name = "tsbUndo";
            tsbUndo.Text = "되돌리기";
            tsbUndo.Click += tsbUndo_Click;
            //
            // flpPhrases
            //
            flpPhrases.Dock = DockStyle.Bottom;
            flpPhrases.Padding = new Padding(0, 3, 0, 0);
            flpPhrases.Location = new Point(3, 221);
            flpPhrases.Size = new Size(468, 76);
            flpPhrases.Name = "flpPhrases";
            flpPhrases.TabIndex = 2;
            //
            // grpRx
            //
            grpRx.Controls.Add(dgvRx);
            grpRx.Controls.Add(pnlRx);
            grpRx.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpRx.Enabled = false;
            grpRx.Location = new Point(236, 382);
            grpRx.Size = new Size(746, 310);
            grpRx.Name = "grpRx";
            grpRx.TabIndex = 6;
            grpRx.Text = "처방";
            //
            // dgvRx
            //
            dgvRx.Columns.AddRange(new DataGridViewColumn[] { colDrug, colDose, colTimes, colDays, colTotal, colDelete });
            dgvRx.Dock = DockStyle.Fill;
            dgvRx.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRx.BackgroundColor = Color.White;
            dgvRx.BorderStyle = BorderStyle.None;
            dgvRx.RowHeadersWidth = 30;
            dgvRx.RowTemplate.Height = 28;
            dgvRx.ColumnHeadersHeight = 30;
            dgvRx.Location = new Point(3, 21);
            dgvRx.Size = new Size(740, 242);
            dgvRx.Name = "dgvRx";
            dgvRx.TabIndex = 0;
            dgvRx.CellContentClick += dgvRx_CellContentClick;
            dgvRx.CellValidating += dgvRx_CellValidating;
            dgvRx.CellEndEdit += dgvRx_CellEndEdit;
            dgvRx.CellValueChanged += dgvRx_CellValueChanged;
            dgvRx.CurrentCellDirtyStateChanged += dgvRx_CurrentCellDirtyStateChanged;
            dgvRx.DataError += dgvRx_DataError;
            dgvRx.DefaultValuesNeeded += dgvRx_DefaultValuesNeeded;
            dgvRx.RowsRemoved += dgvRx_RowsRemoved;
            //
            // colDrug
            //
            colDrug.FillWeight = 180F;
            colDrug.FlatStyle = FlatStyle.Flat;
            colDrug.Name = "colDrug";
            colDrug.HeaderText = "약";
            //
            // colDose
            //
            colDose.Name = "colDose";
            colDose.HeaderText = "한 번에 (알)";
            //
            // colTimes
            //
            colTimes.Name = "colTimes";
            colTimes.HeaderText = "하루 (번)";
            //
            // colDays
            //
            colDays.Name = "colDays";
            colDays.HeaderText = "며칠";
            //
            // colTotal
            //
            colTotal.ReadOnly = true;
            colTotal.Name = "colTotal";
            colTotal.HeaderText = "모두 (알)";
            //
            // colDelete
            //
            colDelete.FillWeight = 50F;
            colDelete.Text = "빼기";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.Name = "colDelete";
            colDelete.HeaderText = "";
            //
            // pnlRx
            //
            pnlRx.Controls.Add(lblRx);
            pnlRx.Controls.Add(btnPrescription);
            pnlRx.Dock = DockStyle.Bottom;
            pnlRx.Location = new Point(3, 263);
            pnlRx.Size = new Size(740, 44);
            pnlRx.Name = "pnlRx";
            pnlRx.TabIndex = 1;
            //
            // lblRx
            //
            lblRx.TextAlign = ContentAlignment.MiddleLeft;
            lblRx.Location = new Point(8, 10);
            lblRx.Size = new Size(500, 24);
            lblRx.Name = "lblRx";
            lblRx.TabIndex = 0;
            lblRx.Text = "";
            //
            // btnPrescription
            //
            btnPrescription.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrescription.Location = new Point(600, 5);
            btnPrescription.Size = new Size(134, 34);
            btnPrescription.Name = "btnPrescription";
            btnPrescription.TabIndex = 1;
            btnPrescription.Text = "처방전 보기…";
            btnPrescription.Click += btnPrescription_Click;
            //
            // toolTip1
            //
            //
            // dlgColor
            //
            //
            // dlgFont
            //
            //
            // ExamView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(990, 700);
            Controls.Add(pnlHead);
            Controls.Add(lblWaiting);
            Controls.Add(lstWaiting);
            Controls.Add(grpBody);
            Controls.Add(grpVital);
            Controls.Add(grpNote);
            Controls.Add(grpRx);
            Font = new Font("맑은 고딕", 10F);
            AutoScroll = true;
            AutoScrollMinSize = new Size(880, 600);
            Name = "ExamView";
            ((System.ComponentModel.ISupportInitialize)picBody).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkPain).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTemp).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHigh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLow).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRx).EndInit();
            pnlHead.ResumeLayout(false);
            pnlHead.PerformLayout();
            grpBody.ResumeLayout(false);
            grpBody.PerformLayout();
            grpVital.ResumeLayout(false);
            grpVital.PerformLayout();
            grpNote.ResumeLayout(false);
            grpNote.PerformLayout();
            tsNote.ResumeLayout(false);
            tsNote.PerformLayout();
            flpPhrases.ResumeLayout(false);
            flpPhrases.PerformLayout();
            grpRx.ResumeLayout(false);
            grpRx.PerformLayout();
            pnlRx.ResumeLayout(false);
            pnlRx.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHead;
        private Label lblPatient;
        private Label lblPatientInfo;
        private Button btnCall;
        private Button btnRecall;
        private Button btnFinish;
        private Label lblWaiting;
        private ListBox lstWaiting;
        private GroupBox grpBody;
        private PictureBox picBody;
        private GroupBox grpVital;
        private Label lblPain;
        private TrackBar trkPain;
        private Label lblTemp;
        private NumericUpDown numTemp;
        private Label lblBp;
        private NumericUpDown numHigh;
        private NumericUpDown numLow;
        private Label lblVitalNote;
        private Label lblSymptoms;
        private LinkLabel lnkHistory;
        private GroupBox grpNote;
        private RichTextBox rtbNote;
        private ToolStrip tsNote;
        private ToolStripButton tsbBold;
        private ToolStripButton tsbUnder;
        private ToolStripSeparator tsn1;
        private ToolStripButton tsbColor;
        private ToolStripButton tsbFont;
        private ToolStripSeparator tsn2;
        private ToolStripButton tsbUndo;
        private FlowLayoutPanel flpPhrases;
        private GroupBox grpRx;
        private DataGridView dgvRx;
        private DataGridViewComboBoxColumn colDrug;
        private DataGridViewTextBoxColumn colDose;
        private DataGridViewTextBoxColumn colTimes;
        private DataGridViewTextBoxColumn colDays;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewButtonColumn colDelete;
        private Panel pnlRx;
        private Label lblRx;
        private Button btnPrescription;
        private ToolTip toolTip1;
        private ColorDialog dlgColor;
        private FontDialog dlgFont;
    }
}
