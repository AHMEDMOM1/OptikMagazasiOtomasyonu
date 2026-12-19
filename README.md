# 👓 Optik Mağazası Otomasyonu (Stitch Pro Desktop)

[![Fırat Üniversitesi](https://img.shields.io/badge/F%C3%BCrat-%C3%9Cniversitesi-blue.svg)](https://www.firat.edu.tr)
[![YMH219](https://img.shields.io/badge/YMH219-Nesne%20Tabanl%C4%B1%20Programlama-red.svg)](https://yazilim.teknoloji.firat.edu.tr/)
[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512bd4.svg)](https://dotnet.microsoft.com/)
[![DevExpress](https://img.shields.io/badge/UI-DevExpress%20v24.1-orange.svg)](https://www.devexpress.com/)

> **[📄 DÖNEM PROJESİ RESMİ RAPORU (7 BÖLÜM) İÇİN TIKLAYINIZ](DOCS/Donem_Projesi_Raporu.md)**

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü **YMH219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilen, lüks optik mağazaları için tasarlanmış klinik ve ticari yönetim sistemidir.

## 🎓 Proje Bilgileri
- **Öğrenci:** Ahmed AL HAMED (225541606)
- **Proje Yürütücüleri:** Dr. Öğr. Üyesi V. Cem BAYDOĞAN & Arş. Gör. Beyzanur DURMUŞ
- **Dönem:** 2024-2025 Güz (Aralık 2024)
- **Hedef Platform:** Windows Desktop (C# .NET 8.0 WinForms)

## 💎 Stitch Luxury-Clinical Tasarım Sistemi
Proje, **Google Stitch** tasarım dilinden esinlenen, yüksek kontrastlı ve profesyonel bir arayüze sahiptir:
- **Sidebar:** Deep Midnight Navy (#0F172A)
- **Vurgu Rengi:** Optical Teal (#0D9488)
- **Tipografi:** Segoe UI (Tablo verilerinde Consolas)
- **Bileşenler:** DevExpress XtraForm, GridControl, ChartControl ve özel KPI kartları.

## 🛠 Teknik Mimari (OOP & SOLID)
Proje, YMH219 müfredatına uygun olarak ileri düzey Nesne Tabanlı Programlama prensipleriyle inşa edilmiştir:

- **Kalıtım (Inheritance):** `OptikUrun` soyut sınıfından türeyen `CerceveUrunu`, `GozlukCamiUrunu` ve `GunesGozluguUrunu`.
- **Arayüzler (Interfaces):** `IKayitVarligi` (Id, Tarih takibi) ve `IFiyatHesaplanabilir` (KDV ve indirim mantığı).
- **Veri Erişimi:** Entity Framework Core 8.0 (SQLite) ile Repository Pattern kullanımı.
- **Hata Yönetimi:** `GecersizVeriException` ve `YetersizStokException` gibi özel istisna sınıfları.
- **Asenkron Programlama:** UI kilitlenmelerini önlemek için `async/await` mimarisi.

## 🚀 Öne Çıkan Özellikler
1.  **AI Optik Asistanı:** NVIDIA Nemotron 3 Ultra ve Google Gemini 3 Flash API'leri kullanılarak reçete değerlerine (SPH, CYL, AX) göre en uygun cam ve çerçeve önerileri.
2.  **PDF Raporlama:** Ürün stok listeleri ve satış grafiklerinin resmi PDF formatında dışa aktarımı.
3.  **Gelişmiş Reçete Takibi:** Müşteri bazlı geçmiş reçete ve muayene verilerinin yönetimi.
4.  **Dinamik Dashboard:** 4 ana KPI kartı (Toplam Ciro, Müşteri Sayısı, Kritik Stok, Bekleyen Randevu) ve satış trend grafikleri.

## 📂 Proje Yapısı
```text
OptikMagazasiOtomasyonu/
├── OptikOtomasyonu.Entities/   # IKayitVarligi, OptikUrun, Musteri, GozRecetesi...
├── OptikOtomasyonu.Data/       # OptikDbContext, EfRepository, VeritabaniBaslatici
├── OptikOtomasyonu.Services/   # UrunYonetimServisi, SatisServisi, GeminiOptikAsistanServisi
├── OptikOtomasyonu.UI/         # StitchTemaYonetici (Tasarım Sistemi)
├── OptikOtomasyonu.Forms/      # AnaForm, MusteriForm, SatisForm, AiAsistanForm...
├── installer/                  # Build-Setup.ps1 ve Inno Setup scriptleri
└── DOCS/                       # YMH219_Final_Raporu.pdf ve Markdown dokümanları
```

## ⚙️ Kurulum ve Çalıştırma
1.  **Gereksinimler:** Visual Studio 2022, .NET 8.0 SDK, DevExpress v24.1.
2.  **Derleme:** `OptikMagazasiOtomasyonu.sln` dosyasını açın ve `Build Solution` (F6) yapın.
3.  **Veritabanı:** Uygulama ilk açılışta `optik_magaza.db` dosyasını otomatik oluşturur ve örnek verileri yükler.
4.  **Kurulum Paketi Oluşturma:** `installer/` dizinindeki `Build-Setup.ps1` dosyasını PowerShell ile çalıştırarak `.exe` yükleyicisini oluşturabilirsiniz.

## 📜 Lisans ve Akademik Dürüstlük
Bu proje Fırat Üniversitesi YMH219 dersi için hazırlanmıştır. Tüm hakları Ahmed AL HAMED'e aittir. Akademik amaçlı referans gösterilerek kullanılabilir.
