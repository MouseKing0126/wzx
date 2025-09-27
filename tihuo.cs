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
    public partial class tihuo : Form
    {
        
        public tihuo()
        {
            InitializeComponent();
            Table();
        }
        public tihuo(string ID, string Name, string Number)
        {
            InitializeComponent();
            
           

            textBox4.Text = Number;
        }
        private void tihuo_Load(object sender, EventArgs e)
        {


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

        private void button1_Click(object sender, EventArgs e)
        {
            string id = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();//获取货号
            int Number = int.Parse(dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
            string input = textBox4.Text;  // 获取 TextBox 中的输入内容
            int number = int.Parse(input);
            
            if (Number < 1)
            {
                MessageBox.Show("库存不足，请联系管理员");
            }
            else
            {
                string sql = $"insert into Record ([uid],[cid],[number1],[datetime])values('{data.UID}','{id}','{number}',getdate());update Cargo set Number = Number-number where ID='{id}'";
                Dao dao = new Dao();
                if (dao.Execute(sql) > 1)
                {//执行两条语句
                    MessageBox.Show("sucsess");
                    Table();
                }
                else
                {
                    MessageBox.Show("error");
                }
            }
        }
    }
}
