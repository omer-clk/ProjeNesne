using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    public class OgrenciClass : KullaniciClass
    {
        public string OgrenciNo { get; set; }
        public string TelefonNo { get; set; }
        public string Bolum { get; set; }
        public int MevutPuan { get; set; }
        public double EngellenenCo2 { get; set; }
        public double KurtarılanSu { get; set; }
    }
}
