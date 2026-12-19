# YMH219 Nesne Tabanlı Programlama Dönem Projesi Sunum ve Canlı Demo Rehberi

## 1. Proje Kimliği
*   **Proje Adı:** Optik Mağazası Otomasyonu (Stitch Luxury-Clinical UI)
*   **Öğrenci:** 225541606 - Ahmed AL HAMED
*   **Danışmanlar:** Dr. Öğr. Üyesi V. Cem BAYDOĞAN & Arş. Gör. Beyzanur DURMUŞ
*   **Dönem:** ARALIK - 2026
*   **Teknoloji Yığını:** .NET 8.0, WinForms, DevExpress v24.1, EF Core 8.0 (SQLite), NVIDIA Nemotron 3 Ultra AI.

---

## 2. 10 Dakikalık Canlı Demo Senaryosu (Adım Adım)

### Adım 1: Açılış ve Dashboard (1 Dakika)
*   **Eylem:** Uygulamayı başlatın (`AnaForm`).
*   **Anlatım:** "Sayın hocalarım, projemde Google Stitch tasarım dilini kullanarak modern ve klinik bir arayüz hedefledim. Sol tarafta `Deep Midnight Navy` (#0F172A) renginde navigasyon menümüz, üstte ise anlık durumu gösteren 4 adet KPI kartımız (Toplam Müşteri, Kritik Stok, Günlük Ciro, Bekleyen Randevu) bulunmaktadır."
*   **Görsel Vurgu:** `StitchTemaYonetici` tarafından dinamik oluşturulan kartlardaki `Optical Teal` vurgularını gösterin.

### Adım 2: Müşteri ve Reçete Yönetimi + AI Asistan (3 Dakika)
*   **Eylem:** `Müşteriler` formuna gidin, yeni bir müşteri ekleyin. Ardından `Reçeteler` formuna geçin.
*   **Anlatım:** "Müşteri bilgilerini girdikten sonra, hastanın göz reçetesini sisteme kaydediyoruz. Burada projemin en güçlü yanlarından biri olan **AI Optik Asistanı** devreye giriyor. NVIDIA Nemotron 3 Ultra motorunu kullanarak, girilen SPH, CYL ve Aks değerlerine göre hastaya en uygun cam indeksini ve çerçeve tipini otomatik öneriyoruz."
*   **Görsel Vurgu:** AI butonuna basın ve gelen teknik öneri metnini gösterin.

### Adım 3: Ürün Stok ve PDF Raporlama (2 Dakika)
*   **Eylem:** `Ürün & Stok` formuna gidin. Bir `Güneş Gözlüğü` veya `Çerçeve` ekleyin.
*   **Anlatım:** "Ürün yönetiminde OOP'nin kalıtım (inheritance) özelliğini kullandım. `OptikUrun` abstract sınıfından türeyen Çerçeve, Cam ve Güneş Gözlüğü sınıflarımız var. Stok listesini tek tıkla **YMH219 zorunlu teslimatı** olan PDF formatında dışa aktarabiliyoruz."
*   **Görsel Vurgu:** `PDF Dışa Aktar` butonuna basın ve oluşan profesyonel raporu açın.

### Adım 4: Satış ve Kasa İşlemi (2 Dakika)
*   **Eylem:** `Satış & Kasa` formuna gelin. Bir müşteri seçin, sepete ürün ekleyin ve satışı tamamlayın.
*   **Anlatım:** "Satış ekranında `IFiyatHesaplanabilir` arayüzü sayesinde KDV ve indirim hesaplamaları polimorfik olarak yapılıyor. Stok miktarı yetersizse sistem `YetersizStokException` fırlatarak hatalı satışı engelliyor."
*   **Görsel Vurgu:** Satış sonrası stok adedinin otomatik düştüğünü `GridControl` üzerinde gösterin.

### Adım 5: Raporlar ve Kapanış (2 Dakika)
*   **Eylem:** `Raporlar` formundaki `ChartControl` grafiklerini gösterin.
*   **Anlatım:** "Son olarak, mağaza performansını kategori bazlı ciro grafikleriyle izleyebiliyoruz. Projemin kurulum dosyası `installer/` dizini altında `Setup.exe` olarak hazırdır ve 7 bölümlük akademik raporum GitHub reposunda mevcuttur."

---

## 3. Akademik Savunma: 10 Kritik OOP Sorusu ve Cevapları

**S1: Neden `OptikUrun` sınıfını `abstract` olarak tanımladın?**
*   **Cevap:** Çünkü mağazada soyut bir "ürün" satılamaz. Satılan şey ya bir çerçevedir ya da bir camdır. `abstract` yaparak bu sınıftan doğrudan nesne üretilmesini (instantiation) engelledim ve alt sınıflar için ortak bir şablon oluşturdum.

**S2: `IKayitVarligi` arayüzü (interface) projede ne işe yarıyor?**
*   **Cevap:** Veritabanına kaydedilecek tüm sınıfların (Müşteri, Ürün, Reçete) mutlaka bir `Id` ve `OlusturmaTarihi` içermesini garanti altına alıyor. Bu sayede `EfRepository<T>` sınıfım tüm varlıklar için ortak metodları çalıştırabiliyor.

**S3: Polimorfizm (Çok Biçimlilik) örneği verir misin?**
*   **Cevap:** `IFiyatHesaplanabilir` arayüzündeki `KdvDahilFiyatHesapla()` metodu. Çerçeve ürünlerinde KDV %20 iken, tıbbi cihaz statüsündeki gözlük camlarında farklı oranlar uygulanabilir. Her sınıf bu metodu kendi ihtiyacına göre `override` eder.

**S4: `Encapsulation` (Kapsülleme) ilkesini nasıl uyguladın?**
*   **Cevap:** Sınıf içindeki alanları (fields) `private` tutarak bunlara sadece `public properties` üzerinden erişim sağladım. Örneğin, stok adedi set edilirken negatif değer girilmesi property içinde kontrol edilerek engellenebilir.

**S5: Veritabanı mimarinde neden `TPH (Table-Per-Hierarchy)` kullandın?**
*   **Cevap:** `OptikUrun` hiyerarşisindeki tüm ürünleri (Çerçeve, Cam, Güneş Gözlüğü) tek bir `Urunler` tablosunda tutmak performansı artırıyor. EF Core, `UrunTipi` adlı bir ayırıcı (discriminator) kolon ile hangi satırın hangi sınıfa ait olduğunu otomatik yönetiyor.

**S6: `Dependency Injection` (Bağımlılık Enjeksiyonu) kullandın mı?**
*   **Cevap:** Evet, Formların constructor seviyesinde. Örneğin `MusteriForm(OptikDbContext db)` imzası, formun çalışması için gerekli olan veritabanı bağlamını dışarıdan almasını sağlar, bu da test edilebilirliği artırır.

**S7: `async/await` yapısını neden kullandın?**
*   **Cevap:** Özellikle AI asistanı sorguları ve PDF üretimi gibi uzun süren işlemlerde WinForms UI thread'inin donmasını engellemek için. Kullanıcı arayüzü işlem devam ederken yanıt vermeye devam eder.

**S8: Özel hata sınıfları (`Exceptions.cs`) neden gerekli?**
*   **Cevap:** Standart `Exception` sınıfı çok geneldir. `YetersizStokException` fırlattığımda, hatanın nedenini (hangi ürün, ne kadar eksik) yakalayan koda (catch bloğuna) daha anlamlı veri aktarabiliyorum.

**S9: `StitchTemaYonetici` sınıfı neden `static`?**
*   **Cevap:** Bu sınıf bir nesne durumu (state) tutmaz; sadece yardımcı (utility) metodlar içerir. Uygulamanın her yerinden yeni bir nesne oluşturmadan `FormuStille()` gibi metodlara hızlıca erişmek için static tercih ettim.

**S10: `List<SatisKalemi>` kullanımı hangi ilişki türünü temsil eder?**
*   **Cevap:** "One-to-Many" (Bire-Çok) ilişkisini temsil eder. Bir `SatisKaydi` nesnesi birden fazla `SatisKalemi` içerebilir. Bu, OOP'de "Composition" (Kompozisyon) ilkesine örnektir.

---

## 4. Teknik Teslimat Kontrol Listesi
- [ ] **Setup.exe:** `installer/` klasörü altında oluşturuldu mu?
- [ ] **PDF Export:** `UrunStokForm` ve `RaporGrafikForm` içerisinde çalışıyor mu?
- [ ] **AI Entegrasyonu:** NVIDIA/Gemini API anahtarları `AppAyarlar` üzerinden güvenli okunuyor mu?
- [ ] **Veritabanı:** `optik_magaza.db` dosyası ilk çalıştırmada otomatik oluşuyor mu?
- [ ] **Rapor:** 7 bölümlük YMH219 Final Raporu PDF olarak repoda mevcut mu?
- [ ] **UI:** Tüm formlar `StitchTemaYonetici` ile görsel uyum içinde mi?
