namespace Proje.Kullanicilar
{
    public abstract class KullaniciClass
    {
        private string _kullaniciAdi;
        public string KullaniciAdi
        {
            get { return _kullaniciAdi;}
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Kullanıcı adı boş olamaz!");
                }
                else if (value.Trim().Contains(" "))
                {
                    throw new ArgumentException("Kullanıcı adı boşluk içeremez!");
                }
                _kullaniciAdi = value.Trim();
            }
        }
        private string _sifre;
        public string Sifre
        {
            get
            {
                return _sifre;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 8)
                {
                    throw new ArgumentException("Şifre en az 8 karakter olmalıdır!");
                }
                _sifre = value;
            }
        }
        private string _adSoyad;
        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ad soyad boş olamaz!");
                }
                else if (value.Any(char.IsDigit))
                {
                    throw new ArgumentException("Ad soyad sayısal değer içeremez!");
                }
                _adSoyad = value.Trim();
            }
        }
        public KullaniciClass()
        {
        }
        public KullaniciClass(string kullaniciAdi, string sifre, string adSoyad)
        {
            KullaniciAdi = kullaniciAdi;
            Sifre = sifre;
            AdSoyad = adSoyad;
        }
        public bool SifreDogrula(string girilenSifre)
        {
            return _sifre == girilenSifre;
        }
        public abstract string RolGetir();
        public virtual string BilgiGoster()
        {
            return $"{AdSoyad} (@{KullaniciAdi})";
        }
    }
}
