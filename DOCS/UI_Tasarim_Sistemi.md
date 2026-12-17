# Optik Mağazası Otomasyonu — UI Tasarım Sistemi

## 1. Amaç ve kapsam

**Tasarım kaynağı:** Google Stitch — *Optik Mağazası Otomasyonu - Pro Desktop UI*  
**Tasarım dili:** Luxury-Clinical  
**Proje:** OptikMagazasiOtomasyonu — Nesne Tabanlı Programlama dönem projesi  
**Öğrenci:** Ahmed Al Hamed · 225541606  
**Depo:** https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu  
**Belge yolu:** `DOCS/UI_Tasarim_Sistemi.md`

Bu belge, onaylı dokuz Stitch ekranının C# .NET 8 Windows Forms ve DevExpress v24.1 ile uygulanması için ortak görsel ve davranışsal kuralları tanımlar. Arayüz; klinik okunabilirliği, yönetici paneli sadeliğini ve ölçülü premium vurguları birleştirir.

Belge bir uygulama ve kabul ölçütüdür; ekranların geliştirilmiş veya çalışma zamanında test edilmiş olduğunu tek başına göstermez.

### Temel ilkeler

- **Klinik netlik:** Reçete, stok ve ödeme bilgileri kolay taranabilir olmalıdır.
- **Ölçülü lüks:** Altın yalnızca VIP ve lüks çerçeve etiketlerinde kullanılmalıdır.
- **Tutarlılık:** Görsel stillerin tek kaynağı `OptikOtomasyonu.UI.StitchTemaYonetici` olmalıdır.
- **Ferahlık:** Sıkışık tablolar, ağır gölgeler ve gri 3B kontrol çerçevelerinden kaçınılmalıdır.
- **Güvenli işlem:** Silme, ödeme ve stok değişiklikleri açık geri bildirimle sunulmalıdır.
- **Dürüst gösterim:** Eksik veri, yükleme hatası veya henüz uygulanmamış özellik, başarılı sonuç gibi gösterilmemelidir.

## 2. Teknoloji ve uygulama sınırları

| Başlık | Standart |
|---|---|
| Hedef platform | `net8.0-windows` |
| Proje ayarları | `Nullable=disable`, `ImplicitUsings=enable` |
| Form tabanı | DevExpress `XtraForm` |
| UI kütüphanesi | DevExpress WinForms v24.1 |
| Yerleşim | Formun kendi `InitializeUi` metodu içinde C# ile oluşturulur |
| Designer dosyası | Ayrı `.Designer.cs` kullanılmaz |
| Tema ad alanı | `OptikOtomasyonu.UI` |
| Form ad alanı | `OptikOtomasyonu.Forms` |
| Varlık ad alanı | `OptikOtomasyonu.Entities` |
| Veri erişimi ad alanı | `OptikOtomasyonu.Data` |
| Servis ad alanı | `OptikOtomasyonu.Services` |
| Veri erişimi | EF Core ve `Microsoft.EntityFrameworkCore.Sqlite` 8.0.11 |
| Veritabanı | SQLite `optik_magaza.db` |

Her form `using OptikOtomasyonu.UI;` içermeli ve `StitchTemaYonetici` üzerinden stillendirilmelidir. Formlara özel alternatif paletler oluşturulmaz.

`Nullable=disable`, çalışma zamanında `null` oluşmasını engellemez. Kurucu bağımlılıkları, seçili kayıtlar, ilişkili veriler ve kullanıcı girdileri kullanılmadan önce doğrulanmalıdır.

Bu belge yeni varlık, DbSet, servis veya form kurucusu tanımlamaz; mevcut sözleşmeyi temel alır.

## 3. Renk sistemi

### Ana palet ve anlamsal renkler

Aşağıdaki alanlar `StitchTemaYonetici` içinde `public static readonly Color` olarak tanımlanır.

| Kullanım | Renk | HEX | RGB | Tema alanı |
|---|---|---|---|---|
| Sol menü | Deep Midnight Navy | `#0F172A` | `15, 23, 42` | `LacivertMenu` |
| Birincil işlem, etkin vurgu | Optical Teal | `#0D9488` | `13, 148, 136` | `OptikTurkuaz` |
| Birincil buton hover | Koyu turkuaz | `#0F766E` | `15, 118, 110` | `TurkuazKoyu` |
| Ana çalışma alanı | Airy Off-White | `#F7F9FB` | `247, 249, 251` | `TuvalArkaPlan` |
| Kart ve üst başlık yüzeyi | Pure White | `#FFFFFF` | `255, 255, 255` | `KartBeyaz` |
| Kart kenarlığı, ayırıcı | Açık slate | `#E2E8F0` | `226, 232, 240` | `KenarlikGri` |
| Ana metin | Koyu navy | `#0F172A` | `15, 23, 42` | `MetinKoyu` |
| İkincil metin | Slate | `#64748B` | `100, 116, 139` | `MetinSoluk` |
| VIP yazısı | Champagne Gold | `#D97706` | `217, 119, 6` | `AltinVipYazi` |
| VIP etiketi zemini | Açık şampanya | `#FEF3C7` | `254, 243, 199` | `AltinVipBg` |
| Tamamlandı / sağlıklı yazısı | Koyu emerald | `#065F46` | `6, 95, 70` | `YesilTamamYazi` |
| Tamamlandı / sağlıklı zemini | Açık emerald | `#D1FAE5` | `209, 250, 229` | `YesilTamamBg` |
| Kritik / yıkıcı yazı | Koyu coral | `#93000A` | `147, 0, 10` | `KirmiziKritikYazi` |
| Kritik / yıkıcı zemin | Açık coral | `#FEE2E2` | `254, 226, 226` | `KirmiziKritikBg` |

Renkler `Color.FromArgb(r, g, b)` ile oluşturulur; zorunlu yüzeylerde saydamlıkla farklı tonlar türetilmez.

### Tamamlayıcı renkler

| Kullanım | HEX | RGB | Kural |
|---|---|---|---|
| Pasif menü metni | `#94A3B8` | `148, 163, 184` | Lacivert menü üzerinde kullanılır |
| Olumlu durum vurgusu | `#10B981` | `16, 185, 129` | Simge, grafik ve durum göstergesi |
| Kritik durum vurgusu | `#EF4444` | `239, 68, 68` | Uyarı simgesi ve düşük stok vurgusu |
| Alternatif / hover satırı | `#F8FAFC` | `248, 250, 252` | Grid satırlarının hafif ayrımı |

Tamamlayıcı renklerin tanımları da tema katmanında merkezileştirilir. Formlar içinde tekrarlanan renk sabitleri kullanılmaz. Bu renkler için yeni bir zorunlu genel alan veya metot adı bu belgeyle dayatılmaz.

### Kullanım kuralları

- Etkin menü öğesi: solda **3 px Optical Teal şerit**, beyaz ve kalın metin.
- Birincil buton: `OptikTurkuaz` zemin, beyaz metin; hover durumunda `TurkuazKoyu`.
- Kartlar: beyaz yüzey ve **1 px `#E2E8F0` kenarlık**.
- Durum etiketleri: açık zemin üzerinde anlamsal yazı rengi.
- Başarı ve kritik durumların küçük metinlerinde parlak emerald veya coral yerine koyu yazı renkleri kullanılır.
- Renk tek başına anlam taşımaz; “Kritik stok”, “Tamamlandı” veya “VIP” metni eşlik eder.
- Seçim, hover, klavye odağı ve devre dışı durumlar birbirinden ayırt edilebilir olmalıdır.

**Kontrast notu:** Zorunlu paletteki beyaz–turkuaz ve altın–açık şampanya eşleşmeleri, küçük metinlerde 4,5:1 kontrast hedefini karşılamaz. Bu nedenle paletin kullanılması tek başına WCAG AA uygunluğu olarak raporlanmamalıdır. Kritik açıklamalar koyu metinle ayrıca sunulmalı; kontrast ölçümleri ve tasarım istisnaları kabul testinde kaydedilmelidir. Zorunlu renkler form bazında sessizce değiştirilmemelidir.

## 4. Tipografi ve veri gösterimi

| Öğe | Yazı tipi | Boyut / ağırlık |
|---|---|---|
| Sayfa başlığı | Segoe UI | 20 pt Bold |
| Kart başlığı | Segoe UI Semibold | 11 pt SemiBold |
| Gövde, alan etiketi, tablo | Segoe UI | 9,5 pt Regular |
| İkincil açıklama | Segoe UI | 9–9,5 pt Regular |
| KPI değeri | Segoe UI | 22–26 pt Bold |
| Para ve optik değerler | Consolas veya Segoe UI | 9,5–11 pt, hizalı |

Segoe UI birincil yazı tipidir; bulunmadığı uygun kurulumlarda Inter yedek olarak kullanılabilir. Inter’ın her bilgisayarda kurulu olduğu varsayılmaz.

`System.Drawing.FontStyle` içinde `SemiBold` üyesi bulunmaz. Kart başlıklarında kuruluysa `Segoe UI Semibold` ailesi, aksi durumda Segoe UI Bold kullanılır.

### Biçimlendirme kuralları

- Kullanıcıya görünen tarih ve sayılar `tr-TR` kültürüne göre biçimlendirilir.
- Tarih gösterimi `dd.MM.yyyy`; saat gerekiyorsa `dd.MM.yyyy HH:mm` olur.
- Para değerleri `1.250,00 ₺` biçiminde, sağa hizalı gösterilir.
- Para hesapları `decimal` değerlerle yapılır; gösterim metni üzerinden hesap yapılmaz.
- SPH ve CYL iki ondalıkla, pozitif değerlerde `+` işaretiyle sunulur: `+1,25`, `-0,75`, `0,00`.
- AX tam sayı ve derece simgesiyle; PD milimetre birimiyle gösterilir.
- Ekrandaki AX etiketi, modelde `SagAks` ve `SolAks` alanlarına karşılık gelir; model üyeleri yeniden adlandırılmaz.
- Sağ ve sol göz alanları ayrı, açık başlıklı gruplarda yer alır.
- Gerçekten eksik veri `—` olarak gösterilir. Sıfır geçerli bir ölçüm veya tutar olabilir; otomatik olarak eksik kabul edilmez.
- Sayısal alanların varsayılan değeri, klinik ölçüm yapılmış gibi yorumlanmaz; giriş doğrulaması uygulanır.
- Yer tutucu metin, kalıcı alan etiketinin yerine kullanılmaz.
- Biçimlendirme yalnızca gösterimi etkiler; kayıtlı klinik değerleri değiştirmez.

## 5. Yerleşim ve gezinme

### Uygulama kabuğu

`AnaForm`, ortak uygulama kabuğunu oluşturur:

1. Solda Deep Midnight Navy gezinme menüsü.
2. Üstte beyaz başlık alanı.
3. İçerikte Airy Off-White tuval.
4. Yönetim panelinde dört KPI kartı.
5. KPI şeridinin altında iki sütunlu özet alanı.

Menü sırası:

**Yönetim Paneli → Müşteriler → Reçeteler → Ürün & Stok → Satış & Kasa → Randevular → Raporlar → AI Optik Asistanı → Ayarlar**

Etkin menü öğesi, gerçekten görüntülenen ekranla eşleşmelidir. Sol menü uygulama kabuğuna aittir; alt formlarda ikinci bir sol menü oluşturulmaz.

### Ölçü ve boşluklar

| Öğe | 96 DPI referans ölçüsü |
|---|---|
| Dış boşluk | 16–24 px |
| Kart iç boşluğu | 16–24 px |
| Komşu kartlar arası boşluk | 16 px |
| Alanlar arası boşluk | 8–12 px |
| Buton yüksekliği | Yaklaşık 36–40 px |
| Grid veri satırı yüksekliği | 40 px |
| Sol menü genişliği | Önerilen 232–248 px |
| Kart kenarlığı | 1 px |
| Etkin menü şeridi | 3 px |

Bu ölçüler mantıksal tasarım ölçüleridir; yüksek DPI’da fiziksel piksel sayısına sabitlenmez. Uygulamanın DPI stratejisi tutarlı olmalı, otomatik ölçeklendirmeye ek elle ölçeklendirme yapılarak ölçüler iki kez büyütülmemelidir.

`Dock`, `Anchor` ve düzen panelleriyle yeniden boyutlandırma desteklenir. Yalnızca sabit koordinatlara dayalı yerleşim yapılmaz. Daralan pencerede içerik yeniden düzenlenir veya uygun kapsayıcıda kaydırma sağlanır.

Üst başlıkta başlık ve alt açıklama solda, ilgili eylemler sağda konumlandırılır. Uzun Türkçe başlıklar ve eylem metinleri çakışmamalıdır. Aynı görünümde birincil işlem baskın, diğer eylemler ikincil stilde sunulur.

## 6. Bileşen standartları

### KPI kartları

Yönetim paneli ve ana veri görünümlerinde dört kartlık şerit kullanılır. Kart yapısı:

- Kısa ve anlaşılır başlık.
- Güçlü sayısal değer.
- Açıklayıcı rozet veya dönem bilgisi.

Örnek metrikler: toplam müşteri, toplam reçete, kritik stoktaki ürün sayısı ve günlük satış tutarı.

- Metrikler mevcut modelden hesaplanır; desteklenmeyen değerler gerçek veri gibi gösterilmez.
- “Bugün” veya “Bu ay” gibi dönemler kart üzerinde belirtilir.
- Satış toplamı, modelde ayrı bir tahsilat takibi yoksa “Tahsilat” olarak adlandırılmaz.
- Gerçek sıfır `0` veya `0,00 ₺` olarak gösterilir.
- Yükleme hatası sıfırla gizlenmez; “Yüklenemedi” gibi açıklama sunulur.
- Ayarlar ve sohbet gibi görev odaklı ekranlarda KPI şeridi zorunlu değildir.

### Tablolar

`GridControl` içindeki her `GridView`, `GridStille` ile biçimlendirilir.

- Temiz, düz ve kenarlıksız görünüm; varsayılan gri 3B çerçeve kullanılmaz.
- 40 px satır yüksekliği ve `#F8FAFC` alternatif / hover yüzeyi.
- Türkçe, iş alanına uygun sütun başlıkları.
- Tutarlı tarih, para ve sayısal biçimlendirme.
- Görünür satır seçimi ve klavye odağı.
- İç kimliklerin ve teknik alanların varsayılan olarak gizlenmesi.
- Liste ekranlarında varsayılan salt okunur davranış; düzenlemenin açık bir eylemle başlatılması.
- Sıralama ve filtrelemede biçimlendirilmiş metin yerine uygun veri türlerinin kullanılması.

Gridin dış çerçevesi `GridControl` düzeyinde de kontrol edilmelidir; yalnızca `GridView` stilinin uygulanması tüm çerçeveleri kaldırmayabilir.

Seçili kayıt yoksa düzenleme ve silme eylemleri devre dışı bırakılır veya “Lütfen bir kayıt seçin.” mesajı gösterilir. Grup satırı, filtre satırı ve boş alan gerçek veri kaydı olarak işlenmez.

Boş veri kümesinde “Henüz kayıt bulunmuyor”, filtre sonucu boşsa “Aramanızla eşleşen kayıt bulunamadı” açıklaması kullanılır.

### Form alanları

| Kontrol | Kullanım |
|---|---|
| `TextEdit` | Ad, barkod, telefon ve kısa metinler |
| `SpinEdit` | Stok, adet, indirim ve uygun sayısal değerler |
| `LookUpEdit` | Müşteri, ürün ve ilişkili kayıt seçimi |
| `ComboBoxEdit` | Ödeme tipi ve sınırlı seçenekler |
| `DateEdit` | Tarih seçimi |
| `MemoEdit` | Notlar ve uzun açıklamalar |

- Zorunlu alanlar açıkça işaretlenir.
- Boş ve yalnızca boşluk içeren girdiler doğrulanır.
- `EditValue` değerinin dolu ve beklenen türde olduğu kontrol edilmeden dönüşüm yapılmaz.
- `LookUpEdit`, kullanıcıya anlaşılır kayıt özeti gösterir; yalnızca sayısal kimlik göstermez.
- Telefon, TC kimlik numarası ve barkod aritmetik sayı gibi ele alınmaz; baştaki sıfırlar korunur.
- Reçete alanları negatif ve ondalıklı optik değerleri destekler.
- Stok ve adet alanlarında tam sayı davranışı sağlanır.
- Girdi sınırları iş kurallarıyla uyumlu olmalıdır; UI maskesi servis doğrulamasının yerine geçmez.
- Doğrulama hatası alanın yakınında gösterilir; ilk hatalı alana odak verilir.

### Butonlar ve bildirimler

| Tür | Örnekler | Tema metodu |
|---|---|---|
| Birincil | Kaydet, Satışı Tamamla, Öneri Al | `BirincilButonStille` |
| İkincil | İptal, Yenile, Filtreyi Temizle | `IkincilButonStille` |
| Tehlike | Sil | `TehlikeButonStille` |

Yıkıcı işlemler kayıt özeti içeren onay ister; güvenli varsayılan seçenek iptal olmalıdır. Satış tamamlanmadan önce müşteri, sepet, ödeme tipi ve toplam görünür olmalıdır.

`XtraMessageBox` mesajları kısa ve Türkçe olmalıdır. Kullanıcıya ham exception, SQL, bağlantı bilgisi veya anahtar gösterilmez.

Örnek mesajlar:

- “Lütfen bir müşteri seçin.”
- “Satışı tamamlamak için sepete en az bir ürün ekleyin.”
- “Stok yetersiz. Lütfen ürün adedini kontrol edin.”
- “İşlem tamamlanamadı. Lütfen tekrar deneyin.”

Başarı bildirimi yalnızca kayıt işlemi gerçekten tamamlandıktan sonra gösterilir. Başarısız satışta sepet temizlenmez.

## 7. Dokuz Stitch ekranının form eşlemesi

Aşağıdaki mevcut formların tamamı `OptikOtomasyonu.Forms` ad alanındadır ve `XtraForm` tabanlıdır.

| Stitch ekranı | C# formu / kurucu | Ana içerik |
|---|---|---|
| Yönetim Paneli | `AnaForm()` | Sol menü, üst başlık, dört KPI ve iki sütunlu özet |
| Müşteriler | `MusteriForm(OptikDbContext db)` | Müşteri listesi, arama, iletişim ve kayıt işlemleri |
| Reçeteler | `ReceteForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis)` | Sağ / sol göz değerleri, reçete listesi ve AI önerisi |
| Ürün & Stok | `UrunStokForm(OptikDbContext db, UrunYonetimServisi urunServis)` | Ürün listesi, kategori, stok ve kritik stok uyarıları |
| Satış & Kasa | `SatisForm(OptikDbContext db, SatisServisi satisServis)` | Müşteri / reçete seçimi, sepet, ödeme ve toplam |
| Randevular | **Mevcut sözleşmede form tanımlı değil** | Onaylı tasarım; uygulama kapsamı genişletilene kadar yer tutucu |
| Raporlar | `RaporGrafikForm(OptikDbContext db, UrunYonetimServisi urunServis, SatisServisi satisServis)` | Ciro, kategori ve stok grafikleri |
| AI Optik Asistanı | `AiAsistanForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis, SatisServisi satisServis)` | Soru-cevap, mağaza özeti ve asistan durumu |
| Ayarlar | `AyarlarForm(OptikDbContext db)` | Uygulama ve AI yapılandırma alanları |

**Randevular kapsam notu:** Onaylı tasarım sayısı dokuz, mevcut form sözleşmesi sekizdir. Sözleşmede randevu varlığı, DbSet veya servis bulunmaz. Menü öğesi görünür bir “Yakında” açıklamasıyla pasif sunulur; çalışmayan bir kayıt eylemi veya sahte randevu verisi gösterilmez. Bu belge yeni bir form kurucusu dayatmaz.

### Ekrana özgü kurallar

- **Yönetim Paneli:** İki sütunlu alan, örneğin satış özeti ve kritik stok listesi için kullanılır. Her özet kendi dönemini veya kapsamını belirtir.
- **Müşteriler:** İletişim bilgileri gereksiz yere çoğaltılmaz. Kişisel bilgiler ekran görüntülerinde gerçek müşteri verileriyle paylaşılmaz.
- **Reçeteler:** Sağ / sol göz grupları karıştırılmayacak şekilde etiketlenir. AI önerisi ayrı panelde sunulur; kayıtlı değerleri kendiliğinden değiştirmez.
- **Ürün & Stok:** Kritik stok, sayı ve açıklayıcı rozetle gösterilir. `KritikStokUrunleriGetir(int esik = 5)` için kullanılan eşik filtre veya açıklamada görünür olmalıdır.
- **Satış & Kasa:** Sepet ve ödeme özeti yan yana bulunur. Seçilen reçete müşteriye ait olmalıdır. Ödenecek toplam en güçlü parasal vurgudur; UI hesapları ile servis sonucu tutarlı olmalıdır.
- **Raporlar:** `ChartControl` aynı paleti kullanır. Grafiklerde başlık, dönem, birim ve gerektiğinde açıklama bulunur. Renklerin yanında kategori adları veya veri etiketleri yer alır.
- **AI Optik Asistanı:** Yanıtların destek amaçlı olduğu, tanı veya hekim değerlendirmesi yerine geçmediği açıkça belirtilir.
- **Ayarlar:** API anahtarları maskelenir. Maskelemenin güvenli saklama anlamına gelmediği dikkate alınır; anahtarlar kaynak koda, loglara veya depoya eklenmez.

## 8. StitchTemaYonetici mimarisi

### Sorumluluk ve sınırlar

`public static class StitchTemaYonetici`, tüm formların görsel sözleşmesini merkezileştirir.

Tema yöneticisi:

- Renkleri `public static readonly Color` alanlarında tutar.
- Form, grid, buton ve kart görünümlerini uygular.
- Ortak başlık ve KPI bileşenlerini oluşturur.
- İş kuralları, veri erişimi veya ağ çağrısı içermez.
- `OptikDbContext` oluşturmaz ve yaşam döngüsünü yönetmez.
- Tekrarlanan stil çağrılarında olay aboneliklerini çoğaltmaz.
- Formların veri ve iş akışı sorumluluklarını üstlenmez.

Bağımlılık yönü **Form → Tema yöneticisi** şeklindedir. Veri ve servis katmanları UI temasına bağımlı olmamalıdır.

### Zorunlu metot sözleşmesi

| İmza | Sorumluluk |
|---|---|
| `public static void FormuStille(XtraForm form, string baslik)` | Form başlığı, temel yazı tipi ve tuval görünümü |
| `public static void GridStille(GridView view)` | Satır yüksekliği, başlıklar, seçim ve alternatif satır görünümü |
| `public static void BirincilButonStille(SimpleButton btn)` | Turkuaz birincil eylem görünümü |
| `public static void IkincilButonStille(SimpleButton btn)` | Sade ikincil eylem görünümü |
| `public static void TehlikeButonStille(SimpleButton btn)` | Coral ailesiyle yıkıcı eylem görünümü |
| `public static void KartPanelStille(PanelControl panel)` | Beyaz kart ve ince slate kenarlık |
| `public static PanelControl KpiKartiOlustur(string baslik, string deger, string rozetMetni, Color rozetBg, Color rozetYazi, out LabelControl degerLabel)` | Başlık, değer ve rozet içeren KPI kartı |
| `public static PanelControl UstBaslikOlustur(string baslik, string altBaslik)` | Ortak beyaz başlık alanı |

`degerLabel`, veri yenilendiğinde kartı yeniden oluşturmadan KPI değerinin güncellenmesini sağlar. Güncelleme UI iş parçacığında yapılır.

Kontrol bekleyen metotlara `null` verilmesi erken ve anlaşılır biçimde reddedilmelidir. Bileşen üreticileri her çağrıda yeni kontrol oluşturur; aynı kontrol örneği farklı formlar arasında paylaşılmaz.

### Form oluşturma akışı

1. Kurucu, sözleşmedeki bağımlılıkları doğrular ve alanlarda saklar.
2. `InitializeUi` çağrılır; yerleşim sırasında gereksiz yeniden çizim sınırlandırılır.
3. `FormuStille` uygulanır; başlık ve düzen kapsayıcıları oluşturulur.
4. Kartlar, gridler ve butonlar ortak tema metotlarıyla stillendirilir.
5. Olaylar bir kez bağlanır; yerleşim tamamlanır.
6. Veriler uygun yükleme akışında alınır.
7. Yenilemede mevcut veri kaynakları ve etiketler güncellenir; tüm ekran yeniden oluşturulmaz.

### DevExpress görünüm ve kaynak yönetimi

- Gerekli `Appearance.Options.UseBackColor`, `UseForeColor` ve `UseFont` seçenekleri etkinleştirilir.
- Normal, hover, basılı ve devre dışı görünümler kullanılan skin ile birlikte kontrol edilir.
- Varsayılan panel kenarlığı, zorunlu 1 px slate kenarlığın yerine otomatik olarak yeterli kabul edilmez.
- Özel çizim gerekiyorsa tema katmanında tutulur; çizim olayları tekrar tekrar bağlanmaz.
- Tema metotları uygulamanın genel skin ayarını her çağrıda değiştirmez.
- Kontrol ağacına eklenen bileşenler sahibi tarafından dispose edilir. Elle oluşturulan çizim kaynaklarının yaşam döngüsü ayrıca yönetilir; paylaşılan kaynaklar kullanım sürerken dispose edilmez.

## 9. Etkileşim, asenkron işlemler ve güvenlik

### UI ve veri yaşam döngüsü

- Asenkron UI olayları `async void` kullanır; `await` çağrıları `try/catch` içinde tutulur.
- Olay işleyicileri dışındaki asenkron yardımcı metotlar `Task` veya `Task<T>` döndürür.
- `.Result` ve `.Wait()` kullanılmaz.
- İşlem sürerken ilgili eylemler devre dışı bırakılır; ikinci tetikleme ayrıca işlem durumu kontrolüyle engellenir.
- Kontroller hâlâ geçerliyse durum `finally` içinde geri yüklenir.
- Uzun işlemlerde “Yükleniyor…” veya “Öneri hazırlanıyor…” geri bildirimi gösterilir.
- Form kapandıktan sonra tamamlanan işlemler dispose edilmiş kontrollere erişmemelidir.
- Aynı EF Core bağlamında paralel sorgular yürütülmez. Paylaşılan bağlam, arka planda kullanılması için `Task.Run` içine taşınmaz.
- `AnaForm`, yaşam süresi boyunca `_db` alanını sahiplenir ve `OnFormClosed` içinde dispose eder. Bağlamı kullanan işlemler kapanışla koordine edilir.
- Paylaşılan bağlamı alan alt formlar bu bağlamı dispose etmez.
- Kaydetme hatasında girilmiş bilgiler korunur; kullanıcı düzeltme veya yeniden deneme yapabilir.

### AI akışı

AI işlemleri formdan doğrudan HTTP çağrılarıyla değil, `GeminiOptikAsistanServisi` üzerinden yürütülür. Servis adı, yalnızca Gemini kullanıldığı anlamına gelmez.

| Sıra | Sağlayıcı | Yapılandırma |
|---|---|---|
| Birincil | NVIDIA Nemotron 3 Ultra | Model: `nemotron-3-ultra-550b`; OpenAI uyumlu uç nokta: `http://127.0.0.1:31415/v1/chat/completions`; `reasoning_effort: "none"` |
| Otomatik yedek | Google Gemini 3 Flash | `https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent` |
| Çevrimdışı | Türkçe optik sezgisel kuralları | Ağ erişimi gerektirmeyen, sınırlılığı açıkça belirtilen destek |

- Yapılandırma erişimi `AppAyarlar` üzerinden yürütülür; form içine anahtar veya bağlantı parolası gömülmez.
- Kullanılan sağlayıcı yalnızca doğrulanabiliyorsa etiketlenir.
- Mevcut `Task<string>` yanıt sözleşmesi sağlayıcı bilgisini ayrıca garanti etmez; yanıt metninden tahmin edilerek sağlayıcı rozeti üretilmez.
- Çevrimdışı sonuç, çevrimiçi model yanıtı veya klinik tanı gibi sunulmaz.
- Dış sağlayıcıya veri aktarımı olabileceği kullanıcıya açıkça belirtilir.
- TC kimlik numarası, telefon ve e-posta gibi öneri için gereksiz kişisel veriler AI isteğine eklenmez.
- Mağaza özeti mümkün olduğunca toplulaştırılmış verilerden oluşur.
- AI yanıtları öneri niteliğindedir; kayıt, stok veya ödeme işlemini kendiliğinden başlatmaz.

### Hata ve gizlilik

Beklenen doğrulama ve stok hataları anlaşılır Türkçe mesajlarla sunulur. Beklenmeyen hatalarda genel kullanıcı mesajı verilir; gerekiyorsa teknik kayıtlar kişisel ve gizli bilgiler ayıklanarak tutulur.

Anahtarlar, klinik ayrıntılar ve kimlik bilgileri hata mesajına, URL kaydına, ekran görüntüsüne veya GitHub deposuna taşınmaz.

## 10. Erişilebilirlik ve kabul kontrolü

Aşağıdaki maddeler uygulama üzerinde doğrulanmalıdır. İşaretlenmemiş maddeler test başarısı anlamına gelmez.

### Görsel tutarlılık

- [ ] Her form `StitchTemaYonetici` kullanıyor.
- [ ] Zorunlu alan ve metot adları sözleşmeyle eşleşiyor.
- [ ] Ana palet, anlamsal rozetler ve menü vurgusu korunuyor.
- [ ] Başlıklar, kartlar ve gövde metinleri tipografi standardına uyuyor.
- [ ] Dış boşluklar 16–24 px; kartlar ferah ve hizalı.
- [ ] Ana veri görünümlerinde dört KPI kartı bulunuyor.
- [ ] Grid satırları 40 px referans yüksekliğinde; gri 3B görünüm yok.
- [ ] Kullanılan DevExpress skin, zorunlu renkleri geçersiz kılmıyor.

### Erişilebilirlik ve ölçeklendirme

- [ ] Sekme sırası mantıklı; klavye odağı görünür.
- [ ] Etkileşimli kontroller anlamlı `AccessibleName` değerlerine sahip.
- [ ] Simge içeren eylemler anlaşılır metin veya erişilebilir açıklamayla destekleniyor.
- [ ] Durumlar yalnızca renk ile anlatılmıyor.
- [ ] Metin kontrastı ölçülmüş; zorunlu palet istisnaları kaydedilmiş.
- [ ] %100, %125, %150 ve %200 ölçeklerde temel görevler gerçekleştirilebiliyor.
- [ ] Uzun Türkçe metinler, büyüyen para tutarları ve dar pencere boyutları denenmiş.
- [ ] Başlık, eylem düğmeleri ve kritik klinik değerler kırpılmıyor.

### Veri ve işlem güvenilirliği

- [ ] Para, tarih ve reçete değerleri `tr-TR` biçiminde doğru gösteriliyor.
- [ ] Sıfır, eksik veri ve yükleme hatası birbirinden ayrılıyor.
- [ ] Boş, yükleniyor, hata ve başarı durumları tanımlı.
- [ ] Seçimsiz işlem, boş giriş ve geçersiz `EditValue` güvenle ele alınıyor.
- [ ] Yıkıcı işlemler onay istiyor.
- [ ] Kaydetme ve satış tamamlama çift tetiklenmeye karşı korunuyor.
- [ ] Satış başarısızlığında sepet ve kullanıcı girdileri korunuyor.
- [ ] Asenkron işlemlerde UI engellenmiyor; `.Result` ve `.Wait()` kullanılmıyor.
- [ ] Form kapatılırken devam eden işlemler kontrol ve bağlam yaşam döngüsüne uyuyor.
- [ ] Paylaşılan `OptikDbContext` eşzamanlı kullanılmıyor.

### Kapsam ve gizlilik

- [ ] Dokuz Stitch ekranı ile sekiz mevcut form arasındaki kapsam farkı açık.
- [ ] Randevular uygulanmış bir modül gibi gösterilmiyor.
- [ ] AI yanıtları klinik kayıt alanlarından ayrılıyor.
- [ ] Sağlayıcı ve çevrimdışı durum etiketleri doğrulanmış bilgiye dayanıyor.
- [ ] Dış AI sağlayıcısına veri aktarımı kullanıcıya açıklanıyor.
- [ ] Gizli bilgiler ve teknik hata ayrıntıları kullanıcı arayüzüne sızmıyor.
- [ ] Test ekran görüntüleri gerçek müşteri verisi veya API anahtarı içermiyor.

Kabul kaydında test edilen sürüm veya commit, Windows ölçeklendirmesi, DevExpress skin seçimi ve bulunan sapmalar belirtilmelidir. Statik kontrollerin geçmesi; görsel uygunluğun, çalışma zamanı davranışının veya erişilebilirliğin doğrulandığı anlamına gelmez.
