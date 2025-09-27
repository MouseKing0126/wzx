namespace WSMS
{
    partial class mrecord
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
            dataGridView1 = new DataGridView();
            Column0 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column0, Column7, Column1, Column2, Column3, Column4, Column6 });
            dataGridView1.Dock = DockStyle.Left;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1389, 879);
            dataGridView1.TabIndex = 1;
            // 
            // Column0
            // 
            Column0.HeaderText = "编号";
            Column0.MinimumWidth = 25;
            Column0.Name = "Column0";
            Column0.Width = 80;
            // 
            // Column7
            // 
            Column7.HeaderText = "提货商编号";
            Column7.MinimumWidth = 10;
            Column7.Name = "Column7";
            Column7.Width = 150;
            // 
            // Column1
            // 
            Column1.FillWeight = 104.967949F;
            Column1.HeaderText = "货号";
            Column1.MinimumWidth = 25;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.FillWeight = 104.967949F;
            Column2.HeaderText = "货名";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            Column2.Width = 228;
            // 
            // Column3
            // 
            Column3.FillWeight = 104.967949F;
            Column3.HeaderText = "生产商";
            Column3.MinimumWidth = 10;
            Column3.Name = "Column3";
            Column3.Width = 228;
            // 
            // Column4
            // 
            Column4.FillWeight = 104.967949F;
            Column4.HeaderText = "数量";
            Column4.MinimumWidth = 10;
            Column4.Name = "Column4";
            Column4.Width = 200;
            // 
            // Column6
            // 
            Column6.FillWeight = 104.967949F;
            Column6.HeaderText = "日期";
            Column6.MaxInputLength = 327670;
            Column6.MinimumWidth = 10;
            Column6.Name = "Column6";
            Column6.Width = 350;
            // 
            // mrecord
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1390, 879);
            Controls.Add(dataGridView1);
            Name = "mrecord";
            Text = "提货记录";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column0;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column6;
    }
}