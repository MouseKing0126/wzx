namespace WSMS
{
    partial class Company1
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
            menuStrip1 = new MenuStrip();
            系统ToolStripMenuItem = new ToolStripMenuItem();
            帮助ToolStripMenuItem = new ToolStripMenuItem();
            退出ToolStripMenuItem = new ToolStripMenuItem();
            联系管理员ToolStripMenuItem = new ToolStripMenuItem();
            货物查看和提货ToolStripMenuItem = new ToolStripMenuItem();
            提货ToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 系统ToolStripMenuItem, 货物查看和提货ToolStripMenuItem, 提货ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 39);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 系统ToolStripMenuItem
            // 
            系统ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 帮助ToolStripMenuItem, 退出ToolStripMenuItem, 联系管理员ToolStripMenuItem });
            系统ToolStripMenuItem.Name = "系统ToolStripMenuItem";
            系统ToolStripMenuItem.Size = new Size(82, 35);
            系统ToolStripMenuItem.Text = "系统";
            // 
            // 帮助ToolStripMenuItem
            // 
            帮助ToolStripMenuItem.Name = "帮助ToolStripMenuItem";
            帮助ToolStripMenuItem.Size = new Size(267, 44);
            帮助ToolStripMenuItem.Text = "帮助";
            // 
            // 退出ToolStripMenuItem
            // 
            退出ToolStripMenuItem.Name = "退出ToolStripMenuItem";
            退出ToolStripMenuItem.Size = new Size(267, 44);
            退出ToolStripMenuItem.Text = "退出";
            // 
            // 联系管理员ToolStripMenuItem
            // 
            联系管理员ToolStripMenuItem.Name = "联系管理员ToolStripMenuItem";
            联系管理员ToolStripMenuItem.Size = new Size(267, 44);
            联系管理员ToolStripMenuItem.Text = "联系管理员";
            // 
            // 货物查看和提货ToolStripMenuItem
            // 
            货物查看和提货ToolStripMenuItem.Name = "货物查看和提货ToolStripMenuItem";
            货物查看和提货ToolStripMenuItem.Size = new Size(202, 35);
            货物查看和提货ToolStripMenuItem.Text = "货物查看和提货";
            货物查看和提货ToolStripMenuItem.Click += 货物查看和提货ToolStripMenuItem_Click;
            // 
            // 提货ToolStripMenuItem
            // 
            提货ToolStripMenuItem.Name = "提货ToolStripMenuItem";
            提货ToolStripMenuItem.Size = new Size(178, 35);
            提货ToolStripMenuItem.Text = "当前提货记录";
            提货ToolStripMenuItem.Click += 提货ToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("华文行楷", 13.8749981F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.Location = new Point(232, 203);
            label1.Name = "label1";
            label1.Size = new Size(350, 39);
            label1.TabIndex = 1;
            label1.Text = "欢迎登录提货系统！";
            // 
            // Company1
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Company1";
            Text = "提货方主页";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem 系统ToolStripMenuItem;
        private ToolStripMenuItem 帮助ToolStripMenuItem;
        private ToolStripMenuItem 退出ToolStripMenuItem;
        private ToolStripMenuItem 联系管理员ToolStripMenuItem;
        private ToolStripMenuItem 货物查看和提货ToolStripMenuItem;
        private ToolStripMenuItem 提货ToolStripMenuItem;
        private Label label1;
    }
}