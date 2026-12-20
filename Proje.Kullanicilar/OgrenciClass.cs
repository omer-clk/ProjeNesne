using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Kullanicilar
{
    public class OgrenciClass : KullaniciClass, ICevreEtkisi
    {
        private string _ogrenciNo = "";
        public string OgrenciNo
        {
            get
            {
                return _ogrenciNo;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    {
                        throw new ArgumentException("Öğrenci Numarası Boş Bırakılamaz!");
                    }
                else if (!value.Trim().All(char.IsLetterOrDigit))
                {
                    throw new ArgumentException("Öğrenci Numarası Yalnızca Rakam ve Harflerden Oluşmalıdır");
                }
                else
                {
                    _ogrenciNo = value.Trim();
                }
            }
        }
        private string _telefonNo = "";
        public string TelefonNo
        {
            get {  return _telefonNo; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Telefon Numarası Boş Bırakılamaz!");
                }
                string temiz = value.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Trim();

                string rakamKismi = temiz.StartsWith("+") ? temiz.Substring(1) : temiz; 

                if (!rakamKismi.All(char.IsDigit))
                {
                    throw new ArgumentException("Telefon numarası sadece rakamlardan (ve başta '+' işaretinden) oluşmalıdır!");
                }
                else if (rakamKismi.Length > 15 || rakamKismi.Length < 7)
                {
                    throw new ArgumentException("Telefon numarası 7 ile 15 hane arasında olmalıdır!"); //Uluslararası numaralar
                }
                else
                {
                    _telefonNo = temiz;
                }

            }
        }

        private string _bolum = "";
        public string Bolum
        {
            get { return _bolum; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Bölüm Bilgisi Boş bırakılamaz");
                }
                else 
                {
                    _bolum = value.Trim();
                }
            }
        }
        private int _mevcutPuan;
        public int MevcutPuan
        {
            get { return _mevcutPuan; }
            private set
            {
                if (value < 0)
                    _mevcutPuan = 0;
                else
                    _mevcutPuan = value;
            }
        }
        private double _engellenenCo2;
        public double EngellenenCo2
        {
            get { return _engellenenCo2; }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                    _engellenenCo2 = 0;
                else
                    _engellenenCo2 = value;
            }
        }
        private double _kurtarilanSu;
        public double KurtarilanSu
        {
            get { return _kurtarilanSu; }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                    _kurtarilanSu = 0;
                else
                    _kurtarilanSu = value;
            }
        }

        private readonly List<AlinanOdulClass> _alinanOduller = new List<AlinanOdulClass>();
        // Dışarıdan doğrudan Add/Clear yapılamaması için salt-okunur liste olarak açılıyor
        public IReadOnlyList<AlinanOdulClass> AlinanOduller => _alinanOduller.AsReadOnly();

        public override string RolGetir()
        {
            return "Öğrenci";
        }
        // NEDEN BOŞ CONSTRUCTOR YAZDIK?
        // 1. Aşağıda parametreli constructor yazdığımız için C# varsayılan boş kurucuyu otomatik siler.
        // 2. "OgrenciClass ogr = new OgrenciClass();" diyerek önce boş nesne oluşturup 
        //    özelliklerini sonradan tek tek (ogr.AdSoyad = "..." gibi) doldurabilmek için bu şarttır.
        // 3. İleride dosya/JSON/veritabanı okuması yaparken sistem önce bu boş yapıcıyı çağırır.
        public OgrenciClass()
        {
        }
        public OgrenciClass(string kullaniciAdi, string sifre, string adSoyad, string ogrenciNo, string bolum, string telefonNo)
            : base(kullaniciAdi, sifre, adSoyad)
        {
            this.OgrenciNo = ogrenciNo;
            this.Bolum = bolum;
            this.TelefonNo = telefonNo;
            this.MevcutPuan = 0;
            this.EngellenenCo2 = 0.0;
            this.KurtarilanSu = 0.0;
        }
        public override string BilgiGoster()
        {
            return $"{base.BilgiGoster()} | No: {OgrenciNo} | {Bolum} | Puan: {MevcutPuan}";
        }
        public string CevreRaporuGetir()
        {
            return $"{AdSoyad} (Toplam Katkı) -> CO₂: {EngellenenCo2:0.0} kg | Su: {KurtarilanSu:0.0} L";
        }
        public void KatkiEkle(int puan, double co2, double su)
        {
            if (puan > 0) MevcutPuan += puan;
            if (!double.IsNaN(co2) && !double.IsInfinity(co2) && co2 > 0) EngellenenCo2 += co2;
            if (!double.IsNaN(su) && !double.IsInfinity(su) && su > 0) KurtarilanSu += su;
        }
        public void PuanHarca(int puan)
        {
            if (puan <= 0)
            {
                throw new ArgumentException("Harcanacak puan 0'dan büyük olmalıdır!");
            }
            else if (puan > MevcutPuan)
            {
                throw new InvalidOperationException($"Yetersiz puan! Gerekli: {puan} P, Mevcut: {MevcutPuan} P");
            }
            MevcutPuan -= puan;
        }
        public AlinanOdulClass OdulAl(OdulClass odul, DateTime? tarih = null)
        {
            if (odul == null)
            {
                throw new ArgumentNullException(nameof(odul));
            }
            PuanHarca(odul.GerekliPuan);
            string kuponKodu = "KSA-" + Random.Shared.Next(100000, 1_000_000);
            AlinanOdulClass kayit = new AlinanOdulClass(odul.OdulAdi, odul.GerekliPuan, kuponKodu, tarih);
            _alinanOduller.Add(kayit);
            return kayit;
        }
    }
}