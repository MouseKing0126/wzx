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
    public partial class xiugai : Form
    {
        string id = "";
        public xiugai()
        {
            InitializeComponent();
        }
        public xiugai(string ID, string Name, string Producer, string Number)
        {
            InitializeComponent();
            id = textBox1.Text = ID;
            textBox2.Text = Name;
            textBox3.Text = Producer;
            textBox4.Text = Number;
        }

        private void xiugai_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = $"update Cargo set ID = '{textBox1.Text}',Name='{textBox2.Text}',Producer='{textBox3.Text}',Number={textBox4.Text} where ID='{id}'";
            Dao dao = new Dao();
            if (dao.Execute(sql)>0) 
            {
                MessageBox.Show("修改成功");
                this.Close();
                
            }
            

        }
    }
}
