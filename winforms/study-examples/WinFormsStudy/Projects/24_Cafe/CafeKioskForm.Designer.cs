namespace WinFormsStudy.Projects
{
    partial class CafeKioskForm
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
            pnlReady = new Panel();
            lblReady = new Label();
            lblReadyTitle = new Label();
            tabMenu = new TabControl();
            tabCoffee = new TabPage();
            flpCoffee = new FlowLayoutPanel();
            tabDrink = new TabPage();
            flpDrink = new FlowLayoutPanel();
            tabDessert = new TabPage();
            flpDessert = new FlowLayoutPanel();
            pnlCart = new Panel();
            lvCart = new ListView();
            colName = new ColumnHeader();
            colOption = new ColumnHeader();
            colQty = new ColumnHeader();
            colTotal = new ColumnHeader();
            lblCartTitle = new Label();
            pnlCartBottom = new Panel();
            btnPlus = new Button();
            btnMinus = new Button();
            btnRemove = new Button();
            btnClear = new Button();
            lblTotal = new Label();
            btnOrder = new Button();
            statusStrip1 = new StatusStrip();
            lblConn = new ToolStripStatusLabel();
            lblMessage = new ToolStripStatusLabel();
            pnlReady.SuspendLayout();
            tabMenu.SuspendLayout();
            tabCoffee.SuspendLayout();
            tabDrink.SuspendLayout();
            tabDessert.SuspendLayout();
            pnlCart.SuspendLayout();
            pnlCartBottom.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // pnlReady
            //
            pnlReady.BackColor = Color.FromArgb(60, 40, 20);
            pnlReady.Controls.Add(lblReady);
            pnlReady.Controls.Add(lblReadyTitle);
            pnlReady.Dock = DockStyle.Top;
            pnlReady.Location = new Point(0, 0);
            pnlReady.Name = "pnlReady";
            pnlReady.Size = new Size(900, 64);
            pnlReady.TabIndex = 0;
            //
            // lblReady
            //
            lblReady.Dock = DockStyle.Fill;
            lblReady.Font = new Font("맑은 고딕", 22F, FontStyle.Bold);
            lblReady.ForeColor = Color.Gold;
            lblReady.Location = new Point(150, 0);
            lblReady.Name = "lblReady";
            lblReady.Size = new Size(750, 64);
            lblReady.TabIndex = 1;
            lblReady.Text = "-";
            lblReady.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblReadyTitle
            //
            lblReadyTitle.Dock = DockStyle.Left;
            lblReadyTitle.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblReadyTitle.ForeColor = Color.White;
            lblReadyTitle.Location = new Point(0, 0);
            lblReadyTitle.Name = "lblReadyTitle";
            lblReadyTitle.Padding = new Padding(16, 0, 0, 0);
            lblReadyTitle.Size = new Size(150, 64);
            lblReadyTitle.TabIndex = 0;
            lblReadyTitle.Text = "준비된 번호";
            lblReadyTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tabMenu
            //
            tabMenu.Controls.Add(tabCoffee);
            tabMenu.Controls.Add(tabDrink);
            tabMenu.Controls.Add(tabDessert);
            tabMenu.Dock = DockStyle.Fill;
            tabMenu.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            tabMenu.ItemSize = new Size(110, 36);
            tabMenu.Location = new Point(0, 64);
            tabMenu.Name = "tabMenu";
            tabMenu.Padding = new Point(12, 4);
            tabMenu.SelectedIndex = 0;
            tabMenu.Size = new Size(540, 534);
            tabMenu.SizeMode = TabSizeMode.Fixed;
            tabMenu.TabIndex = 1;
            //
            // tabCoffee
            //
            tabCoffee.Controls.Add(flpCoffee);
            tabCoffee.Location = new Point(4, 40);
            tabCoffee.Name = "tabCoffee";
            tabCoffee.Size = new Size(532, 490);
            tabCoffee.TabIndex = 0;
            tabCoffee.Text = "커피";
            tabCoffee.UseVisualStyleBackColor = true;
            //
            // flpCoffee
            //
            flpCoffee.AutoScroll = true;
            flpCoffee.BackColor = Color.FromArgb(250, 245, 238);
            flpCoffee.Dock = DockStyle.Fill;
            flpCoffee.Location = new Point(0, 0);
            flpCoffee.Name = "flpCoffee";
            flpCoffee.Padding = new Padding(8);
            flpCoffee.Size = new Size(532, 490);
            flpCoffee.TabIndex = 0;
            //
            // tabDrink
            //
            tabDrink.Controls.Add(flpDrink);
            tabDrink.Location = new Point(4, 40);
            tabDrink.Name = "tabDrink";
            tabDrink.Size = new Size(532, 490);
            tabDrink.TabIndex = 1;
            tabDrink.Text = "음료";
            tabDrink.UseVisualStyleBackColor = true;
            //
            // flpDrink
            //
            flpDrink.AutoScroll = true;
            flpDrink.BackColor = Color.FromArgb(250, 245, 238);
            flpDrink.Dock = DockStyle.Fill;
            flpDrink.Location = new Point(0, 0);
            flpDrink.Name = "flpDrink";
            flpDrink.Padding = new Padding(8);
            flpDrink.Size = new Size(532, 490);
            flpDrink.TabIndex = 0;
            //
            // tabDessert
            //
            tabDessert.Controls.Add(flpDessert);
            tabDessert.Location = new Point(4, 40);
            tabDessert.Name = "tabDessert";
            tabDessert.Size = new Size(532, 490);
            tabDessert.TabIndex = 2;
            tabDessert.Text = "디저트";
            tabDessert.UseVisualStyleBackColor = true;
            //
            // flpDessert
            //
            flpDessert.AutoScroll = true;
            flpDessert.BackColor = Color.FromArgb(250, 245, 238);
            flpDessert.Dock = DockStyle.Fill;
            flpDessert.Location = new Point(0, 0);
            flpDessert.Name = "flpDessert";
            flpDessert.Padding = new Padding(8);
            flpDessert.Size = new Size(532, 490);
            flpDessert.TabIndex = 0;
            //
            // pnlCart
            //
            pnlCart.Controls.Add(lvCart);
            pnlCart.Controls.Add(lblCartTitle);
            pnlCart.Controls.Add(pnlCartBottom);
            pnlCart.Dock = DockStyle.Right;
            pnlCart.Location = new Point(540, 64);
            pnlCart.Name = "pnlCart";
            pnlCart.Padding = new Padding(8, 8, 8, 0);
            pnlCart.Size = new Size(360, 534);
            pnlCart.TabIndex = 2;
            //
            // lvCart
            //
            lvCart.Columns.AddRange(new ColumnHeader[] { colName, colOption, colQty, colTotal });
            lvCart.Dock = DockStyle.Fill;
            lvCart.FullRowSelect = true;
            lvCart.HideSelection = false;
            lvCart.Location = new Point(8, 38);
            lvCart.MultiSelect = false;
            lvCart.Name = "lvCart";
            lvCart.Size = new Size(344, 334);
            lvCart.TabIndex = 1;
            lvCart.UseCompatibleStateImageBehavior = false;
            lvCart.View = View.Details;
            lvCart.SelectedIndexChanged += lvCart_SelectedIndexChanged;
            //
            // colName
            //
            colName.Text = "메뉴";
            colName.Width = 92;
            //
            // colOption
            //
            colOption.Text = "옵션";
            colOption.Width = 136;
            //
            // colQty
            //
            colQty.Text = "수량";
            colQty.TextAlign = HorizontalAlignment.Right;
            colQty.Width = 42;
            //
            // colTotal
            //
            colTotal.Text = "금액";
            colTotal.TextAlign = HorizontalAlignment.Right;
            colTotal.Width = 64;
            //
            // lblCartTitle
            //
            lblCartTitle.Dock = DockStyle.Top;
            lblCartTitle.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblCartTitle.Location = new Point(8, 8);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(344, 30);
            lblCartTitle.TabIndex = 0;
            lblCartTitle.Text = "장바구니";
            //
            // pnlCartBottom
            //
            pnlCartBottom.Controls.Add(btnPlus);
            pnlCartBottom.Controls.Add(btnMinus);
            pnlCartBottom.Controls.Add(btnRemove);
            pnlCartBottom.Controls.Add(btnClear);
            pnlCartBottom.Controls.Add(lblTotal);
            pnlCartBottom.Controls.Add(btnOrder);
            pnlCartBottom.Dock = DockStyle.Bottom;
            pnlCartBottom.Location = new Point(8, 372);
            pnlCartBottom.Name = "pnlCartBottom";
            pnlCartBottom.Size = new Size(344, 162);
            pnlCartBottom.TabIndex = 2;
            //
            // btnPlus
            //
            btnPlus.Location = new Point(0, 8);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(56, 34);
            btnPlus.TabIndex = 0;
            btnPlus.Text = "＋";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += btnPlus_Click;
            //
            // btnMinus
            //
            btnMinus.Location = new Point(62, 8);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(56, 34);
            btnMinus.TabIndex = 1;
            btnMinus.Text = "－";
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += btnMinus_Click;
            //
            // btnRemove
            //
            btnRemove.Location = new Point(124, 8);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(80, 34);
            btnRemove.TabIndex = 2;
            btnRemove.Text = "빼기";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            //
            // btnClear
            //
            btnClear.Location = new Point(240, 8);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 34);
            btnClear.TabIndex = 3;
            btnClear.Text = "전체 취소";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // lblTotal
            //
            lblTotal.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            lblTotal.Location = new Point(0, 50);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(344, 36);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "합계 0원";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnOrder
            //
            btnOrder.BackColor = Color.FromArgb(150, 80, 20);
            btnOrder.FlatStyle = FlatStyle.Flat;
            btnOrder.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            btnOrder.ForeColor = Color.White;
            btnOrder.Location = new Point(0, 94);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(344, 56);
            btnOrder.TabIndex = 5;
            btnOrder.Text = "결제하고 주문";
            btnOrder.UseVisualStyleBackColor = false;
            btnOrder.Click += btnOrder_Click;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblConn, lblMessage });
            statusStrip1.Location = new Point(0, 598);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 24);
            statusStrip1.TabIndex = 3;
            //
            // lblConn
            //
            lblConn.ForeColor = Color.Gray;
            lblConn.Name = "lblConn";
            lblConn.Size = new Size(110, 19);
            lblConn.Text = "● 연결하는 중…";
            //
            // lblMessage
            //
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(775, 19);
            lblMessage.Spring = true;
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            //
            // CafeKioskForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 622);
            Controls.Add(tabMenu);
            Controls.Add(pnlCart);
            Controls.Add(pnlReady);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(760, 520);
            Name = "CafeKioskForm";
            Text = "24 카페 키오스크";
            FormClosed += CafeKioskForm_FormClosed;
            Load += CafeKioskForm_Load;
            pnlReady.ResumeLayout(false);
            tabMenu.ResumeLayout(false);
            tabCoffee.ResumeLayout(false);
            tabDrink.ResumeLayout(false);
            tabDessert.ResumeLayout(false);
            pnlCart.ResumeLayout(false);
            pnlCartBottom.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlReady;
        private Label lblReady;
        private Label lblReadyTitle;
        private TabControl tabMenu;
        private TabPage tabCoffee;
        private FlowLayoutPanel flpCoffee;
        private TabPage tabDrink;
        private FlowLayoutPanel flpDrink;
        private TabPage tabDessert;
        private FlowLayoutPanel flpDessert;
        private Panel pnlCart;
        private ListView lvCart;
        private ColumnHeader colName;
        private ColumnHeader colOption;
        private ColumnHeader colQty;
        private ColumnHeader colTotal;
        private Label lblCartTitle;
        private Panel pnlCartBottom;
        private Button btnPlus;
        private Button btnMinus;
        private Button btnRemove;
        private Button btnClear;
        private Label lblTotal;
        private Button btnOrder;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblConn;
        private ToolStripStatusLabel lblMessage;
    }
}
