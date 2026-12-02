using Proje.Kullanicilar;


namespace ProjeNesne
{
    public partial class Form1 : Form
    {
        public static List<KullaniciClass> Kullanicilar = new List<KullaniciClass>(); // program kapanana kadar hafızada sabit
        public static List<AtikTalebiClass> Talepler = new List<AtikTalebiClass>(); // öğrenci ve görevli paneli aynı listeyi kullanıyor
        private CheckBox chkSifreGoster = new CheckBox(); // bu ikisi tasarım ekranında yok, TasarimiDuzenle içinde ekleniyor
        private Label lblSifreGucu = new Label();
        public Form1()
        {
            InitializeComponent();
            TasarimiDuzenle();
            if (Kullanicilar.Count == 0)
            {
                // şifre kuralı en az 8 karakter olduğu için örnek şifreler de 8 karakter
                Kullanicilar.Add(new OgrenciClass("ogrenci1", "12345678", "Ali", "1234", "Bilgisayar Mühendisliği", "555-123-4567"));
                Kullanicilar.Add(new GorevliClass("gorevli1", "56781234", "Yaşar", "Geri Dönüşüm Merkezi", "Saha Personeli"));
            }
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
            foreach (KullaniciClass k in Kullanicilar)
            {
                if (k.KullaniciAdi.Equals(txtKayitKullanici.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut. Lütfen başka bir kullanıcı adı seçin.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    // Büyük/küçük harf ve boşlukları yok sayarak aynı kullanıcı adı var mı kontrol 
                    return;
                }
            }

            // sınıfta kontrolü olmayan alanlar burada kontrol ediliyor
            string ogrNo = txtKayitOgrNo.Text.Trim();
            if (ogrNo == "" || !ogrNo.All(char.IsDigit))
            {
                MessageBox.Show("Öğrenci numarası boş olamaz ve sadece rakamlardan oluşmalıdır.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKayitOgrNo.Focus();
                return;
            }
            if (txtKayitBolum.Text.Trim() == "")
            {
                MessageBox.Show("Bölüm boş olamaz.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKayitBolum.Focus();
                return;
            }
            string tel = txtKayitTel.Text.Replace(" ", "").Replace("-", "");
            if (tel.Length < 10 || !tel.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası en az 10 haneli olmalı ve sadece rakam içermelidir.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKayitTel.Focus();
                return;
            }

            try
            {
                // kullanıcı adı, şifre ve ad soyad kuralları sınıfın içinde, hata varsa catch'e düşer
                OgrenciClass yeni = new OgrenciClass(txtKayitKullanici.Text, txtKayitSifre.Text, txtKayitAdSoyad.Text, ogrNo, txtKayitBolum.Text.Trim(), tel);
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
            SolYaziEkle(pnlSol, "Atığını teslim et,\npuan kazan.", new Font("Segoe UI Semibold", 22F), Color.White, 150, 90);
            SolYaziEkle(pnlSol, "Geri dönüştürdüğün her atık puana,\nher puan ödüle dönüşür.", new Font("Segoe UI", 10F), acikYazi, 250, 44);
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
            lblSifreGucu.Font = new Font("Segoe UI Semibold", 8F);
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
            lblYazi.Font = new Font("Segoe UI", 10F);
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
            if (sifre.Length < 8)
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
            // panelden çıkış yapılınca giriş ekranı geri geliyor
            this.Show();
        }
    }
}
