using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WSMS
{
    public partial class guanli : Form
    {
        public guanli()
        {
            InitializeComponent();
            

        }

        private void guanli_Load(object sender, EventArgs e)
        {
            Table();
            CheckStock();

            string ID = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();//获取书号
            label2.Text = ID + dataGridView1.SelectedRows[0].Cells[1].Value.ToString();

        }
        public void Table()
        {
            dataGridView1.Rows.Clear();//清空旧数据
            Dao dao = new Dao();
            string sql = "select * from Cargo";
            IDataReader dc = dao.read(sql);
            while (dc.Read())
            {
                dataGridView1.Rows.Add(dc[0].ToString(), dc[1].ToString(), dc[2].ToString(), dc[3].ToString());
            }
            dc.Close();
            dao.DaoClose();
        }
        
        //根据货号显示数据
        public void TableID()
        {
            dataGridView1.Rows.Clear();//清空旧数据
            Dao dao = new Dao();
            string sql = $"select * from Cargo where ID='{textBox1.Text}'";
            IDataReader dc = dao.read(sql);
            while (dc.Read())
            {
                dataGridView1.Rows.Add(dc[0].ToString(), dc[1].ToString(), dc[2].ToString(), dc[3].ToString());
            }
            dc.Close();
            dao.DaoClose();
        }
        public void CheckStock()
        {
            Dao dao = new Dao();
            string sql = "select * from Cargo";  // 查询所有货物
            IDataReader dc = dao.read(sql);

            while (dc.Read())
            {
                int stock = Convert.ToInt32(dc[3].ToString()); // 假设库存字段是第3列，索引为2
                if (stock < 2)
                {
                    MessageBox.Show($"货物 {dc[0].ToString()}{dc[1].ToString()} 库存不足，请及时补充", "库存不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    
                }

            }

            dc.Close();
            dao.DaoClose();
        }
        //根据货名显示数据
        public void TableName()
        {
            dataGridView1.Rows.Clear();//清空旧数据
            Dao dao = new Dao();
            string sql = $"select * from Cargo where Name like '%{textBox2.Text}%'";
            IDataReader dc = dao.read(sql);
            while (dc.Read())
            {
                dataGridView1.Rows.Add(dc[0].ToString(), dc[1].ToString(), dc[2].ToString(), dc[3].ToString());
            }
            dc.Close();
            dao.DaoClose();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            tianjia tj = new tianjia();

            tj.ShowDialog();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string ID = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();//获取书号
                label2.Text = ID + dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                DialogResult dr = MessageBox.Show("确认删除？", "信息提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    string sql = $"delete from Cargo where ID = '{ID}'";
                    Dao dao = new Dao();
                    if (dao.Execute(sql) > 0)
                    {
                        MessageBox.Show("删除成功");
                    }
                    dao.DaoClose();

                }
            }
            catch
            {
                MessageBox.Show("请先选择要删除的库存记录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            string ID = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();//获取书号
            label2.Text = ID + dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string ID = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                string Name = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                string Producer = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                string Number = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                xiugai xg1 = new xiugai(ID, Name, Producer, Number);
                xg1.ShowDialog();
                Table();
            }
            catch
            {
                MessageBox.Show("error");
            }
            xiugai xg = new xiugai();
            xg.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TableID();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TableName();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Table();
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
