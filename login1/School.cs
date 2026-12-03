using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login1
{
    public partial class School : Form
    {
        private string name;
        public School(string na)
        {
            InitializeComponent();
            name = na;
        }

        private void School_Load(object sender, EventArgs e)
        {
            label1.Text = name;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 od = new Form1();
            od.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fdgv bs = new Fdgv();
            bs.Show();
        }
    }
}
