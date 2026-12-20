using System;

namespace Proje.Kullanicilar
{
    // Bütün atık türlerinin ortak kısmı. Puan ve çevre etkisi her türde farklı olduğu için
    // değerleri alt sınıflar veriyor (AtikTurleri.cs).
    public abstract class AtikTuruClass
    {
        public const double MaksimumKg = 500.0;
        public const int MaksimumAdet = 1000;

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

        // Miktar, NaN/Infinity, tam sayı (Adet) ve üst sınır kurallarını tek merkezden doğrular
        public static void MiktarDogrula(double miktar, BirimEnum birim)
        {
            if (double.IsNaN(miktar) || double.IsInfinity(miktar) || miktar <= 0)
            {
                throw new ArgumentException("Atık miktarı 0'dan büyük olmalıdır!");
            }

            if (birim == BirimEnum.Adet)
            {
                if (miktar != Math.Truncate(miktar))
                {
                    throw new ArgumentException("Adet seçildiğinde miktar tam sayı olmalıdır!");
                }
                if (miktar > MaksimumAdet)
                {
                    throw new ArgumentException($"Tek seferde en fazla {MaksimumAdet} adet atık girilebilir!");
                }
            }
            else if (birim == BirimEnum.Kg)
            {
                if (miktar > MaksimumKg)
                {
                    throw new ArgumentException($"Tek seferde en fazla {MaksimumKg} kg atık girilebilir!");
                }
            }
            else
            {
                throw new ArgumentException("Birim Kg veya Adet olmalıdır!");
            }
        }

        // CO2 ve su kg üzerinden hesaplandığı için adet girilirse kg'a çevriliyor
        public double KgCinsinden(double miktar, BirimEnum birim)
        {
            MiktarDogrula(miktar, birim);
            return birim == BirimEnum.Kg ? miktar : miktar * AdetAgirligi;
        }

        public virtual int PuanHesapla(double miktar, BirimEnum birim)
        {
            MiktarDogrula(miktar, birim);
            if (birim == BirimEnum.Kg)
            {
                return (int)Math.Round(miktar * KgPuan);
            }
            return (int)Math.Round(miktar * AdetPuan);
        }

        public double Co2Hesapla(double miktar, BirimEnum birim)
        {
            return KgCinsinden(miktar, birim) * Co2Katsayisi;
        }

        public double SuHesapla(double miktar, BirimEnum birim)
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
