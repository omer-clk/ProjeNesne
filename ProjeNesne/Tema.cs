using System.Drawing.Drawing2D;
using System.Globalization;

namespace ProjeNesne
{
    // Formlarda ortak kullanılan renkler, yazı tipleri ve tasarım metotları
    // Aynı kod her formda tekrar yazılmasın diye buraya alındı
    public static class Tema
    {
        // Ana renk yeşil, vurgu rengi turuncu. Kırmızı sadece red ve hata için.
        public static readonly Color Yesil = Color.FromArgb(46, 125, 50);
        public static readonly Color KoyuYesil = Color.FromArgb(27, 94, 32);
        public static readonly Color AcikYesil = Color.FromArgb(232, 245, 233);
        public static readonly Color Turuncu = Color.FromArgb(217, 119, 6);
        public static readonly Color Kirmizi = Color.FromArgb(192, 57, 43);
        public static readonly Color KoyuYazi = Color.FromArgb(30, 41, 59);
        public static readonly Color GriYazi = Color.FromArgb(100, 116, 139);
        public static readonly Color Kenarlik = Color.FromArgb(226, 232, 240);
        public static readonly Color Zemin = Color.FromArgb(243, 244, 246);

        // Yazı tipleri tek merkezde paylaşımlı tutuluyor (form açılıp kapandıkça yeni HFONT sızmaması için)
        public static readonly Font Slogan = new Font("Segoe UI Semibold", 22F);
        public static readonly Font KartDeger = new Font("Segoe UI Semibold", 15F);
        public static readonly Font Baslik = new Font("Segoe UI Semibold", 14F);
        public static readonly Font MenuMarka = new Font("Segoe UI Semibold", 12F);
        public static readonly Font AltBaslik = new Font("Segoe UI Semibold", 10.5F);
        public static readonly Font Orta = new Font("Segoe UI", 10F);
        public static readonly Font Metin = new Font("Segoe UI", 9F);
        public static readonly Font MetinKalin = new Font("Segoe UI Semibold", 9F);
        public static readonly Font Kucuk = new Font("Segoe UI", 8F);
        public static readonly Font KucukKalin = new Font("Segoe UI Semibold", 8F);

        private static readonly Dictionary<float, Font> _butonFontlari = new Dictionary<float, Font>();
        private static readonly CultureInfo _trKultur = new CultureInfo("tr-TR");

        public const int MenuGenislik = 210;

        private static Font ButonFontuGetir(float boyut)
        {
            if (!_butonFontlari.TryGetValue(boyut, out Font? font))
            {
                font = new Font("Segoe UI Semibold", boyut);
                _butonFontlari[boyut] = font;
            }
            return font;
        }

        // Köşeleri yuvarlatılmış dikdörtgen çizgisi (çağıran yer using ile Dispose etmelidir)
        public static GraphicsPath YuvarlakYol(Rectangle r, int yaricap)
        {
            int cap = Math.Max(2, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
            yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        // Kontrolün köşelerini yuvarlatır; DPI ölçekleme veya boyut değişiminde Region'ı günceller
        public static void Yuvarlat(Control c, int yaricap)
        {
            c.Tag = yaricap;
            c.SizeChanged -= Kontrol_SizeChanged;
            c.SizeChanged += Kontrol_SizeChanged;
            BolgeGuncelle(c, yaricap);
        }

        private static void Kontrol_SizeChanged(object? sender, EventArgs e)
        {
            if (sender is Control c && c.Tag is int yaricap)
            {
                BolgeGuncelle(c, yaricap);
            }
        }

        private static void BolgeGuncelle(Control c, int yaricap)
        {
            if (c.Width <= 0 || c.Height <= 0)
            {
                return;
            }

            using GraphicsPath yol = YuvarlakYol(new Rectangle(0, 0, c.Width, c.Height), yaricap);
            Region? eskiBolge = c.Region;
            c.Region = new Region(yol);
            eskiBolge?.Dispose();
        }

        // Beyaz panelleri kart görünümüne çevirir: yuvarlak köşe ve ince gri kenarlık
        public static void KartYap(Panel kart)
        {
            Yuvarlat(kart, 8);
            kart.Paint -= Kart_Paint;
            kart.Paint += Kart_Paint;
        }

        private static void Kart_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is Panel kart && kart.Width > 1 && kart.Height > 1)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using Pen kalem = new Pen(Kenarlik, 2);
                using GraphicsPath yol = YuvarlakYol(new Rectangle(0, 0, kart.Width - 1, kart.Height - 1), 8);
                e.Graphics.DrawPath(kalem, yol);
            }
        }

        // Dolu renkli buton: üzerine gelince koyulaşır
        public static void ButonStili(Button b, Color renk)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = renk;
            b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(renk, 0.05F);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(renk, 0.15F);
            b.Font = ButonFontuGetir(b.Font.Size);
            b.Cursor = Cursors.Hand;
            Yuvarlat(b, 6);
        }

        // Tabloların görünümü: başlık rengi, satır yüksekliği
        public static void TabloStili(DataGridView tablo)
        {
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.ColumnHeadersHeight = 38;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = GriYazi;
            tablo.ColumnHeadersDefaultCellStyle.Font = MetinKalin;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            tablo.ColumnHeadersDefaultCellStyle.SelectionForeColor = GriYazi;
            tablo.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            tablo.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            tablo.RowTemplate.Height = 36;
            tablo.DefaultCellStyle.Font = Metin;
            tablo.DefaultCellStyle.ForeColor = KoyuYazi;
            tablo.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            tablo.DefaultCellStyle.SelectionBackColor = AcikYesil;
            tablo.DefaultCellStyle.SelectionForeColor = KoyuYazi;

            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.GridColor = Kenarlik;
            tablo.AllowUserToResizeRows = false;
        }

        public static Color DurumRengi(string durum)
        {
            if (durum == "Onaylandı") return Yesil;
            if (durum == "Reddedildi") return Kirmizi;
            return Turuncu;
        }

        // Tablodaki durum sütununu renkli etiket şeklinde çizer
        // Hangi sütun olduğu tablonun Tag özelliğinde tutuluyor
        public static void DurumEtiketiEkle(DataGridView tablo, int sutun)
        {
            tablo.Tag = sutun;
            tablo.CellPainting -= Tablo_CellPainting;
            tablo.CellPainting += Tablo_CellPainting;
        }

        private static void Tablo_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (sender is DataGridView tablo && tablo.Tag is int sutun && e.RowIndex >= 0 && e.ColumnIndex == sutun && e.Value != null && e.Graphics != null)
            {
                string durum = e.Value.ToString() ?? "";
                Color renk = DurumRengi(durum);

                e.PaintBackground(e.CellBounds, true); // hücrenin zemini normal çizilsin
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Size yaziBoyut = TextRenderer.MeasureText(durum, MetinKalin);
                int kutuYukseklik = Math.Max(22, yaziBoyut.Height + 6);
                Rectangle kutu = new Rectangle(
                    e.CellBounds.X + 8,
                    e.CellBounds.Y + (e.CellBounds.Height - kutuYukseklik) / 2,
                    yaziBoyut.Width + 14,
                    kutuYukseklik);

                if (kutu.Width > 0 && kutu.Height > 0)
                {
                    using SolidBrush zemin = new SolidBrush(Color.FromArgb(35, renk)); // rengin açık hali
                    using GraphicsPath yol = YuvarlakYol(kutu, kutuYukseklik / 2);
                    e.Graphics.FillPath(zemin, yol);
                    TextRenderer.DrawText(e.Graphics, durum, MetinKalin, kutu, renk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
            }
        }

        // Üstteki özet kartı: solda renkli şerit, üstte başlık, altında büyük değer
        // Değer etiketi formda zaten var, kartın içine taşınıyor
        public static void KartOlustur(Form form, string baslik, Color seritRengi, int x, Label degerEtiketi)
        {
            Panel kart = new Panel();
            kart.BackColor = Color.White;
            kart.Location = new Point(x, 80);
            kart.Size = new Size(256, 68);

            Panel serit = new Panel();
            serit.BackColor = seritRengi;
            serit.Dock = DockStyle.Left;
            serit.Width = 5;

            Label lblBaslik = new Label();
            lblBaslik.AutoSize = true;
            lblBaslik.Font = Metin;
            lblBaslik.ForeColor = GriYazi;
            lblBaslik.Location = new Point(18, 10);
            lblBaslik.Text = baslik;

            degerEtiketi.Font = KartDeger;
            degerEtiketi.ForeColor = KoyuYazi;
            degerEtiketi.Location = new Point(16, 29);

            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(degerEtiketi); // etiket eski yerinden çıkıp karta giriyor
            kart.Controls.Add(serit);
            form.Controls.Add(kart);
            KartYap(kart);
        }
        public static readonly Icon? UygulamaIkonu = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        public static void IkonUygula(Form form)
        {
            if (UygulamaIkonu != null)
            {
                form.Icon = UygulamaIkonu;
            }
        }

        // Soldaki koyu yeşil menü: üstte sistemin adı, altında kullanıcı, en altta çıkış butonu
        public static Panel SolMenuOlustur(Form form, string adSoyad, string altYazi, Button btnCikis)
        {
            Color acikYazi = Color.FromArgb(200, 230, 201);

            Panel menu = new Panel();
            menu.BackColor = KoyuYesil;
            menu.Dock = DockStyle.Left;
            menu.Width = MenuGenislik;

            Label lblMarka = new Label();
            lblMarka.AutoSize = true;
            lblMarka.Font = MenuMarka;
            lblMarka.ForeColor = Color.White;
            lblMarka.Location = new Point(18, 20);
            lblMarka.Text = "Kampüs Sıfır Atık";

            Label lblMarkaAlt = new Label();
            lblMarkaAlt.AutoSize = true;
            lblMarkaAlt.Font = Kucuk;
            lblMarkaAlt.ForeColor = acikYazi;
            lblMarkaAlt.Location = new Point(20, 44);
            lblMarkaAlt.Text = "Takip Sistemi";

            Panel cizgi = new Panel();
            cizgi.BackColor = Color.FromArgb(56, 142, 60);
            cizgi.Location = new Point(20, 76);
            cizgi.Size = new Size(170, 1);

            // kullanıcının baş harfi yuvarlak içinde (Türkçe İ/I uyumlu)
            string basHarf = !string.IsNullOrWhiteSpace(adSoyad)
                ? adSoyad.Trim().Substring(0, 1).ToUpper(_trKultur)
                : "?";

            Label lblHarf = new Label();
            lblHarf.BackColor = Color.White;
            lblHarf.ForeColor = KoyuYesil;
            lblHarf.Font = MenuMarka;
            lblHarf.TextAlign = ContentAlignment.MiddleCenter;
            lblHarf.Location = new Point(20, 94);
            lblHarf.Size = new Size(36, 36);
            lblHarf.Text = basHarf;
            Yuvarlat(lblHarf, 18);

            Label lblAd = new Label();
            lblAd.AutoEllipsis = true;
            lblAd.Font = MetinKalin;
            lblAd.ForeColor = Color.White;
            lblAd.Location = new Point(64, 93);
            lblAd.Size = new Size(140, 18);
            lblAd.Text = adSoyad;

            Label lblAlt = new Label();
            lblAlt.Font = Kucuk;
            lblAlt.ForeColor = acikYazi;
            lblAlt.Location = new Point(64, 112);
            lblAlt.Size = new Size(140, 46);
            lblAlt.Text = altYazi;

            // çıkış butonu formdan alınıp menünün en altına konuyor
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.FlatAppearance.BorderSize = 1;
            btnCikis.FlatAppearance.BorderColor = Color.FromArgb(129, 199, 132);
            btnCikis.FlatAppearance.MouseOverBackColor = Yesil;
            btnCikis.FlatAppearance.MouseDownBackColor = Yesil;
            btnCikis.BackColor = KoyuYesil;
            btnCikis.ForeColor = Color.White;
            btnCikis.Font = Metin;
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.Size = new Size(170, 34);

            menu.Controls.Add(lblMarka);
            menu.Controls.Add(lblMarkaAlt);
            menu.Controls.Add(cizgi);
            menu.Controls.Add(lblHarf);
            menu.Controls.Add(lblAd);
            menu.Controls.Add(lblAlt);
            menu.Controls.Add(btnCikis);

            form.Controls.Add(menu);
            menu.SendToBack(); // en arkada olunca üst şeritten önce yerleşiyor ve formun tüm yüksekliğini kaplıyor

            btnCikis.Location = new Point(20, menu.ClientSize.Height - 54);
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            return menu;
        }

        // Menüdeki satırlar. Seçili olan daha açık yeşil görünür.
        public static void MenuButonu(Panel menu, Button b, string yazi, int y, bool secili)
        {
            b.Text = "   " + yazi;
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Yesil;
            b.FlatAppearance.MouseDownBackColor = Yesil;
            b.BackColor = secili ? Yesil : KoyuYesil;
            b.ForeColor = Color.White;
            b.Font = secili ? MetinKalin : Metin;
            b.Cursor = Cursors.Hand;
            b.Location = new Point(10, y);
            b.Size = new Size(190, 36);
            Yuvarlat(b, 6);
            menu.Controls.Add(b);
        }

        // Formun üstüne doğrudan konmuş kontrolleri menü kadar sağa kaydırır
        public static void MenuIcinKaydir(Form form)
        {
            foreach (Control c in form.Controls)
            {
                if (c.Dock == DockStyle.None)
                {
                    c.Left += MenuGenislik;
                }
            }
        }

        // Yazı kutusuna tıklanınca açık yeşil, çıkınca beyaz olsun
        public static void OdakRengiEkle(Control kapsayici)
        {
            foreach (Control c in kapsayici.Controls)
            {
                if (c is TextBox kutu)
                {
                    kutu.Enter -= Kutu_Enter;
                    kutu.Enter += Kutu_Enter;
                    kutu.Leave -= Kutu_Leave;
                    kutu.Leave += Kutu_Leave;
                }
            }
        }

        private static void Kutu_Enter(object? sender, EventArgs e)
        {
            if (sender is TextBox kutu)
            {
                kutu.BackColor = Color.FromArgb(240, 249, 241);
            }
        }

        private static void Kutu_Leave(object? sender, EventArgs e)
        {
            if (sender is TextBox kutu)
            {
                kutu.BackColor = Color.White;
            }
        }
    }
}
