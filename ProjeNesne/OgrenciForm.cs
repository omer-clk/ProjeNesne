using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjeNesne
{
    public partial class OgrenciForm : Form
    {
        public OgrenciForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 giris = new Form1();
            giris.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void rbBirim_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAdet.Checked || rbKg.Checked)
            {
                textBox1.Enabled = true;
                textBox1.Focus(); // 
            }
        }
    }
}
