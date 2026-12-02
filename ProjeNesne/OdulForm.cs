using Proje.Kullanicilar;

namespace ProjeNesne
{
    // Puanla ödül alma penceresi. Tasarım ekranı yok, bütün kontroller kodla ekleniyor.
    public class OdulForm : Form
    {
        private OgrenciClass aktifOgrenci;
        private ListBox lstOduller = new ListBox();
        private Label lblPuan = new Label();
        private Label lblAciklama = new Label();
        private Button btnKullan = new Button();
        private Button btnKapat = new Button();

        public OdulForm(OgrenciClass ogrenci)
        {
            aktifOgrenci = ogrenci;
            TasarimiDuzenle();

            lstOduller.Items.Add(new OdulClass("Kütüphane Kahve Kuponu", 100, "Kütüphane kafeteryasında geçerli bir kahve."));
            lstOduller.Items.Add(new OdulClass("Yemekhane %20 İndirim", 250, "Bir öğün için yemekhanede %20 indirim."));
            lstOduller.Items.Add(new OdulClass("TEMA Fidan Bağışı", 500, "Adınıza TEMA Vakfı'na bir fidan bağışlanır."));
            lstOduller.Items.Add(new OdulClass("Kırtasiye Hediye Çeki", 1000, "Kampüs kırtasiyesinde 100 TL'lik alışveriş."));
            lstOduller.SelectedIndex = 0;

            PuanGuncelle();
        }

        private void TasarimiDuzenle()
        {
            Text = "Ödül Al";
            ClientSize = new Size(420, 370);
            BackColor = Color.White;
            Font = Tema.Metin;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Label lblBaslik = new Label();
            lblBaslik.AutoSize = true;
            lblBaslik.Font = Tema.Baslik;
            lblBaslik.ForeColor = Tema.KoyuYazi;
            lblBaslik.Location = new Point(18, 16);
            lblBaslik.Text = "Puanını ödüle çevir";
            Controls.Add(lblBaslik);

            lblPuan.AutoSize = true;
            lblPuan.Font = Tema.MetinKalin;
            lblPuan.ForeColor = Tema.Yesil;
            lblPuan.Location = new Point(20, 50);
            Controls.Add(lblPuan);

            lstOduller.BorderStyle = BorderStyle.FixedSingle;
            lstOduller.Font = new Font("Segoe UI", 10F);
            lstOduller.IntegralHeight = false;
            lstOduller.Location = new Point(20, 80);
            lstOduller.Size = new Size(380, 160);
            lstOduller.SelectedIndexChanged += lstOduller_SelectedIndexChanged;
            Controls.Add(lstOduller);

            lblAciklama.Font = Tema.Metin;
            lblAciklama.ForeColor = Tema.GriYazi;
            lblAciklama.Location = new Point(20, 250);
            lblAciklama.Size = new Size(380, 40);
            Controls.Add(lblAciklama);

            btnKullan.Location = new Point(20, 305);
            btnKullan.Size = new Size(185, 42);
            btnKullan.Text = "Ödülü Kullan";
            Tema.ButonStili(btnKullan, Tema.Yesil);
            btnKullan.Click += btnKullan_Click;
            Controls.Add(btnKullan);

            btnKapat.Location = new Point(215, 305);
            btnKapat.Size = new Size(185, 42);
            btnKapat.Text = "Kapat";
            Tema.ButonStili(btnKapat, Tema.GriYazi);
            btnKapat.Click += btnKapat_Click;
            Controls.Add(btnKapat);
        }

        private void PuanGuncelle()
        {
            lblPuan.Text = "Mevcut puanınız: " + aktifOgrenci.MevcutPuan + " P";
        }

        private void lstOduller_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstOduller.SelectedItem is OdulClass odul)
            {
                lblAciklama.Text = odul.Aciklama;
            }
        }

        private void btnKullan_Click(object? sender, EventArgs e)
        {
            if (lstOduller.SelectedItem is not OdulClass odul)
            {
                return;
            }

            DialogResult cevap = MessageBox.Show(odul.OdulAdi + " için " + odul.GerekliPuan + " puan harcanacak. Onaylıyor musunuz?", "Ödül", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                aktifOgrenci.PuanHarca(odul.GerekliPuan); // puan yetmezse sınıf hata fırlatıyor
                string kuponKodu = "KSA-" + new Random().Next(100000, 999999);
                MessageBox.Show(odul.OdulAdi + " alındı.\nKupon kodunuz: " + kuponKodu, "Ödül", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PuanGuncelle();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Yetersiz Puan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKapat_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
