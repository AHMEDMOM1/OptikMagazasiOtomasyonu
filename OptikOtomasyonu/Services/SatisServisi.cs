using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Services;

/// <summary>
/// Satış işlemlerini, stok kontrolünü ve ciro raporlamasını yöneten servis sınıfı.
/// </summary>
public class SatisServisi
{
    private readonly OptikDbContext _db;

    public SatisServisi(OptikDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Yeni bir satış kaydı oluşturur, stoktan düşer ve veritabanına kaydeder.
    /// </summary>
    /// <param name="musteriId">Satış yapılan müşteri ID</param>
    /// <param name="receteId">Varsa reçete ID</param>
    /// <param name="odemeTipi">Nakit, Kredi Kartı vb.</param>
    /// <param name="sepet">Ürün ID, Adet ve İndirim Yüzdesi içeren liste</param>
    public void SatisOlustur(int musteriId, int? receteId, string odemeTipi, List<(int urunId, int adet, decimal indirimYuzdesi)> sepet)
    {
        if (sepet == null || !sepet.Any())
            throw new GecersizVeriException("Sepet boş olamaz.");

        // Veritabanı işlemi için transaction başlatıyoruz (Atomik işlem)
        using var transaction = _db.Database.BeginTransaction();
        try
        {
            var satis = new SatisKaydi
            {
                MusteriId = musteriId,
                GozRecetesiId = receteId,
                OdemeTipi = odemeTipi,
                SatisTarihi = DateTime.Now,
                OlusturmaTarihi = DateTime.Now,
                Kalemler = new List<SatisKalemi>()
            };

            decimal genelToplam = 0;

            foreach (var item in sepet)
            {
                var urun = _db.Urunler.Find(item.urunId);
                
                if (urun == null)
                    throw new GecersizVeriException($"{item.urunId} ID'li ürün bulunamadı.");

                // Stok Kontrolü
                if (urun.StokAdedi < item.adet)
                    throw new YetersizStokException($"{urun.Marka} {urun.ModelAdi}", urun.StokAdedi);

                // Fiyat Hesaplama (KDV Dahil ve İndirimli)
                decimal birimFiyat = urun.IndirimliFiyatHesapla(item.indirimYuzdesi);
                decimal satirToplami = birimFiyat * item.adet;

                // Satış Kalemi Oluşturma
                var kalem = new SatisKalemi
                {
                    OptikUrunId = urun.Id,
                    Adet = item.adet,
                    BirimSatisFiyati = birimFiyat,
                    SatirToplami = satirToplami
                };

                // Stoktan Düşme
                urun.StokAdedi -= item.adet;

                satis.Kalemler.Add(kalem);
                genelToplam += satirToplami;
            }

            satis.ToplamTutar = genelToplam;
            _db.Satislar.Add(satis);
            
            _db.SaveChanges();
            transaction.Commit();
        }
        catch (Exception)
        {
            transaction.Rollback();
            throw; // Hatayı yukarı fırlat (UI katmanında yakalanacak)
        }
    }

    /// <summary>
    /// Tüm satışları müşteri ve ürün detaylarıyla birlikte getirir.
    /// </summary>
    public List<SatisKaydi> TumSatislariGetir()
    {
        return _db.Satislar
            .Include(s => s.Musteri)
            .Include(s => s.Kalemler)
                .ThenInclude(k => k.OptikUrun)
            .OrderByDescending(s => s.SatisTarihi)
            .ToList();
    }

    /// <summary>
    /// Grafik raporları için kategori bazlı toplam ciro verisini döner.
    /// </summary>
    public Dictionary<string, decimal> KategoriBazliCiroGetir()
    {
        return _db.SatisKalemleri
            .Include(k => k.OptikUrun)
            .AsEnumerable() // Bellekte gruplama (SQLite sınırlamaları için)
            .GroupBy(k => k.OptikUrun.KategoriAdi)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(k => k.SatirToplami)
            );
    }

    /// <summary>
    /// Belirli bir tarihten sonraki toplam ciroyu hesaplar.
    /// </summary>
    public decimal ToplamCiroGetir(DateTime baslangicTarihi)
    {
        return _db.Satislar
            .Where(s => s.SatisTarihi >= baslangicTarihi)
            .Sum(s => s.ToplamTutar);
    }
}
