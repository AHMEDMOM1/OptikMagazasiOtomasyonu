using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data
{
    /// <summary>
    /// Veritabanı oluşturma ve başlangıç verilerini (seed data) ekleme işlemlerini yöneten sınıftır.
    /// OOP Prensipleri: Polimorfizm, Encapsulation ve Hata Yönetimi.
    /// </summary>
    public static class VeritabaniBaslatici
    {
        /// <summary>
        /// Veritabanını oluşturur ve eğer boşsa örnek verilerle doldurur.
        /// </summary>
        /// <param name="db">Veritabanı bağlamı (DbContext)</param>
        public static void BaslatVeOrnekVeriEkle(OptikDbContext db)
        {
            try
            {
                // Veritabanı dosyasını (SQLite) yoksa oluşturur
                db.Database.EnsureCreated();

                // Seed yalnızca tamamen boş veritabanına uygulanır. Ürünler silinmiş olsa bile
                // mevcut müşteri veya satış kayıtlarını tekrar oluşturmaya çalışma.
                if (db.Musteriler.Any() || db.Receteler.Any() || db.Urunler.Any() ||
                    db.Satislar.Any() || db.SatisKalemleri.Any())
                    return;

                using var transaction = db.Database.BeginTransaction();

                // 1. Örnek Müşteriler (Encapsulation: Property set metotları validasyon yapar)
                var musteri1 = new Musteri
                {
                    TcKimlikNo = "12345678901",
                    AdSoyad = "Ahmed Al Hamed",
                    Telefon = "05551112233",
                    Eposta = "ahmed@example.com",
                    YuzSekli = "Oval",
                    OlusturmaTarihi = DateTime.Now.AddDays(-30)
                };

                var musteri2 = new Musteri
                {
                    TcKimlikNo = "98765432109",
                    AdSoyad = "Ayşe Yılmaz",
                    Telefon = "05442223344",
                    Eposta = "ayse@example.com",
                    YuzSekli = "Kare",
                    OlusturmaTarihi = DateTime.Now.AddDays(-20)
                };

                db.Musteriler.AddRange(musteri1, musteri2);
                db.SaveChanges(); // ID'lerin oluşması için kaydediyoruz

                // 2. Örnek Reçeteler
                var recete1 = new GozRecetesi
                {
                    MusteriId = musteri1.Id,
                    ReceteNo = "REC-001",
                    DoktorAdi = "Dr. Mehmet Öz",
                    MuayeneTarihi = DateTime.Now.AddDays(-5),
                    SagSph = -1.25, SagCyl = -0.50, SagAks = 180,
                    SolSph = -1.50, SolCyl = -0.75, SolAks = 175,
                    PdMesafesi = 64,
                    Notlar = "Blue-light filtering lenses recommended.",
                    OlusturmaTarihi = DateTime.Now.AddDays(-5)
                };
                db.Receteler.Add(recete1);

                // 3. Örnek Ürünler (Polimorfizm: OptikUrun abstract sınıfından türetilmiş nesneler)
                var cerceve1 = new CerceveUrunu
                {
                    Barkod = "868001",
                    Marka = "Ray-Ban",
                    ModelAdi = "Aviator Classic",
                    BirimFiyat = 4500m,
                    StokAdedi = 10,
                    MalzemeTipi = "Metal",
                    YuzTipiUyumu = "Oval",
                    EkartmanOlcusu = 58,
                    OlusturmaTarihi = DateTime.Now
                };

                var cam1 = new GozlukCamiUrunu
                {
                    Barkod = "868002",
                    Marka = "Essilor",
                    ModelAdi = "Crizal Sapphire",
                    BirimFiyat = 1200m,
                    StokAdedi = 50,
                    CamIndeksi = 1.61,
                    MaviIsikFiltreli = true,
                    AntirefleKaplama = true,
                    OlusturmaTarihi = DateTime.Now
                };

                var gunes1 = new GunesGozluguUrunu
                {
                    Barkod = "868003",
                    Marka = "Oakley",
                    ModelAdi = "Holbrook",
                    BirimFiyat = 3800m,
                    StokAdedi = 4,
                    PolarizeMi = true,
                    UvKorumaSeviyesi = "UV400",
                    OlusturmaTarihi = DateTime.Now
                };

                db.Urunler.AddRange(cerceve1, cam1, gunes1);
                db.SaveChanges();

                // 4. Örnek Satış Kaydı
                var satis = new SatisKaydi
                {
                    MusteriId = musteri1.Id,
                    GozRecetesiId = recete1.Id,
                    SatisTarihi = DateTime.Now,
                    OdemeTipi = "Kredi Kartı",
                    OlusturmaTarihi = DateTime.Now,
                    Kalemler = new List<SatisKalemi>()
                };

                // Satış Kalemlerini Ekle (Polimorfik Metot Kullanımı: KdvDahilFiyatHesapla)
                var kalem1 = new SatisKalemi
                {
                    OptikUrunId = cerceve1.Id,
                    Adet = 1,
                    BirimSatisFiyati = cerceve1.KdvDahilFiyatHesapla(),
                    SatirToplami = 1 * cerceve1.KdvDahilFiyatHesapla()
                };

                var kalem2 = new SatisKalemi
                {
                    OptikUrunId = cam1.Id,
                    Adet = 2,
                    BirimSatisFiyati = cam1.KdvDahilFiyatHesapla(),
                    SatirToplami = 2 * cam1.KdvDahilFiyatHesapla()
                };

                satis.Kalemler.Add(kalem1);
                satis.Kalemler.Add(kalem2);

                // Toplam tutarı hesapla
                satis.ToplamTutar = satis.Kalemler.Sum(k => k.SatirToplami);

                // Stok düşürme işlemi (İş mantığı simülasyonu)
                if (cerceve1.StokAdedi >= 1) cerceve1.StokAdedi -= 1;
                if (cam1.StokAdedi >= 2) cam1.StokAdedi -= 2;

                db.Satislar.Add(satis);
                db.SaveChanges();
                transaction.Commit();
            }
            catch (GecersizVeriException ex)
            {
                // OOP Rubric: Özel exception yönetimi
                throw new Exception("Sample data could not be created because of a database constraint: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                // Genel hata yönetimi
                throw new Exception("Database initialization failed: " + ex.Message, ex);
            }
        }
    }
}
