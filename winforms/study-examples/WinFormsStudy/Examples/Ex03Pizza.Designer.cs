namespace WinFormsStudy.Examples
{
    partial class Ex03Pizza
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
            grpSize = new GroupBox();
            rdoLarge = new RadioButton();
            rdoMedium = new RadioButton();
            rdoSmall = new RadioButton();
            grpTopping = new GroupBox();
            chkOlive = new CheckBox();
            chkMushroom = new CheckBox();
            chkPepperoni = new CheckBox();
            chkCheese = new CheckBox();
            lblDough = new Label();
            cboDough = new ComboBox();
            lblPrice = new Label();
            btnOrder = new Button();
            lstOrders = new ListBox();
            btnRemove = new Button();
            lblTotal = new Label();
            grpSize.SuspendLayout();
            grpTopping.SuspendLayout();
            SuspendLayout();
            //
            // grpSize
            //
            grpSize.Controls.Add(rdoLarge);
            grpSize.Controls.Add(rdoMedium);
            grpSize.Controls.Add(rdoSmall);
            grpSize.Location = new Point(12, 12);
            grpSize.Name = "grpSize";
            grpSize.Size = new Size(210, 130);
            grpSize.TabIndex = 0;
            grpSize.TabStop = false;
            grpSize.Text = "크기 (하나만)";
            //
            // rdoSmall
            //
            rdoSmall.AutoSize = true;
            rdoSmall.Checked = true;
            rdoSmall.Location = new Point(16, 28);
            rdoSmall.Name = "rdoSmall";
            rdoSmall.Size = new Size(110, 23);
            rdoSmall.TabIndex = 0;
            rdoSmall.TabStop = true;
            rdoSmall.Text = "S  12,000원";
            rdoSmall.UseVisualStyleBackColor = true;
            rdoSmall.CheckedChanged += Option_Changed;
            //
            // rdoMedium
            //
            rdoMedium.AutoSize = true;
            rdoMedium.Location = new Point(16, 60);
            rdoMedium.Name = "rdoMedium";
            rdoMedium.Size = new Size(114, 23);
            rdoMedium.TabIndex = 1;
            rdoMedium.Text = "M  15,000원";
            rdoMedium.UseVisualStyleBackColor = true;
            rdoMedium.CheckedChanged += Option_Changed;
            //
            // rdoLarge
            //
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(16, 92);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(110, 23);
            rdoLarge.TabIndex = 2;
            rdoLarge.Text = "L  18,000원";
            rdoLarge.UseVisualStyleBackColor = true;
            rdoLarge.CheckedChanged += Option_Changed;
            //
            // grpTopping
            //
            grpTopping.Controls.Add(chkOlive);
            grpTopping.Controls.Add(chkMushroom);
            grpTopping.Controls.Add(chkPepperoni);
            grpTopping.Controls.Add(chkCheese);
            grpTopping.Location = new Point(234, 12);
            grpTopping.Name = "grpTopping";
            grpTopping.Size = new Size(230, 160);
            grpTopping.TabIndex = 1;
            grpTopping.TabStop = false;
            grpTopping.Text = "토핑 (여러 개)";
            //
            // chkCheese
            //
            chkCheese.AutoSize = true;
            chkCheese.Location = new Point(16, 28);
            chkCheese.Name = "chkCheese";
            chkCheese.Size = new Size(140, 23);
            chkCheese.TabIndex = 0;
            chkCheese.Text = "치즈 추가 +2,000";
            chkCheese.UseVisualStyleBackColor = true;
            chkCheese.CheckedChanged += Option_Changed;
            //
            // chkPepperoni
            //
            chkPepperoni.AutoSize = true;
            chkPepperoni.Location = new Point(16, 60);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(140, 23);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "페퍼로니 +2,500";
            chkPepperoni.UseVisualStyleBackColor = true;
            chkPepperoni.CheckedChanged += Option_Changed;
            //
            // chkMushroom
            //
            chkMushroom.AutoSize = true;
            chkMushroom.Location = new Point(16, 92);
            chkMushroom.Name = "chkMushroom";
            chkMushroom.Size = new Size(110, 23);
            chkMushroom.TabIndex = 2;
            chkMushroom.Text = "버섯 +1,500";
            chkMushroom.UseVisualStyleBackColor = true;
            chkMushroom.CheckedChanged += Option_Changed;
            //
            // chkOlive
            //
            chkOlive.AutoSize = true;
            chkOlive.Location = new Point(16, 124);
            chkOlive.Name = "chkOlive";
            chkOlive.Size = new Size(120, 23);
            chkOlive.TabIndex = 3;
            chkOlive.Text = "올리브 +1,000";
            chkOlive.UseVisualStyleBackColor = true;
            chkOlive.CheckedChanged += Option_Changed;
            //
            // lblDough
            //
            lblDough.AutoSize = true;
            lblDough.Location = new Point(12, 152);
            lblDough.Name = "lblDough";
            lblDough.Size = new Size(37, 19);
            lblDough.TabIndex = 2;
            lblDough.Text = "도우";
            //
            // cboDough
            //
            cboDough.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDough.Items.AddRange(new object[] { "오리지널", "씬", "치즈 크러스트 +3,000" });
            cboDough.Location = new Point(12, 176);
            cboDough.Name = "cboDough";
            cboDough.Size = new Size(210, 25);
            cboDough.TabIndex = 3;
            cboDough.SelectedIndexChanged += Option_Changed;
            //
            // lblPrice
            //
            lblPrice.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblPrice.Location = new Point(234, 178);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(230, 25);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "가격: 0원";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnOrder
            //
            btnOrder.Location = new Point(12, 214);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(452, 36);
            btnOrder.TabIndex = 5;
            btnOrder.Text = "장바구니에 담기";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnOrder_Click;
            //
            // lstOrders
            //
            lstOrders.FormattingEnabled = true;
            lstOrders.ItemHeight = 17;
            lstOrders.Location = new Point(12, 260);
            lstOrders.Name = "lstOrders";
            lstOrders.Size = new Size(452, 140);
            lstOrders.TabIndex = 6;
            lstOrders.SelectedIndexChanged += lstOrders_SelectedIndexChanged;
            //
            // btnRemove
            //
            btnRemove.Enabled = false;
            btnRemove.Location = new Point(12, 410);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(120, 32);
            btnRemove.TabIndex = 7;
            btnRemove.Text = "선택 삭제";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            //
            // lblTotal
            //
            lblTotal.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.Firebrick;
            lblTotal.Location = new Point(204, 412);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(260, 28);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "합계 0원";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // Ex03Pizza
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(476, 456);
            Controls.Add(lblTotal);
            Controls.Add(btnRemove);
            Controls.Add(lstOrders);
            Controls.Add(btnOrder);
            Controls.Add(lblPrice);
            Controls.Add(cboDough);
            Controls.Add(lblDough);
            Controls.Add(grpTopping);
            Controls.Add(grpSize);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Ex03Pizza";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "03 피자 주문";
            grpSize.ResumeLayout(false);
            grpSize.PerformLayout();
            grpTopping.ResumeLayout(false);
            grpTopping.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpSize;
        private RadioButton rdoLarge;
        private RadioButton rdoMedium;
        private RadioButton rdoSmall;
        private GroupBox grpTopping;
        private CheckBox chkOlive;
        private CheckBox chkMushroom;
        private CheckBox chkPepperoni;
        private CheckBox chkCheese;
        private Label lblDough;
        private ComboBox cboDough;
        private Label lblPrice;
        private Button btnOrder;
        private ListBox lstOrders;
        private Button btnRemove;
        private Label lblTotal;
    }
}
