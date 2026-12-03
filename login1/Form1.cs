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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
         
          /*  if (textBox1.Text == "manger" && textBox2.Text == "000")
            {
                string name = textBox1.Text;
                this.Hide();
                School AB = new School(name); 
                AB.Show();
            }
            else if (textBox1.Text == "employee" && textBox2.Text == "123") {
                this.Hide();
                Employee Eb = new Employee();
                Eb.Show();
            }



            else
               MessageBox.Show("no");*/

          

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cyberButton1_Click(object sender, EventArgs e)
        {

        }

        private void iconButton6_Click(object sender, EventArgs e)
        {

        }

        private void cyberButton1_Click_1(object sender, EventArgs e)
        {
           

        }

        private void cyberTextBox2_Load(object sender, EventArgs e)
        {

        }

        private void cyberTextBox1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void iconButton5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void iconButton6_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void bigLabel3_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void cyberTextBox1_Load_1(object sender, EventArgs e)
        {

        }

        private void cyberTextBox2_Load_1(object sender, EventArgs e)
        {

        }

        private void cyberButton1_Click_2(object sender, EventArgs e)
        {
           /* if (cyberTextBox1.TextButton == "manger" && cyberTextBox2.TextButton == "000")
            {
                string name = cyberTextBox1.TextButton;
                this.Hide();
                School AB = new School(name);
                AB.Show();
            }
            else if (cyberTextBox1.TextButton == "em" && cyberTextBox2.TextButton == "123")
            {
                this.Hide();
                Employee Eb = new Employee();
                Eb.Show();
            }



            else
                MessageBox.Show("no");*/

        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel2_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click_2(object sender, EventArgs e)
        {

        }

        private void cyberButton1_Click_3(object sender, EventArgs e)
        {
            if (cyberTextBox1.TextButton == "manger" && cyberTextBox2.TextButton == "000")
            {
                // string name = cyberTextBox1.TextButton;
                   this.Hide();
                Dashboard AB = new Dashboard();
                AB.Show();
            }
            else if (cyberTextBox1.TextButton == "em" && cyberTextBox2.TextButton == "123")
            {
              this.Hide();
                Employee Eb = new Employee();
                Eb.Show();
            }



            else
                MessageBox.Show("no");
        }

        private void cyberTextBox1_Load_2(object sender, EventArgs e)
        {

        }

        private void cyberTextBox2_Load_2(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();    // x ذاك عشان يغلق البرنامج نهاءي عندما نغمز علي علامه 
        }
    }
}
