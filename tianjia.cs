using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WSMS
{
    public partial class tianjia : Form
    {
        public tianjia()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            {
                string input = textBox4.Text;  // 获取 TextBox 中的输入内容
                int number = int.Parse(input);
                if (number > 1000) {
                    MessageBox.Show("添加失败,库存超量");
                }
                else
                {
                    Dao dao = new Dao();
                    string sql = $"insert into Cargo values('{textBox1.Text}','{textBox2.Text}','{textBox3.Text}',{textBox4.Text})";
                    int n = dao.Execute(sql);
                    if (n > 0 && number <= 1000)
                    {
                        MessageBox.Show("添加成功");
                    }
                    else
                    {
                        MessageBox.Show("添加失败,请查看库存是否超量或是信息不完整");
                    }
                }
                
                
                
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
            }
            else
            {
                MessageBox.Show("输入不允许为空");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }
    }
}
