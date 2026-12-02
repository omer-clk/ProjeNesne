using System;
using System.Collections.Generic;
using System.Text;


namespace Proje.Kullanicilar
{
    public class AtikTalebiClass
    {
        private double _miktar;
        private string _talepDurumu;

        //Properties
        public int TalepId { get; set; }
        public string OgrenciKullaniciAdi { get; set; }
        public string OgrenciAdi { get; set; }
        public string AtikTipi { get; set; }

        public double Miktar
        {
            get => _miktar;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Atık miktarı 0'dan büyük olmalıdır!"); 
                _miktar = value;
            }
        }

        public string Birim { get; set; }
        public string TeslimNoktasi { get; set; }
        public int KazanilicakPuan { get; set; }

        public string TalepDurumu
        {
            get => _talepDurumu;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    _talepDurumu = "Beklemede";
                else
                    _talepDurumu = value.Trim();
            }
        }

        public DateTime TalepTarihi { get; set; }
        public double EngellenenCo2 { get; set; }
        public double KurtarilanSu { get; set; }

        //Default Constructor
        public AtikTalebiClass()
        {
            TalepDurumu = "Beklemede";
            TalepTarihi = DateTime.Now;
        }

        public AtikTalebiClass(int talepId, string ogrenciKullaniciAdi, string ogrenciAdi, string atikTipi, double miktar, string birim, string teslimNoktasi, int kazanilicakPuan, double engellenenCo2, double kurtarilanSu)
        {
            TalepId = talepId;
            OgrenciKullaniciAdi = ogrenciKullaniciAdi;
            OgrenciAdi = ogrenciAdi;
            AtikTipi = atikTipi;
            Miktar = miktar;
            Birim = birim;
            TeslimNoktasi = teslimNoktasi;
            KazanilicakPuan = kazanilicakPuan;
            EngellenenCo2 = engellenenCo2;
            KurtarilanSu = kurtarilanSu;
            TalepDurumu = "Beklemede";
            TalepTarihi = DateTime.Now;
        }
    }
}
