using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace OptikOtomasyonu.Services
{
    /// <summary>
    /// Optik ürünlerin (Çerçeve, Cam, Güneş Gözlüğü) stok ve CRUD işlemlerini yöneten servis sınıfı.
    /// 2. Sınıf Nesne Tabanlı Programlama prensiplerine uygun olarak tasarlanmıştır.
    /// </summary>
    public class UrunYonetimServisi
    {
        private readonly OptikDbContext _db;

        public UrunYonetimServisi(OptikDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Veritabanındaki tüm optik ürünleri marka ve model adına göre sıralı döner.
        /// </summary>
        public List<OptikUrun> TumUrunleriGetir()
        {
            try
            {
                return _db.Urunler
                    .OrderBy(u => u.Marka)
                    .ThenBy(u => u.ModelAdi)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("The product list could not be loaded: " + ex.Message);
            }
        }

        /// <summary>
        /// Yeni bir optik ürünü veritabanına ekler. Barkod çakışmasını kontrol eder.
        /// </summary>
        public void UrunEkle(OptikUrun urun)
        {
            try
            {
                if (urun == null)
                    throw new GecersizVeriException("Product details are required.");

                // Barkod çakışma kontrolü
                if (_db.Urunler.Any(u => u.Barkod == urun.Barkod))
                    throw new GecersizVeriException($"Barcode {urun.Barkod} is already registered.");

                _db.Urunler.Add(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("The product could not be added: " + ex.Message);
            }
        }

        /// <summary>
        /// Mevcut bir ürünün bilgilerini günceller.
        /// </summary>
        public void UrunGuncelle(OptikUrun urun)
        {
            try
            {
                if (urun == null)
                    throw new GecersizVeriException("Product details are required.");

                var varolanUrun = _db.Urunler.AsNoTracking().FirstOrDefault(u => u.Id == urun.Id);
                if (varolanUrun == null)
                    throw new GecersizVeriException("The product to update was not found.");

                _db.Urunler.Update(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("The product could not be updated: " + ex.Message);
            }
        }

        /// <summary>
        /// Belirtilen ID'ye sahip ürünü sistemden siler. Satış kaydı varsa silmeyi engeller.
        /// </summary>
        public void UrunSil(int id)
        {
            try
            {
                var urun = _db.Urunler.Find(id);
                if (urun == null)
                    throw new GecersizVeriException("The product to delete was not found.");

                // İlişkisel bütünlük kontrolü: Satış yapılmış ürün silinemez
                bool satisVarMi = _db.SatisKalemleri.Any(sk => sk.OptikUrunId == id);
                if (satisVarMi)
                    throw new GecersizVeriException("A product with sales history cannot be deleted. Set its stock to 0 to mark it unavailable.");

                _db.Urunler.Remove(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("The product could not be deleted: " + ex.Message);
            }
        }

        /// <summary>
        /// Kategorilere göre toplam stok miktarlarını hesaplar.
        /// </summary>
        public Dictionary<string, int> KategoriStokOzetiGetir()
        {
            try
            {
                return _db.Urunler
                    .GroupBy(u => u.KategoriAdi)
                    .Select(g => new { Kategori = g.Key, ToplamStok = g.Sum(u => u.StokAdedi) })
                    .ToDictionary(x => x.Kategori, x => x.ToplamStok);
            }
            catch (Exception ex)
            {
                throw new Exception("The stock summary could not be calculated: " + ex.Message);
            }
        }

        /// <summary>
        /// Stok miktarı belirlenen eşik değerin altına düşen ürünleri listeler.
        /// </summary>
        public List<OptikUrun> KritikStokUrunleriGetir(int esik = 5)
        {
            try
            {
                return _db.Urunler
                    .Where(u => u.StokAdedi <= esik)
                    .OrderBy(u => u.StokAdedi)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("The low-stock report could not be loaded: " + ex.Message);
            }
        }

        /// <summary>
        /// ID üzerinden tekil ürün detayı getirir.
        /// </summary>
        public OptikUrun IdIleGetir(int id)
        {
            try
            {
                return _db.Urunler.Find(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Product details could not be loaded: " + ex.Message);
            }
        }
    }
}
