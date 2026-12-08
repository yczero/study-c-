namespace WinFormsStudy.Examples
{
    partial class Ex02Calculator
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
            txtDisplay = new TextBox();
            tlpKeys = new TableLayoutPanel();
            btnClear = new Button();
            btnDiv = new Button();
            btnMul = new Button();
            btnSub = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnAdd = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnEquals = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn0 = new Button();
            tlpKeys.SuspendLayout();
            SuspendLayout();
            //
            // txtDisplay
            //
            txtDisplay.BackColor = Color.White;
            txtDisplay.Font = new Font("맑은 고딕", 22F);
            txtDisplay.Location = new Point(12, 12);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.ReadOnly = true;
            txtDisplay.Size = new Size(300, 47);
            txtDisplay.TabIndex = 0;
            txtDisplay.TabStop = false;
            txtDisplay.Text = "0";
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            //
            // tlpKeys
            //
            tlpKeys.ColumnCount = 4;
            tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKeys.Controls.Add(btnClear, 0, 0);
            tlpKeys.Controls.Add(btnDiv, 1, 0);
            tlpKeys.Controls.Add(btnMul, 2, 0);
            tlpKeys.Controls.Add(btnSub, 3, 0);
            tlpKeys.Controls.Add(btn7, 0, 1);
            tlpKeys.Controls.Add(btn8, 1, 1);
            tlpKeys.Controls.Add(btn9, 2, 1);
            tlpKeys.Controls.Add(btnAdd, 3, 1);
            tlpKeys.Controls.Add(btn4, 0, 2);
            tlpKeys.Controls.Add(btn5, 1, 2);
            tlpKeys.Controls.Add(btn6, 2, 2);
            tlpKeys.Controls.Add(btnEquals, 3, 2);
            tlpKeys.Controls.Add(btn1, 0, 3);
            tlpKeys.Controls.Add(btn2, 1, 3);
            tlpKeys.Controls.Add(btn3, 2, 3);
            tlpKeys.Controls.Add(btn0, 0, 4);
            tlpKeys.Location = new Point(12, 70);
            tlpKeys.Name = "tlpKeys";
            tlpKeys.RowCount = 5;
            tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpKeys.Size = new Size(300, 340);
            tlpKeys.TabIndex = 1;
            //
            // btnClear
            //
            btnClear.BackColor = Color.MistyRose;
            btnClear.Dock = DockStyle.Fill;
            btnClear.Font = new Font("맑은 고딕", 14F);
            btnClear.Name = "btnClear";
            btnClear.TabIndex = 0;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            //
            // btnDiv
            //
            btnDiv.Dock = DockStyle.Fill;
            btnDiv.Font = new Font("맑은 고딕", 14F);
            btnDiv.Name = "btnDiv";
            btnDiv.TabIndex = 1;
            btnDiv.Text = "÷";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += Operator_Click;
            //
            // btnMul
            //
            btnMul.Dock = DockStyle.Fill;
            btnMul.Font = new Font("맑은 고딕", 14F);
            btnMul.Name = "btnMul";
            btnMul.TabIndex = 2;
            btnMul.Text = "×";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += Operator_Click;
            //
            // btnSub
            //
            btnSub.Dock = DockStyle.Fill;
            btnSub.Font = new Font("맑은 고딕", 14F);
            btnSub.Name = "btnSub";
            btnSub.TabIndex = 3;
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += Operator_Click;
            //
            // btn7
            //
            btn7.Dock = DockStyle.Fill;
            btn7.Font = new Font("맑은 고딕", 14F);
            btn7.Name = "btn7";
            btn7.TabIndex = 4;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Number_Click;
            //
            // btn8
            //
            btn8.Dock = DockStyle.Fill;
            btn8.Font = new Font("맑은 고딕", 14F);
            btn8.Name = "btn8";
            btn8.TabIndex = 5;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Number_Click;
            //
            // btn9
            //
            btn9.Dock = DockStyle.Fill;
            btn9.Font = new Font("맑은 고딕", 14F);
            btn9.Name = "btn9";
            btn9.TabIndex = 6;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Number_Click;
            //
            // btnAdd
            //
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Font = new Font("맑은 고딕", 14F);
            btnAdd.Name = "btnAdd";
            btnAdd.TabIndex = 7;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += Operator_Click;
            //
            // btn4
            //
            btn4.Dock = DockStyle.Fill;
            btn4.Font = new Font("맑은 고딕", 14F);
            btn4.Name = "btn4";
            btn4.TabIndex = 8;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Number_Click;
            //
            // btn5
            //
            btn5.Dock = DockStyle.Fill;
            btn5.Font = new Font("맑은 고딕", 14F);
            btn5.Name = "btn5";
            btn5.TabIndex = 9;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Number_Click;
            //
            // btn6
            //
            btn6.Dock = DockStyle.Fill;
            btn6.Font = new Font("맑은 고딕", 14F);
            btn6.Name = "btn6";
            btn6.TabIndex = 10;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Number_Click;
            //
            // btnEquals
            //
            btnEquals.BackColor = Color.LightSkyBlue;
            btnEquals.Dock = DockStyle.Fill;
            btnEquals.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            btnEquals.Name = "btnEquals";
            tlpKeys.SetRowSpan(btnEquals, 3);
            btnEquals.TabIndex = 11;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += btnEquals_Click;
            //
            // btn1
            //
            btn1.Dock = DockStyle.Fill;
            btn1.Font = new Font("맑은 고딕", 14F);
            btn1.Name = "btn1";
            btn1.TabIndex = 12;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Number_Click;
            //
            // btn2
            //
            btn2.Dock = DockStyle.Fill;
            btn2.Font = new Font("맑은 고딕", 14F);
            btn2.Name = "btn2";
            btn2.TabIndex = 13;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Number_Click;
            //
            // btn3
            //
            btn3.Dock = DockStyle.Fill;
            btn3.Font = new Font("맑은 고딕", 14F);
            btn3.Name = "btn3";
            btn3.TabIndex = 14;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Number_Click;
            //
            // btn0
            //
            tlpKeys.SetColumnSpan(btn0, 3);
            btn0.Dock = DockStyle.Fill;
            btn0.Font = new Font("맑은 고딕", 14F);
            btn0.Name = "btn0";
            btn0.TabIndex = 15;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Number_Click;
            //
            // Ex02Calculator
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(324, 422);
            Controls.Add(tlpKeys);
            Controls.Add(txtDisplay);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Ex02Calculator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "02 계산기";
            tlpKeys.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDisplay;
        private TableLayoutPanel tlpKeys;
        private Button btnClear;
        private Button btnDiv;
        private Button btnMul;
        private Button btnSub;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnAdd;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnEquals;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn0;
    }
}
