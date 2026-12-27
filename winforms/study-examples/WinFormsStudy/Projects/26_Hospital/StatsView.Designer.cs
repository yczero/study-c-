namespace WinFormsStudy.Projects
{
    partial class StatsView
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
            rdoDoctor = new RadioButton();
            rdoHour = new RadioButton();
            rdoSymptom = new RadioButton();
            lblPeriod = new Label();
            cboPeriod = new ComboBox();
            chkValues = new CheckBox();
            lblBar = new Label();
            hsbWidth = new HScrollBar();
            chart1 = new BarChart();
            dgvStats = new DataGridView();
            lblSum = new Label();
            btnCsv = new Button();
            dlgCsv = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dgvStats).BeginInit();
            SuspendLayout();
            //
            // rdoDoctor
            //
            rdoDoctor.Appearance = Appearance.Button;
            rdoDoctor.TextAlign = ContentAlignment.MiddleCenter;
            rdoDoctor.Checked = true;
            rdoDoctor.Location = new Point(8, 10);
            rdoDoctor.Size = new Size(100, 34);
            rdoDoctor.Name = "rdoDoctor";
            rdoDoctor.TabIndex = 0;
            rdoDoctor.Text = "의사별";
            rdoDoctor.CheckedChanged += Option_Changed;
            //
            // rdoHour
            //
            rdoHour.Appearance = Appearance.Button;
            rdoHour.TextAlign = ContentAlignment.MiddleCenter;
            rdoHour.Location = new Point(112, 10);
            rdoHour.Size = new Size(100, 34);
            rdoHour.Name = "rdoHour";
            rdoHour.TabIndex = 1;
            rdoHour.Text = "시간대별";
            rdoHour.CheckedChanged += Option_Changed;
            //
            // rdoSymptom
            //
            rdoSymptom.Appearance = Appearance.Button;
            rdoSymptom.TextAlign = ContentAlignment.MiddleCenter;
            rdoSymptom.Location = new Point(216, 10);
            rdoSymptom.Size = new Size(100, 34);
            rdoSymptom.Name = "rdoSymptom";
            rdoSymptom.TabIndex = 2;
            rdoSymptom.Text = "증상별";
            rdoSymptom.CheckedChanged += Option_Changed;
            //
            // lblPeriod
            //
            lblPeriod.TextAlign = ContentAlignment.MiddleLeft;
            lblPeriod.Location = new Point(344, 15);
            lblPeriod.Size = new Size(40, 24);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.TabIndex = 3;
            lblPeriod.Text = "기간";
            //
            // cboPeriod
            //
            cboPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriod.Items.AddRange(new object[] { "오늘", "최근 7일", "최근 14일" });
            cboPeriod.Location = new Point(388, 14);
            cboPeriod.Size = new Size(130, 25);
            cboPeriod.Name = "cboPeriod";
            cboPeriod.TabIndex = 4;
            cboPeriod.SelectedIndexChanged += Option_Changed;
            //
            // chkValues
            //
            chkValues.Checked = true;
            chkValues.CheckState = CheckState.Checked;
            chkValues.Location = new Point(540, 14);
            chkValues.Size = new Size(120, 26);
            chkValues.Name = "chkValues";
            chkValues.TabIndex = 5;
            chkValues.Text = "숫자 표시";
            chkValues.CheckedChanged += Option_Changed;
            //
            // lblBar
            //
            lblBar.TextAlign = ContentAlignment.MiddleLeft;
            lblBar.Location = new Point(668, 15);
            lblBar.Size = new Size(78, 24);
            lblBar.Name = "lblBar";
            lblBar.TabIndex = 6;
            lblBar.Text = "막대 굵기";
            //
            // hsbWidth
            //
            hsbWidth.LargeChange = 10;
            hsbWidth.Maximum = 99;
            hsbWidth.Minimum = 20;
            hsbWidth.Value = 60;
            hsbWidth.Location = new Point(750, 18);
            hsbWidth.Size = new Size(150, 18);
            hsbWidth.Name = "hsbWidth";
            hsbWidth.TabIndex = 7;
            hsbWidth.ValueChanged += hsbWidth_ValueChanged;
            //
            // chart1
            //
            chart1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chart1.BackColor = Color.White;
            chart1.Location = new Point(8, 54);
            chart1.Size = new Size(974, 400);
            chart1.Name = "chart1";
            chart1.TabIndex = 8;
            //
            // dgvStats
            //
            dgvStats.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStats.AllowUserToAddRows = false;
            dgvStats.AllowUserToDeleteRows = false;
            dgvStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStats.BackgroundColor = Color.White;
            dgvStats.ReadOnly = true;
            dgvStats.RowHeadersVisible = false;
            dgvStats.ColumnHeadersHeight = 30;
            dgvStats.Location = new Point(8, 462);
            dgvStats.Size = new Size(700, 230);
            dgvStats.Name = "dgvStats";
            dgvStats.TabIndex = 9;
            //
            // lblSum
            //
            lblSum.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblSum.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblSum.Location = new Point(724, 466);
            lblSum.Size = new Size(258, 120);
            lblSum.Name = "lblSum";
            lblSum.TabIndex = 10;
            lblSum.Text = "";
            //
            // btnCsv
            //
            btnCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCsv.Location = new Point(724, 650);
            btnCsv.Size = new Size(258, 42);
            btnCsv.Name = "btnCsv";
            btnCsv.TabIndex = 11;
            btnCsv.Text = "엑셀에서 열 수 있게 저장 (CSV)…";
            btnCsv.Click += btnCsv_Click;
            //
            // dlgCsv
            //
            dlgCsv.DefaultExt = "csv";
            dlgCsv.Filter = "CSV 파일 (*.csv)|*.csv";
            //
            // StatsView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(990, 700);
            Controls.Add(rdoDoctor);
            Controls.Add(rdoHour);
            Controls.Add(rdoSymptom);
            Controls.Add(lblPeriod);
            Controls.Add(cboPeriod);
            Controls.Add(chkValues);
            Controls.Add(lblBar);
            Controls.Add(hsbWidth);
            Controls.Add(chart1);
            Controls.Add(dgvStats);
            Controls.Add(lblSum);
            Controls.Add(btnCsv);
            Font = new Font("맑은 고딕", 10F);
            AutoScroll = true;
            AutoScrollMinSize = new Size(900, 560);
            Name = "StatsView";
            ((System.ComponentModel.ISupportInitialize)dgvStats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdoDoctor;
        private RadioButton rdoHour;
        private RadioButton rdoSymptom;
        private Label lblPeriod;
        private ComboBox cboPeriod;
        private CheckBox chkValues;
        private Label lblBar;
        private HScrollBar hsbWidth;
        private BarChart chart1;
        private DataGridView dgvStats;
        private Label lblSum;
        private Button btnCsv;
        private SaveFileDialog dlgCsv;
    }
}
