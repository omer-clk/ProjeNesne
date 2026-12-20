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
    public partial class AdminForm : Form
    {
        private GorevliClass aktifGorevli; // giriş yapan görevli
        private Label lblBosTalepler = new Label();

        public AdminForm(GorevliClass gorevli)
        {
            InitializeComponent();
            aktifGorevli = gorevli;

            TasarimiDuzenle();
            cmbFiltre.SelectedIndex = 0; // "Tümü" seçili gelsin, seçim değişince liste kendisi doluyor
        }

        // Tasarım ekranından eklenmeyen parçalar burada kodla ekleniyor
        private void TasarimiDuzenle()
        {
            Tema.IkonUygula(this);
            // sol menüye ve kartlara yer açmak için form büyütüldü, alttaki kontroller 80 piksel aşağı alındı
            ClientSize = new Size(830 + Tema.MenuGenislik, 600);
            lblTabloBaslik.Top += 80;
            lblFiltre.Top += 80;
            cmbFiltre.Top += 80;
            dgvTalepler.Top += 80;
            panelAltIslem.Top += 80;

            // bekleyen, CO2 ve su yazıları üst şeritten çıkıp özet kartlarına taşınıyor
            Tema.KartOlustur(this, "Bekleyen Talep", Tema.Turuncu, 20, lblBekleyen);
            Tema.KartOlustur(this, "Onaylanan Toplam CO₂", Tema.Yesil, 287, lblToplamCo2);
            Tema.KartOlustur(this, "Onaylanan Toplam Su", Tema.Yesil, 554, lblToplamSu);

            // üst şeritte başlık ve altında açıklama
            lblHeaderTitle.Font = Tema.Baslik;
            lblHeaderTitle.ForeColor = Tema.KoyuYazi;
            lblHeaderTitle.Location = new Point(20, 9);
            lblGorevYeri.Font = Tema.Metin;
            lblGorevYeri.ForeColor = Tema.GriYazi;
            lblGorevYeri.Location = new Point(22, 38);
            lblGorevYeri.Text = "Öğrencilerin teslim taleplerini buradan onaylayabilir veya reddedebilirsiniz.";
            lblTabloBaslik.Font = Tema.AltBaslik;

            // sol menü: çıkış butonu üst şeritten menüye taşınıyor
            Tema.MenuIcinKaydir(this);
            // RolGetir her kullanıcı tipinde farklı yazı döndürüyor (override)
            Panel menu = Tema.SolMenuOlustur(this, aktifGorevli.AdSoyad, aktifGorevli.RolGetir() + " - " + aktifGorevli.GorevliTipi + "\n" + aktifGorevli.GorevYeri, btnCikis);
            Tema.MenuButonu(menu, new Button(), "Talepler", 170, true);
            Button btnKullanicilar = new Button();
            Tema.MenuButonu(menu, btnKullanicilar, "Kullanıcılar", 210, false);
            btnKullanicilar.Click += btnKullanicilar_Click;

            Tema.KartYap(panelAltIslem);
            Tema.ButonStili(btnOnayla, Tema.Yesil);
            Tema.ButonStili(btnReddet, Tema.Kirmizi);
            Tema.TabloStili(dgvTalepler);
            Tema.DurumEtiketiEkle(dgvTalepler, 6); // 6 = durum sütunu

            // kısa sütunlar dar, teslim noktası geniş olsun
            colTalepNo.FillWeight = 60;
            colPuan.FillWeight = 60;
            colNokta.FillWeight = 150;

            // talep seçilmeden butonlar basılamasın
            btnOnayla.Enabled = false;
            btnReddet.Enabled = false;

            // filtre sonucunda talep yoksa tablo ortasında görünecek bilgi yazısı
            lblBosTalepler.AutoSize = false;
            lblBosTalepler.BackColor = Color.White;
            lblBosTalepler.ForeColor = Tema.GriYazi;
            lblBosTalepler.Font = Tema.Metin;
            lblBosTalepler.TextAlign = ContentAlignment.MiddleCenter;
            lblBosTalepler.Location = new Point(20, 115);
            lblBosTalepler.Size = new Size(dgvTalepler.Width - 40, 50);
            lblBosTalepler.Text = "Seçili filtreye uygun talep bulunmuyor.";
            dgvTalepler.Controls.Add(lblBosTalepler);
        }

        // Filtreye uyan talepler tabloya (en yeni en üstte), toplamlar üstteki kartlara yazılıyor
        private void TalepleriListele()
        {
            dgvTalepler.Rows.Clear();
            lblBosTalepler.Visible = true;

            int bekleyen = 0;
            double toplamCo2 = 0;
            double toplamSu = 0;

            for (int i = Form1.Talepler.Count - 1; i >= 0; i--)
            {
                AtikTalebiClass t = Form1.Talepler[i];
                if (t.TalepDurumu == TalepDurumEnum.Beklemede)
                {
                    bekleyen++;
                }
                else if (t.TalepDurumu == TalepDurumEnum.Onaylandi)
                {
                    toplamCo2 += t.EngellenenCo2;
                    toplamSu += t.KurtarilanSu;
                }

                if (cmbFiltre.Text != "Tümü" && t.DurumMetni != cmbFiltre.Text)
                {
                    continue;
                }

                lblBosTalepler.Visible = false;
                // durum sütununun rengini Tema.DurumEtiketiEkle çiziyor
                dgvTalepler.Rows.Add(t.TalepId, t.OgrenciAdi, t.AtikTipi, t.Miktar.ToString("0.##") + " " + t.Birim, t.TeslimNoktasi, t.KazanilicakPuan, t.DurumMetni);
            }

            lblBekleyen.Text = bekleyen.ToString();
            lblToplamCo2.Text = toplamCo2.ToString("0.0") + " kg";
            lblToplamSu.Text = toplamSu.ToString("0.0") + " L";

            dgvTalepler_SelectionChanged(this, EventArgs.Empty); // alttaki yazı ve butonlar güncellensin
        }

        // Tabloda seçili satırın talebini listeden buluyor, seçim yoksa null
        private AtikTalebiClass? SeciliTalepGetir()
        {
            if (dgvTalepler.SelectedRows.Count == 0)
            {
                return null;
            }

            int talepId = Convert.ToInt32(dgvTalepler.SelectedRows[0].Cells[0].Value);
            foreach (AtikTalebiClass t in Form1.Talepler)
            {
                if (t.TalepId == talepId)
                {
                    return t;
                }
            }
            return null;
        }

        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            TalepleriListele();
        }

        private void dgvTalepler_SelectionChanged(object sender, EventArgs e)
        {
            AtikTalebiClass? talep = SeciliTalepGetir();
            if (talep == null)
            {
                lblSecimBilgi.Text = "İşlem yapmak için yukarıdaki tablodan bir talep seçiniz.";
                btnOnayla.Enabled = false;
                btnReddet.Enabled = false;
            }
            else
            {
                lblSecimBilgi.Text = "Seçili talep: #" + talep.TalepId + " - " + talep.OgrenciAdi + " (" + talep.DurumMetni + ")";
                // sadece bekleyen taleplerde onay/red yapılabilir
                btnOnayla.Enabled = talep.TalepDurumu == TalepDurumEnum.Beklemede;
                btnReddet.Enabled = talep.TalepDurumu == TalepDurumEnum.Beklemede;
            }

            // basılamayan buton gri görünsün
            btnOnayla.BackColor = btnOnayla.Enabled ? Tema.Yesil : Color.Silver;
            btnReddet.BackColor = btnReddet.Enabled ? Tema.Kirmizi : Color.Silver;
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            AtikTalebiClass? talep = SeciliTalepGetir();
            if (talep == null)
            {
                MessageBox.Show("Lütfen tablodan bir talep seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OgrenciClass? hedefOgrenci = null;
            foreach (KullaniciClass k in Form1.Kullanicilar)
            {
                if (k is OgrenciClass ogrenci && ogrenci.KullaniciAdi.Equals(talep.OgrenciKullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    hedefOgrenci = ogrenci;
                    break;
                }
            }

            if (hedefOgrenci == null)
            {
                MessageBox.Show("Talebin sahibi olan öğrenci bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                talep.Onayla(); // talep beklemede değilse sınıf hata fırlatıyor
                hedefOgrenci.KatkiEkle(talep.KazanilicakPuan, talep.EngellenenCo2, talep.KurtarilanSu);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TalepleriListele();
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            AtikTalebiClass? talep = SeciliTalepGetir();
            if (talep == null)
            {
                MessageBox.Show("Lütfen tablodan bir talep seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult cevap = MessageBox.Show("Talep reddedilsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                try
                {
                    talep.Reddet(); // talep beklemede değilse sınıf hata fırlatıyor
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                TalepleriListele();
            }
        }

        private void btnKullanicilar_Click(object? sender, EventArgs e)
        {
            // liste KullaniciClass tipinde ama BilgiGoster her nesnede kendi sınıfının yazısını döndürüyor (override)
            string liste = "";
            foreach (KullaniciClass k in Form1.Kullanicilar)
            {
                liste += "[" + k.RolGetir() + "] " + k.BilgiGoster() + "\n\n";
            }
            MessageBox.Show(liste, "Kayıtlı Kullanıcılar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close(); // kapanınca Form1 tekrar görünüyor
        }
    }
}
