# VetKlinik

# VetKlinik – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

|                | Öğrenci 1       | Öğrenci 2         |
| -------------- | --------------- | ----------------- |
| **Öğrenci No** | B241200068      | B241200061        |
| **Ad Soyad**   | Sude Nur Yurt   | İbrahim Can Gülec |
| **Ders Grubu** | <Ders grubunuz> | <Ders grubunuz>   |

**GitHub:** <https://github.com/sudenur93/VetKlinik>

---

## Proje Hakkında

Bu proje, Sakarya Üniversitesi **Web Programlama** dersi 2026-2027 Güz dönemi proje ödevidir.

**VetKlinik**, bir veteriner kliniğinin günlük işleyişini dijital ortama taşıyan bir web uygulamasıdır.
Klinikte verilen hizmetler (muayene, aşı, kısırlaştırma, diş temizliği, tıraş ve bakım vb.) süre ve ücretleriyle,
veteriner hekimler ise uzmanlık alanları ve müsaitlik saatleriyle sisteme tanımlanır.

Hayvan sahipleri sisteme üye olarak evcil hayvanlarını kaydedebilir, aşı geçmişlerini takip edebilir ve
uygun hekimden çevrim içi randevu alabilir. Sistem; hekimin çalışma saatlerini, mevcut randevuları ve
hizmet süresini hesaba katarak çakışan randevuların önüne geçer. Oluşturulan randevular "Bekliyor"
durumunda başlar ve ilgili veteriner ya da yönetici tarafından onaylanır veya reddedilir.

Uygulama ayrıca bir **MCP (Model Context Protocol) sunucusu** içerir. Böylece Claude Desktop veya
VS Code gibi bir yapay zekâ asistanına "Pamuk'un bir sonraki aşısı ne zaman?" diye sorulduğunda,
asistan cevabı doğrudan bu uygulamadan alabilir.

## Özellikler

- Hizmet tanımlama (süre ve ücret bilgisiyle)
- Veteriner hekim, uzmanlık alanı ve müsaitlik saatleri yönetimi
- Üyelik sistemi ve birden fazla evcil hayvan kaydı
- Aşı kayıtları ve yaklaşan aşı takibi
- Çakışma kontrollü randevu sistemi ve onay mekanizması
- Tamamlanan randevular için muayene notu
- Rol bazlı yetkilendirme: **Admin**, **Veteriner**, **Üye**
- LINQ sorguları kullanan REST API
- Yapay zekâ asistanlarının kullanabileceği MCP sunucusu

## Kullanılan Teknolojiler

| Alan             | Teknoloji                                                   |
| ---------------- | ----------------------------------------------------------- |
| Çatı             | ASP.NET Core MVC (.NET 10 LTS), C#                          |
| Veritabanı       | SQLite, Entity Framework Core (Code First, Migration), LINQ |
| Kimlik Doğrulama | ASP.NET Core Identity                                       |
| Yapay Zekâ       | ModelContextProtocol.AspNetCore (MCP C# SDK)                |
| Ön Yüz           | Bootstrap 5, HTML5, CSS3, JavaScript, jQuery                |

## Kurulum ve Çalıştırma

Gereksinim: [.NET 10 SDK](https://dotnet.microsoft.com/download)

1. Depoyu klonlayın: `git clone <depo-adresi>`
2. Proje klasörüne girin: `cd VetKlinik/VetKlinik`
3. Veritabanını oluşturun: `dotnet ef database update`
4. Uygulamayı başlatın: `dotnet run`

Varsayılan yönetici hesabı: `<ogrencinumarasi>@sakarya.edu.tr` / Şifre: `sau`

## Rapor

> Bu bölüm proje geliştikçe doldurulacaktır.

### Veritabanı Modeli (ER Diyagramı)

Veritabanı, Entity Framework Core Code First yaklaşımıyla C# model sınıflarından üretilmiştir. Kullanıcı ve rol tabloları ASP.NET Core Identity'den gelir.

```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvan : "sahibidir"
    AspNetUsers |o--o| Veteriner : "giriş hesabı"
    EvcilHayvan ||--o{ AsiKaydi : "aşılanır"
    EvcilHayvan ||--o{ Randevu : "randevu alır"
    Veteriner ||--o{ Randevu : "karşılar"
    Hizmet ||--o{ Randevu : "içerir"
    Veteriner ||--o{ VeterinerMusaitlik : "çalışma saatleri"
    Veteriner }o--o{ Hizmet : "verir"

    AspNetUsers {
        string Id PK
        string Email
        string PasswordHash
    }
    EvcilHayvan {
        int Id PK
        string Ad
        string Tur
        string Irk "boş olabilir"
        date DogumTarihi
        decimal Kilo
        string FotografYolu "boş olabilir"
        string SahipId FK
    }
    AsiKaydi {
        int Id PK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi "boş olabilir"
        int EvcilHayvanId FK
    }
    Hizmet {
        int Id PK
        string Ad
        string Aciklama "boş olabilir"
        int SureDakika
        decimal Ucret
    }
    Veteriner {
        int Id PK
        string AdSoyad
        string UzmanlikAlani
        string Telefon "boş olabilir"
        string KullaniciId FK "boş olabilir"
    }
    VeterinerMusaitlik {
        int Id PK
        int Gun "0=Pazar ... 6=Cumartesi"
        time Baslangic
        time Bitis
        int VeterinerId FK
    }
    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime Baslangic
        datetime Bitis "Baslangic + hizmet süresi"
        decimal Ucret "randevu anındaki ücret"
        int Durum "Bekliyor, Onaylandi, Reddedildi, Tamamlandi, IptalEdildi"
        string MuayeneNotu "boş olabilir"
        datetime OlusturmaTarihi
    }
```

**İlişkiler**

- Bir üyenin birden fazla evcil hayvanı olabilir; her hayvanın birden fazla aşı kaydı ve randevusu olabilir.
- Veteriner ile Hizmet arasında çoka çok ilişki vardır ve `VeterinerHizmetleri` ara tablosuyla tutulur.
- Her veterinerin haftalık müsaitlik saatleri `VeterinerMusaitlik` tablosundadır; randevular yalnızca bu aralıklarda alınabilir.
- Randevusu bulunan bir veteriner veya hizmet silinemez (`Restrict`); hayvan silindiğinde aşı kayıtları ve randevuları da silinir (`Cascade`).
- Randevudaki `Ucret` alanı, hizmet fiyatı sonradan değişse bile geçmiş kayıtların bozulmaması için randevu anındaki ücreti saklar.

**İlişkiler**

- Bir üyenin birden fazla evcil hayvanı olabilir; her hayvanın birden fazla aşı kaydı ve randevusu olabilir.
- Veteriner ile Hizmet arasında çoka çok ilişki vardır ve `VeterinerHizmetleri` ara tablosuyla tutulur.
- Her veterinerin haftalık müsaitlik saatleri `VeterinerMusaitlik` tablosundadır; randevular yalnızca bu aralıklarda alınabilir.
- Randevusu bulunan bir veteriner veya hizmet silinemez (`Restrict`); hayvan silindiğinde aşı kayıtları ve randevuları da silinir (`Cascade`).
- Randevudaki `Ucret` alanı, hizmet fiyatı sonradan değişse bile geçmiş kayıtların bozulmaması için randevu anındaki ücreti saklar.

### Ekran Görüntüleri

### REST API Uçları

### MCP Araçları

## MCP sunucusu

Klinik REST API'sini Model Context Protocol araçları olarak sunar (`VetKlinik.Mcp`).

1. Web uygulamasını başlatın: `cd VetKlinik && dotnet run`
2. Cursor'da `.vscode/mcp.json` içindeki `vetklinik` sunucusunu açın.
3. Araçlar: `HizmetleriListele`, `VeterinerleriListele`, `VeterinerDetay`, `MusaitSaatler`.

API adresi varsayılan `http://localhost:5140`. Farklı port için `VETKLINIK_API` ortam değişkenini kullanın.

````

```bash

```
````
