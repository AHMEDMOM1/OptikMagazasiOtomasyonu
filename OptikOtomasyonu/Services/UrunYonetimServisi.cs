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
                    .AsNoTracking()
                    .OrderBy(u => u.Marka)
                    .ThenBy(u => u.ModelAdi)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Ürün listesi yüklenemedi: " + ex.Message);
            }
        }

        /// <summary>
        /// Yeni bir optik ürünü veritabanına ekler. Barkod ve aynı kategori/marka/model tekrarlarını engeller.
        /// </summary>
        public void UrunEkle(OptikUrun urun)
        {
            try
            {
                if (urun == null)
                    throw new GecersizVeriException("Ürün bilgileri boş olamaz.");

                UrunAlanlariniNormalizeEt(urun);
                MukerrerKontroluYap(urun, haricId: 0);

                _db.Urunler.Add(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("Ürün eklenemedi: " + ex.Message);
            }
        }

        /// <summary>
        /// Mevcut bir ürünün bilgilerini barkod ve mükerrer kayıt kontrolüyle günceller.
        /// </summary>
        public void UrunGuncelle(OptikUrun urun)
        {
            try
            {
                if (urun == null)
                    throw new GecersizVeriException("Ürün bilgileri boş olamaz.");

                var varolanUrun = _db.Urunler.AsNoTracking().FirstOrDefault(u => u.Id == urun.Id);
                if (varolanUrun == null)
                    throw new GecersizVeriException("Güncellenecek ürün bulunamadı.");

                UrunAlanlariniNormalizeEt(urun);
                MukerrerKontroluYap(urun, haricId: urun.Id);

                _db.Urunler.Update(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("Ürün güncellenemedi: " + ex.Message);
            }
        }

        /// <summary>
        /// Veritabanında aynı kategori, marka ve modele sahip mevcut mükerrer ürün gruplarını döndürür.
        /// </summary>
        public List<List<OptikUrun>> MukerrerGruplariGetir()
        {
            return _db.Urunler
                .AsNoTracking()
                .AsEnumerable()
                .GroupBy(u => (
                    Kategori: (u.KategoriAdi ?? string.Empty).Trim().ToUpperInvariant(),
                    Marka: (u.Marka ?? string.Empty).Trim().ToUpperInvariant(),
                    Model: (u.ModelAdi ?? string.Empty).Trim().ToUpperInvariant()))
                .Where(g => g.Count() > 1)
                .Select(g => g.OrderBy(u => u.OlusturmaTarihi).ToList())
                .ToList();
        }

        private static void UrunAlanlariniNormalizeEt(OptikUrun urun)
        {
            urun.Barkod = (urun.Barkod ?? string.Empty).Trim();
            urun.Marka = (urun.Marka ?? string.Empty).Trim();
            urun.ModelAdi = (urun.ModelAdi ?? string.Empty).Trim();
        }

        private static readonly HashSet<string> GecerliKategoriler = new(StringComparer.OrdinalIgnoreCase)
        {
            "Cerceve",
            "Gozluk Cami",
            "Gunes Gozlugu"
        };

        private void MukerrerKontroluYap(OptikUrun urun, int haricId)
        {
            if (string.IsNullOrWhiteSpace(urun.KategoriAdi) || !GecerliKategoriler.Contains(urun.KategoriAdi.Trim()))
            {
                throw new GecersizVeriException(
                    "Geçersiz kategori. Yalnızca Çerçeve, Numaralı Cam veya Güneş Gözlüğü eklenebilir.");
            }

            var mevcutlar = _db.Urunler.AsNoTracking().Where(u => u.Id != haricId).ToList();

            var ayniBarkod = mevcutlar.FirstOrDefault(u =>
                string.Equals((u.Barkod ?? string.Empty).Trim(), urun.Barkod, StringComparison.OrdinalIgnoreCase));
            if (ayniBarkod != null)
            {
                throw new GecersizVeriException(
                    $"\"{urun.Barkod}\" barkodu zaten kayıtlı ({ayniBarkod.Marka} {ayniBarkod.ModelAdi}).");
            }

            var ayniUrun = mevcutlar.FirstOrDefault(u =>
                string.Equals((u.KategoriAdi ?? string.Empty).Trim(), urun.KategoriAdi, StringComparison.OrdinalIgnoreCase) &&
                string.Equals((u.Marka ?? string.Empty).Trim(), urun.Marka, StringComparison.OrdinalIgnoreCase) &&
                string.Equals((u.ModelAdi ?? string.Empty).Trim(), urun.ModelAdi, StringComparison.OrdinalIgnoreCase));
            if (ayniUrun != null)
            {
                throw new GecersizVeriException(
                    $"\"{ayniUrun.Marka} {ayniUrun.ModelAdi}\" bu kategoride zaten kayıtlı " +
                    $"(Barkod: {ayniUrun.Barkod}, Stok: {ayniUrun.StokAdedi} adet, Fiyat: {ayniUrun.BirimFiyat:C2}).\n\n" +
                    "Yeni kayıt açmak yerine mevcut ürünü seçip \"Stok Güncelle\" butonunu kullanın.");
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
                    throw new GecersizVeriException("Silinecek ürün bulunamadı.");

                // İlişkisel bütünlük kontrolü: Satış yapılmış ürün silinemez
                int satisSatirSayisi = _db.SatisKalemleri.Count(sk => sk.OptikUrunId == id);
                if (satisSatirSayisi > 0)
                    throw new GecersizVeriException(
                        $"Bu ürün {satisSatirSayisi} satış kaydında kullanıldığı için silinemez. " +
                        "Geçmiş fatura ve ciro raporlarının bozulmaması için stoğu 0 yaparak satışa kapatabilirsiniz.");

                _db.Urunler.Remove(urun);
                _db.SaveChanges();
            }
            catch (GecersizVeriException) { throw; }
            catch (Exception ex)
            {
                throw new Exception("Ürün silinemedi: " + ex.Message);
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
