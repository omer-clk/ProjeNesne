using Proje.Kullanicilar;

namespace ProjeNesne
{
    // Puanla ödül alma ve alınan kuponları görüntüleme penceresi. Tasarım ekranı yok, kontroller kodla ekleniyor.
    public class OdulForm : Form
    {
        private OgrenciClass aktifOgrenci;
        private ListBox lstOduller = new ListBox();
        private Label lblPuan = new Label();
        private Label lblAciklama = new Label();
        private Button btnKullan = new Button();
        private Button btnKapat = new Button();
        private DataGridView dgvKuponlar = new DataGridView();
        private Label lblBosKupon = new Label();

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
            KuponlariDoldur();
        }

        private void TasarimiDuzenle()
        {
            Tema.IkonUygula(this);
            Text = "Ödül Al & Kuponlarım";
            ClientSize = new Size(500, 540);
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
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Text = "Puanını ödüle çevir";
            Controls.Add(lblBaslik);

            lblPuan.AutoSize = true;
            lblPuan.Font = Tema.MetinKalin;
            lblPuan.ForeColor = Tema.Yesil;
            lblPuan.Location = new Point(22, 46);
            Controls.Add(lblPuan);

            lstOduller.BorderStyle = BorderStyle.FixedSingle;
            lstOduller.Font = Tema.Orta;
            lstOduller.IntegralHeight = false;
            lstOduller.Location = new Point(20, 74);
            lstOduller.Size = new Size(460, 132);
            lstOduller.SelectedIndexChanged += lstOduller_SelectedIndexChanged;
            Controls.Add(lstOduller);

            lblAciklama.Font = Tema.Metin;
            lblAciklama.ForeColor = Tema.GriYazi;
            lblAciklama.Location = new Point(20, 214);
            lblAciklama.Size = new Size(460, 36);
            Controls.Add(lblAciklama);

            btnKullan.Location = new Point(20, 256);
            btnKullan.Size = new Size(225, 40);
            btnKullan.Text = "Ödülü Kullan";
            Tema.ButonStili(btnKullan, Tema.Yesil);
            btnKullan.Click += btnKullan_Click;
            Controls.Add(btnKullan);

            btnKapat.Location = new Point(255, 256);
            btnKapat.Size = new Size(225, 40);
            btnKapat.Text = "Kapat";
            Tema.ButonStili(btnKapat, Tema.GriYazi);
            btnKapat.Click += btnKapat_Click;
            Controls.Add(btnKapat);

            Panel cizgi = new Panel();
            cizgi.BackColor = Tema.Kenarlik;
            cizgi.Location = new Point(20, 312);
            cizgi.Size = new Size(460, 1);
            Controls.Add(cizgi);

            Label lblKuponBaslik = new Label();
            lblKuponBaslik.AutoSize = true;
            lblKuponBaslik.Font = Tema.AltBaslik;
            lblKuponBaslik.ForeColor = Tema.KoyuYazi;
            lblKuponBaslik.Location = new Point(20, 324);
            lblKuponBaslik.Text = "Aldığım Kuponlar";
            Controls.Add(lblKuponBaslik);

            dgvKuponlar.AllowUserToAddRows = false;
            dgvKuponlar.AllowUserToDeleteRows = false;
            dgvKuponlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKuponlar.BackgroundColor = Color.White;
            dgvKuponlar.BorderStyle = BorderStyle.FixedSingle;
            dgvKuponlar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvKuponlar.EnableHeadersVisualStyles = false;
            dgvKuponlar.Location = new Point(20, 352);
            dgvKuponlar.MultiSelect = false;
            dgvKuponlar.ReadOnly = true;
            dgvKuponlar.RowHeadersVisible = false;
            dgvKuponlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKuponlar.Size = new Size(460, 168);

            DataGridViewTextBoxColumn colTarih = new DataGridViewTextBoxColumn { HeaderText = "Tarih", FillWeight = 95 };
            DataGridViewTextBoxColumn colOdul = new DataGridViewTextBoxColumn { HeaderText = "Ödül", FillWeight = 140 };
            DataGridViewTextBoxColumn colPuan = new DataGridViewTextBoxColumn { HeaderText = "Puan", FillWeight = 55 };
            DataGridViewTextBoxColumn colKod = new DataGridViewTextBoxColumn { HeaderText = "Kupon Kodu", FillWeight = 85 };
            dgvKuponlar.Columns.AddRange(new DataGridViewColumn[] { colTarih, colOdul, colPuan, colKod });

            Tema.TabloStili(dgvKuponlar);
            Controls.Add(dgvKuponlar);

            lblBosKupon.AutoSize = false;
            lblBosKupon.BackColor = Color.White;
            lblBosKupon.ForeColor = Tema.GriYazi;
            lblBosKupon.Font = Tema.Metin;
            lblBosKupon.TextAlign = ContentAlignment.MiddleCenter;
            lblBosKupon.Location = new Point(20, 62);
            lblBosKupon.Size = new Size(dgvKuponlar.Width - 40, 44);
            lblBosKupon.Text = "Henüz alınmış kuponunuz bulunmuyor.";
            dgvKuponlar.Controls.Add(lblBosKupon);
        }

        private void PuanGuncelle()
        {
            lblPuan.Text = "Mevcut puanınız: " + aktifOgrenci.MevcutPuan + " P";
        }

        private void KuponlariDoldur()
        {
            dgvKuponlar.Rows.Clear();
            lblBosKupon.Visible = aktifOgrenci.AlinanOduller.Count == 0;

            for (int i = aktifOgrenci.AlinanOduller.Count - 1; i >= 0; i--)
            {
                AlinanOdulClass kayit = aktifOgrenci.AlinanOduller[i];
                dgvKuponlar.Rows.Add(
                    kayit.AlinmaTarihi.ToString("dd.MM.yyyy HH:mm"),
                    kayit.OdulAdi,
                    kayit.HarcananPuan + " P",
                    kayit.KuponKodu);
            }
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
                AlinanOdulClass alinan = aktifOgrenci.OdulAl(odul); // puan yetmezse sınıf hata fırlatıyor
                PuanGuncelle();
                KuponlariDoldur();
                MessageBox.Show(odul.OdulAdi + " alındı.\nKupon kodunuz: " + alinan.KuponKodu, "Ödül", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
