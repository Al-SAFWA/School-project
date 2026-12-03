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
    public partial class Dgv : Form
    {
        public Dgv()
        {
            InitializeComponent();
        }
        DataTable tabel = new DataTable();
        private void button1_Click(object sender, EventArgs e)
        {
            tabel.Rows.Add(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
            textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = string.Empty;
            dataGridView1.DataSource = tabel;
        }

        private void Dgv_Load(object sender, EventArgs e)
        {
            tabel.Columns.Add("id", typeof(int));
            tabel.Columns.Add("name", typeof(string));
            tabel.Columns.Add("class", typeof(int));
            tabel.Columns.Add("age", typeof(int));
            //tabel.Rows.Add()
            dataGridView1.DataSource = tabel;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.CurrentRow.Cells[0].Value = textBox1.Text;
            dataGridView1.CurrentRow.Cells[1].Value = textBox2.Text;
            dataGridView1.CurrentRow.Cells[2].Value = textBox3.Text;
            dataGridView1.CurrentRow.Cells[3].Value = textBox4.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!dataGridView1.CurrentRow.IsNewRow && dataGridView1.CurrentRow != null)
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            textBox1.Text = row.Cells["id"].Value?.ToString();
            textBox2.Text = row.Cells[1].Value?.ToString();
            textBox3.Text = row.Cells[2].Value?.ToString();
            textBox4.Text = row.Cells[3].Value?.ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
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

            MessageBox.Show("Not Found");

        }
    }
}
