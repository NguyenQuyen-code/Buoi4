namespace Buoi4
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            this.txtMSNV = new TextBox();
            this.txtTen = new TextBox();
            txtLuong = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 69);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "MSNV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 142);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 0;
            label2.Text = "Tên Nhân Viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(56, 218);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 0;
            label3.Text = "Lương cơ bản";
            // 
            // txtMSNV
            // 
            this.txtMSNV.Location = new Point(240, 71);
            this.txtMSNV.Name = "txtMSNV";
            this.txtMSNV.Size = new Size(125, 27);
            this.txtMSNV.TabIndex = 1;
            // 
            // txtTen
            // 
            this.txtTen.Location = new Point(240, 135);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new Size(125, 27);
            this.txtTen.TabIndex = 1;
            // 
            // txtLuong
            // 
            txtLuong.Location = new Point(240, 211);
            txtLuong.Name = "txtLuong";
            txtLuong.Size = new Size(125, 27);
            txtLuong.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(133, 305);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Đồng ý";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(367, 305);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "Bỏ qua";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtLuong);
            Controls.Add(this.txtTen);
            Controls.Add(this.txtMSNV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form4";
            Text = "Nhân viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtMSNV;
        private TextBox txtTen;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox txtLuong;
        private Button button1;
        private Button button2;
    }
}