using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    // Bütün atık türlerinin ortak kısmı. Puan ve çevre etkisi her türde farklı olduğu için
    // değerleri alt sınıflar veriyor (AtikTurleri.cs).
    public abstract class AtikTuruClass
    {
        public abstract string Ad { get; }
        public abstract int KgPuan { get; }          // 1 kg için puan
        public abstract int AdetPuan { get; }        // 1 adet için puan
        public abstract double Co2Katsayisi { get; } // 1 kg için engellenen CO2 (kg)
        public abstract double SuKatsayisi { get; }  // 1 kg için kurtarılan su (L)

        // 1 adetin yaklaşık ağırlığı (kg). Çoğu atık için 0.05, farklı olanlar override ediyor.
        public virtual double AdetAgirligi
        {
            get { return 0.05; }
        }

        // CO2 ve su kg üzerinden hesaplandığı için adet girilirse kg'a çevriliyor
        public double KgCinsinden(double miktar, string birim)
        {
            if (miktar <= 0)
            {
                throw new ArgumentException("Atık miktarı 0'dan büyük olmalıdır!");
            }
            else if (birim == "Kg")
            {
                return miktar;
            }
            else if (birim == "Adet")
            {
                return miktar * AdetAgirligi;
            }
            else
            {
                throw new ArgumentException("Birim Kg veya Adet olmalıdır!");
            }
        }

        public virtual int PuanHesapla(double miktar, string birim)
        {
            if (miktar <= 0)
            {
                throw new ArgumentException("Atık miktarı 0'dan büyük olmalıdır!");
            }
            if (birim == "Kg")
            {
                return (int)Math.Round(miktar * KgPuan);
            }
            return (int)Math.Round(miktar * AdetPuan);
        }

        public double Co2Hesapla(double miktar, string birim)
        {
            return KgCinsinden(miktar, birim) * Co2Katsayisi;
        }

        public double SuHesapla(double miktar, string birim)
        {
            return KgCinsinden(miktar, birim) * SuKatsayisi;
        }

        // ComboBox nesneyi listelerken ToString kullanıyor, ekranda türün adı görünsün
        public override string ToString()
        {
            return Ad;
        }
    }
}
