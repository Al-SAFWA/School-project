using FontAwesome.Sharp;
using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
namespace login1
{
    public partial class Fdgv : Form
    {
        public Fdgv()
        {
            InitializeComponent();
        }
        DataTable tabel = new DataTable();
        private void Fdgv_Load(object sender, EventArgs e)
        {
            tabel.Columns.Add("id", typeof(int));
            tabel.Columns.Add("name", typeof(string));
            tabel.Columns.Add("class", typeof(int));
            tabel.Columns.Add("age", typeof(int));

            dataGridView1.DataSource = tabel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /* tabel.Rows.Add(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
             textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = string.Empty;
             dataGridView1.DataSource = tabel;*/
        }

        private void button2_Click(object sender, EventArgs e)
        {
            /*dataGridView1.CurrentRow.Cells[0].Value = textBox1.Text;
            dataGridView1.CurrentRow.Cells[1].Value = textBox2.Text;
            dataGridView1.CurrentRow.Cells[2].Value = textBox3.Text;
            dataGridView1.CurrentRow.Cells[3].Value = textBox4.Text;*/
        }

        private void button3_Click(object sender, EventArgs e)
        {
            /* if (!dataGridView1.CurrentRow.IsNewRow && dataGridView1.CurrentRow != null)
                 dataGridView1.Rows.Remove(dataGridView1.CurrentRow);*/
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            cyberTextBox2.Text = row.Cells["id"].Value?.ToString();
            cyberTextBox3.Text = row.Cells[1].Value?.ToString();
            cyberTextBox12.Text = row.Cells[2].Value?.ToString();
            cyberTextBox6.Text = row.Cells[3].Value?.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            /* for (int i = 0; i < dataGridView1.Rows.Count; i++)
             {

                 if (dataGridView1.Rows[i].Cells[0].Value?.ToString() == textBox5.Text)
                 {
                     textBox1.Text = dataGridView1.Rows[i].Cells[0].Value?.ToString();
                     textBox2.Text = dataGridView1.Rows[i].Cells[1].Value?.ToString();
                     textBox3.Text = dataGridView1.Rows[i].Cells[2].Value?.ToString();
                     textBox4.Text = dataGridView1.Rows[i].Cells[3].Value?.ToString();
                     return;
                 }
             }

             MessageBox.Show("Not Found");*/
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cyberTextBox1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cyberTextBox6_Load(object sender, EventArgs e)
        {

        }

        private void cyberTextBox5_Load(object sender, EventArgs e)
        {

        }

        private void cyberTextBox4_Load(object sender, EventArgs e)
        {

        }

        private void cyberTextBox3_Load(object sender, EventArgs e)
        {

        }

        private void cyberTextBox2_Load(object sender, EventArgs e)
        {

        }

        private void cyberButton6_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cyberButton1_Click_1(object sender, EventArgs e)
        {

        }

        private void dungeonLabel7_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void iconPictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void dungeonLabel18_Click(object sender, EventArgs e)
        {

        }

        private void cyberButton2_Click(object sender, EventArgs e)
        {
            tabel.Rows.Add(cyberTextBox2.TextButton, cyberTextBox3.TextButton, cyberTextBox12.TextButton, cyberTextBox6.TextButton);
            cyberTextBox2.TextButton = cyberTextBox3.TextButton = cyberTextBox12.TextButton = cyberTextBox6.TextButton = string.Empty;
            dataGridView1.DataSource = tabel;
        }

        private void cyberTextBox12_Load(object sender, EventArgs e)
        {

        }

        private void cyberTextBox6_Load_1(object sender, EventArgs e)
        {

        }

        private void cyberButton5_Click(object sender, EventArgs e)
        {

            dataGridView1.CurrentRow.Cells[0].Value = cyberTextBox2.TextButton;
            dataGridView1.CurrentRow.Cells[1].Value = cyberTextBox3.TextButton;
            dataGridView1.CurrentRow.Cells[2].Value = cyberTextBox12.TextButton;
            dataGridView1.CurrentRow.Cells[3].Value = cyberTextBox6.TextButton;
        }

        private void cyberButton4_Click(object sender, EventArgs e)
        {
            if (!dataGridView1.CurrentRow.IsNewRow && dataGridView1.CurrentRow != null)
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
        }

        private void iconPictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void cyberButton3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {

                if (dataGridView1.Rows[i].Cells[0].Value?.ToString() == cyberTextBox1.TextButton)
                {
                    Text = dataGridView1.Rows[i].Cells[0].Value?.ToString();
                    cyberTextBox2.TextButton = dataGridView1.Rows[i].Cells[0].Value?.ToString();
                    cyberTextBox3.TextButton = dataGridView1.Rows[i].Cells[1].Value?.ToString();
                    cyberTextBox12.TextButton = dataGridView1.Rows[i].Cells[2].Value?.ToString();
                    cyberTextBox6.TextButton = dataGridView1.Rows[i].Cells[3].Value?.ToString();
                    return;
                }
            }

            MessageBox.Show("Not Found");
        }

        private void cyberButton7_Click(object sender, EventArgs e)
        {

            this.Hide();
            Dashboard Eb = new Dashboard();
            Eb.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cyberButton2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Dashboard Eb = new Dashboard();
            Eb.Show();
        }

        private void cyberButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Fdgv AB = new Fdgv();
            AB.Show();
        }

        private void cyberButton3_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Employee Eb = new Employee();
            Eb.Show();
        }

        private void cyberButton5_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Attendance Eb = new Attendance();
            Eb.Show();
        }

        private void cyberButton4_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Classes Eb = new Classes();
            Eb.Show();
        }

        private void cyberButton6_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Subjects Eb = new Subjects();
            Eb.Show();
        }

        private void cyberButton7_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Grades Eb = new Grades();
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

        private void Display()
        {
            using (SqlConnectionconn = new SqlConnection(connString))
            {
                string query = "SELECT* FROM Students";

                SqlDataAdepter adapter = new SqlDataAdepter(query, conn);

                DataTable dt = new DataTable();

                adapter.fill(dt);

                dgvStudents.DataSource = dt;

            }
        }



        private void cyberButton19_Click(object sender, EventArgs e)
        {
            using (SqlConnectionconn = new SqlConnection(connString))
            {
                string query = "INSERT INTO Students VALUES(@ID,@Name,@Age,@Email,@Class)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Paramenters.AddWithValue("@ID", int.Parse(txtID.Text));
                cmd.Paramenters.AddWithValue("@Name", txtName.Text);
                cmd.Paramenters.AddWithValue("@Age", int.Parse(txtAge.Text));
                cmd.Paramenters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Paramenters.AddWithValue("@Email", txtEmail.Text);

                Conn.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("تمت إضافة الطالب بنجاح");
            ClearFields();
            DisplayData();

        }

        private void cyberButton13_Click(object sender, EventArgs e)
        {
            DisplayData();
        }

        private void cyberButton18_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("يرجى تحديد رقم الطالب المراد تعديله أولاً!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "UPDATE Students SET StudentName=@Name, Age=@Age, Phone=@Phone, Email=@Email WHERE StudentID=@ID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text));
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery(); conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("تم تعديل بيانات الطالب بنجاح!");
                    DisplayData();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("لم يتم العثور على طالب بهذا الرقم!");
                }
            }
        }
    }
}
