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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cyberGroupBox2_Load(object sender, EventArgs e)
        {

        }

        private void cyberButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fdgv AB = new Fdgv();
            AB.Show();
        }

        private void iconPictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox19_Click(object sender, EventArgs e)
        {

        }

        private void cyberGroupBox1_Load(object sender, EventArgs e)
        {

        }

        private void moonLabel2_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void cyberButton3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Employee Eb = new Employee();
            Eb.Show();
        }

        private void cyberButton5_Click(object sender, EventArgs e)
        {
           
            this.Hide();
            Attendance Eb = new Attendance();
            Eb.Show();
        }

        private void cyberButton4_Click(object sender, EventArgs e)
        {

            this.Hide();
            Classes Eb = new Classes();
            Eb.Show();
        }

        private void cyberButton6_Click(object sender, EventArgs e)
        {

            this.Hide();
            Subjects Eb = new Subjects();
            Eb.Show();
        }

        private void cyberButton7_Click(object sender, EventArgs e)
        {
            this.Hide();
            Grades Eb = new Grades();
            Eb.Show();
        }

        private void cyberButton2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dashboard Eb = new Dashboard();
            Eb.Show();
        }

        private void cyberButton9_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fees Eb = new Fees();
            Eb.Show();
        }

        private void cyberButton10_Click(object sender, EventArgs e)
        {
            this.Hide();
            Reports Eb = new Reports();
            Eb.Show();
        }

        private void cyberButton11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Users Eb = new Users();
            Eb.Show();
        }

        private void cyberButton8_Click(object sender, EventArgs e)
        {
            this.Hide();
            Settings Eb = new Settings();
            Eb.Show();
        }
    }
}
