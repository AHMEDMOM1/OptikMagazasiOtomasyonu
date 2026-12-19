# OPTIKA — Optik Mağazası Otomasyonu

## Fırat Üniversitesi · Teknoloji Fakültesi · Yazılım Mühendisliği Bölümü

**YMH219 — Nesne Tabanlı Programlama**  
**Proje uygulaması ve dokümantasyonu**  
**Hazırlayan:** Ahmed Al Hamed · 225541606  
**Proje yürütücüleri:** Dr. Öğr. Üyesi V. Cem Baydoğan · Arş. Gör. Beyzanur Durmuş  
**Tarih:** Aralık 2026

---

## Önsöz ve teşekkür

Bu projeyi geliştirirken destek olan aileme, arkadaşlarıma ve ders yürütücülerine teşekkür ederim. Uygulama ve rapor hazırlanırken yararlanılan kaynaklar 7. bölümde listelenmiştir.

## 1. Giriş

### 1.1 Projenin tanıtılması

OPTIKA, bir optik mağazasının müşteri, göz reçetesi, ürün, stok ve satış kayıtlarını tek bir Windows masaüstü uygulamasında yöneten bir otomasyondur. Yönetim paneli mağaza özetini ve son işlemleri gösterir; ayrı çalışma ekranları kayıtların aranmasını ve düzenlenmesini sağlar.

### 1.2 Projenin amacı

- Müşteri ve reçete bilgilerini ilişkili biçimde saklamak.
- Çerçeve, numaralı cam ve güneş gözlüğü ürünlerini türlerine özgü özelliklerle yönetmek.
- Satış sırasında stok, indirim ve KDV dahil tutarı doğrulamak; kayıt ile stok değişimini tek işlem olarak tamamlamak.
- Mağaza performansını grafikler ve listelerle görünür kılmak.
- Reçete için internet bağlantısı gerektirmeyen genel optik önerisi sunmak; isteğe bağlı çevrimiçi AI sağlayıcısı kullanmak.

### 1.3 Projenin kapsamı

Uygulama müşteri, göz reçetesi, katalog/stok, satış/kasa, raporlar, AI asistanı ve ayarlar ekranlarını içerir. Veriler EF Core ve SQLite ile tutulur. Uygulama Windows Forms ve DevExpress WinForms bileşenlerini kullanır.

AI önerileri genel bilgilendirme içindir; klinik reçete veya uzman değerlendirmesinin yerine geçmez. Çevrimiçi analiz, kullanıcı bir sağlayıcı anahtarı yapılandırdığında kullanılabilir.

### 1.4 Kullanılan teknolojiler

| Alan | Teknoloji |
| --- | --- |
| Dil ve çalışma zamanı | C# · .NET 8 · Windows Forms |
| Görsel bileşenler | DevExpress WinForms 24.1 |
| Veri erişimi | Entity Framework Core · SQLite |
| Grafikler | DevExpress Charts |
| Test | xUnit · SQLite in-memory · mock HTTP |
| Kaynak yönetimi | Git · GitHub Actions |

## 2. Proje planı

### 2.1 Sistemin kullanıcıları

Birincil kullanıcı optik mağazası çalışanı veya yöneticisidir. Kullanıcı müşteri/reçete kaydı açar, ürünleri ve stokları yönetir, satış oluşturur, raporları inceler ve gerektiğinde AI asistanına danışır. Uygulamada kullanıcı hesabı veya rol tabanlı yetkilendirme bulunmaz; yerel bilgisayara erişimi olan kullanıcı uygulamayı açabilir.

### 2.2 İş akışı ve zaman planı

Aşağıdaki Gantt, proje iş paketlerinin bağımlılığını gösteren planlama görünümüdür. Gün bazında gerçek çalışma kaydı tutulmadığından süreler verilmemiştir.

```mermaid
gantt
    title OPTIKA geliştirme iş paketleri
    dateFormat X
    axisFormat %s
    section Analiz ve tasarım
    İhtiyaçlar ve veri modeli       :a1, 0, 1
    Arayüz ve ekran tasarımı         :a2, after a1, 1
    section Uygulama
    Varlıklar ve veritabanı          :b1, after a1, 1
    Müşteri ve reçete ekranları      :b2, after b1, 1
    Ürün ve satış işlemleri          :b3, after b2, 1
    Raporlama ve AI                  :b4, after b3, 1
    section Doğrulama ve teslim
    Test ve hata düzeltme            :c1, after b4, 1
    Dokümantasyon ve paketleme       :c2, after c1, 1
```

### 2.3 İşlevsel ihtiyaçlar

1. Müşteri ekleme, arama, düzenleme ve silme; müşteriye reçete bağlama.
2. Reçetede sağ/sol göz ölçümlerini ve muayene bilgilerini kaydetme.
3. Çerçeve, cam ve güneş gözlüğü ekleme; stok/fiyat düzenleme ve ürünü silme.
4. Müşteri seçerek bir veya daha fazla ürünle satış oluşturma; indirim ve ödeme tipini kaydetme.
5. Satışla birlikte ürün stoklarını atomik olarak azaltma ve yetersiz stokta işlemi reddetme.
6. Ciro, kategori stoğu, kritik stok ve son satışları görüntüleme.
7. Reçete için çevrimdışı öneri sunma; anahtar ayarlanmışsa çevrimiçi AI yanıtı alma.
8. Başlangıç örnek verisini yalnızca boş veritabanında oluşturma.

### 2.4 İşlevsel olmayan ihtiyaçlar

- Formları veri erişiminden ayırmak; servis, varlık ve arayüz sorumluluklarını belirgin tutmak.
- Geçersiz müşteri, fiyat, indirim, adet ve stok değerlerini kaydetmeden önce doğrulamak.
- Satış kaydı ve stok değişimini veritabanı transaction'ı içinde tamamlamak.
- Para değerlerini Türk lirası ve iki ondalık basamakla göstermek.
- API anahtarlarını kaynak koda yazmamak; yerel ayar dosyası ve ortam değişkeni kullanmak.
- Temel iş kurallarını SQLite ve taklit HTTP kullanarak çevrimdışı doğrulayabilmek.

### 2.5 UML tasarımları

#### Use-case görünümü

```mermaid
flowchart LR
    U[Mağaza çalışanı]
    U --> C[Müşterileri yönet]
    U --> R[Reçete kaydet ve incele]
    U --> P[Ürün ve stok yönet]
    U --> S[Satış oluştur]
    U --> A[Raporları görüntüle]
    U --> I[AI önerisi iste]
    U --> T[Ayar ve veritabanı durumunu görüntüle]
    S -->|müşteri ve stok doğrulama| P
    I -->|isteğe bağlı anahtar| AI[Çevrimiçi AI sağlayıcısı]
```

#### Sınıf diyagramı

```mermaid
classDiagram
    class IKayitVarligi
    class IFiyatHesaplanabilir
    class OptikUrun {
      +Barkod string
      +Marka string
      +ModelAdi string
      +BirimFiyat decimal
      +StokAdedi int
      +KdvDahilFiyatHesapla() decimal
      +IndirimliFiyatHesapla(indirim) decimal
    }
    class CerceveUrunu
    class GozlukCamiUrunu
    class GunesGozluguUrunu
    class Musteri
    class GozRecetesi
    class SatisKaydi
    class SatisKalemi
    class OptikDbContext
    class SatisServisi
    class UrunYonetimServisi
    OptikUrun ..|> IKayitVarligi
    OptikUrun ..|> IFiyatHesaplanabilir
    OptikUrun <|-- CerceveUrunu
    OptikUrun <|-- GozlukCamiUrunu
    OptikUrun <|-- GunesGozluguUrunu
    Musteri "1" --> "0..*" GozRecetesi
    Musteri "1" --> "0..*" SatisKaydi
    GozRecetesi "0..1" --> "0..*" SatisKaydi
    SatisKaydi "1" *-- "1..*" SatisKalemi
    SatisKalemi "*" --> "1" OptikUrun
    OptikDbContext --> Musteri
    OptikDbContext --> OptikUrun
    SatisServisi --> OptikDbContext
    UrunYonetimServisi --> OptikDbContext
```

#### Satış etkinlik akışı

```mermaid
sequenceDiagram
    actor Kullanıcı
    participant Form as Satış formu
    participant Servis as SatisServisi
    participant DB as SQLite / EF Core
    Kullanıcı->>Form: Müşteri, ürün ve ödeme seç
    Form->>DB: Güncel ürün ve stok bilgisini oku
    Form-->>Kullanıcı: İndirimli, KDV dahil sepet tutarını göster
    Kullanıcı->>Form: Satışı tamamla
    Form->>Servis: müşteri, reçete, ödeme ve sepet
    Servis->>DB: Transaction başlat ve kayıtları doğrula
    Servis->>DB: Satış kalemlerini ekle ve stok düş
    DB-->>Servis: Kaydet ve commit
    Servis-->>Form: Başarı
    Form-->>Kullanıcı: Onay ve yenilenen özet
```

#### Satış etkinlik diyagramı

```mermaid
flowchart TD
    A([Başla]) --> B[Müşteri seç]
    B --> C[Ürün ve adet seç]
    C --> D{Stok yeterli mi?}
    D -- Hayır --> E[Uyarı göster ve sepete ekleme]
    E --> C
    D -- Evet --> F[İndirim ve KDV dahil toplamı hesapla]
    F --> G{Başka ürün var mı?}
    G -- Evet --> C
    G -- Hayır --> H[Ödeme tipini seç ve onayla]
    H --> I{Veritabanı transaction başarılı mı?}
    I -- Hayır --> J[Hata göster, stok değişikliğini geri al]
    I -- Evet --> K[Satışı ve yeni stoğu göster]
    J --> L([Bitiş])
    K --> L
```

### 2.6 Katmanlar arası tasarım

```mermaid
flowchart TB
    Forms[Windows Forms]
    Services[Uygulama servisleri]
    Entities[Alan varlıkları ve iş kuralları]
    Data[OptikDbContext / EF Core]
    SQLite[(SQLite)]
    AI[AI HTTP API]
    Forms --> Services
    Forms --> Data
    Services --> Entities
    Services --> Data
    Data --> SQLite
    Services --> AI
```

## 3. Projenin gerçekleştirilmesi

### 3.1 Modüller ve ekranlar

Arayüz Türkçedir. Ekranlar `Forms` altında; ortak renk, tipografi ve düzen yardımcıları `UI`/`Ui` altında yer alır.

| Ekran | İşlev |
| --- | --- |
| Ana panel | Müşteri, reçete, ürün, ciro ve stok özetleri; son satışlar ve kısayollar |
| Müşteriler | Müşteri profili, iletişim bilgisi, yüz şekli tercihi, arama ve kayıt yönetimi |
| Reçeteler | Sağ/sol göz değerleri, müşteri ilişkisi ve optik öneri |
| Ürün & Stok | Ürün kataloğu, ürün türleri, fiyat ve stok işlemleri; Excel/PDF ürün listesi dışa aktarma |
| Satış & Kasa | Müşteri/reçete, ürün sepeti, indirim, ödeme ve stok düşümü |
| Raporlar | Kategori cirosu, kategori stoğu, kritik stok ve son satış listesi |
| AI Optik Asistanı | Çevrimdışı reçete önerisi ve yapılandırılmış sağlayıcıyla çevrimiçi mağaza analizi |
| Ayarlar | Veritabanı sağlık bilgisi ve AI ayarlarının yapılandırılma durumu |

Mevcut ekran görüntüleri yönetim paneli ve rapor ekranı önizlemelerini içerir. Diğer formlar için ayrı ekran görüntüleri bu kaynak tesliminde henüz bulunmamaktadır.

![OPTIKA ana paneli](docs/images/optika-dashboard.png)

![OPTIKA rapor ekranı](docs/images/optika-reports.png)

### 3.2 Veritabanı tasarımı

`OptikDbContext` müşteri, reçete, ürün alt türleri, satış ve satış kalemlerini SQLite üzerinde yönetir. Bir satış kalemi satış kaydına aittir ve bir ürünü gösterir. Satışa isteğe bağlı olarak, aynı müşteriye ait reçete bağlanabilir.

```mermaid
erDiagram
    MUSTERI ||--o{ GOZ_RECETESI : sahip
    MUSTERI ||--o{ SATIS_KAYDI : alir
    GOZ_RECETESI o|--o{ SATIS_KAYDI : kullanilabilir
    SATIS_KAYDI ||--|{ SATIS_KALEMI : icerir
    OPTIK_URUN ||--o{ SATIS_KALEMI : satilir
    MUSTERI {
      int Id PK
      string TcKimlikNo
      string AdSoyad
      string Telefon
      string Eposta
      string YuzSekli
    }
    GOZ_RECETESI {
      int Id PK
      int MusteriId FK
      string ReceteNo
      decimal SagSph
      decimal SagCyl
      decimal SolSph
      decimal SolCyl
      decimal PdMesafesi
    }
    OPTIK_URUN {
      int Id PK
      string Barkod
      string KategoriAdi
      string Marka
      string ModelAdi
      decimal BirimFiyat
      int StokAdedi
    }
    SATIS_KAYDI {
      int Id PK
      int MusteriId FK
      int GozRecetesiId FK
      string OdemeTipi
      decimal ToplamTutar
      datetime SatisTarihi
    }
    SATIS_KALEMI {
      int Id PK
      int SatisKaydiId FK
      int OptikUrunId FK
      int Adet
      decimal BirimSatisFiyati
      decimal SatirToplami
    }
```

Ürün alt türleri EF Core TPH kalıtım eşlemesi ile saklanır. Çerçeve, numaralı cam ve güneş gözlüğüne ait türsel alanlar `OptikUrun` davranışını genişletir. Satış servisi transaction kullanır; stok aynı anda başka bir bağlantı tarafından değiştirilmişse concurrency kontrolü satışın eski stoğu ezmesini önler.

### 3.3 Çıktılar ve raporlar

Raporlar ekranında ciro ve stok grafikleri, kritik stoklar ve son satışlar görüntülenir. Ürün/stok ekranı ürün listesini Excel veya PDF olarak dışa aktarabilir. Kategori satış raporlarının uygulama içinden PDF dışa aktarımı mevcut değildir; grafik ve listeler ekranda görüntülenir.

## 4. Öngörülen eksiklikler ve geliştirme alanları

### 4.1 Planlanmış olup eksik kalanlar

- Her form için ayrı, rapora yerleştirilmiş çalışma zamanı ekran görüntüsü.
- Kurulum adımlarının ekran görüntüleriyle anlatımı ve doğrulanmış bir setup/installer paketi. `dotnet publish` ile self-contained Windows uygulaması üretilebilir; bu işlem kurulum sihirbazı oluşturmaz.
- Analitik rapor ekranı ve grafiklerini PDF'e aktarma.
- Resmî lisansla son paket üzerinde DevExpress lisans uyarısı olmadan doğrulama.

### 4.2 İçeriği geliştirecek modüller

- Kullanıcı girişi, roller ve denetim günlüğü.
- Otomatik veritabanı yedekleme, geri yükleme ve sürümlü migration akışı.
- Reçete geçmişi, randevu takibi ve satış sonrası iade/değişim.
- Barkod okuyucu entegrasyonu ve düşük stok bildirimleri.
- Gerçek AI sağlayıcısıyla, anahtar içermeyen entegrasyon doğrulaması ve sağlayıcı kullanım maliyeti sınırları.
- Tüm çalışma ekranları için otomatik görsel regresyon kontrolleri.

## 5. Proje teslimi ve çalıştırma

### Kaynak koddan çalıştırma

Windows 10/11, .NET 8 SDK ve DevExpress WinForms paket erişimi gerekir. Depo kökünde:

```powershell
dotnet restore OptikMagazasiOtomasyonu.sln
dotnet build OptikMagazasiOtomasyonu.sln --configuration Release
dotnet run --project OptikOtomasyonu/OptikOtomasyonu.csproj --configuration Release --no-build
```

İlk açılış veritabanını geçerli çalışma dizininde oluşturur ve örnek veri ekler. Sonraki açılışlarda aynı veritabanı kullanılır. AI anahtarı `appsettings.local.json` veya `GEMINI_API_KEY` / `NVIDIA_API_KEY` ortam değişkenleriyle tanımlanabilir. Anahtarsız kullanımda reçete önerileri çevrimdışı çalışır.

### Self-contained Windows yayını

```powershell
dotnet publish OptikOtomasyonu/OptikOtomasyonu.csproj --configuration Release --runtime win-x64 --self-contained true --output "$HOME\OptikDemo\app"
```

Bu yayın Windows çalıştırılabilir dosyasını ve .NET çalışma zamanını içerir; klasik bir setup.exe değildir. Paketleme öncesi DevExpress dağıtım lisansı doğrulanmalıdır. Uygulama ve yayın adımları için [DEMO_GUIDE.md](DEMO_GUIDE.md) kullanılabilir.

## 6. Sonuç

OPTIKA; müşteri, reçete, ürün, stok ve satış işlemlerini nesne yönelimli bir modelle birleştirir. Ürün kalıtımı ve çok biçimli fiyat hesaplaması, farklı ürün türlerinin vergi/indirim davranışını kapsar. EF Core ilişkileri veriyi kalıcı tutar; servisler satış, stok ve raporlama kurallarını uygular. Arayüz ekranları ortak görsel dil ve Türkçe metinlerle sunulur.

Proje; sınıf sorumluluğu, kalıtım, arayüz, kapsülleme, transaction, veri erişim katmanı ve test edilebilir servis kullanımı konularında uygulamalı deneyim sağladı. Mevcut sınırlar raporun 4. bölümünde açıkça listelenmiştir. Sürüm doğrulamasında Release derlemesi ve çevrimdışı testler kullanılmıştır; gerçek AI API çağrısı veya kurulum sihirbazı teslimi bu doğrulamaya dahil değildir.

## 7. Kaynaklar

1. Microsoft, [.NET 8 belgeleri](https://learn.microsoft.com/dotnet/).
2. Microsoft, [Windows Forms belgeleri](https://learn.microsoft.com/dotnet/desktop/winforms/).
3. Microsoft, [Entity Framework Core belgeleri](https://learn.microsoft.com/ef/core/).
4. DevExpress, [WinForms dokumentasyonu](https://docs.devexpress.com/WindowsForms/2162/controls-and-libraries).
5. xUnit, [resmî belgeler](https://xunit.net/).
6. Depo ve kaynak kod: [AHMEDMOM1/OptikMagazasiOtomasyonu](https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu).
7. Ders için sağlanan *NTP-ÖrnekRapor Dosyası.pdf*, Fırat Üniversitesi, YMH219.

---

**Doğrulama notu:** Kaynak teslimindeki ekran görselleri ana panel ve rapor önizlemesiyle sınırlıdır. PDF örneğindeki her forma ait görsel ve kurulum sihirbazı gereksinimleri tamamlanmış teslim olarak değerlendirilmemelidir.
