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

        public OgrenciForm(OgrenciClass ogrenci)
        {
            InitializeComponent();
            aktifOgrenci = ogrenci;

            cmbAtikTuru.Items.AddRange(new object[] { "Plastik", "Kağıt", "Cam", "Metal", "Pil", "Elektronik" });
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
            Panel menu = Tema.SolMenuOlustur(this, aktifOgrenci.AdSoyad, aktifOgrenci.Bolum + "\nNo: " + aktifOgrenci.OgrenciNo, btnCikis);
            Tema.MenuButonu(menu, new Button(), "Panelim", 170, true);
            Tema.MenuButonu(menu, btnOdulRehberi, "Ödül Rehberi", 210, false);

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
                dgvGecmis.Rows.Add(t.TalepTarihi.ToString("dd.MM.yyyy HH:mm"), t.AtikTipi, t.Miktar + " " + t.Birim, t.KazanilicakPuan, t.TalepDurumu);
            }
        }

        // Atık türüne göre 1 kg ve 1 adet için puan, 1 kg için CO2 (kg) ve su (L) değerleri
        // Değerler örnek olarak yazıldı, gerçek veriye göre değiştirilebilir
        private void KatsayiGetir(string atikTuru, out int kgPuan, out int adetPuan, out double co2, out double su)
        {
            switch (atikTuru)
            {
                case "Plastik": kgPuan = 20; adetPuan = 2; co2 = 1.5; su = 20; break;
                case "Kağıt": kgPuan = 10; adetPuan = 1; co2 = 0.9; su = 26; break;
                case "Cam": kgPuan = 8; adetPuan = 3; co2 = 0.3; su = 2; break;
                case "Metal": kgPuan = 25; adetPuan = 3; co2 = 4.0; su = 40; break;
                case "Pil": kgPuan = 50; adetPuan = 5; co2 = 0.5; su = 10; break;
                case "Elektronik": kgPuan = 40; adetPuan = 30; co2 = 2.0; su = 15; break;
                default: kgPuan = 0; adetPuan = 0; co2 = 0; su = 0; break;
            }
        }

        private int PuanHesapla(string atikTuru, double miktar)
        {
            KatsayiGetir(atikTuru, out int kgPuan, out int adetPuan, out double co2, out double su);
            if (rbKg.Checked)
            {
                return (int)Math.Round(miktar * kgPuan);
            }
            return (int)Math.Round(miktar * adetPuan);
        }

        private void TahminiPuanGuncelle()
        {
            int puan = 0;
            if (cmbAtikTuru.SelectedItem != null && double.TryParse(txtMiktar.Text, out double miktar) && miktar > 0)
            {
                puan = PuanHesapla(cmbAtikTuru.Text, miktar);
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
            if (cmbAtikTuru.SelectedItem == null)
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

            string atikTuru = cmbAtikTuru.Text;
            string birim = rbKg.Checked ? "Kg" : "Adet";
            int puan = PuanHesapla(atikTuru, miktar);

            // CO2 ve su kg üzerinden hesaplanıyor, adet seçildiyse 1 adet yaklaşık 0.05 kg kabul edildi
            KatsayiGetir(atikTuru, out int kgPuan, out int adetPuan, out double co2, out double su);
            double kg = rbKg.Checked ? miktar : miktar * 0.05;

            try
            {
                // miktar 0 veya negatifse sınıf hata fırlatıyor
                AtikTalebiClass talep = new AtikTalebiClass(Form1.Talepler.Count + 1, aktifOgrenci.KullaniciAdi, aktifOgrenci.AdSoyad, atikTuru, miktar, birim, cmbNokta.Text, puan, kg * co2, kg * su);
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

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close(); // kapanınca Form1 tekrar görünüyor
        }

        private void btnOdulRehberi_Click(object sender, EventArgs e)
        {
            string mesaj = "🌱 Kampüs Sıfır Atık - Puan & Ödül Rehberi\n\n" +
                   "• 10 Puan = 1 TL değerindedir.\n" +
                   "• Biriken puanlarınızla TEMA fidan bağışı, yemekhane indirimi veya kütüphane kahve kuponu alabilirsiniz.\n\n" +
                   "ℹ️ Not: Bakiyeniz 200 TL (2000 Puan) barajını aştığında Öğrenci İşleri birimine başvurarak talebinizi iletebilirsiniz.";

            MessageBox.Show(mesaj, "Ödül & Bağış Bilgilendirmesi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
