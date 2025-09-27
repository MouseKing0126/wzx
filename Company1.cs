using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WSMS
{
    public partial class Company1 : Form
    {
        public Company1()
        {
            InitializeComponent();
        }

        private void 货物查看和提货ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            chakan ck = new chakan();
            ck.Show();

        }

        private void 提货ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jilu jl = new jilu();
            jl.ShowDialog();
        }
    }
}
