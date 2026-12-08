namespace WinFormsStudy.Projects
{
    partial class KioskForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            lblOrderNo = new Label();
            lblTitle = new Label();
            flpCategory = new FlowLayoutPanel();
            rdoCoffee = new RadioButton();
            rdoTea = new RadioButton();
            rdoDessert = new RadioButton();
            pnlCart = new Panel();
            dgvCart = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colMinus = new DataGridViewButtonColumn();
            colPlus = new DataGridViewButtonColumn();
            colAmount = new DataGridViewTextBoxColumn();
            lblCart = new Label();
            pnlCartBottom = new Panel();
            lblTotal = new Label();
            btnClear = new Button();
            btnPay = new Button();
            flpMenu = new FlowLayoutPanel();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            pnlTop.SuspendLayout();
            flpCategory.SuspendLayout();
            pnlCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlCartBottom.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.FromArgb(78, 52, 38);
            pnlTop.Controls.Add(lblOrderNo);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1000, 60);
            pnlTop.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(160, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "카페 키오스크";
            //
            // lblOrderNo
            //
            lblOrderNo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblOrderNo.ForeColor = Color.Wheat;
            lblOrderNo.Location = new Point(780, 20);
            lblOrderNo.Name = "lblOrderNo";
            lblOrderNo.Size = new Size(204, 22);
            lblOrderNo.TabIndex = 1;
            lblOrderNo.Text = "다음 주문번호 1번";
            lblOrderNo.TextAlign = ContentAlignment.MiddleRight;
            //
            // flpCategory
            //
            flpCategory.BackColor = Color.FromArgb(245, 238, 230);
            flpCategory.Controls.Add(rdoCoffee);
            flpCategory.Controls.Add(rdoTea);
            flpCategory.Controls.Add(rdoDessert);
            flpCategory.Dock = DockStyle.Top;
            flpCategory.Location = new Point(0, 60);
            flpCategory.Name = "flpCategory";
            flpCategory.Padding = new Padding(10, 8, 0, 0);
            flpCategory.Size = new Size(1000, 54);
            flpCategory.TabIndex = 1;
            //
            // rdoCoffee
            //
            rdoCoffee.Appearance = Appearance.Button;
            rdoCoffee.Checked = true;
            rdoCoffee.FlatStyle = FlatStyle.Flat;
            rdoCoffee.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            rdoCoffee.Location = new Point(13, 11);
            rdoCoffee.Name = "rdoCoffee";
            rdoCoffee.Size = new Size(110, 36);
            rdoCoffee.TabIndex = 0;
            rdoCoffee.TabStop = true;
            rdoCoffee.Tag = "커피";
            rdoCoffee.Text = "커피";
            rdoCoffee.TextAlign = ContentAlignment.MiddleCenter;
            rdoCoffee.UseVisualStyleBackColor = true;
            rdoCoffee.CheckedChanged += Category_CheckedChanged;
            //
            // rdoTea
            //
            rdoTea.Appearance = Appearance.Button;
            rdoTea.FlatStyle = FlatStyle.Flat;
            rdoTea.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            rdoTea.Location = new Point(129, 11);
            rdoTea.Name = "rdoTea";
            rdoTea.Size = new Size(110, 36);
            rdoTea.TabIndex = 1;
            rdoTea.Tag = "차 · 에이드";
            rdoTea.Text = "차 · 에이드";
            rdoTea.TextAlign = ContentAlignment.MiddleCenter;
            rdoTea.UseVisualStyleBackColor = true;
            rdoTea.CheckedChanged += Category_CheckedChanged;
            //
            // rdoDessert
            //
            rdoDessert.Appearance = Appearance.Button;
            rdoDessert.FlatStyle = FlatStyle.Flat;
            rdoDessert.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            rdoDessert.Location = new Point(245, 11);
            rdoDessert.Name = "rdoDessert";
            rdoDessert.Size = new Size(110, 36);
            rdoDessert.TabIndex = 2;
            rdoDessert.Tag = "디저트";
            rdoDessert.Text = "디저트";
            rdoDessert.TextAlign = ContentAlignment.MiddleCenter;
            rdoDessert.UseVisualStyleBackColor = true;
            rdoDessert.CheckedChanged += Category_CheckedChanged;
            //
            // pnlCart
            //
            pnlCart.BackColor = Color.WhiteSmoke;
            pnlCart.Controls.Add(dgvCart);
            pnlCart.Controls.Add(lblCart);
            pnlCart.Controls.Add(pnlCartBottom);
            pnlCart.Dock = DockStyle.Right;
            pnlCart.Location = new Point(620, 114);
            pnlCart.Name = "pnlCart";
            pnlCart.Padding = new Padding(12);
            pnlCart.Size = new Size(380, 526);
            pnlCart.TabIndex = 2;
            //
            // lblCart
            //
            lblCart.Dock = DockStyle.Top;
            lblCart.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblCart.Location = new Point(12, 12);
            lblCart.Name = "lblCart";
            lblCart.Size = new Size(356, 34);
            lblCart.TabIndex = 0;
            lblCart.Text = "장바구니";
            //
            // dgvCart
            //
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colName, colQty, colMinus, colPlus, colAmount });
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(12, 46);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(356, 338);
            dgvCart.TabIndex = 1;
            dgvCart.CellContentClick += dgvCart_CellContentClick;
            //
            // colName
            //
            colName.FillWeight = 48F;
            colName.HeaderText = "메뉴";
            colName.Name = "colName";
            colName.ReadOnly = true;
            //
            // colQty
            //
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colQty.DefaultCellStyle = dataGridViewCellStyle1;
            colQty.FillWeight = 16F;
            colQty.HeaderText = "수량";
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            //
            // colMinus
            //
            colMinus.FillWeight = 9F;
            colMinus.HeaderText = "";
            colMinus.Name = "colMinus";
            colMinus.ReadOnly = true;
            colMinus.Text = "−";
            colMinus.UseColumnTextForButtonValue = true;
            //
            // colPlus
            //
            colPlus.FillWeight = 9F;
            colPlus.HeaderText = "";
            colPlus.Name = "colPlus";
            colPlus.ReadOnly = true;
            colPlus.Text = "+";
            colPlus.UseColumnTextForButtonValue = true;
            //
            // colAmount
            //
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAmount.DefaultCellStyle = dataGridViewCellStyle2;
            colAmount.FillWeight = 22F;
            colAmount.HeaderText = "금액";
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            //
            // pnlCartBottom
            //
            pnlCartBottom.Controls.Add(lblTotal);
            pnlCartBottom.Controls.Add(btnClear);
            pnlCartBottom.Controls.Add(btnPay);
            pnlCartBottom.Dock = DockStyle.Bottom;
            pnlCartBottom.Location = new Point(12, 384);
            pnlCartBottom.Name = "pnlCartBottom";
            pnlCartBottom.Size = new Size(356, 130);
            pnlCartBottom.TabIndex = 2;
            //
            // lblTotal
            //
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(78, 52, 38);
            lblTotal.Location = new Point(0, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(356, 42);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "합계 0원";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnClear
            //
            btnClear.Dock = DockStyle.Bottom;
            btnClear.Location = new Point(0, 42);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(356, 34);
            btnClear.TabIndex = 1;
            btnClear.Text = "전체 삭제";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // btnPay
            //
            btnPay.BackColor = Color.DarkOrange;
            btnPay.Dock = DockStyle.Bottom;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(0, 76);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(356, 54);
            btnPay.TabIndex = 2;
            btnPay.Text = "결제하기";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            //
            // flpMenu
            //
            flpMenu.AutoScroll = true;
            flpMenu.BackColor = Color.White;
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.Location = new Point(0, 114);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(10);
            flpMenu.Size = new Size(620, 526);
            flpMenu.TabIndex = 3;
            //
            // printDocument1
            //
            printDocument1.DocumentName = "영수증";
            printDocument1.PrintPage += printDocument1_PrintPage;
            //
            // printPreviewDialog1
            //
            printPreviewDialog1.ClientSize = new Size(500, 640);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Text = "영수증 미리보기";
            //
            // KioskForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 640);
            Controls.Add(flpMenu);
            Controls.Add(pnlCart);
            Controls.Add(flpCategory);
            Controls.Add(pnlTop);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(820, 560);
            Name = "KioskForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "11 카페 키오스크 (미니 프로젝트)";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            flpCategory.ResumeLayout(false);
            pnlCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlCartBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblOrderNo;
        private Label lblTitle;
        private FlowLayoutPanel flpCategory;
        private RadioButton rdoCoffee;
        private RadioButton rdoTea;
        private RadioButton rdoDessert;
        private Panel pnlCart;
        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewButtonColumn colMinus;
        private DataGridViewButtonColumn colPlus;
        private DataGridViewTextBoxColumn colAmount;
        private Label lblCart;
        private Panel pnlCartBottom;
        private Label lblTotal;
        private Button btnClear;
        private Button btnPay;
        private FlowLayoutPanel flpMenu;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}
