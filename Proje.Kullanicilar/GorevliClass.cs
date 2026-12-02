using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    public class GorevliClass : KullaniciClass
    {
        private string _gorevYeri;
        private string _gorevliTipi;
        public string GorevYeri
        {
            get => _gorevYeri;
            set => _gorevYeri = value?.Trim();
        }

        public string GorevliTipi
        {
            get => _gorevliTipi;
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
            GorevYeri = gorevYeri;
            GorevliTipi = gorevliTipi;
        }
    }
}