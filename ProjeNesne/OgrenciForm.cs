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
                txtMiktar.Enabled = true;
                txtMiktar.Focus(); // 
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void btnOdulRehberi_Click(object sender, EventArgs e)
        {
            string mesaj = "🌱 Kampüs Sıfır Atık - Puan & Ödül Rehberi\n\n" +
                   "• 10 Puan = 1 TL değerindedir.\n" +
                   "• Biriken puanlarınızla TEMA fidan bağışı, yemekhane indirimi veya kütüphane kahve kuponu alabilirsiniz.\n\n" +
                   "ℹ️ Not: Bakiyeniz 200 TL (2000 Puan) barajını aştığında Öğrenci İşleri birimine başvurarak talebinizi iletebilirsiniz.";

            MessageBox.Show(mesaj, "Ödül & Bağış Bilgilendirmesi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtMiktar_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbAtikTuru_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

