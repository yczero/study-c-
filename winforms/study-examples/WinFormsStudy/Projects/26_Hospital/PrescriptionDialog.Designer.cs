namespace WinFormsStudy.Projects
{
    partial class PrescriptionDialog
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
            preview1 = new PrintPreviewControl();
            pnlBottom = new Panel();
            lblZoom = new Label();
            trkZoom = new TrackBar();
            btnPrint = new Button();
            btnClose = new Button();
            printDialog1 = new PrintDialog();
            ((System.ComponentModel.ISupportInitialize)trkZoom).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // preview1
            //
            preview1.Dock = DockStyle.Fill;
            preview1.AutoZoom = true;
            preview1.Location = new Point(0, 0);
            preview1.Size = new Size(720, 722);
            preview1.Name = "preview1";
            preview1.TabIndex = 0;
            //
            // pnlBottom
            //
            pnlBottom.Controls.Add(lblZoom);
            pnlBottom.Controls.Add(trkZoom);
            pnlBottom.Controls.Add(btnPrint);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 722);
            pnlBottom.Size = new Size(720, 58);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.TabIndex = 1;
            //
            // lblZoom
            //
            lblZoom.TextAlign = ContentAlignment.MiddleLeft;
            lblZoom.Location = new Point(12, 16);
            lblZoom.Size = new Size(90, 24);
            lblZoom.Name = "lblZoom";
            lblZoom.TabIndex = 0;
            lblZoom.Text = "크기";
            //
            // trkZoom
            //
            trkZoom.LargeChange = 25;
            trkZoom.Maximum = 200;
            trkZoom.Minimum = 25;
            trkZoom.SmallChange = 5;
            trkZoom.TickFrequency = 25;
            trkZoom.Value = 60;
            trkZoom.Location = new Point(56, 10);
            trkZoom.Size = new Size(240, 45);
            trkZoom.Name = "trkZoom";
            trkZoom.TabIndex = 1;
            trkZoom.ValueChanged += trkZoom_ValueChanged;
            //
            // btnPrint
            //
            btnPrint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrint.Location = new Point(480, 12);
            btnPrint.Size = new Size(110, 34);
            btnPrint.Name = "btnPrint";
            btnPrint.TabIndex = 2;
            btnPrint.Text = "인쇄…";
            btnPrint.Click += btnPrint_Click;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(598, 12);
            btnClose.Size = new Size(110, 34);
            btnClose.Name = "btnClose";
            btnClose.TabIndex = 3;
            btnClose.Text = "닫기";
            //
            // printDialog1
            //
            //
            // PrescriptionDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(720, 780);
            Controls.Add(preview1);
            Controls.Add(pnlBottom);
            Font = new Font("맑은 고딕", 10F);
            CancelButton = btnClose;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "PrescriptionDialog";
            Text = "처방전";
            ((System.ComponentModel.ISupportInitialize)trkZoom).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PrintPreviewControl preview1;
        private Panel pnlBottom;
        private Label lblZoom;
        private TrackBar trkZoom;
        private Button btnPrint;
        private Button btnClose;
        private PrintDialog printDialog1;
    }
}
