namespace WinFormsStudy.Projects
{
    partial class OxView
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            rdoO = new RadioButton();
            rdoX = new RadioButton();
            SuspendLayout();
            //
            // rdoO
            //
            rdoO.Appearance = Appearance.Button;
            rdoO.BackColor = Color.White;
            rdoO.FlatAppearance.BorderColor = Color.FromArgb(52, 120, 200);
            rdoO.FlatAppearance.BorderSize = 2;
            rdoO.FlatAppearance.CheckedBackColor = Color.FromArgb(52, 120, 200);
            rdoO.FlatStyle = FlatStyle.Flat;
            rdoO.Font = new Font("맑은 고딕", 36F, FontStyle.Bold);
            rdoO.ForeColor = Color.DimGray;
            rdoO.Location = new Point(110, 30);
            rdoO.Name = "rdoO";
            rdoO.Size = new Size(150, 120);
            rdoO.TabIndex = 0;
            rdoO.Text = "O";
            rdoO.TextAlign = ContentAlignment.MiddleCenter;
            rdoO.UseVisualStyleBackColor = false;
            rdoO.CheckedChanged += Ox_CheckedChanged;
            //
            // rdoX
            //
            rdoX.Appearance = Appearance.Button;
            rdoX.BackColor = Color.White;
            rdoX.FlatAppearance.BorderColor = Color.FromArgb(210, 70, 70);
            rdoX.FlatAppearance.BorderSize = 2;
            rdoX.FlatAppearance.CheckedBackColor = Color.FromArgb(210, 70, 70);
            rdoX.FlatStyle = FlatStyle.Flat;
            rdoX.Font = new Font("맑은 고딕", 36F, FontStyle.Bold);
            rdoX.ForeColor = Color.DimGray;
            rdoX.Location = new Point(300, 30);
            rdoX.Name = "rdoX";
            rdoX.Size = new Size(150, 120);
            rdoX.TabIndex = 1;
            rdoX.Text = "X";
            rdoX.TextAlign = ContentAlignment.MiddleCenter;
            rdoX.UseVisualStyleBackColor = false;
            rdoX.CheckedChanged += Ox_CheckedChanged;
            //
            // OxView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(rdoO);
            Controls.Add(rdoX);
            Font = new Font("맑은 고딕", 10F);
            Name = "OxView";
            Size = new Size(560, 240);
            ResumeLayout(false);
        }

        #endregion

        private RadioButton rdoO;
        private RadioButton rdoX;
    }
}
