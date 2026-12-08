namespace WinFormsStudy.Projects
{
    partial class KioskOptionDialog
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
            lblItem = new Label();
            grpTemp = new GroupBox();
            rdoIce = new RadioButton();
            rdoHot = new RadioButton();
            grpSize = new GroupBox();
            rdoLarge = new RadioButton();
            rdoRegular = new RadioButton();
            lblShot = new Label();
            nudShot = new NumericUpDown();
            lblPrice = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            grpTemp.SuspendLayout();
            grpSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudShot).BeginInit();
            SuspendLayout();
            //
            // lblItem
            //
            lblItem.Font = new Font("Segoe UI Emoji", 14F, FontStyle.Bold);
            lblItem.Location = new Point(20, 14);
            lblItem.Name = "lblItem";
            lblItem.Size = new Size(320, 34);
            lblItem.TabIndex = 0;
            lblItem.Text = "☕ 아메리카노";
            //
            // grpTemp
            //
            grpTemp.Controls.Add(rdoIce);
            grpTemp.Controls.Add(rdoHot);
            grpTemp.Location = new Point(20, 56);
            grpTemp.Name = "grpTemp";
            grpTemp.Size = new Size(320, 60);
            grpTemp.TabIndex = 1;
            grpTemp.TabStop = false;
            grpTemp.Text = "온도";
            //
            // rdoHot
            //
            rdoHot.AutoSize = true;
            rdoHot.Checked = true;
            rdoHot.Location = new Point(16, 25);
            rdoHot.Name = "rdoHot";
            rdoHot.Size = new Size(55, 23);
            rdoHot.TabIndex = 0;
            rdoHot.TabStop = true;
            rdoHot.Text = "HOT";
            rdoHot.UseVisualStyleBackColor = true;
            rdoHot.CheckedChanged += Option_Changed;
            //
            // rdoIce
            //
            rdoIce.AutoSize = true;
            rdoIce.Location = new Point(130, 25);
            rdoIce.Name = "rdoIce";
            rdoIce.Size = new Size(46, 23);
            rdoIce.TabIndex = 1;
            rdoIce.Text = "ICE";
            rdoIce.UseVisualStyleBackColor = true;
            rdoIce.CheckedChanged += Option_Changed;
            //
            // grpSize
            //
            grpSize.Controls.Add(rdoLarge);
            grpSize.Controls.Add(rdoRegular);
            grpSize.Location = new Point(20, 124);
            grpSize.Name = "grpSize";
            grpSize.Size = new Size(320, 60);
            grpSize.TabIndex = 2;
            grpSize.TabStop = false;
            grpSize.Text = "크기";
            //
            // rdoRegular
            //
            rdoRegular.AutoSize = true;
            rdoRegular.Checked = true;
            rdoRegular.Location = new Point(16, 25);
            rdoRegular.Name = "rdoRegular";
            rdoRegular.Size = new Size(67, 23);
            rdoRegular.TabIndex = 0;
            rdoRegular.TabStop = true;
            rdoRegular.Text = "레귤러";
            rdoRegular.UseVisualStyleBackColor = true;
            rdoRegular.CheckedChanged += Option_Changed;
            //
            // rdoLarge
            //
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(130, 25);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(103, 23);
            rdoLarge.TabIndex = 1;
            rdoLarge.Text = "라지 +500원";
            rdoLarge.UseVisualStyleBackColor = true;
            rdoLarge.CheckedChanged += Option_Changed;
            //
            // lblShot
            //
            lblShot.AutoSize = true;
            lblShot.Location = new Point(22, 200);
            lblShot.Name = "lblShot";
            lblShot.Size = new Size(140, 19);
            lblShot.TabIndex = 3;
            lblShot.Text = "샷 추가 (1샷 +500원)";
            //
            // nudShot
            //
            nudShot.Location = new Point(240, 197);
            nudShot.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            nudShot.Name = "nudShot";
            nudShot.Size = new Size(100, 25);
            nudShot.TabIndex = 4;
            nudShot.TextAlign = HorizontalAlignment.Center;
            nudShot.ValueChanged += Option_Changed;
            //
            // lblPrice
            //
            lblPrice.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(78, 52, 38);
            lblPrice.Location = new Point(20, 234);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(320, 36);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "4,000원";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnOk
            //
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(130, 282);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 36);
            btnOk.TabIndex = 6;
            btnOk.Text = "담기";
            btnOk.UseVisualStyleBackColor = true;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(240, 282);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // KioskOptionDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(360, 334);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(lblPrice);
            Controls.Add(nudShot);
            Controls.Add(lblShot);
            Controls.Add(grpSize);
            Controls.Add(grpTemp);
            Controls.Add(lblItem);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "KioskOptionDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "옵션 선택";
            grpTemp.ResumeLayout(false);
            grpTemp.PerformLayout();
            grpSize.ResumeLayout(false);
            grpSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudShot).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblItem;
        private GroupBox grpTemp;
        private RadioButton rdoIce;
        private RadioButton rdoHot;
        private GroupBox grpSize;
        private RadioButton rdoLarge;
        private RadioButton rdoRegular;
        private Label lblShot;
        private NumericUpDown nudShot;
        private Label lblPrice;
        private Button btnOk;
        private Button btnCancel;
    }
}
