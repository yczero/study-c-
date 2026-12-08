namespace WinFormsStudy.Examples
{
    partial class Ex10Paint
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
            pnlTools = new Panel();
            btnSave = new Button();
            btnClear = new Button();
            lblWidth = new Label();
            trkWidth = new TrackBar();
            pnlColor = new Panel();
            btnColor = new Button();
            picCanvas = new PictureBox();
            colorDialog1 = new ColorDialog();
            saveFileDialog1 = new SaveFileDialog();
            pnlTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            SuspendLayout();
            //
            // pnlTools
            //
            pnlTools.BackColor = Color.WhiteSmoke;
            pnlTools.Controls.Add(btnSave);
            pnlTools.Controls.Add(btnClear);
            pnlTools.Controls.Add(lblWidth);
            pnlTools.Controls.Add(trkWidth);
            pnlTools.Controls.Add(pnlColor);
            pnlTools.Controls.Add(btnColor);
            pnlTools.Dock = DockStyle.Top;
            pnlTools.Location = new Point(0, 0);
            pnlTools.Name = "pnlTools";
            pnlTools.Size = new Size(720, 52);
            pnlTools.TabIndex = 0;
            //
            // btnColor
            //
            btnColor.Location = new Point(10, 10);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(90, 32);
            btnColor.TabIndex = 0;
            btnColor.Text = "색 선택...";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            //
            // pnlColor
            //
            pnlColor.BackColor = Color.Black;
            pnlColor.BorderStyle = BorderStyle.FixedSingle;
            pnlColor.Location = new Point(108, 14);
            pnlColor.Name = "pnlColor";
            pnlColor.Size = new Size(24, 24);
            pnlColor.TabIndex = 1;
            //
            // trkWidth
            //
            trkWidth.AutoSize = false;
            trkWidth.Location = new Point(196, 12);
            trkWidth.Maximum = 30;
            trkWidth.Minimum = 1;
            trkWidth.Name = "trkWidth";
            trkWidth.Size = new Size(160, 30);
            trkWidth.TabIndex = 2;
            trkWidth.TickStyle = TickStyle.None;
            trkWidth.Value = 4;
            trkWidth.Scroll += trkWidth_Scroll;
            //
            // lblWidth
            //
            lblWidth.AutoSize = true;
            lblWidth.Location = new Point(146, 16);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(50, 19);
            lblWidth.TabIndex = 3;
            lblWidth.Text = "굵기 4";
            //
            // btnClear
            //
            btnClear.Location = new Point(370, 10);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 32);
            btnClear.TabIndex = 4;
            btnClear.Text = "모두 지우기";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // btnSave
            //
            btnSave.Location = new Point(476, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 32);
            btnSave.TabIndex = 5;
            btnSave.Text = "PNG로 저장...";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // picCanvas
            //
            picCanvas.BackColor = Color.White;
            picCanvas.Cursor = Cursors.Cross;
            picCanvas.Dock = DockStyle.Fill;
            picCanvas.Location = new Point(0, 52);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(720, 428);
            picCanvas.TabIndex = 1;
            picCanvas.TabStop = false;
            picCanvas.MouseDown += picCanvas_MouseDown;
            picCanvas.MouseMove += picCanvas_MouseMove;
            picCanvas.MouseUp += picCanvas_MouseUp;
            picCanvas.Resize += picCanvas_Resize;
            //
            // saveFileDialog1
            //
            saveFileDialog1.DefaultExt = "png";
            saveFileDialog1.FileName = "그림.png";
            saveFileDialog1.Filter = "PNG 이미지 (*.png)|*.png";
            //
            // Ex10Paint
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(720, 480);
            Controls.Add(picCanvas);
            Controls.Add(pnlTools);
            Font = new Font("맑은 고딕", 10F);
            Name = "Ex10Paint";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "10 미니 그림판 (왼쪽: 그리기, 오른쪽: 지우개)";
            pnlTools.ResumeLayout(false);
            pnlTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTools;
        private Button btnSave;
        private Button btnClear;
        private Label lblWidth;
        private TrackBar trkWidth;
        private Panel pnlColor;
        private Button btnColor;
        private PictureBox picCanvas;
        private ColorDialog colorDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
