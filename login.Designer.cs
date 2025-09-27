namespace WSMS
{
    partial class login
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
            button1 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            radioButtonManager = new RadioButton();
            radioButtonCompany = new RadioButton();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(301, 67);
            label1.Name = "label1";
            label1.Size = new Size(356, 31);
            label1.TabIndex = 0;
            label1.Text = "欢迎登录WZX船舶库存管理系统";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(197, 171);
            label2.Name = "label2";
            label2.Size = new Size(86, 31);
            label2.TabIndex = 1;
            label2.Text = "账户：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(197, 257);
            label3.Name = "label3";
            label3.Size = new Size(86, 31);
            label3.TabIndex = 2;
            label3.Text = "密码：";
            label3.Click += label3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(402, 437);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 3;
            button1.Text = "登录";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(309, 171);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(348, 38);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(309, 250);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(348, 38);
            textBox2.TabIndex = 5;
            // 
            // radioButtonManager
            // 
            radioButtonManager.AutoSize = true;
            radioButtonManager.Checked = true;
            radioButtonManager.Location = new Point(301, 348);
            radioButtonManager.Name = "radioButtonManager";
            radioButtonManager.Size = new Size(117, 35);
            radioButtonManager.TabIndex = 6;
            radioButtonManager.TabStop = true;
            radioButtonManager.Text = "管理员";
            radioButtonManager.UseVisualStyleBackColor = true;
            radioButtonManager.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButtonCompany
            // 
            radioButtonCompany.AutoSize = true;
            radioButtonCompany.Location = new Point(540, 348);
            radioButtonCompany.Name = "radioButtonCompany";
            radioButtonCompany.Size = new Size(117, 35);
            radioButtonCompany.TabIndex = 7;
            radioButtonCompany.TabStop = true;
            radioButtonCompany.Text = "提货方";
            radioButtonCompany.UseVisualStyleBackColor = true;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Action3;
            ClientSize = new Size(972, 540);
            Controls.Add(radioButtonCompany);
            Controls.Add(radioButtonManager);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private TextBox textBox1;
        private TextBox textBox2;
        private RadioButton radioButtonManager;
        private RadioButton radioButtonCompany;
    }
}
