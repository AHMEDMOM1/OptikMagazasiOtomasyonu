# FIRAT ÜNİVERSİTESİ / TEKNOLOJİ FAKÜLTESİ
## Yazılım Mühendisliği Bölümü
## YMH219 – NESNE TABANLI PROGRAMLAMA

### Dersi Proje Uygulaması ve Dokümantasyonu

**Proje Adı:** Optik Mağazası ve Reçete Takip Otomasyonu (OptikMagazasiOtomasyonu)  
**Geliştiren:** 225541606 Ahmed AL HAMED  
**GitHub:** [https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu](https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu)  
**Proje Yürütücüleri:** Dr. Öğr. Üyesi V. Cem BAYDOĞAN & Arş. Gör. Beyzanur DURMUŞ  
**Tarih:** ARALIK – 2026

---

## ÖNSÖZ VE TEŞEKKÜR

Bu proje, Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü bünyesinde verilen YMH219 Nesne Tabanlı Programlama dersi kapsamında, modern yazılım geliştirme prensiplerini (OOP, SOLID, Design Patterns) gerçek dünya senaryolarına uygulamak amacıyla geliştirilmiştir. Optik sektöründeki karmaşık reçete hesaplamaları ve stok yönetim süreçlerini kolaylaştırmayı hedefleyen bu çalışmada, yapay zeka destekli asistan entegrasyonu ile yenilikçi bir yaklaşım sergilenmiştir.

Proje süresince değerli yönlendirmeleriyle ufkumu açan hocalarım Dr. Öğr. Üyesi V. Cem BAYDOĞAN ve Arş. Gör. Beyzanur DURMUŞ'a teşekkürlerimi sunarım.

**Ahmed AL HAMED**  
225541606

---

## 1. GİRİŞ

### 1.1. Projenin Tanıtılması
OptikMagazasiOtomasyonu, bir optik mağazasının günlük operasyonlarını (müşteri kaydı, reçete takibi, stok yönetimi, satış ve raporlama) tek bir merkezden yöneten, .NET 8.0 tabanlı bir Windows Forms uygulamasıdır. Uygulama, "Google Stitch Luxury-Clinical" tasarım dilini kullanarak kullanıcıya üst düzey bir deneyim sunar.

### 1.2. Projenin Amacı
Projenin temel amacı, optik mağazalarında manuel olarak yürütülen süreçleri dijitalleştirerek hata payını minimize etmek, stok takibini otomatize etmek ve NVIDIA/Gemini yapay zeka modelleri aracılığıyla optisyenlere reçete analizi ve ürün önerisi konusunda asistanlık yapmaktır.

### 1.3. Projenin Kapsamı
- Müşteri ve Reçete Yönetimi (SPH, CYL, AX, PD değerleri takibi).
- Ürün ve Stok Yönetimi (Çerçeve, Cam, Güneş Gözlüğü kategorileri).
- Satış ve Kasa İşlemleri (İndirim ve KDV hesaplamaları).
- AI Optik Asistanı (Reçeteye göre cam ve çerçeve önerisi).
- PDF Raporlama ve Grafiksel Analizler.

### 1.4. Kullanılacak Teknolojiler
- **Dil:** C# 12.0 (.NET 8.0 Windows Forms)
- **UI Kütüphanesi:** DevExpress WinForms v24.1 (XtraForm, GridControl, ChartControl)
- **Veritabanı:** SQLite (Microsoft.EntityFrameworkCore.Sqlite 8.0.11)
- **Yapay Zeka:** NVIDIA Nemotron 3 Ultra & Google Gemini 3 Flash
- **Raporlama:** DevExpress PDF Export & Reporting

---

## 2. PROJE PLANI

### 2.1. Sistemin Kullanıcıları
Sistem, temel olarak "Mağaza Yöneticisi" ve "Optisyen/Satış Danışmanı" rollerine hitap etmektedir. Yönetici tüm finansal raporlara erişebilirken, optisyenler müşteri ve reçete süreçlerini yönetir.

### 2.2. GANT İş Akış Diyagramı
```mermaid
gantt
    title Optik Otomasyonu Geliştirme Süreci (Aralık 2026)
    dateFormat  YYYY-MM-DD
    section Analiz ve Tasarım
    Gereksinim Analizi       :done, des1, 2026-12-01, 3d
    Veritabanı Modelleme     :done, des2, 2026-12-04, 2d
    section Geliştirme
    Entity ve Data Katmanı   :active, dev1, 2026-12-06, 4d
    UI Tasarımı (Stitch)     :active, dev2, 2026-12-10, 5d
    AI Servis Entegrasyonu   :dev3, 2026-12-15, 3d
    section Test ve Teslim
    Birim Testleri           :test1, 2026-12-18, 3d
    Setup Oluşturma          :test2, 2026-12-21, 2d
    Final Raporu Hazırlama   :test3, 2026-12-23, 2d
```

### 2.3. İşlevsel İhtiyaçlar (Olmazsa Olmazlar)
- Müşteri bilgilerinin ve optik reçetelerin eksiksiz kaydedilmesi.
- Stok miktarının satış sonrası otomatik düşülmesi.
- Kritik stok seviyesindeki ürünlerin uyarı vermesi.
- Satış verilerinin PDF formatında raporlanabilmesi.

### 2.4. İşlevsel Olmayan İhtiyaçlar (İlave Özellikler)
- **AI Asistan:** Reçete değerlerine göre en uygun cam indeksini önerme.
- **Lüks Tasarım:** Stitch Tema Yönetici ile tutarlı renk paleti.
- **Hız:** SQLite ile milisaniye mertebesinde veri erişimi.

### 2.5. UML Diyagramları

#### 2.5.1 Class Diagram
```mermaid
classDiagram
    class IKayitVarligi {
        <<interface>>
        +int Id
        +DateTime OlusturmaTarihi
        +OzetBilgiGetir() string
    }
    class IFiyatHesaplanabilir {
        <<interface>>
        +KdvDahilFiyatHesapla() decimal
        +IndirimliFiyatHesapla(decimal) decimal
    }
    class OptikUrun {
        <<abstract>>
        +string Barkod
        +string Marka
        +decimal BirimFiyat
        +int StokAdedi
    }
    IKayitVarligi <|.. OptikUrun
    IFiyatHesaplanabilir <|.. OptikUrun
    OptikUrun <|-- CerceveUrunu
    OptikUrun <|-- GozlukCamiUrunu
    OptikUrun <|-- GunesGozluguUrunu
    Musteri "1" *-- "n" GozRecetesi
    SatisKaydi "1" *-- "n" SatisKalemi
```

#### 2.5.2 Activity Diagram (Satış Süreci)
```mermaid
flowchart TD
    A[Başla] --> B[Müşteri Seç]
    B --> C{Reçete Var mı?}
    C -- Evet --> D[Reçete Seç]
    C -- Hayır --> E[Ürünleri Sepete Ekle]
    D --> E
    E --> F[Ödeme Tipi Belirle]
    F --> G[Stok Güncelle ve Kaydet]
    G --> H[PDF Fatura Üret]
    H --> I[Bitir]
```

#### 2.5.3 Use-Case Diagram
```mermaid
flowchart LR
    Optisyen((Optisyen))
    Admin((Yönetici))
    UC1(Müşteri Kaydı)
    UC2(Reçete Analizi)
    UC3(Satış Yap)
    UC4(Stok Yönetimi)
    UC5(Finansal Raporlar)
    
    Optisyen --> UC1
    Optisyen --> UC2
    Optisyen --> UC3
    Admin --> UC4
    Admin --> UC5
```

#### 2.5.4 Sequence Diagram (AI Asistan Sorgusu)
```mermaid
sequenceDiagram
    participant U as Kullanıcı
    participant F as AiAsistanForm
    participant S as GeminiOptikAsistanServisi
    participant A as Gemini API
    
    U->>F: Reçete Seç ve Soru Sor
    F->>S: ReceteyeGoreOneriAlAsync(recete)
    S->>A: POST /v1/chat/completions
    A-->>S: JSON Response (Öneri)
    S-->>F: Metin Sonucu
    F->>U: Öneriyi Ekranda Göster
```

#### 2.5.5 Interaction Diagram
```mermaid
flowchart TD
    UI[UI Forms] -- Veri Talebi --> Repo[EfRepository]
    Repo -- Sorgu --> DB[(SQLite db)]
    DB -- Veri Seti --> Repo
    Repo -- Entity Listesi --> UI
```

---

## 3. PROJE GERÇEKLEŞTİRİLMESİ

### 3.1. Modüllerin ve Tüm Formların Tasarımı
1.  **AnaForm:** Uygulamanın merkezi. Sol tarafta Midnight Navy (#0F172A) navigasyon menüsü ve üstte KPI kartları (Toplam Satış, Kritik Stok vb.) bulunur.
2.  **Müşteriler:** Müşteri CRUD işlemleri ve yüz şekli tanımlama.
3.  **Reçeteler:** SPH, CYL, AX değerlerinin girildiği klinik ekran.
4.  **Ürün & Stok:** Ürünlerin teknik detayları (Cam indeksi, UV koruma vb.) ile yönetimi.
5.  **Satış & Kasa:** Dinamik sepet yönetimi ve ödeme işlemleri.
6.  **AI Optik Asistanı:** NVIDIA/Gemini modelleri ile entegre danışmanlık ekranı.
7.  **Raporlar:** Satış grafiklerinin ve ciro analizlerinin sunulduğu ekran.

### 3.2. Veritabanı Tasarımı
Entity Framework Core kullanılarak TPH (Table-Per-Hierarchy) yaklaşımı benimsenmiştir. `Urunler` tablosu `UrunTipi` diskriminatörü ile tüm ürün çeşitlerini saklar.

```mermaid
erDiagram
    MUSTERI ||--o{ GOZ_RECETESI : "sahiptir"
    MUSTERI ||--o{ SATIS_KAYDI : "yapar"
    SATIS_KAYDI ||--|{ SATIS_KALEMI : "içerir"
    OPTIK_URUN ||--o{ SATIS_KALEMI : "satılır"
    
    MUSTERI {
        int Id
        string TcKimlikNo
        string AdSoyad
    }
    OPTIK_URUN {
        int Id
        string Barkod
        string UrunTipi
        decimal BirimFiyat
    }
```

### 3.3. Çıktılar & Raporlar
Uygulama, `UrunStokForm` ve `RaporGrafikForm` üzerinden DevExpress `ExportToPdf` metodunu kullanarak profesyonel PDF raporları üretir. Bu raporlar mağaza logosu, tarih ve tablo verilerini içerir.

---

## 4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER

### 4.1. Eksik Kalan Modüller
- SMS Entegrasyonu: Müşterilere randevu hatırlatma SMS'i gönderimi zaman kısıtı nedeniyle simüle edilmiştir.
- Çoklu Dil Desteği: Şu an için sadece Türkçe dil desteği mevcuttur.

### 4.2. İçeriği Zenginleştirecek Modüller
- Sanal Gözlük Deneme (AR): Kamera üzerinden müşterinin yüzünde gözlük denemesi yapabileceği bir modül eklenebilir.
- Barkod Yazıcı Entegrasyonu: Ürün girişinde otomatik etiket basımı.

---

## 5. PROJE TESLİM

Proje, son kullanıcıya kolay kurulum sağlamak amacıyla bir yükleyici paketi ile sunulmaktadır.
- **Kurulum Dosyası:** `installer/OptikMagazasiOtomasyonu_Setup.exe`
- **Kurulum Adımları:**
    1. `Build-Setup.ps1` betiği çalıştırılarak güncel derleme alınır.
    2. Oluşturulan `.exe` dosyası çalıştırılır.
    3. Kurulum sihirbazı takip edilerek uygulama `C:\Program Files\OptikOtomasyonu` dizinine kurulur.
    4. Masaüstü kısayolu ile uygulama başlatılır.

---

## 6. SONUÇ

Bu projede, Nesne Tabanlı Programlamanın temel taşları olan kalıtım, arayüzler ve çok biçimlilik (polymorphism) kullanılarak sürdürülebilir bir mimari inşa edilmiştir. DevExpress kütüphanesi ile endüstriyel standartlarda bir UI sunulmuş, SQLite ile taşınabilirlik sağlanmıştır. Yapay zeka entegrasyonu, projenin sadece bir kayıt tutma aracı değil, aynı zamanda bir karar destek sistemi olmasını sağlamıştır. Geliştirme süreci, C# ve .NET 8.0 ekosistemindeki yetkinliğimi artırmış, katmanlı mimari (N-Tier) konusunda pratik deneyim kazandırmıştır.

---

## 7. KAYNAKLAR

1.  Microsoft .NET Documentation: [https://learn.microsoft.com/en-us/dotnet/](https://learn.microsoft.com/en-us/dotnet/)
2.  DevExpress WinForms Controls: [https://docs.devexpress.com/WindowsForms/](https://docs.devexpress.com/WindowsForms/)
3.  Entity Framework Core Docs: [https://learn.microsoft.com/en-us/ef/core/](https://learn.microsoft.com/en-us/ef/core/)
4.  Google Gemini API Reference: [https://ai.google.dev/docs](https://ai.google.dev/docs)
5.  GitHub Repository: [https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu](https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu)
