using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    public class GorevliClass : KullaniciClass
    {
        private string _gorevYeri = "";
        public string GorevYeri
        {
            get { return _gorevYeri; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Görev yeri Boş bırakılamaz");
                }
                else
                {
                    _gorevYeri = value.Trim();
                }
            }
        }
        private string _gorevliTipi = "Saha Personeli";
        public string GorevliTipi
        {
            get { return _gorevliTipi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    _gorevliTipi = "Saha Personeli";
                else
                    _gorevliTipi = value.Trim();
            }
        }
        public override string RolGetir()
        {
            return "Görevli";
        }
        public GorevliClass()
        {
        }

        public GorevliClass(string kullaniciAdi, string sifre, string adSoyad, string gorevYeri, string gorevliTipi = "Saha Personeli")
            : base(kullaniciAdi, sifre, adSoyad)
        {
            this.GorevYeri = gorevYeri;
            this.GorevliTipi = gorevliTipi;
        }
        public override string BilgiGoster()
        {
            return $"{base.BilgiGoster()} | Görev: {GorevliTipi} | Yer: {GorevYeri}";
        }
    }
}