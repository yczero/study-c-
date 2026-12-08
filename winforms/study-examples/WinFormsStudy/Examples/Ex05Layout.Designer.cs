namespace WinFormsStudy.Examples
{
    partial class Ex05Layout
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
            tabMain = new TabControl();
            tabDock = new TabPage();
            pnlFill = new Panel();
            lblFill = new Label();
            pnlLeft = new Panel();
            lblLeft = new Label();
            pnlBottom = new Panel();
            lblBottom = new Label();
            pnlTop = new Panel();
            lblTop = new Label();
            tabAnchor = new TabPage();
            btnBottomRight = new Button();
            btnBottomLeft = new Button();
            txtAll = new TextBox();
            txtLeftRight = new TextBox();
            lblAnchorHint = new Label();
            tabTable = new TabPage();
            tlpDemo = new TableLayoutPanel();
            lblT00 = new Label();
            lblT01 = new Label();
            lblT02 = new Label();
            lblT10 = new Label();
            lblT11 = new Label();
            lblT12 = new Label();
            lblSpan = new Label();
            tabFlow = new TabPage();
            flpDemo = new FlowLayoutPanel();
            pnlFlowTools = new Panel();
            cboDirection = new ComboBox();
            lblDirection = new Label();
            chkWrap = new CheckBox();
            tabMain.SuspendLayout();
            tabDock.SuspendLayout();
            pnlFill.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlBottom.SuspendLayout();
            pnlTop.SuspendLayout();
            tabAnchor.SuspendLayout();
            tabTable.SuspendLayout();
            tlpDemo.SuspendLayout();
            tabFlow.SuspendLayout();
            pnlFlowTools.SuspendLayout();
            SuspendLayout();
            //
            // tabMain
            //
            tabMain.Controls.Add(tabDock);
            tabMain.Controls.Add(tabAnchor);
            tabMain.Controls.Add(tabTable);
            tabMain.Controls.Add(tabFlow);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(640, 460);
            tabMain.TabIndex = 0;
            //
            // tabDock
            //
            tabDock.Controls.Add(pnlFill);
            tabDock.Controls.Add(pnlLeft);
            tabDock.Controls.Add(pnlBottom);
            tabDock.Controls.Add(pnlTop);
            tabDock.Location = new Point(4, 26);
            tabDock.Name = "tabDock";
            tabDock.Size = new Size(632, 430);
            tabDock.TabIndex = 0;
            tabDock.Text = "Dock";
            tabDock.UseVisualStyleBackColor = true;
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.LightSkyBlue;
            pnlTop.Controls.Add(lblTop);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(632, 60);
            pnlTop.TabIndex = 0;
            //
            // lblTop
            //
            lblTop.Dock = DockStyle.Fill;
            lblTop.Name = "lblTop";
            lblTop.TabIndex = 0;
            lblTop.Text = "Dock = Top  (위에 붙고, 가로로 늘어남 · 높이 60 고정)";
            lblTop.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlBottom
            //
            pnlBottom.BackColor = Color.Plum;
            pnlBottom.Controls.Add(lblBottom);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 390);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(632, 40);
            pnlBottom.TabIndex = 1;
            //
            // lblBottom
            //
            lblBottom.Dock = DockStyle.Fill;
            lblBottom.Name = "lblBottom";
            lblBottom.TabIndex = 0;
            lblBottom.Text = "Dock = Bottom  (상태 표시줄 자리)";
            lblBottom.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlLeft
            //
            pnlLeft.BackColor = Color.LightGreen;
            pnlLeft.Controls.Add(lblLeft);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 60);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(150, 330);
            pnlLeft.TabIndex = 2;
            //
            // lblLeft
            //
            lblLeft.Dock = DockStyle.Fill;
            lblLeft.Name = "lblLeft";
            lblLeft.TabIndex = 0;
            lblLeft.Text = "Dock = Left\r\n(너비 150 고정)\r\n\r\n메뉴·목록 자리";
            lblLeft.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlFill
            //
            pnlFill.BackColor = Color.LightYellow;
            pnlFill.Controls.Add(lblFill);
            pnlFill.Dock = DockStyle.Fill;
            pnlFill.Location = new Point(150, 60);
            pnlFill.Name = "pnlFill";
            pnlFill.Size = new Size(482, 330);
            pnlFill.TabIndex = 3;
            //
            // lblFill
            //
            lblFill.Dock = DockStyle.Fill;
            lblFill.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblFill.Name = "lblFill";
            lblFill.TabIndex = 0;
            lblFill.Text = "Dock = Fill\r\n남은 공간 전부\r\n\r\n창 크기를 바꿔 보세요";
            lblFill.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tabAnchor
            //
            tabAnchor.Controls.Add(btnBottomRight);
            tabAnchor.Controls.Add(btnBottomLeft);
            tabAnchor.Controls.Add(txtAll);
            tabAnchor.Controls.Add(txtLeftRight);
            tabAnchor.Controls.Add(lblAnchorHint);
            tabAnchor.Location = new Point(4, 26);
            tabAnchor.Name = "tabAnchor";
            tabAnchor.Size = new Size(632, 430);
            tabAnchor.TabIndex = 1;
            tabAnchor.Text = "Anchor";
            tabAnchor.UseVisualStyleBackColor = true;
            //
            // lblAnchorHint
            //
            lblAnchorHint.AutoSize = true;
            lblAnchorHint.Location = new Point(16, 14);
            lblAnchorHint.Name = "lblAnchorHint";
            lblAnchorHint.Size = new Size(469, 19);
            lblAnchorHint.TabIndex = 0;
            lblAnchorHint.Text = "창 크기를 바꿔 보세요. 이 글자는 기본값 Anchor = Top, Left (제자리)";
            //
            // txtLeftRight
            //
            txtLeftRight.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLeftRight.Location = new Point(16, 46);
            txtLeftRight.Name = "txtLeftRight";
            txtLeftRight.Size = new Size(600, 25);
            txtLeftRight.TabIndex = 1;
            txtLeftRight.Text = "Anchor = Top, Left, Right → 가로로만 늘어남";
            //
            // txtAll
            //
            txtAll.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtAll.Location = new Point(16, 84);
            txtAll.Multiline = true;
            txtAll.Name = "txtAll";
            txtAll.Size = new Size(600, 284);
            txtAll.TabIndex = 2;
            txtAll.Text = "Anchor = Top, Bottom, Left, Right\r\n→ 네 변과의 거리를 모두 유지하니까 가로·세로로 늘어남";
            //
            // btnBottomLeft
            //
            btnBottomLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBottomLeft.Location = new Point(16, 382);
            btnBottomLeft.Name = "btnBottomLeft";
            btnBottomLeft.Size = new Size(170, 34);
            btnBottomLeft.TabIndex = 3;
            btnBottomLeft.Text = "Bottom, Left";
            btnBottomLeft.UseVisualStyleBackColor = true;
            //
            // btnBottomRight
            //
            btnBottomRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBottomRight.Location = new Point(446, 382);
            btnBottomRight.Name = "btnBottomRight";
            btnBottomRight.Size = new Size(170, 34);
            btnBottomRight.TabIndex = 4;
            btnBottomRight.Text = "Bottom, Right (확인 버튼 자리)";
            btnBottomRight.UseVisualStyleBackColor = true;
            //
            // tabTable
            //
            tabTable.Controls.Add(tlpDemo);
            tabTable.Location = new Point(4, 26);
            tabTable.Name = "tabTable";
            tabTable.Size = new Size(632, 430);
            tabTable.TabIndex = 2;
            tabTable.Text = "TableLayoutPanel";
            tabTable.UseVisualStyleBackColor = true;
            //
            // tlpDemo
            //
            tlpDemo.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlpDemo.ColumnCount = 3;
            tlpDemo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tlpDemo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDemo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDemo.Controls.Add(lblT00, 0, 0);
            tlpDemo.Controls.Add(lblT01, 1, 0);
            tlpDemo.Controls.Add(lblT02, 2, 0);
            tlpDemo.Controls.Add(lblT10, 0, 1);
            tlpDemo.Controls.Add(lblT11, 1, 1);
            tlpDemo.Controls.Add(lblT12, 2, 1);
            tlpDemo.Controls.Add(lblSpan, 0, 2);
            tlpDemo.Dock = DockStyle.Fill;
            tlpDemo.Location = new Point(0, 0);
            tlpDemo.Name = "tlpDemo";
            tlpDemo.RowCount = 3;
            tlpDemo.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpDemo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDemo.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpDemo.Size = new Size(632, 430);
            tlpDemo.TabIndex = 0;
            //
            // lblT00
            //
            lblT00.Dock = DockStyle.Fill;
            lblT00.Name = "lblT00";
            lblT00.TabIndex = 0;
            lblT00.Text = "열 Absolute 140";
            lblT00.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblT01
            //
            lblT01.Dock = DockStyle.Fill;
            lblT01.Name = "lblT01";
            lblT01.TabIndex = 1;
            lblT01.Text = "열 Percent 50%";
            lblT01.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblT02
            //
            lblT02.Dock = DockStyle.Fill;
            lblT02.Name = "lblT02";
            lblT02.TabIndex = 2;
            lblT02.Text = "열 Percent 50%";
            lblT02.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblT10
            //
            lblT10.BackColor = Color.Honeydew;
            lblT10.Dock = DockStyle.Fill;
            lblT10.Name = "lblT10";
            lblT10.TabIndex = 3;
            lblT10.Text = "행 Percent 100%\r\n(남은 높이 전부)";
            lblT10.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblT11
            //
            lblT11.BackColor = Color.AliceBlue;
            lblT11.Dock = DockStyle.Fill;
            lblT11.Name = "lblT11";
            lblT11.TabIndex = 4;
            lblT11.Text = "창을 넓히면\r\n이 칸과 오른쪽 칸이\r\n반씩 나눠 커짐";
            lblT11.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblT12
            //
            lblT12.BackColor = Color.AliceBlue;
            lblT12.Dock = DockStyle.Fill;
            lblT12.Name = "lblT12";
            lblT12.TabIndex = 5;
            lblT12.Text = "왼쪽 140px 칸은\r\n그대로";
            lblT12.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSpan
            //
            lblSpan.BackColor = Color.LemonChiffon;
            tlpDemo.SetColumnSpan(lblSpan, 3);
            lblSpan.Dock = DockStyle.Fill;
            lblSpan.Name = "lblSpan";
            lblSpan.TabIndex = 6;
            lblSpan.Text = "ColumnSpan = 3 (세 칸 합치기) · 행 Absolute 50";
            lblSpan.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tabFlow
            //
            tabFlow.Controls.Add(flpDemo);
            tabFlow.Controls.Add(pnlFlowTools);
            tabFlow.Location = new Point(4, 26);
            tabFlow.Name = "tabFlow";
            tabFlow.Size = new Size(632, 430);
            tabFlow.TabIndex = 3;
            tabFlow.Text = "FlowLayoutPanel";
            tabFlow.UseVisualStyleBackColor = true;
            //
            // pnlFlowTools
            //
            pnlFlowTools.Controls.Add(cboDirection);
            pnlFlowTools.Controls.Add(lblDirection);
            pnlFlowTools.Controls.Add(chkWrap);
            pnlFlowTools.Dock = DockStyle.Top;
            pnlFlowTools.Location = new Point(0, 0);
            pnlFlowTools.Name = "pnlFlowTools";
            pnlFlowTools.Size = new Size(632, 46);
            pnlFlowTools.TabIndex = 0;
            //
            // chkWrap
            //
            chkWrap.AutoSize = true;
            chkWrap.Checked = true;
            chkWrap.CheckState = CheckState.Checked;
            chkWrap.Location = new Point(12, 12);
            chkWrap.Name = "chkWrap";
            chkWrap.Size = new Size(118, 23);
            chkWrap.TabIndex = 0;
            chkWrap.Text = "WrapContents";
            chkWrap.UseVisualStyleBackColor = true;
            chkWrap.CheckedChanged += chkWrap_CheckedChanged;
            //
            // lblDirection
            //
            lblDirection.AutoSize = true;
            lblDirection.Location = new Point(160, 13);
            lblDirection.Name = "lblDirection";
            lblDirection.Size = new Size(96, 19);
            lblDirection.TabIndex = 1;
            lblDirection.Text = "FlowDirection";
            //
            // cboDirection
            //
            cboDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDirection.Items.AddRange(new object[] { "LeftToRight", "TopDown", "RightToLeft", "BottomUp" });
            cboDirection.Location = new Point(266, 10);
            cboDirection.Name = "cboDirection";
            cboDirection.Size = new Size(160, 25);
            cboDirection.TabIndex = 2;
            cboDirection.SelectedIndexChanged += cboDirection_SelectedIndexChanged;
            //
            // flpDemo
            //
            flpDemo.AutoScroll = true;
            flpDemo.BackColor = Color.WhiteSmoke;
            flpDemo.Dock = DockStyle.Fill;
            flpDemo.Location = new Point(0, 46);
            flpDemo.Name = "flpDemo";
            flpDemo.Padding = new Padding(6);
            flpDemo.Size = new Size(632, 384);
            flpDemo.TabIndex = 1;
            //
            // Ex05Layout
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(640, 460);
            Controls.Add(tabMain);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(480, 360);
            Name = "Ex05Layout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "05 배치 — 창 크기를 바꿔 보세요";
            tabMain.ResumeLayout(false);
            tabDock.ResumeLayout(false);
            pnlFill.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            tabAnchor.ResumeLayout(false);
            tabAnchor.PerformLayout();
            tabTable.ResumeLayout(false);
            tlpDemo.ResumeLayout(false);
            tabFlow.ResumeLayout(false);
            pnlFlowTools.ResumeLayout(false);
            pnlFlowTools.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabDock;
        private Panel pnlFill;
        private Label lblFill;
        private Panel pnlLeft;
        private Label lblLeft;
        private Panel pnlBottom;
        private Label lblBottom;
        private Panel pnlTop;
        private Label lblTop;
        private TabPage tabAnchor;
        private Button btnBottomRight;
        private Button btnBottomLeft;
        private TextBox txtAll;
        private TextBox txtLeftRight;
        private Label lblAnchorHint;
        private TabPage tabTable;
        private TableLayoutPanel tlpDemo;
        private Label lblT00;
        private Label lblT01;
        private Label lblT02;
        private Label lblT10;
        private Label lblT11;
        private Label lblT12;
        private Label lblSpan;
        private TabPage tabFlow;
        private FlowLayoutPanel flpDemo;
        private Panel pnlFlowTools;
        private ComboBox cboDirection;
        private Label lblDirection;
        private CheckBox chkWrap;
    }
}
