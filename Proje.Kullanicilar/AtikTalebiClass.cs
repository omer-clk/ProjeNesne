using System;
using System.Collections.Generic;
using System.Text;


namespace Proje.Kullanicilar
{
    public class AtikTalebiClass : ICevreEtkisi
    {
        public int TalepId { get; set; }
        public string OgrenciKullaniciAdi { get; set; }
        public string OgrenciAdi { get; set; }
        public string AtikTipi { get; set; }
        private double _miktar;
        public double Miktar
        {
            get {  return _miktar; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Atık miktarı 0'dan büyük olmalıdır!");
                else
                {
                    _miktar = value;
                }
            }
        }

        public string Birim { get; set; }
        public string TeslimNoktasi { get; set; }
        private int _kazanilicakPuan;
        public int KazanilicakPuan
        {
            get => _kazanilicakPuan;
            set => _kazanilicakPuan = value < 0 ? 0 : value;
        }
        private double _engellenenCo2;
        public double EngellenenCo2
        {
            get => _engellenenCo2;
            set => _engellenenCo2 = value < 0 ? 0 : value;
        }
        private double _kurtarilanSu;
        public double KurtarilanSu
        {
            get => _kurtarilanSu;
            set => _kurtarilanSu = value < 0 ? 0 : value;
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

        public DateTime TalepTarihi { get; set; }

        //Default Constructor
        public AtikTalebiClass()
        {
            TalepDurumu = TalepDurumEnum.Beklemede;
            TalepTarihi = DateTime.Now;
        }

        public AtikTalebiClass(int talepId, string ogrenciKullaniciAdi, string ogrenciAdi, string atikTipi, double miktar, string birim, string teslimNoktasi, int kazanilicakPuan, double engellenenCo2, double kurtarilanSu)
        {
            this.TalepId = talepId;
            this.OgrenciKullaniciAdi = ogrenciKullaniciAdi;
            this.OgrenciAdi = ogrenciAdi;
            this.AtikTipi = atikTipi;
            this.Miktar = miktar;
            this.Birim = birim;
            this.TeslimNoktasi = teslimNoktasi;
            this.KazanilicakPuan = kazanilicakPuan;
            this.EngellenenCo2 = engellenenCo2;
            this.KurtarilanSu = kurtarilanSu;
            this.TalepDurumu = TalepDurumEnum.Beklemede;
            this.TalepTarihi = DateTime.Now;
        }
        public string CevreRaporuGetir()
        {
            return $"{AtikTipi} ({Miktar} {Birim}) -> CO₂: {EngellenenCo2:0.0} kg | Su: {KurtarilanSu:0.0} L";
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
