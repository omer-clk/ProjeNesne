namespace Proje.Kullanicilar
{
    public class KullaniciClass
    {
        public string KullaniciAdi { get; set; }
        private string _sifre;
        public string Sifre
        {
            get
            {
                return _sifre;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 4)
                {
                    throw new ArgumentException("Şifre en az 4 karakter olmalıdır!");
                }
                _sifre = value;
            }
        }
        public string AdSoyad { get; set; }
        public KullaniciClass()
        {
        }
        public KullaniciClass(string kullaniciAdi, string sifre, string adSoyad)
        {
            KullaniciAdi = kullaniciAdi;
            Sifre = sifre;
            AdSoyad = adSoyad;
        }

    }
}
