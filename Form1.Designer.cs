namespace BMI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cboGender = new ComboBox();
            txtHeight = new TextBox();
            txtWeight = new TextBox();
            btnCalculate = new Button();
            txtBMI = new TextBox();
            txtResult = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 99);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 0;
            label1.Text = "น้ำหนัก (kg)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 137);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 1;
            label2.Text = "ส่วนสูง (cm)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(125, 193);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 2;
            label3.Text = "เพศ";
            // 
            // cboGender
            // 
            cboGender.FormattingEnabled = true;
            cboGender.Items.AddRange(new object[] { "ชาย", "หญิง", "อื่นๆ" });
            cboGender.Location = new Point(163, 185);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(151, 28);
            cboGender.TabIndex = 3;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(163, 137);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(125, 27);
            txtHeight.TabIndex = 4;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(163, 96);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(125, 27);
            txtWeight.TabIndex = 5;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = SystemColors.ButtonFace;
            btnCalculate.Location = new Point(171, 291);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 29);
            btnCalculate.TabIndex = 7;
            btnCalculate.Text = "คำนวณ";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtBMI
            // 
            txtBMI.BackColor = SystemColors.MenuHighlight;
            txtBMI.Location = new Point(375, 88);
            txtBMI.Multiline = true;
            txtBMI.Name = "txtBMI";
            txtBMI.Size = new Size(205, 65);
            txtBMI.TabIndex = 8;
            txtBMI.Text = "BMI";
            // 
            // txtResult
            // 
            txtResult.BackColor = SystemColors.Info;
            txtResult.Location = new Point(375, 185);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(379, 151);
            txtResult.TabIndex = 9;
            txtResult.Text = "เกณฑ์ประเมิณ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(800, 450);
            Controls.Add(txtResult);
            Controls.Add(txtBMI);
            Controls.Add(btnCalculate);
            Controls.Add(txtWeight);
            Controls.Add(txtHeight);
            Controls.Add(cboGender);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cboGender;
        private TextBox txtHeight;
        private TextBox txtWeight;
        private Button btnCalculate;
        private TextBox txtBMI;
        private TextBox txtResult;
    }
}
