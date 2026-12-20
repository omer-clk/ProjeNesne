#  Kampüs Sıfır Atık Takip Sistemi

Üniversite kampüsündeki geri dönüştürülebilir atıkların (plastik, kağıt, cam, metal, pil ve elektronik atık) teslim süreçlerini yöneten, öğrencileri puan/kupon sistemiyle teşvik eden ve kazanılan çevresel etkiyi (engellenen CO₂ ve kurtarılan su) hesaplayan **C# (.NET 10) Windows Forms** masaüstü uygulamasıdır.

Bu proje, **Nesne Yönelimli Programlama (OOP)** dersi kapsamında temel OOP prensiplerini katmanlı bir mimaride uygulamak amacıyla geliştirilmiştir.

---

## Projenin Amacı

- Kampüs içi atık teslim taleplerinin öğrenci ve görevli panelleri üzerinden uçtan uca takip edilmesi,
- Her atık türünün kendi katsayı ve kurallarına göre **puan**, **engellenen CO₂ (kg)** ve **kurtarılan su (L)** değerlerinin hesaplanması,
- Öğrencilerin biriktirdikleri puanları kampüs içi ödül ve bağış kuponlarına dönüştürebilmesi.

---

##  Ekran Görüntüleri

<img width="802" height="632" alt="01_Giris_Ekrani" src="https://github.com/user-attachments/assets/250733a9-0d51-4681-9ce8-2be58e467e6c" />
<img width="1042" height="632" alt="02_Ogrenci_Paneli" src="https://github.com/user-attachments/assets/1b546745-0ef7-4a1b-b595-874c42445ff7" />
<img width="502" height="572" alt="03_Odul_Al_Kuponlarim" src="https://github.com/user-attachments/assets/14dd39d8-a796-47af-bc3c-38c0da56803d" />
<img width="1042" height="632" alt="04_Gorevli_Paneli" src="https://github.com/user-attachments/assets/bea70537-8cd0-4e4f-a129-972eb9942a7d" />





##  Çözüm ve OOP Mimarisi

Çözüm (`SifirAtikTakipSistemi.slnx`) iki ayrı katmandan oluşmaktadır:

1. **`Proje.Kullanicilar` (Class Library - `net10.0`):** İş kuralları, doğrulamalar ve alan modelleri (arayüzden tamamen bağımsız).
2. **`ProjeNesne` (Windows Forms - `net10.0-windows`):** Özel GDI+ tema bileşenleriyle (`Tema.cs`) tasarlanmış kullanıcı arayüzü.

### Uygulanan OOP Prensipleri

| Prensip | Projedeki Karşılığı |
| :--- | :--- |
| **Soyutlama (Abstraction)** | `KullaniciClass` ve `AtikTuruClass` soyut (`abstract`) temel sınıfları üzerinden ortak davranış ve zorunlu üyelerin tanımlanması. |
| **Kalıtım (Inheritance)** | `KullaniciClass` sınıfından `OgrenciClass` ve `GorevliClass`; `AtikTuruClass` sınıfından ise `PlastikAtik`, `KagitAtik`, `CamAtik`, `MetalAtik`, `PilAtik`, `ElektronikAtik` sınıflarının türetilmesi. |
| **Çok Biçimlilik (Polymorphism)** | `RolGetir()`, `BilgiGoster()`, `AdetAgirligi` ve `PuanHesapla()` metotlarının alt sınıflarda `override` edilmesi (ör. tehlikeli atık olan `PilAtik` sınıfının `%50` teşvik bonusu uygulaması). |
| **Arayüz (Interface)** | Farklı kalıtım hiyerarşilerindeki `OgrenciClass` ve `AtikTalebiClass` sınıflarının `ICevreEtkisi` arayüzünü uygulayarak tek bir `List<ICevreEtkisi>` üzerinden çevre raporu üretmesi. |
| **Kapsülleme (Encapsulation)** | Alan doğrulamalarının property setter ve kurucu metotlarda yapılması, şifrenin dışarıdan okunamaması (`SifreDogrula`), puan/katkı/durum alanlarının `private set` ile korunup yalnızca kontrollü metotlarla (`Onayla`, `Reddet`, `KatkiEkle`, `OdulAl`) değiştirilmesi. |
| **Tip Güvenliği (Enum)** | Talep durumları için `TalepDurumEnum` (`Beklemede`, `Onaylandi`, `Reddedildi`) ve ölçü birimleri için `BirimEnum` (`Kg`, `Adet`) kullanımı. |

> **Veri Yönetimi Notu:** Ders kapsamı doğrultusunda harici veritabanı kullanılmamış; veriler çalışma zamanında bellek içi koleksiyonlar (`List<KullaniciClass>`, `List<AtikTalebiClass>`) üzerinde yönetilmiştir.

---

##  Kurulum ve Çalıştırma

### Gereksinimler
- **.NET 10 SDK** (Windows)
- Visual Studio 2022 / 2026 (Windows Forms iş yükü ile) veya `dotnet` CLI

### Hazır Çalıştırılabilir Dosya (.exe)
Projeyi derlemeden doğrudan denemek için sağdaki **Releases** bölümünden `SifirAtikTakipSistemi.exe` dosyasını indirip çalıştırabilirsiniz. *(Sistemde **.NET 10 Windows Desktop Runtime** kurulu olmalıdır.)*

### Çalıştırma Adımları
```bash
git clone https://github.com/omer-clk/Sifir-Atik-Takip-Sistemi.git
cd Sifir-Atik-Takip-Sistemi
dotnet build SifirAtikTakipSistemi.slnx
dotnet run --project ProjeNesne/SifirAtikTakipSistemi.csproj
```
*(Alternatif olarak `SifirAtikTakipSistemi.slnx` dosyasını Visual Studio ile açıp **F5** tuşuna basarak doğrudan çalıştırabilirsiniz.)*



---

##  Örnek Giriş Bilgileri

Uygulama ilk açıldığında tüm özellikleri (filtreleme, talep onay/red, çevre raporu ve kupon geçmişi) hemen deneyimleyebilmeniz için örnek verilerle başlar:

| Rol | Kullanıcı Adı | Şifre | Açıklama |
| :--- | :--- | :--- | :--- |
| **Öğrenci** | `ogrenci1` | `12345678` | Hazır puanı, onaylı/bekleyen talepleri ve kupon geçmişi bulunan örnek öğrenci |
| **Öğrenci** | `ogrenci2` | `12345678` | Çevre Mühendisliği örnek öğrenci hesabı |
| **Öğrenci** | `ogrenci3` | `12345678` | Elektrik-Elektronik Mühendisliği örnek öğrenci hesabı |
| **Öğrenci** | `ogrenci4` | `12345678` | Endüstri Mühendisliği örnek öğrenci hesabı |
| **Görevli** | `gorevli1` | `56781234` | Geri Dönüşüm Merkezi - Saha Personeli |
| **Görevli** | `gorevli2` | `56781234` | Merkezi Kütüphane - Birim Sorumlusu |

*Ayrıca giriş ekranındaki **Kayıt Ol** sekmesinden yeni öğrenci hesabı oluşturabilirsiniz.*
