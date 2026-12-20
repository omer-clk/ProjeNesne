using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    // AtikTuruClass'tan türeyen atık türleri
    // Değerler örnek olarak yazıldı, gerçek veriye göre değiştirilebilir

    public class PlastikAtik : AtikTuruClass
    {
        public override string Ad => "Plastik";
        public override int KgPuan => 20;
        public override int AdetPuan => 2;
        public override double Co2Katsayisi => 1.5;
        public override double SuKatsayisi => 20;
    }

    public class KagitAtik : AtikTuruClass
    {
        public override string Ad => "Kağıt";
        public override int KgPuan => 10;
        public override int AdetPuan => 1;
        public override double Co2Katsayisi => 0.9;
        public override double SuKatsayisi => 26;
    }

    public class CamAtik : AtikTuruClass
    {
        public override string Ad => "Cam";
        public override int KgPuan => 8;
        public override int AdetPuan => 3;
        public override double Co2Katsayisi => 0.3;
        public override double SuKatsayisi => 2;

        // cam şişe diğer atıklardan ağır, 1 adet yaklaşık 0.3 kg
        public override double AdetAgirligi => 0.3;
    }

    public class MetalAtik : AtikTuruClass
    {
        public override string Ad => "Metal";
        public override int KgPuan => 25;
        public override int AdetPuan => 3;
        public override double Co2Katsayisi => 4.0;
        public override double SuKatsayisi => 40;
    }

    public class PilAtik : AtikTuruClass
    {
        public override string Ad => "Pil";
        public override int KgPuan => 50;
        public override int AdetPuan => 5;
        public override double Co2Katsayisi => 0.5;
        public override double SuKatsayisi => 10;

        // pil tehlikeli atık, ayrı toplanması teşvik edilsin diye %50 fazla puan veriyor
        public override int PuanHesapla(double miktar, BirimEnum birim)
        {
            return (int)Math.Round(base.PuanHesapla(miktar, birim) * 1.5);
        }
    }

    public class ElektronikAtik : AtikTuruClass
    {
        public override string Ad => "Elektronik";
        public override int KgPuan => 40;
        public override int AdetPuan => 30;
        public override double Co2Katsayisi => 2.0;
        public override double SuKatsayisi => 15;

        // telefon, kulaklık gibi küçük cihazlar için 1 adet yaklaşık 1.5 kg
        public override double AdetAgirligi => 1.5;
    }
}
