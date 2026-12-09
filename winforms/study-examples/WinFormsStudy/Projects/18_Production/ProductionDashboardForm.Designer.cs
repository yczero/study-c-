namespace WinFormsStudy.Projects
{
    partial class ProductionDashboardForm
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            toolStrip = new ToolStrip();
            btnRun = new ToolStripButton();
            lblSpeed = new ToolStripLabel();
            cboSpeed = new ToolStripComboBox();
            btnReset = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            lblChartLine = new ToolStripLabel();
            cboLine = new ToolStripComboBox();
            toolStripSeparator2 = new ToolStripSeparator();
            btnPreview = new ToolStripButton();
            btnPrint = new ToolStripButton();
            lblClock = new ToolStripLabel();
            tlpCards = new TableLayoutPanel();
            card1 = new LineCard();
            card2 = new LineCard();
            card3 = new LineCard();
            card4 = new LineCard();
            pnlAlerts = new Panel();
            lstAlerts = new ListBox();
            lblAlerts = new Label();
            chart = new ProductionChart();
            grid = new DataGridView();
            colLine = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colTarget = new DataGridViewTextBoxColumn();
            colProduced = new DataGridViewTextBoxColumn();
            colRate = new DataGridViewTextBoxColumn();
            colDefects = new DataGridViewTextBoxColumn();
            colDefectRate = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblSummary = new ToolStripStatusLabel();
            timer = new System.Windows.Forms.Timer(components);
            toolStrip.SuspendLayout();
            tlpCards.SuspendLayout();
            pnlAlerts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip
            //
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.ImageScalingSize = new Size(20, 20);
            toolStrip.Items.AddRange(new ToolStripItem[] { btnRun, lblSpeed, cboSpeed, btnReset, toolStripSeparator1, lblChartLine, cboLine, toolStripSeparator2, btnPreview, btnPrint, lblClock });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Padding = new Padding(6, 4, 6, 4);
            toolStrip.Size = new Size(1120, 37);
            toolStrip.TabIndex = 0;
            //
            // btnRun
            //
            btnRun.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRun.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(64, 26);
            btnRun.Text = "▶ 시작";
            btnRun.Click += btnRun_Click;
            //
            // lblSpeed
            //
            lblSpeed.Margin = new Padding(12, 1, 0, 2);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(34, 26);
            lblSpeed.Text = "속도";
            //
            // cboSpeed
            //
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.Items.AddRange(new object[] { "느리게 (1초 = 10분)", "보통 (0.3초 = 10분)", "빠르게 (0.1초 = 10분)" });
            cboSpeed.Name = "cboSpeed";
            cboSpeed.Size = new Size(170, 29);
            cboSpeed.SelectedIndexChanged += cboSpeed_SelectedIndexChanged;
            //
            // btnReset
            //
            btnReset.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(70, 26);
            btnReset.Text = "처음부터";
            btnReset.Click += btnReset_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 29);
            //
            // lblChartLine
            //
            lblChartLine.Name = "lblChartLine";
            lblChartLine.Size = new Size(34, 26);
            lblChartLine.Text = "차트";
            //
            // cboLine
            //
            cboLine.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLine.Name = "cboLine";
            cboLine.Size = new Size(110, 29);
            cboLine.SelectedIndexChanged += cboLine_SelectedIndexChanged;
            //
            // toolStripSeparator2
            //
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 29);
            //
            // btnPreview
            //
            btnPreview.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(118, 26);
            btnPreview.Text = "🔍 인쇄 미리보기";
            btnPreview.Click += btnPreview_Click;
            //
            // btnPrint
            //
            btnPrint.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(58, 26);
            btnPrint.Text = "🖨 인쇄";
            btnPrint.Click += btnPrint_Click;
            //
            // lblClock
            //
            lblClock.Alignment = ToolStripItemAlignment.Right;
            lblClock.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(80, 26);
            lblClock.Text = "🕒 08:00";
            //
            // tlpCards
            //
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpCards.Controls.Add(card1, 0, 0);
            tlpCards.Controls.Add(card2, 1, 0);
            tlpCards.Controls.Add(card3, 2, 0);
            tlpCards.Controls.Add(card4, 3, 0);
            tlpCards.Dock = DockStyle.Top;
            tlpCards.Location = new Point(0, 37);
            tlpCards.Name = "tlpCards";
            tlpCards.Padding = new Padding(4);
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(1120, 136);
            tlpCards.TabIndex = 1;
            //
            // card1
            //
            card1.Dock = DockStyle.Fill;
            card1.Location = new Point(10, 10);
            card1.Margin = new Padding(6);
            card1.Name = "card1";
            card1.Size = new Size(266, 116);
            card1.TabIndex = 0;
            //
            // card2
            //
            card2.Dock = DockStyle.Fill;
            card2.Location = new Point(288, 10);
            card2.Margin = new Padding(6);
            card2.Name = "card2";
            card2.Size = new Size(266, 116);
            card2.TabIndex = 1;
            //
            // card3
            //
            card3.Dock = DockStyle.Fill;
            card3.Location = new Point(566, 10);
            card3.Margin = new Padding(6);
            card3.Name = "card3";
            card3.Size = new Size(266, 116);
            card3.TabIndex = 2;
            //
            // card4
            //
            card4.Dock = DockStyle.Fill;
            card4.Location = new Point(844, 10);
            card4.Margin = new Padding(6);
            card4.Name = "card4";
            card4.Size = new Size(266, 116);
            card4.TabIndex = 3;
            //
            // pnlAlerts
            //
            pnlAlerts.Controls.Add(lstAlerts);
            pnlAlerts.Controls.Add(lblAlerts);
            pnlAlerts.Dock = DockStyle.Right;
            pnlAlerts.Location = new Point(810, 173);
            pnlAlerts.Name = "pnlAlerts";
            pnlAlerts.Padding = new Padding(6, 4, 10, 8);
            pnlAlerts.Size = new Size(310, 539);
            pnlAlerts.TabIndex = 3;
            //
            // lstAlerts
            //
            lstAlerts.Dock = DockStyle.Fill;
            lstAlerts.HorizontalScrollbar = true;
            lstAlerts.IntegralHeight = false;
            lstAlerts.ItemHeight = 17;
            lstAlerts.Location = new Point(6, 30);
            lstAlerts.Name = "lstAlerts";
            lstAlerts.Size = new Size(294, 501);
            lstAlerts.TabIndex = 1;
            //
            // lblAlerts
            //
            lblAlerts.Dock = DockStyle.Top;
            lblAlerts.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblAlerts.Location = new Point(6, 4);
            lblAlerts.Name = "lblAlerts";
            lblAlerts.Size = new Size(294, 26);
            lblAlerts.TabIndex = 0;
            lblAlerts.Text = "알림 (새것이 위)";
            //
            // chart
            //
            chart.Dock = DockStyle.Top;
            chart.Location = new Point(0, 173);
            chart.Name = "chart";
            chart.Size = new Size(810, 290);
            chart.TabIndex = 2;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = SystemColors.Control;
            headerStyle.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            headerStyle.ForeColor = SystemColors.WindowText;
            headerStyle.SelectionBackColor = SystemColors.Control;
            headerStyle.SelectionForeColor = SystemColors.WindowText;
            headerStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = headerStyle;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new DataGridViewColumn[] { colLine, colProduct, colTarget, colProduced, colRate, colDefects, colDefectRate, colState });
            cellStyle.SelectionBackColor = Color.FromArgb(220, 232, 248);
            cellStyle.SelectionForeColor = Color.Black;
            grid.DefaultCellStyle = cellStyle;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.Location = new Point(0, 463);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 30;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(810, 249);
            grid.TabIndex = 4;
            grid.CellFormatting += grid_CellFormatting;
            //
            // colLine
            //
            colLine.HeaderText = "라인";
            colLine.Name = "colLine";
            colLine.ReadOnly = true;
            //
            // colProduct
            //
            colProduct.FillWeight = 130F;
            colProduct.HeaderText = "제품";
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            //
            // colTarget
            //
            colTarget.HeaderText = "목표 (지금까지)";
            colTarget.Name = "colTarget";
            colTarget.ReadOnly = true;
            //
            // colProduced
            //
            colProduced.HeaderText = "생산";
            colProduced.Name = "colProduced";
            colProduced.ReadOnly = true;
            //
            // colRate
            //
            colRate.HeaderText = "달성률";
            colRate.Name = "colRate";
            colRate.ReadOnly = true;
            //
            // colDefects
            //
            colDefects.FillWeight = 80F;
            colDefects.HeaderText = "불량";
            colDefects.Name = "colDefects";
            colDefects.ReadOnly = true;
            //
            // colDefectRate
            //
            colDefectRate.HeaderText = "불량률";
            colDefectRate.Name = "colDefectRate";
            colDefectRate.ReadOnly = true;
            //
            // colState
            //
            colState.FillWeight = 80F;
            colState.HeaderText = "상태";
            colState.Name = "colState";
            colState.ReadOnly = true;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblSummary });
            statusStrip.Location = new Point(0, 712);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1120, 28);
            statusStrip.TabIndex = 5;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(700, 22);
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblSummary
            //
            lblSummary.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(380, 22);
            //
            // timer
            //
            timer.Interval = 300;
            timer.Tick += timer_Tick;
            //
            // ProductionDashboardForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 248);
            ClientSize = new Size(1120, 740);
            Controls.Add(grid);
            Controls.Add(chart);
            Controls.Add(pnlAlerts);
            Controls.Add(tlpCards);
            Controls.Add(toolStrip);
            Controls.Add(statusStrip);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(900, 600);
            Name = "ProductionDashboardForm";
            Text = "18 생산 현황 대시보드";
            FormClosed += ProductionDashboardForm_FormClosed;
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            tlpCards.ResumeLayout(false);
            pnlAlerts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip;
        private ToolStripButton btnRun;
        private ToolStripLabel lblSpeed;
        private ToolStripComboBox cboSpeed;
        private ToolStripButton btnReset;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripLabel lblChartLine;
        private ToolStripComboBox cboLine;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnPreview;
        private ToolStripButton btnPrint;
        private ToolStripLabel lblClock;
        private TableLayoutPanel tlpCards;
        private LineCard card1;
        private LineCard card2;
        private LineCard card3;
        private LineCard card4;
        private Panel pnlAlerts;
        private ListBox lstAlerts;
        private Label lblAlerts;
        private ProductionChart chart;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colLine;
        private DataGridViewTextBoxColumn colProduct;
        private DataGridViewTextBoxColumn colTarget;
        private DataGridViewTextBoxColumn colProduced;
        private DataGridViewTextBoxColumn colRate;
        private DataGridViewTextBoxColumn colDefects;
        private DataGridViewTextBoxColumn colDefectRate;
        private DataGridViewTextBoxColumn colState;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblSummary;
        private System.Windows.Forms.Timer timer;
    }
}
