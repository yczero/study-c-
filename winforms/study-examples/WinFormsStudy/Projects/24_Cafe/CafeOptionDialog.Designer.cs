namespace WinFormsStudy.Projects
{
    partial class CafeOptionDialog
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
            lblName = new Label();
            grpSize = new GroupBox();
            rdoRegular = new RadioButton();
            rdoLarge = new RadioButton();
            lblShots = new Label();
            nudShots = new NumericUpDown();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            lblPrice = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            grpSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudShots).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            SuspendLayout();
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            lblName.Location = new Point(20, 16);
            lblName.Name = "lblName";
            lblName.Size = new Size(110, 25);
            lblName.TabIndex = 0;
            lblName.Text = "아메리카노";
            //
            // grpSize
            //
            grpSize.Controls.Add(rdoRegular);
            grpSize.Controls.Add(rdoLarge);
            grpSize.Location = new Point(20, 56);
            grpSize.Name = "grpSize";
            grpSize.Size = new Size(300, 62);
            grpSize.TabIndex = 1;
            grpSize.TabStop = false;
            grpSize.Text = "사이즈";
            //
            // rdoRegular
            //
            rdoRegular.AutoSize = true;
            rdoRegular.Checked = true;
            rdoRegular.Location = new Point(16, 26);
            rdoRegular.Name = "rdoRegular";
            rdoRegular.Size = new Size(57, 23);
            rdoRegular.TabIndex = 0;
            rdoRegular.TabStop = true;
            rdoRegular.Text = "보통";
            rdoRegular.CheckedChanged += Option_Changed;
            //
            // rdoLarge
            //
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(130, 26);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(140, 23);
            rdoLarge.TabIndex = 1;
            rdoLarge.Text = "큰 사이즈 +500원";
            rdoLarge.CheckedChanged += Option_Changed;
            //
            // lblShots
            //
            lblShots.AutoSize = true;
            lblShots.Location = new Point(20, 136);
            lblShots.Name = "lblShots";
            lblShots.Size = new Size(150, 19);
            lblShots.TabIndex = 2;
            lblShots.Text = "샷 추가 (1개당 500원)";
            //
            // nudShots
            //
            nudShots.Location = new Point(240, 132);
            nudShots.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            nudShots.Name = "nudShots";
            nudShots.Size = new Size(80, 25);
            nudShots.TabIndex = 3;
            nudShots.TextAlign = HorizontalAlignment.Right;
            nudShots.ValueChanged += Option_Changed;
            //
            // lblQty
            //
            lblQty.AutoSize = true;
            lblQty.Location = new Point(20, 172);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(37, 19);
            lblQty.TabIndex = 4;
            lblQty.Text = "수량";
            //
            // nudQty
            //
            nudQty.Location = new Point(240, 168);
            nudQty.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.Name = "nudQty";
            nudQty.Size = new Size(80, 25);
            nudQty.TabIndex = 5;
            nudQty.TextAlign = HorizontalAlignment.Right;
            nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.ValueChanged += Option_Changed;
            //
            // lblPrice
            //
            lblPrice.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(150, 80, 20);
            lblPrice.Location = new Point(20, 210);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(300, 28);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "3,000원 × 1 = 3,000원";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnOk
            //
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(120, 252);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(110, 38);
            btnOk.TabIndex = 7;
            btnOk.Text = "담기";
            btnOk.UseVisualStyleBackColor = true;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(240, 252);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 38);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // CafeOptionDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(342, 308);
            Controls.Add(lblName);
            Controls.Add(grpSize);
            Controls.Add(lblShots);
            Controls.Add(nudShots);
            Controls.Add(lblQty);
            Controls.Add(nudQty);
            Controls.Add(lblPrice);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CafeOptionDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "옵션";
            grpSize.ResumeLayout(false);
            grpSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudShots).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private GroupBox grpSize;
        private RadioButton rdoRegular;
        private RadioButton rdoLarge;
        private Label lblShots;
        private NumericUpDown nudShots;
        private Label lblQty;
        private NumericUpDown nudQty;
        private Label lblPrice;
        private Button btnOk;
        private Button btnCancel;
    }
}
