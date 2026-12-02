using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    public class OdulClass
    {
        private string _odulAdi = "";
        public string OdulAdi
        {
            get { return _odulAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ödül adı boş bırakılamaz!");
                }
                _odulAdi = value.Trim();
            }
        }

        private int _gerekliPuan;
        public int GerekliPuan
        {
            get { return _gerekliPuan; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Ödül için gereken puan 0'dan büyük olmalıdır!");
                }
                _gerekliPuan = value;
            }
        }

        public string Aciklama { get; set; } = "";

        public OdulClass()
        {
        }

        public OdulClass(string odulAdi, int gerekliPuan, string aciklama)
        {
            this.OdulAdi = odulAdi;
            this.GerekliPuan = gerekliPuan;
            this.Aciklama = aciklama;
        }

        // ListBox nesneyi listelerken ToString kullanıyor
        public override string ToString()
        {
            return $"{OdulAdi}  -  {GerekliPuan} Puan";
        }
    }
}
