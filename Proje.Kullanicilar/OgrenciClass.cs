using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    public class OgrenciClass : KullaniciClass
    {
        private string _ogrenciNo;
        private string _telefonNo;
        private int _mevcutPuan;


        public string OgrenciNo
        {
            get => _ogrenciNo;
            set => _ogrenciNo = value?.Trim();
        }

        public string TelefonNo
        {
            get => _telefonNo;
            set => _telefonNo = value?.Replace(" ", "").Trim();
        }

        public string Bolum { get; set; }

        public int MevcutPuan
        {
            get => _mevcutPuan;
            set
            {
                if (value < 0)
                    _mevcutPuan = 0;
                else
                    _mevcutPuan = value;
            }
        }

        public double EngellenenCo2 { get; set; }
        public double KurtarilanSu { get; set; }

        public OgrenciClass()
        {
        }

        public OgrenciClass(string kullaniciAdi, string sifre, string adSoyad, string ogrenciNo, string bolum, string telefonNo)
            : base(kullaniciAdi, sifre, adSoyad)
        {
            OgrenciNo = ogrenciNo;
            Bolum = bolum;
            TelefonNo = telefonNo;
            MevcutPuan = 0;
            EngellenenCo2 = 0.0;
            KurtarilanSu = 0.0;
        }
    }
}