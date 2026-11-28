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

### Ekran Görüntüleri

### REST API Uçları

### MCP Araçları
