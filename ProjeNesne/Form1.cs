using Proje.Kullanicilar;

namespace ProjeNesne
{
    public partial class Form1 : Form
    {
        public static List<KullaniciClass> Kullanicilar = new List<KullaniciClass>(); // program kapanana kadar hafızada sabit
        public static List<AtikTalebiClass> Talepler = new List<AtikTalebiClass>();   // öğrenci ve görevli paneli aynı listeyi kullanıyor
        private static int _sonTalepId = 0;

        private CheckBox chkSifreGoster = new CheckBox(); // bu ikisi tasarım ekranında yok, TasarimiDuzenle içinde ekleniyor
        private Label lblSifreGucu = new Label();

        public static int YeniTalepId()
        {
            return ++_sonTalepId;
        }

        public Form1()
        {
            InitializeComponent();
            TasarimiDuzenle();
            if (Kullanicilar.Count == 0)
            {
                OrnekVerileriYukle();
            }
        }

        // Sunumda tüm özelliklerin (filtreler, çevre raporu, ödül/kupon alma) hemen test edilebilmesi için başlangıç verileri
        private static void OrnekVerileriYukle()
        {
            OgrenciClass ogr1 = new OgrenciClass("ogrenci1", "12345678", "Ali Yılmaz", "220501001", "Bilgisayar Mühendisliği", "0555-123-4567");
            OgrenciClass ogr2 = new OgrenciClass("ogrenci2", "12345678", "Zeynep Kaya", "220501014", "Çevre Mühendisliği", "0532-410-2233");
            OgrenciClass ogr3 = new OgrenciClass("ogrenci3", "12345678", "Mehmet Demir", "230502008", "Elektrik-Elektronik Mühendisliği", "0544-320-1188");
            OgrenciClass ogr4 = new OgrenciClass("ogrenci4", "12345678", "Elif Şahin", "230503019", "Endüstri Mühendisliği", "0505-612-9900");

            GorevliClass grv1 = new GorevliClass("gorevli1", "56781234", "Yaşar Aydın", "Geri Dönüşüm Merkezi", "Saha Personeli");
            GorevliClass grv2 = new GorevliClass("gorevli2", "56781234", "Ayşe Çelik", "Merkezi Kütüphane", "Birim Sorumlusu");

            Kullanicilar.AddRange(new KullaniciClass[] { ogr1, ogr2, ogr3, ogr4, grv1, grv2 });

            DateTime simdi = DateTime.Now;

            // Onaylanmış örnek talepler (öğrencilerin puan, CO2 ve su değerlerine otomatik yansır)
            OrnekTalepEkle(ogr1, new PlastikAtik(), 4.5, BirimEnum.Kg, "Geri Dönüşüm Merkezi", TalepDurumEnum.Onaylandi, simdi.AddDays(-4).AddHours(-2));
            OrnekTalepEkle(ogr1, new ElektronikAtik(), 6, BirimEnum.Adet, "Mühendislik Fakültesi", TalepDurumEnum.Onaylandi, simdi.AddDays(-3).AddHours(1));
            OrnekTalepEkle(ogr1, new PilAtik(), 10, BirimEnum.Adet, "Merkezi Kütüphane", TalepDurumEnum.Onaylandi, simdi.AddDays(-2));
            OrnekTalepEkle(ogr2, new MetalAtik(), 6.0, BirimEnum.Kg, "Geri Dönüşüm Merkezi", TalepDurumEnum.Onaylandi, simdi.AddDays(-2).AddHours(3));
            OrnekTalepEkle(ogr3, new KagitAtik(), 12.5, BirimEnum.Kg, "Merkezi Kütüphane", TalepDurumEnum.Onaylandi, simdi.AddDays(-1).AddHours(-4));

            // Reddedilmiş örnek talep
            OrnekTalepEkle(ogr1, new CamAtik(), 2, BirimEnum.Adet, "Yemekhane Girişi", TalepDurumEnum.Reddedildi, simdi.AddDays(-1).AddHours(1));

            // Görevli ekranında hemen onaylanabilecek / reddedilebilecek bekleyen talepler
            OrnekTalepEkle(ogr1, new KagitAtik(), 2.5, BirimEnum.Kg, "Merkezi Kütüphane", TalepDurumEnum.Beklemede, simdi.AddHours(-3));
            OrnekTalepEkle(ogr3, new PilAtik(), 20, BirimEnum.Adet, "Mühendislik Fakültesi", TalepDurumEnum.Beklemede, simdi.AddHours(-2));
            OrnekTalepEkle(ogr4, new PlastikAtik(), 3.2, BirimEnum.Kg, "Yemekhane Girişi", TalepDurumEnum.Beklemede, simdi.AddMinutes(-45));

            // ogrenci1 için kupon geçmişini hemen gösterecek 1 örnek ödül kullanımı
            ogr1.OdulAl(new OdulClass("Kütüphane Kahve Kuponu", 100, "Kütüphane kafeteryasında geçerli bir kahve."), simdi.AddDays(-1).AddHours(4));
        }

        private static void OrnekTalepEkle(OgrenciClass ogrenci, AtikTuruClass tur, double miktar, BirimEnum birim, string nokta, TalepDurumEnum durum, DateTime tarih)
        {
            AtikTalebiClass talep = new AtikTalebiClass(YeniTalepId(), ogrenci, tur, miktar, birim, nokta, tarih);
            if (durum == TalepDurumEnum.Onaylandi)
            {
                talep.Onayla();
                ogrenci.KatkiEkle(talep.KazanilicakPuan, talep.EngellenenCo2, talep.KurtarilanSu);
            }
            else if (durum == TalepDurumEnum.Reddedildi)
            {
                talep.Reddet();
            }
            Talepler.Add(talep);
        }

        private void btnTabGiris_Click(object sender, EventArgs e)
        {
            pnlGiris.Visible = true;
            pnlKayit.Visible = false;
            AcceptButton = btnGirisYap; // Enter'a basınca giriş yapsın
            lblTitle.Text = "Hesabınıza giriş yapın";

            btnTabGiris.BackColor = Color.FromArgb(240, 244, 241);
            btnTabGiris.ForeColor = Color.FromArgb(46, 125, 50);

            btnTabKayit.BackColor = Color.White;
            btnTabKayit.ForeColor = Color.DimGray;
        }

        private void btnTabKayit_Click(object sender, EventArgs e)
        {
            pnlGiris.Visible = false;
            pnlKayit.Visible = true;
            AcceptButton = btnKayitOl; // Enter'a basınca kayıt olsun
            lblTitle.Text = "Yeni hesap oluşturun";

            btnTabKayit.BackColor = Color.FromArgb(240, 244, 241);
            btnTabKayit.ForeColor = Color.FromArgb(46, 125, 50);

            btnTabGiris.BackColor = Color.White;
            btnTabGiris.ForeColor = Color.DimGray;
        }

        private void btnNoKopyala_Click(object sender, EventArgs e)
        {
            txtKayitKullanici.Text = txtKayitOgrNo.Text.Trim();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string girilenKullaniciAdi = txtKayitKullanici.Text.Trim();
            string girilenOgrNo = txtKayitOgrNo.Text.Trim();

            foreach (KullaniciClass k in Kullanicilar)
            {
                if (!string.IsNullOrEmpty(girilenKullaniciAdi) && k.KullaniciAdi.Equals(girilenKullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut. Lütfen başka bir kullanıcı adı seçin.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (k is OgrenciClass mevcutOgrenci && !string.IsNullOrEmpty(girilenOgrNo) && mevcutOgrenci.OgrenciNo.Equals(girilenOgrNo, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Bu öğrenci numarası ile kayıtlı bir hesap zaten mevcut.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            try
            {
                // bütün alan kuralları sınıfların içinde, hatalı alan varsa catch'e düşer
                OgrenciClass yeni = new OgrenciClass(txtKayitKullanici.Text, txtKayitSifre.Text, txtKayitAdSoyad.Text, txtKayitOgrNo.Text, txtKayitBolum.Text, txtKayitTel.Text);
                Kullanicilar.Add(yeni);

                MessageBox.Show("Kayıt başarılı. Giriş yapabilirsiniz.", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtGirisKullanici.Text = yeni.KullaniciAdi;
                KayitAlanlariniTemizle();
                btnTabGiris_Click(sender, e);
                txtGirisSifre.Focus();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void KayitAlanlariniTemizle()
        {
            txtKayitOgrNo.Clear();
            txtKayitKullanici.Clear();
            txtKayitAdSoyad.Clear();
            txtKayitBolum.Clear();
            txtKayitTel.Clear();
            txtKayitSifre.Clear();
        }

        // Tasarım ekranından eklenmeyen parçalar burada kodla ekleniyor
        private void TasarimiDuzenle()
        {
            Tema.IkonUygula(this);
            // form genişletildi: solda yeşil tanıtım alanı, sağda giriş kartı
            ClientSize = new Size(800, 600);
            BackColor = Color.White;
            panelCard.Location = new Point(380, 45);

            Color acikYazi = Color.FromArgb(200, 230, 201);
            Panel pnlSol = new Panel();
            pnlSol.BackColor = Tema.KoyuYesil;
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Width = 340;
            Controls.Add(pnlSol);

            SolYaziEkle(pnlSol, "KAMPÜS SIFIR ATIK", Tema.MetinKalin, acikYazi, 40, 20);
            SolYaziEkle(pnlSol, "Atığını teslim et,\npuan kazan.", Tema.Slogan, Color.White, 150, 90);
            SolYaziEkle(pnlSol, "Geri dönüştürdüğün her atık puana,\nher puan ödüle dönüşür.", Tema.Orta, acikYazi, 250, 44);
            AdimEkle(pnlSol, "1", "Atığını teslim noktasına götür", 330);
            AdimEkle(pnlSol, "2", "Görevli talebini onaylasın", 370);
            AdimEkle(pnlSol, "3", "Puanını ödüle çevir", 410);
            SolYaziEkle(pnlSol, "Kampüs Sıfır Atık Takip Sistemi", Tema.Kucuk, acikYazi, 560, 18);

            // kartın başlığı ve sekmeler
            lblTitle.Font = Tema.Baslik;
            lblTitle.ForeColor = Tema.KoyuYazi;
            lblTitle.Location = new Point(30, 20);
            lblTitle.Text = "Hesabınıza giriş yapın";
            btnTabGiris.Top = 62;
            btnTabKayit.Top = 62;
            pnlGiris.Top = 108;
            pnlKayit.Top = 108;
            Tema.Yuvarlat(btnTabGiris, 6);
            Tema.Yuvarlat(btnTabKayit, 6);

            // kutuların içindeki gri örnek yazılar
            txtGirisKullanici.PlaceholderText = "Kullanıcı adınız";
            txtGirisSifre.PlaceholderText = "Şifreniz";
            txtKayitOgrNo.PlaceholderText = "Örn: 220501001";
            txtKayitAdSoyad.PlaceholderText = "Adınız ve soyadınız";
            txtKayitSifre.PlaceholderText = "En az 8 karakter";

            Tema.ButonStili(btnGirisYap, Tema.Yesil);
            Tema.ButonStili(btnKayitOl, Tema.Yesil);
            btnNoKopyala.Text = "No'yu Kullan";
            btnNoKopyala.Cursor = Cursors.Hand;
            lblIpucu.Font = Tema.Kucuk;

            // giriş ekranında şifreyi göster kutusu
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Font = Tema.Metin;
            chkSifreGoster.ForeColor = Tema.GriYazi;
            chkSifreGoster.Location = new Point(15, 147);
            chkSifreGoster.Text = "Şifreyi göster";
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            pnlGiris.Controls.Add(chkSifreGoster);

            // giriş butonunun altındaki bilgi yazısı
            Label lblGirisNot = new Label();
            lblGirisNot.Font = Tema.Kucuk;
            lblGirisNot.ForeColor = Tema.GriYazi;
            lblGirisNot.TextAlign = ContentAlignment.MiddleCenter;
            lblGirisNot.Location = new Point(15, 230);
            lblGirisNot.Size = new Size(310, 36);
            lblGirisNot.Text = "Hesabınız yoksa Kayıt Ol sekmesinden\nöğrenci hesabı oluşturabilirsiniz.";
            pnlGiris.Controls.Add(lblGirisNot);

            // kayıt ekranında şifre kutusunun altındaki yazı
            lblSifreGucu.AutoSize = true;
            lblSifreGucu.Font = Tema.KucukKalin;
            lblSifreGucu.Location = new Point(15, 299);
            pnlKayit.Controls.Add(lblSifreGucu);
            btnKayitOl.Top = 324; // yazıya yer açmak için buton biraz aşağı alındı
            txtKayitSifre.TextChanged += txtKayitSifre_TextChanged;
            txtKayitSifre_TextChanged(this, EventArgs.Empty);

            // yazı kutusuna tıklanınca rengi değişsin
            Tema.OdakRengiEkle(pnlGiris);
            Tema.OdakRengiEkle(pnlKayit);

            AcceptButton = btnGirisYap;
        }

        // Soldaki yeşil alana yazı ekler
        private void SolYaziEkle(Panel pnlSol, string yazi, Font font, Color renk, int y, int yukseklik)
        {
            Label lbl = new Label();
            lbl.Font = font;
            lbl.ForeColor = renk;
            lbl.Location = new Point(36, y);
            lbl.Size = new Size(290, yukseklik);
            lbl.Text = yazi;
            pnlSol.Controls.Add(lbl);
        }

        // Soldaki yeşil alana numaralı adım ekler
        private void AdimEkle(Panel pnlSol, string numara, string yazi, int y)
        {
            Label lblNumara = new Label();
            lblNumara.BackColor = Color.White;
            lblNumara.ForeColor = Tema.KoyuYesil;
            lblNumara.Font = Tema.MetinKalin;
            lblNumara.TextAlign = ContentAlignment.MiddleCenter;
            lblNumara.Location = new Point(38, y);
            lblNumara.Size = new Size(26, 26);
            lblNumara.Text = numara;
            Tema.Yuvarlat(lblNumara, 13);

            Label lblYazi = new Label();
            lblYazi.Font = Tema.Orta;
            lblYazi.ForeColor = Color.White;
            lblYazi.Location = new Point(76, y + 3);
            lblYazi.Size = new Size(250, 22);
            lblYazi.Text = yazi;

            pnlSol.Controls.Add(lblNumara);
            pnlSol.Controls.Add(lblYazi);
        }

        private void chkSifreGoster_CheckedChanged(object? sender, EventArgs e)
        {
            if (chkSifreGoster.Checked)
            {
                txtGirisSifre.PasswordChar = '\0'; // '\0' olunca yazı gizlenmiyor
            }
            else
            {
                txtGirisSifre.PasswordChar = '●';
            }
        }

        private void txtKayitSifre_TextChanged(object? sender, EventArgs e)
        {
            string sifre = txtKayitSifre.Text;
            if (sifre.Contains(" "))
            {
                lblSifreGucu.Text = "Şifre boşluk karakteri içeremez";
                lblSifreGucu.ForeColor = Tema.Kirmizi;
            }
            else if (sifre.Length < 8)
            {
                lblSifreGucu.Text = "En az 8 karakter olmalı (" + sifre.Length + "/8)";
                lblSifreGucu.ForeColor = Tema.Kirmizi;
            }
            else if (sifre.Any(char.IsDigit) && sifre.Any(char.IsLetter))
            {
                lblSifreGucu.Text = "Şifre güçlü";
                lblSifreGucu.ForeColor = Tema.Yesil;
            }
            else
            {
                lblSifreGucu.Text = "Şifre orta (harf ve rakam birlikte kullanın)";
                lblSifreGucu.ForeColor = Tema.Turuncu;
            }

            if (sifre.Length == 0)
            {
                lblSifreGucu.Text = "En az 8 karakter olmalı";
                lblSifreGucu.ForeColor = Color.Gray;
            }
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            KullaniciClass? bulunan = null;
            foreach (KullaniciClass k in Kullanicilar)
            {
                if (k.KullaniciAdi.Equals(txtGirisKullanici.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    bulunan = k;
                    break;
                }
            }

            if (bulunan == null || !bulunan.SifreDogrula(txtGirisSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // kullanıcının tipine göre açılacak panel seçiliyor
            Form panel;
            if (bulunan is OgrenciClass ogrenci)
            {
                panel = new OgrenciForm(ogrenci);
            }
            else if (bulunan is GorevliClass gorevli)
            {
                panel = new AdminForm(gorevli);
            }
            else
            {
                return;
            }

            panel.FormClosed += Panel_FormClosed;
            txtGirisSifre.Clear();
            this.Hide(); // Form1 ana form, kapatılırsa program biter o yüzden gizleniyor
            panel.Show();
        }

        private void Panel_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (sender is Form kapananPanel)
            {
                kapananPanel.FormClosed -= Panel_FormClosed;
            }
            // panelden çıkış yapılınca giriş ekranı geri geliyor
            this.Show();
        }
    }
}
