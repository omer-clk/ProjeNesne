namespace ProjeNesne
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txtSifre_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void btnTabGiris_Click(object sender, EventArgs e)
        {
            pnlGiris.Visible = true;
            pnlKayit.Visible = false;

            btnTabGiris.BackColor = Color.FromArgb(240, 244, 241);
            btnTabGiris.ForeColor = Color.FromArgb(46, 125, 50);

            btnTabKayit.BackColor = Color.White;
            btnTabKayit.ForeColor = Color.DimGray;
        }

        private void btnTabKayit_Click(object sender, EventArgs e)
        {
            pnlGiris.Visible = false;
            pnlKayit.Visible = true;

            btnTabKayit.BackColor = Color.FromArgb(240, 244, 241);
            btnTabKayit.ForeColor = Color.FromArgb(46, 125, 50);

            btnTabGiris.BackColor = Color.White;
            btnTabGiris.ForeColor = Color.DimGray;
        }

        private void btnNoKopyala_Click(object sender, EventArgs e)
        {
            txtKayitKullanici.Text = txtKayitOgrNo.Text.Trim();
        }

    }
}
