using System;

namespace Proje.Kullanicilar
{
    // Öğrencinin puan harcayarak aldığı ödül ve üretilen kupon kaydı
    public class AlinanOdulClass
    {
        public string OdulAdi { get; private set; } = "";
        public int HarcananPuan { get; private set; }
        public string KuponKodu { get; private set; } = "";
        public DateTime AlinmaTarihi { get; private set; }

        public AlinanOdulClass()
        {
            AlinmaTarihi = DateTime.Now;
        }

        public AlinanOdulClass(string odulAdi, int harcananPuan, string kuponKodu, DateTime? alinmaTarihi = null)
        {
            if (string.IsNullOrWhiteSpace(odulAdi))
            {
                throw new ArgumentException("Ödül adı boş bırakılamaz!");
            }
            if (harcananPuan <= 0)
            {
                throw new ArgumentException("Harcanan puan 0'dan büyük olmalıdır!");
            }
            if (string.IsNullOrWhiteSpace(kuponKodu))
            {
                throw new ArgumentException("Kupon kodu boş bırakılamaz!");
            }

            OdulAdi = odulAdi.Trim();
            HarcananPuan = harcananPuan;
            KuponKodu = kuponKodu.Trim();
            AlinmaTarihi = alinmaTarihi ?? DateTime.Now;
        }

        public override string ToString()
        {
            return $"{AlinmaTarihi:dd.MM.yyyy HH:mm} - {OdulAdi} ({KuponKodu})";
        }
    }
}
