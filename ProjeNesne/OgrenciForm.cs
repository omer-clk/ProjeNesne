using Proje.Kullanicilar;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ProjeNesne
{
    public partial class OgrenciForm : Form
    {
        private OgrenciClass aktifOgrenci; // giriş yapan öğrenci
        private Label lblBosGecmis = new Label(); // tablo boşken görünen yazı, TasarimiDuzenle içinde ekleniyor
        private Button btnOdulAl = new Button();  // bu ikisi sol menüde, TasarimiDuzenle içinde ekleniyor
        private Button btnCevreRaporu = new Button();

        public OgrenciForm(OgrenciClass ogrenci)
        {
            InitializeComponent();
            aktifOgrenci = ogrenci;

            // listeye atık türü nesneleri ekleniyor, ekranda ToString'den gelen Ad görünüyor
            cmbAtikTuru.Items.AddRange(new object[] { new PlastikAtik(), new KagitAtik(), new CamAtik(), new MetalAtik(), new PilAtik(), new ElektronikAtik() });
            cmbNokta.Items.AddRange(new object[] { "Geri Dönüşüm Merkezi", "Merkezi Kütüphane", "Yemekhane Girişi", "Mühendislik Fakültesi" });

            txtMiktar.Enabled = false; // birim seçilmeden miktar girilemesin

            TasarimiDuzenle();

            BilgileriGuncelle();
            GecmisiDoldur();
        }

        // Tasarım ekranından eklenmeyen parçalar burada kodla ekleniyor
        private void TasarimiDuzenle()
        {
            Tema.IkonUygula(this);
            // sol menüye ve kartlara yer açmak için form büyütüldü, alttaki kontroller 80 piksel aşağı alındı
            ClientSize = new Size(830 + Tema.MenuGenislik, 600);
            panelTalepKarti.Top += 80;
            lblGecmisBaslik.Top += 80;
            dgvGecmis.Top += 80;

            // puan, CO2 ve su yazıları üst şeritten çıkıp özet kartlarına taşınıyor
            Tema.KartOlustur(this, "Toplam Puan", Tema.Yesil, 20, lblPuan);
            Tema.KartOlustur(this, "Engellenen CO₂", Tema.Yesil, 287, lblCo2);
            Tema.KartOlustur(this, "Kurtarılan Su", Tema.Yesil, 554, lblSu);

            // üst şeritte başlık ve altında açıklama
            lblKullaniciAd.Font = Tema.Baslik;
            lblKullaniciAd.ForeColor = Tema.KoyuYazi;
            lblKullaniciAd.Location = new Point(20, 9);
            Label lblAciklama = new Label();
            lblAciklama.AutoSize = true;
            lblAciklama.Font = Tema.Metin;
            lblAciklama.ForeColor = Tema.GriYazi;
            lblAciklama.Location = new Point(22, 38);
            lblAciklama.Text = "Atık teslim talebi oluşturabilir, eski taleplerinizi takip edebilirsiniz.";
            panelHeader.Controls.Add(lblAciklama);

            // sol menü: çıkış ve ödül rehberi butonları üst şeritten menüye taşınıyor
            Tema.MenuIcinKaydir(this);
            // RolGetir her kullanıcı tipinde farklı yazı döndürüyor (override)
            Panel menu = Tema.SolMenuOlustur(this, aktifOgrenci.AdSoyad, aktifOgrenci.RolGetir() + " - No: " + aktifOgrenci.OgrenciNo + "\n" + aktifOgrenci.Bolum, btnCikis);
            Tema.MenuButonu(menu, new Button(), "Panelim", 170, true);
            Tema.MenuButonu(menu, btnOdulAl, "Ödül Al", 210, false);
            Tema.MenuButonu(menu, btnCevreRaporu, "Çevre Raporum", 250, false);
            Tema.MenuButonu(menu, btnOdulRehberi, "Ödül Rehberi", 290, false);
            btnOdulAl.Click += btnOdulAl_Click;
            btnCevreRaporu.Click += btnCevreRaporu_Click;

            // talep kartı
            Tema.KartYap(panelTalepKarti);
            lblTalepBaslik.Font = Tema.AltBaslik;
            lblGecmisBaslik.Font = Tema.AltBaslik;
            lblTahminiPuan.Top = 240;
            btnTalepOlustur.Top = 268;
            Tema.ButonStili(btnTalepOlustur, Tema.Yesil);
            Label lblNot = new Label();
            lblNot.Font = Tema.Kucuk;
            lblNot.ForeColor = Tema.GriYazi;
            lblNot.Location = new Point(15, 322);
            lblNot.Size = new Size(230, 50);
            lblNot.Text = "Talebiniz görevli tarafından onaylandıktan sonra puanınız hesabınıza eklenir.";
            panelTalepKarti.Controls.Add(lblNot);
            TahminiPuanGuncelle();

            Tema.TabloStili(dgvGecmis);
            Tema.DurumEtiketiEkle(dgvGecmis, 4); // 4 = durum sütunu
            colTarih.FillWeight = 125;
            colPuanGrid.FillWeight = 65;
            colDurum.FillWeight = 110;
            dgvGecmis.DefaultCellStyle.SelectionBackColor = Color.White; // geçmiş tablosunda seçim yapılmadığı için seçili satır renklenmesin
            Tema.OdakRengiEkle(panelTalepKarti);

            // tablo boşken ortasında görünen yazı
            lblBosGecmis.AutoSize = false;
            lblBosGecmis.BackColor = Color.White;
            lblBosGecmis.ForeColor = Tema.GriYazi;
            lblBosGecmis.Font = Tema.Metin;
            lblBosGecmis.TextAlign = ContentAlignment.MiddleCenter;
            lblBosGecmis.Location = new Point(20, 120);
            lblBosGecmis.Size = new Size(dgvGecmis.Width - 40, 60);
            lblBosGecmis.Text = "Henüz teslimatınız yok.\nSoldaki formdan ilk talebinizi oluşturabilirsiniz.";
            dgvGecmis.Controls.Add(lblBosGecmis); // tablonun içine eklendiği için konumu tabloya göre
        }

        // Üstteki isim, puan, CO2 ve su yazıları
        private void BilgileriGuncelle()
        {
            lblKullaniciAd.Text = "Hoş Geldiniz, " + aktifOgrenci.AdSoyad;
            lblCo2.Text = aktifOgrenci.EngellenenCo2.ToString("0.0") + " kg";
            lblSu.Text = aktifOgrenci.KurtarilanSu.ToString("0.0") + " L";
            lblPuan.Text = aktifOgrenci.MevcutPuan.ToString();
        }

        // Sadece bu öğrenciye ait talepler tabloya yazılıyor (en yeni talep en üstte)
        private void GecmisiDoldur()
        {
            dgvGecmis.Rows.Clear();
            lblBosGecmis.Visible = true;
            for (int i = Form1.Talepler.Count - 1; i >= 0; i--)
            {
                AtikTalebiClass t = Form1.Talepler[i];
                if (!t.OgrenciKullaniciAdi.Equals(aktifOgrenci.KullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                lblBosGecmis.Visible = false;

                // durum sütununun rengini Tema.DurumEtiketiEkle çiziyor
                dgvGecmis.Rows.Add(
                    t.TalepTarihi.ToString("dd.MM.yyyy HH:mm"),
                    t.AtikTipi,
                    t.Miktar.ToString("0.##") + " " + t.Birim,
                    t.KazanilicakPuan,
                    t.DurumMetni);
            }
        }

        private BirimEnum SeciliBirim()
        {
            return rbKg.Checked ? BirimEnum.Kg : BirimEnum.Adet;
        }

        // Hem nokta (1.5) hem virgül (1,5) girişini binlik ayraç hatasına düşmeden çözümler
        private static bool MiktarCozumle(string giris, out double miktar)
        {
            miktar = 0;
            if (string.IsNullOrWhiteSpace(giris))
            {
                return false;
            }

            string duzenli = giris.Trim().Replace(',', '.');
            return double.TryParse(
                duzenli,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out miktar) && !double.IsNaN(miktar) && !double.IsInfinity(miktar);
        }

        // puan hesabı atık türünün kendi sınıfında (AtikTurleri.cs)
        private void TahminiPuanGuncelle()
        {
            int puan = 0;
            if (cmbAtikTuru.SelectedItem is AtikTuruClass tur
                && (rbAdet.Checked || rbKg.Checked)
                && MiktarCozumle(txtMiktar.Text, out double miktar)
                && miktar > 0)
            {
                try
                {
                    puan = tur.PuanHesapla(miktar, SeciliBirim());
                }
                catch (ArgumentException)
                {
                    puan = 0;
                }
            }
            lblTahminiPuan.Text = "Tahmini Kazanım: " + puan + " P";
        }

        private void rbBirim_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAdet.Checked || rbKg.Checked)
            {
                txtMiktar.Enabled = true;
                txtMiktar.PlaceholderText = rbAdet.Checked ? "Örn: 5 (tam sayı)" : "Örn: 2,5";
                txtMiktar.Focus();
            }
            TahminiPuanGuncelle();
        }

        private void txtMiktar_TextChanged(object sender, EventArgs e)
        {
            TahminiPuanGuncelle();
        }

        private void cmbAtikTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            TahminiPuanGuncelle();
        }

        private void btnTalepOlustur_Click(object sender, EventArgs e)
        {
            if (cmbAtikTuru.SelectedItem is not AtikTuruClass tur)
            {
                MessageBox.Show("Lütfen atık türü seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!rbAdet.Checked && !rbKg.Checked)
            {
                MessageBox.Show("Lütfen birim (Adet/Kg) seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!MiktarCozumle(txtMiktar.Text, out double miktar))
            {
                MessageBox.Show("Geçerli bir sayısal miktar giriniz (Örn: 2 veya 1,5).", "Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMiktar.Focus();
                return;
            }
            if (cmbNokta.SelectedItem == null)
            {
                MessageBox.Show("Lütfen teslim noktası seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BirimEnum birim = SeciliBirim();

            try
            {
                // puan, CO2, su hesabı ve miktar/tam sayı/üst sınır kontrolleri sınıfların içinde yapılıyor
                AtikTalebiClass talep = new AtikTalebiClass(Form1.YeniTalepId(), aktifOgrenci, tur, miktar, birim, cmbNokta.Text);
                Form1.Talepler.Add(talep);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMiktar.Focus();
                return;
            }

            MessageBox.Show("Talebiniz oluşturuldu. Görevli onayladığında puanınız hesabınıza eklenecek.", "Talep", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cmbAtikTuru.SelectedIndex = -1;
            cmbNokta.SelectedIndex = -1;
            txtMiktar.Clear();
            GecmisiDoldur();
        }

        private void btnOdulAl_Click(object? sender, EventArgs e)
        {
            // ShowDialog modal formu otomatik Dispose etmediği için using bloğu ile kaynak sızıntısı önleniyor
            using (OdulForm odulForm = new OdulForm(aktifOgrenci))
            {
                odulForm.ShowDialog(this);
            }
            BilgileriGuncelle(); // puan harcandıysa kart güncellensin
        }

        private void btnCevreRaporu_Click(object? sender, EventArgs e)
        {
            // öğrenci de talep de ICevreEtkisi'ni uyguladığı için aynı listeye konabiliyor
            List<ICevreEtkisi> kayitlar = new List<ICevreEtkisi>();
            kayitlar.Add(aktifOgrenci);
            foreach (AtikTalebiClass t in Form1.Talepler)
            {
                if (t.OgrenciKullaniciAdi.Equals(aktifOgrenci.KullaniciAdi, StringComparison.OrdinalIgnoreCase)
                    && t.TalepDurumu == TalepDurumEnum.Onaylandi)
                {
                    kayitlar.Add(t);
                }
            }

            // aynı metot, nesnenin tipine göre farklı yazı döndürüyor
            string rapor = "";
            for (int i = 0; i < kayitlar.Count; i++)
            {
                rapor += kayitlar[i].CevreRaporuGetir() + "\n";
                if (i == 0)
                {
                    rapor += "\nOnaylanan teslimatlar:\n";
                }
            }
            if (kayitlar.Count == 1)
            {
                rapor += "Henüz onaylanmış teslimatınız yok.";
            }

            MessageBox.Show(rapor, "Çevre Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close(); // kapanınca Form1 tekrar görünüyor
        }

        private void btnOdulRehberi_Click(object sender, EventArgs e)
        {
            string mesaj = "🌱 Kampüs Sıfır Atık - Puan & Ödül Rehberi\n\n" +
                   "• 10 Puan = 1 TL değerindedir.\n" +
                   "• Biriken puanlarınızla TEMA fidan bağışı, yemekhane indirimi veya kütüphane kahve kuponu alabilirsiniz.\n\n" +
                   "ℹ️ Not: Puanınızı ve geçmiş kuponlarınızı sol menüdeki \"Ödül Al\" bölümünden görüntüleyebilirsiniz.";

            MessageBox.Show(mesaj, "Ödül & Bağış Bilgilendirmesi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
