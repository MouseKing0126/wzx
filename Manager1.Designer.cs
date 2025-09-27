namespace WSMS
{
    partial class Manager1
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
            货物管理ToolStripMenuItem = new ToolStripMenuItem();
            帮助ToolStripMenuItem = new ToolStripMenuItem();
            记录查询ToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 系统ToolStripMenuItem, 货物管理ToolStripMenuItem, 记录查询ToolStripMenuItem, 帮助ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1053, 39);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 系统ToolStripMenuItem
            // 
            系统ToolStripMenuItem.Name = "系统ToolStripMenuItem";
            系统ToolStripMenuItem.Size = new Size(82, 35);
            系统ToolStripMenuItem.Text = "系统";
            // 
            // 货物管理ToolStripMenuItem
            // 
            货物管理ToolStripMenuItem.Name = "货物管理ToolStripMenuItem";
            货物管理ToolStripMenuItem.Size = new Size(130, 35);
            货物管理ToolStripMenuItem.Text = "货物管理";
            货物管理ToolStripMenuItem.Click += 货物管理ToolStripMenuItem_Click;
            // 
            // 帮助ToolStripMenuItem
            // 
            帮助ToolStripMenuItem.Name = "帮助ToolStripMenuItem";
            帮助ToolStripMenuItem.Size = new Size(82, 35);
            帮助ToolStripMenuItem.Text = "帮助";
            // 
            // 记录查询ToolStripMenuItem
            // 
            记录查询ToolStripMenuItem.Name = "记录查询ToolStripMenuItem";
            记录查询ToolStripMenuItem.Size = new Size(178, 35);
            记录查询ToolStripMenuItem.Text = "记录视图查询";
            记录查询ToolStripMenuItem.Click += 记录查询ToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("黑体", 18F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.Location = new Point(23, 206);
            label1.Name = "label1";
            label1.Size = new Size(1012, 48);
            label1.TabIndex = 1;
            label1.Text = "欢迎管理员登录系统！Ciallo～(∠・ω< )⌒☆";
            label1.Click += label1_Click;
            // 
            // Manager1
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 493);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Manager1";
            Text = "管理员主页";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem 系统ToolStripMenuItem;
        private ToolStripMenuItem 货物管理ToolStripMenuItem;
        private ToolStripMenuItem 帮助ToolStripMenuItem;
        private Label label1;
        private ToolStripMenuItem 记录查询ToolStripMenuItem;
    }
}