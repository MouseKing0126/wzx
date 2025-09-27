using System.Data;
using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WSMS
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
           
        }
        

        private void label1_Click(object sender, EventArgs e)
        {
            SqlConnection objconnect = new SqlConnection("server=127.0.0.1;uid=sa;pwd=1234;database=WSMS");
            objconnect.Open();
            MessageBox.Show("你找到了一个隐藏彩蛋，耶");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text!=""&&textBox2.Text!="")
            {
                Login();
            }
            else
            {
                MessageBox.Show("输入为空，请重新输入");
            }
        }

        //登录方法，验证是否允许登录，允许返回真
        
        public void Login()
        { 
        //提货方
        if(radioButtonCompany.Checked == true)
            {
                Dao dao = new Dao();
                string sql = "select * from Company where ID = '"+textBox1.Text+"' and PassWord = '"+textBox2.Text+"'";
                IDataReader dc = dao.read(sql);
                if (dc.Read())
                {
                    data.UID = dc["ID"].ToString();
                    data.UNname = dc["Name"].ToString();
                    MessageBox.Show("登录成功");
                    Company1 company = new Company1();
                    this.Hide();
                    company.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("登录失败");
                    
                }
                dao.DaoClose();
                
            }
        //管理员
        else if (radioButtonManager.Checked == true)
            {
                Dao dao = new Dao();
                string sql = "select * from Manager where ID = '" + textBox1.Text + "' and Password = '" + textBox2.Text + "'";
                IDataReader dc = dao.read(sql);
                if (dc.Read())
                {
                    
                    Manager1 manager = new Manager1();
                    this.Hide();
                    manager.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("登录失败");
                    
                }
                dao.DaoClose();
            }
        else MessageBox.Show("单选框失效，请先选中");
            

        }
    }
}
