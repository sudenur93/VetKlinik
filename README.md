# VetKlinik – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

|            | Öğrenci 1              | Öğrenci 2              |
| ---------- | ---------------------- | ---------------------- |
| Öğrenci No | B241200068             | B241200061             |
| Ad Soyad   | Sude Nur Yurt          | İbrahim Can Güleç      |
| Ders Grubu | Bilişim Sistemleri Müh | Bilişim Sistemleri Müh |

**GitHub:** https://github.com/sudenur93/VetKlinik

## Proje hakkında

Sakarya Üniversitesi Web Programlama dersi 2026-2027 Güz dönemi proje ödevidir.

VetKlinik, veteriner kliniğinin hizmetlerini, hekim müsaitliğini, evcil hayvan ve aşı kayıtlarını ve randevuları yöneten bir ASP.NET Core MVC uygulamasıdır. Randevu saati hekimin çalışma aralığı, hizmet süresi ve mevcut randevulara bakılarak hesaplanır. İptal veya red edilen saatler tekrar açılır.

Uygulama bir REST API ve bir MCP (Model Context Protocol) sunucusu da içerir.

## Özellikler

- Hizmet tanımlama (süre ve ücret)
- Veteriner, uzmanlık, verdiği hizmetler ve haftalık müsaitlik
- Üyelik ve evcil hayvan CRUD (yalnızca sahibi)
- Aşı kayıtları, gecikme / yaklaşıyor etiketleri
- Çakışma kontrollü randevu; üye iptali; veteriner onay / red / tamamlama; admin listesi ve iptal
- Muayene notu
- Roller: Admin, Veteriner, Üye
- REST API (LINQ, DTO, 401 / 404 / 409)
- MCP sunucusu (`VetKlinik.Mcp`)

## Teknolojiler

| Alan       | Teknoloji                                     |
| ---------- | --------------------------------------------- |
| Çatı       | ASP.NET Core MVC (.NET 10 LTS), C#            |
| Veritabanı | SQLite, EF Core (Code First, Migration), LINQ |
| Kimlik     | ASP.NET Core Identity                         |
| Yapay zekâ | ModelContextProtocol (C# SDK, stdio)          |
| Ön yüz     | Bootstrap 5, HTML5, CSS, JavaScript           |

## Kurulum

Gereksinim: [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/sudenur93/VetKlinik.git
cd VetKlinik/VetKlinik
dotnet run
```

İlk çalışmada migration ve seed çalışır. `app.db` git'e eklenmez.

Tarayıcı: `http://localhost:5140` (port farklıysa `dotnet run` çıktısındaki adresi kullanın).

### Demo hesaplar

Şifrelerin hepsi: `sau`

| Rol       | E-posta                     |
| --------- | --------------------------- |
| Admin     | b241200068@sakarya.edu.tr   |
| Veteriner | ayse.yilmaz@vetklinik.local |
| Veteriner | mehmet.kaya@vetklinik.local |

Üye için siteden Kayıt Ol. Şifre en az 3 karakter.

Seed: Genel Muayene, Aşı Uygulaması, Tırnak ve Tüy Bakımı, Diş Bakımı; iki hekim; Pazartesi–Cuma 09:00–12:00 ve 13:00–17:00.

## REST API

Giriş gerektirmez:

| Metot | Adres                                                      |
| ----- | ---------------------------------------------------------- |
| GET   | `/api/hizmetler`                                           |
| GET   | `/api/hizmetler/{id}`                                      |
| GET   | `/api/veterinerler`                                        |
| GET   | `/api/veterinerler/{id}`                                   |
| GET   | `/api/musaitlik?veterinerId=1&hizmetId=1&tarih=2026-12-14` |

İsteğe bağlı sorgular: `ara`, `enFazlaUcret`, `hizmetId`, `uzmanlik`.

Üye (önce giriş):

| Metot  | Adres                  | Gövde                                                                                |
| ------ | ---------------------- | ------------------------------------------------------------------------------------ |
| POST   | `/api/giris`           | `{"email":"...","sifre":"sau"}`                                                      |
| POST   | `/api/cikis`           |                                                                                      |
| GET    | `/api/randevular`      |                                                                                      |
| GET    | `/api/randevular/{id}` |                                                                                      |
| POST   | `/api/randevular`      | `{"evcilHayvanId":1,"hizmetId":1,"veterinerId":1,"baslangic":"2026-12-14T11:00:00"}` |
| DELETE | `/api/randevular/{id}` |                                                                                      |

Girişsiz korumalı adres **401**. Dolu veya geçmiş saat **409**. Başkasının kaydı **404**.

## MCP

Proje: `VetKlinik.Mcp`. Web uygulaması açıkken Cursor içinde `.vscode/mcp.json` dosyasındaki `vetklinik` sunucusunu başlatın.

Ortam değişkeni: `VETKLINIK_API` (varsayılan `http://localhost:5140`).

| Araç                 | Açıklama                      |
| -------------------- | ----------------------------- |
| HizmetleriListele    | Hizmet listesi                |
| VeterinerleriListele | Hekim listesi                 |
| VeterinerDetay       | Hizmetler ve çalışma saatleri |
| MusaitSaatler        | Boş saatler (`HH:mm`)         |
| GirisYap             | Üye e-posta ve şifre          |
| Randevularim         | Giriş yapanın randevuları     |
| RandevuOlustur       | Yeni randevu                  |
| RandevuIptalEt       | Randevu iptali                |

## Veritabanı modeli

## Veritabanı modeli

Veritabanı Entity Framework Core Code First ile C# modellerinden üretilir. Kullanıcı ve rol tabloları ASP.NET Core Identity’den gelir.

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
        string Irk
        date DogumTarihi
        decimal Kilo
        string FotografYolu
        string SahipId FK
    }
    AsiKaydi {
        int Id PK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
        int EvcilHayvanId FK
    }
    Hizmet {
        int Id PK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
    }
    Veteriner {
        int Id PK
        string AdSoyad
        string UzmanlikAlani
        string Telefon
        string KullaniciId FK
    }
    VeterinerMusaitlik {
        int Id PK
        int Gun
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
        datetime Bitis
        decimal Ucret
        int Durum
        string MuayeneNotu
        datetime OlusturmaTarihi
    }
```

**Alan notları**

- `EvcilHayvan.Irk`, `FotografYolu`, `Hizmet.Aciklama`, `Veteriner.Telefon`, `Veteriner.KullaniciId`, `AsiKaydi.SonrakiDozTarihi`, `Randevu.MuayeneNotu` boş olabilir.
- `VeterinerMusaitlik.Gun`: 0 Pazar … 6 Cumartesi (`DayOfWeek`).
- `Randevu.Bitis` = `Baslangic` + hizmet süresi.
- `Randevu.Durum`: Bekliyor, Onaylandi, Reddedildi, Tamamlandi, IptalEdildi.
- `Randevu.Ucret` randevu anındaki hizmet ücretidir; fiyat sonradan değişse bile eski kayıt bozulmaz.

**İlişkiler**

- Bir üyenin birden fazla evcil hayvanı olabilir; her hayvanın birden fazla aşı kaydı ve randevusu olabilir.
- Veteriner ile Hizmet çoka çoktur; ara tabloyu EF Core üretir.
- Her veterinerin haftalık saatleri `VeterinerMusaitlik` tablosundadır
  İlişkiler:

- Bir üyenin birden fazla evcil hayvanı olabilir.
- Veteriner ve hizmet çoka çok bağlıdır.
- Randevu yalnızca müsaitlik aralığında ve çakışmayan saatte alınır.
- Randevusu olan veteriner veya hizmet silinemez. Hayvan silinince aşı ve randevular silinir.
- `Randevu.Ucret` alanı, hizmet fiyatı değişse bile randevu anındaki ücreti saklar.

## Ekran görüntüleri

Teslim dosyasına ana sayfa, randevu alma, Randevularım, veteriner paneli ve admin randevu listesi görsellerini ekleyin.

## Görseller

Ana sayfa ve boş durum illüstrasyonları [unDraw](https://undraw.co) kaynağındandır.
