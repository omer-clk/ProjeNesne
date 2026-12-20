using System;

namespace Proje.Kullanicilar
{
    public class AtikTalebiClass : ICevreEtkisi
    {
        public int TalepId { get; private set; }
        public string OgrenciKullaniciAdi { get; private set; } = "";
        public string OgrenciAdi { get; private set; } = "";
        public string AtikTipi { get; private set; } = "";

        private double _miktar;
        public double Miktar
        {
            get { return _miktar; }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
                {
                    throw new ArgumentException("Atık miktarı 0'dan büyük olmalıdır!");
                }
                _miktar = value;
            }
        }

        public BirimEnum Birim { get; private set; }
        public string TeslimNoktasi { get; private set; } = "";

        private int _kazanilicakPuan;
        public int KazanilicakPuan
        {
            get => _kazanilicakPuan;
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Girilen miktar puan kazanmak için çok düşük (en az 1 puan olmalıdır)!");
                }
                _kazanilicakPuan = value;
            }
        }

        private double _engellenenCo2;
        public double EngellenenCo2
        {
            get => _engellenenCo2;
            private set => _engellenenCo2 = (double.IsNaN(value) || double.IsInfinity(value) || value < 0) ? 0 : value;
        }

        private double _kurtarilanSu;
        public double KurtarilanSu
        {
            get => _kurtarilanSu;
            private set => _kurtarilanSu = (double.IsNaN(value) || double.IsInfinity(value) || value < 0) ? 0 : value;
        }

        // durum dışarıdan değiştirilemiyor, sadece Onayla() ve Reddet() ile değişiyor
        public TalepDurumEnum TalepDurumu { get; private set; }

        // ekranda gösterilecek Türkçe yazı
        public string DurumMetni
        {
            get
            {
                if (TalepDurumu == TalepDurumEnum.Onaylandi)
                    return "Onaylandı";
                else if (TalepDurumu == TalepDurumEnum.Reddedildi)
                    return "Reddedildi";
                else
                    return "Beklemede";
            }
        }

        public DateTime TalepTarihi { get; private set; }

        // Default Constructor
        public AtikTalebiClass()
        {
            TalepDurumu = TalepDurumEnum.Beklemede;
            TalepTarihi = DateTime.Now;
        }

        // Nesne yönelimli kurucu: puan, CO2 ve su değerlerini doğrudan AtikTuruClass üzerinden hesaplar
        public AtikTalebiClass(int talepId, OgrenciClass ogrenci, AtikTuruClass atikTuru, double miktar, BirimEnum birim, string teslimNoktasi, DateTime? talepTarihi = null)
            : this(
                talepId,
                ogrenci?.KullaniciAdi ?? throw new ArgumentNullException(nameof(ogrenci)),
                ogrenci.AdSoyad,
                atikTuru?.Ad ?? throw new ArgumentNullException(nameof(atikTuru)),
                miktar,
                birim,
                teslimNoktasi,
                atikTuru.PuanHesapla(miktar, birim),
                atikTuru.Co2Hesapla(miktar, birim),
                atikTuru.SuHesapla(miktar, birim),
                talepTarihi)
        {
        }

        public AtikTalebiClass(int talepId, string ogrenciKullaniciAdi, string ogrenciAdi, string atikTipi, double miktar, BirimEnum birim, string teslimNoktasi, int kazanilicakPuan, double engellenenCo2, double kurtarilanSu, DateTime? talepTarihi = null)
        {
            if (talepId <= 0)
            {
                throw new ArgumentException("Talep numarası 0'dan büyük olmalıdır!");
            }
            if (string.IsNullOrWhiteSpace(ogrenciKullaniciAdi))
            {
                throw new ArgumentException("Öğrenci kullanıcı adı boş bırakılamaz!");
            }
            if (string.IsNullOrWhiteSpace(ogrenciAdi))
            {
                throw new ArgumentException("Öğrenci adı boş bırakılamaz!");
            }
            if (string.IsNullOrWhiteSpace(atikTipi))
            {
                throw new ArgumentException("Atık tipi boş bırakılamaz!");
            }
            if (string.IsNullOrWhiteSpace(teslimNoktasi))
            {
                throw new ArgumentException("Teslim noktası boş bırakılamaz!");
            }

            AtikTuruClass.MiktarDogrula(miktar, birim);

            this.TalepId = talepId;
            this.OgrenciKullaniciAdi = ogrenciKullaniciAdi.Trim();
            this.OgrenciAdi = ogrenciAdi.Trim();
            this.AtikTipi = atikTipi.Trim();
            this.Miktar = miktar;
            this.Birim = birim;
            this.TeslimNoktasi = teslimNoktasi.Trim();
            this.KazanilicakPuan = kazanilicakPuan;
            this.EngellenenCo2 = engellenenCo2;
            this.KurtarilanSu = kurtarilanSu;
            this.TalepDurumu = TalepDurumEnum.Beklemede;
            this.TalepTarihi = talepTarihi ?? DateTime.Now;
        }

        public string CevreRaporuGetir()
        {
            return $"{AtikTipi} ({Miktar:0.##} {Birim}) -> CO₂: {EngellenenCo2:0.0} kg | Su: {KurtarilanSu:0.0} L";
        }

        // sadece bekleyen talep onaylanıp reddedilebilir
        public void Onayla()
        {
            if (TalepDurumu != TalepDurumEnum.Beklemede)
            {
                throw new InvalidOperationException("Bu talep için daha önce işlem yapılmış!");
            }
            TalepDurumu = TalepDurumEnum.Onaylandi;
        }

        public void Reddet()
        {
            if (TalepDurumu != TalepDurumEnum.Beklemede)
            {
                throw new InvalidOperationException("Bu talep için daha önce işlem yapılmış!");
            }
            TalepDurumu = TalepDurumEnum.Reddedildi;
        }
    }
}
