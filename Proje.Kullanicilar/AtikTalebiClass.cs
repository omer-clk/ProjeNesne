using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    public class AtikTalebiClass
    {
        public int TalepId { get; set; }
        public string OgrenciKullaniciAdi { get; set; }
        public string OgrenciAdi { get; set; }
        public string AtikTipi { get; set; }
        public double Miktar { get; set; }
        public string Birim { get; set; }
        public string TeslimNoktasi { get; set; }
        public int KazanilicakPuan { get; set; }
        public string TalepDurumu { get; set; }
        public DateTime TalepTarihi { get; set; }
        public double EngellenenCo2 { get; set; }
        public double KurtarilanSu { get; set; }


    }

}
