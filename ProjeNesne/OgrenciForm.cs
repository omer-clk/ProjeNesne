using Proje.Kullanicilar;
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
        private OgrenciClass aktifOgrenci; // giriş yapan öğrenci
        private Label lblBosGecmis = new Label(); // tablo boşken görünen yazı, TasarimiDuzenle içinde ekleniyor
        private Button btnOdulAl = new Button(); // bu ikisi sol menüde, TasarimiDuzenle içinde ekleniyor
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

        // Sadece bu öğrenciye ait talepler tabloya yazılıyor
        private void GecmisiDoldur()
        {
            dgvGecmis.Rows.Clear();
            lblBosGecmis.Visible = true;
            foreach (AtikTalebiClass t in Form1.Talepler)
            {
                if (t.OgrenciKullaniciAdi != aktifOgrenci.KullaniciAdi)
                {
                    continue;
                }
                lblBosGecmis.Visible = false;

                // durum sütununun rengini Tema.DurumEtiketiEkle çiziyor
                dgvGecmis.Rows.Add(t.TalepTarihi.ToString("dd.MM.yyyy HH:mm"), t.AtikTipi, t.Miktar + " " + t.Birim, t.KazanilicakPuan, t.DurumMetni);
            }
        }

        private string SeciliBirim()
        {
            return rbKg.Checked ? "Kg" : "Adet";
        }

        // puan hesabı atık türünün kendi sınıfında (AtikTurleri.cs)
        private void TahminiPuanGuncelle()
        {
            int puan = 0;
            if (cmbAtikTuru.SelectedItem is AtikTuruClass tur && double.TryParse(txtMiktar.Text, out double miktar) && miktar > 0)
            {
                puan = tur.PuanHesapla(miktar, SeciliBirim());
            }
            lblTahminiPuan.Text = "Tahmini Kazanım: " + puan + " P";
        }

        private void rbBirim_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAdet.Checked || rbKg.Checked)
            {
                txtMiktar.Enabled = true;
                txtMiktar.Focus(); // 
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
            if (!double.TryParse(txtMiktar.Text, out double miktar))
            {
                MessageBox.Show("Miktar sayı olmalıdır.", "Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMiktar.Focus();
                return;
            }
            if (cmbNokta.SelectedItem == null)
            {
                MessageBox.Show("Lütfen teslim noktası seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string birim = SeciliBirim();

            try
            {
                // puan, CO2 ve su atık türünün kendi sınıfında hesaplanıyor
                // miktar 0 veya negatifse sınıf hata fırlatıyor, formda ayrıca kontrol edilmiyor
                int puan = tur.PuanHesapla(miktar, birim);
                AtikTalebiClass talep = new AtikTalebiClass(Form1.Talepler.Count + 1, aktifOgrenci.KullaniciAdi, aktifOgrenci.AdSoyad, tur.Ad, miktar, birim, cmbNokta.Text, puan, tur.Co2Hesapla(miktar, birim), tur.SuHesapla(miktar, birim));
                Form1.Talepler.Add(talep);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            OdulForm odulForm = new OdulForm(aktifOgrenci);
            odulForm.ShowDialog();
            BilgileriGuncelle(); // puan harcandıysa kart güncellensin
        }

        private void btnCevreRaporu_Click(object? sender, EventArgs e)
        {
            // öğrenci de talep de ICevreEtkisi'ni uyguladığı için aynı listeye konabiliyor
            List<ICevreEtkisi> kayitlar = new List<ICevreEtkisi>();
            kayitlar.Add(aktifOgrenci);
            foreach (AtikTalebiClass t in Form1.Talepler)
            {
                if (t.OgrenciKullaniciAdi == aktifOgrenci.KullaniciAdi && t.TalepDurumu == TalepDurumEnum.Onaylandi)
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
                   "ℹ️ Not: Puanınızı sol menüdeki \"Ödül Al\" bölümünden kullanabilirsiniz.";

            MessageBox.Show(mesaj, "Ödül & Bağış Bilgilendirmesi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
