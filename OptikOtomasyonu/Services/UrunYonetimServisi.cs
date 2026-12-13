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
                throw new Exception("Ürün listesi yüklenirken bir hata oluştu: " + ex.Message);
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
                    throw new GecersizVeriException("Eklenecek ürün verisi boş olamaz.");

                // Barkod çakışma kontrolü
                if (_db.Urunler.Any(u => u.Barkod == urun.Barkod))
                    throw new GecersizVeriException($"{urun.Barkod} barkod numarası zaten kayıtlı.");

                _db.Urunler.Add(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("Ürün ekleme işlemi başarısız: " + ex.Message);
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
                    throw new GecersizVeriException("Güncellenecek ürün verisi boş olamaz.");

                var varolanUrun = _db.Urunler.AsNoTracking().FirstOrDefault(u => u.Id == urun.Id);
                if (varolanUrun == null)
                    throw new GecersizVeriException("Güncellenmek istenen ürün sistemde bulunamadı.");

                _db.Urunler.Update(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("Ürün güncelleme işlemi başarısız: " + ex.Message);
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
                    throw new GecersizVeriException("Silinmek istenen ürün bulunamadı.");

                // İlişkisel bütünlük kontrolü: Satış yapılmış ürün silinemez
                bool satisVarMi = _db.SatisKalemleri.Any(sk => sk.OptikUrunId == id);
                if (satisVarMi)
                    throw new GecersizVeriException("Bu ürünün geçmiş satış hareketleri bulunduğu için silinemez. Stok miktarını 0 yaparak pasife alabilirsiniz.");

                _db.Urunler.Remove(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("Ürün silme işlemi başarısız: " + ex.Message);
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
                throw new Exception("Stok özeti hesaplanırken bir hata oluştu: " + ex.Message);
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
                throw new Exception("Kritik stok raporu alınırken bir hata oluştu: " + ex.Message);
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
                throw new Exception("Ürün bilgisi getirilirken bir hata oluştu: " + ex.Message);
            }
        }
    }
}
