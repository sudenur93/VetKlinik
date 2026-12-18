# VetKlinik – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| | Öğrenci 1 | Öğrenci 2 |
| --- | --- | --- |
| Öğrenci No | B241200068 | B241200061 |
| Ad Soyad | Sude Nur Yurt | İbrahim Can Güleç |
| Ders Grubu | (hocanın grubu) | (hocanın grubu) |

**GitHub:** https://github.com/sudenur93/VetKlinik

---

## 1. Özet

Sakarya Üniversitesi Web Programlama dersi 2026-2027 Güz dönemi proje ödevidir.

VetKlinik, bir veteriner kliniğinin hizmetlerini, hekim müsaitliğini, evcil hayvan ve aşı kayıtlarını ve randevuları yöneten bir ASP.NET Core MVC uygulamasıdır. Randevu saati; hekimin haftalık çalışma aralığı, hizmet süresi ve mevcut randevulara bakılarak hesaplanır. İptal veya red edilen saatler yeniden açılır.

Uygulama bir REST API ve bir MCP (Model Context Protocol) sunucusu da içerir. Böylece tarayıcı dışındaki bir asistan, aynı iş kurallarıyla hizmet / veteriner / boş saat ve (giriş sonrası) randevu işlemlerini yapabilir.

## 2. Gereksinim karşılama

| Ödev maddesi | Nerede |
| --- | --- |
| ASP.NET Core MVC, .NET 10 | `VetKlinik/` |
| EF Core Code First, SQLite | `Data/`, `Migrations/` |
| Identity, roller | Admin, Veteriner, Üye |
| Evcil hayvan CRUD + sahiplik | `EvcilHayvanlarController` — başkasının kaydı 404 |
| Aşı takibi | Hayvan detayı, gecikti / yaklaşıyor |
| Randevu, çakışma, onay | `MusaitlikServisi`, üye / veteriner / admin |
| REST API + LINQ | `/api/hizmetler`, `/api/veterinerler`, `/api/musaitlik`, `/api/randevular` |
| MCP | `VetKlinik.Mcp` + `.vscode/mcp.json` |

## 3. Roller

| Rol | Ne yapar |
| --- | --- |
| **Admin** | Hizmet, veteriner (hesap), müsaitlik, tüm randevular (filtre, iptal) |
| **Veteriner** | Kendi randevularını onaylar / reddeder / muayene notuyla tamamlar |
| **Üye** | Hayvan ve aşı, randevu alma ve iptal |

Demo hesaplar (şifre `sau`):

| Rol | E-posta |
| --- | --- |
| Admin | b241200068@sakarya.edu.tr |
| Veteriner | ayse.yilmaz@vetklinik.local |
| Veteriner | mehmet.kaya@vetklinik.local |

Üye siteden kayıt olur (en az 3 karakter şifre). Yeni kayıt **Üye** rolüne yazılır.

## 4. Randevu kuralı (sözlüde anlatılacak)

`Services/MusaitlikServisi.cs`:

1. Veteriner o hizmeti veriyor mu?
2. Seçilen gün için `VeterinerMusaitlik` aralıkları 15 dakikalık adımlarla taranır.
3. Aday saat + hizmet süresi çalışma bitişini aşmamalıdır.
4. Geçmiş saatler elenir.
5. Durumu **İptalEdildi** veya **Reddedildi** olmayan randevularla çakışan adaylar elenir.
6. Kayıt öncesi `SaatUygunMu` aynı hesabı tekrar çalıştırır (çift rezervasyon yok).

Randevu anındaki ücret `Randevu.Ucret` alanına kopyalanır; hizmet fiyatı sonradan değişse bile eski kayıt bozulmaz.

## 5. Teknolojiler

| Alan | Teknoloji |
| --- | --- |
| Çatı | ASP.NET Core MVC (.NET 10 LTS), C# |
| Veri | SQLite, EF Core (Code First, Migration), LINQ |
| Kimlik | ASP.NET Core Identity |
| API | JSON, DTO; 401 / 404 / 409 |
| MCP | `ModelContextProtocol` (stdio) |
| Ön yüz | Bootstrap 5, Bootstrap Icons, Nunito, unDraw |

## 6. Kurulum

```bash
git clone https://github.com/sudenur93/VetKlinik.git
cd VetKlinik/VetKlinik
dotnet run
```

Tarayıcı: `http://localhost:5140` (port `dotnet run` çıktısında farklı olabilir).

İlk çalışmada `Migrate` ve seed çalışır: hizmetler, iki hekim, Pzt–Cuma 09:00–12:00 ve 13:00–17:00. `app.db` git'e eklenmez.

## 7. REST API

Giriş gerektirmez:

| Metot | Adres |
| --- | --- |
| GET | `/api/hizmetler` |
| GET | `/api/hizmetler/{id}` |
| GET | `/api/veterinerler` |
| GET | `/api/veterinerler/{id}` |
| GET | `/api/musaitlik?veterinerId=1&hizmetId=1&tarih=2026-12-21` |

Üye (önce `POST /api/giris` — gövde `email`, `sifre`):

| Metot | Adres |
| --- | --- |
| GET | `/api/randevular` |
| POST | `/api/randevular` |
| DELETE | `/api/randevular/{id}` |

Girişsiz korumalı adres **401**. Dolu veya geçmiş saat **409**. Başkasının hayvanı veya randevusu **404**.

## 8. MCP

Proje: `VetKlinik.Mcp`. Web açıkken Cursor `.vscode/mcp.json` içindeki `vetklinik` sunucusu.

`VETKLINIK_API` varsayılan `http://localhost:5140`.

| Araç | İş |
| --- | --- |
| HizmetleriListele | Hizmet listesi |
| VeterinerleriListele | Hekim listesi |
| VeterinerDetay | Hizmet ve çalışma saatleri |
| MusaitSaatler | Boş `HH:mm` |
| GirisYap | Üye e-posta / şifre |
| Randevularim | Randevu listesi |
| RandevuOlustur | Yeni randevu |
| RandevuIptalEt | İptal |

## 9. Veritabanı modeli

EF Core Code First. Kullanıcı ve rol tabloları Identity’dendir.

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

- `Gun`: 0 Pazar … 6 Cumartesi.
- `Randevu.Durum`: Bekliyor, Onaylandi, Reddedildi, Tamamlandi, IptalEdildi.
- `Randevu.Bitis` = başlangıç + hizmet süresi.
- Veteriner–hizmet çoka çok (ara tablo).
- Randevusu olan veteriner veya hizmet silinemez (`Restrict`). Hayvan silinince aşı ve randevu silinir (`Cascade`).
- Boş olabilir: ırk, fotoğraf, hizmet açıklaması, telefon, sonraki doz, muayene notu.

## 10. İş bölümü (özet)

| Sude Nur Yurt | İbrahim Can Güleç |
| --- | --- |
| Seed, aşı, veteriner paneli, admin randevu, MCP iskeleti, tema iskeleti | Evcil hayvan CRUD, randevu alma / iptal, REST randevu API, MCP randevu araçları, unDraw, giriş-kayıt Türkçe |

Ayrıntılı commit geçmişi GitHub’dadır.

## 11. Ekran görüntüleri
### Ana sayfa

![Ana sayfa](docs/ana-sayfa.png)

### Randevu alma

![Randevu al](docs/randevual.png)

### Randevularım

![Randevularım](docs/randevularim.png)

### Veteriner paneli

![Veteriner paneli](docs/veteriner-paneli.png)

### Admin randevu listesi

![Admin randevular](docs/admin-randevular.png)

### REST API (`GET /api/hizmetler`)

![Hizmet API](docs/api-hizmetler.png)


## 12. Görseller

İllüstrasyonlar [unDraw](https://undraw.co) kaynağındandır.