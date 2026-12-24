using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using Xunit;

namespace OptikOtomasyonu.Tests;

public sealed class DatabaseTests : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly OptikDbContext _db;

    public DatabaseTests()
    {
        _connection.Open();
        _db = new OptikDbContext(new DbContextOptionsBuilder<OptikDbContext>().UseSqlite(_connection).Options);
        VeritabaniBaslatici.BaslatVeOrnekVeriEkle(_db);
    }

    [Fact]
    public void SeedIsIdempotentAndPersistsRelationshipsAndReports()
    {
        VeritabaniBaslatici.BaslatVeOrnekVeriEkle(_db);
        Assert.Equal(2, _db.Musteriler.Count());
        Assert.Equal(3, _db.Urunler.Count());
        Assert.Single(_db.Receteler);
        Assert.Single(_db.Satislar);
        _db.ChangeTracker.Clear();
        var sale = _db.Satislar.Include(s => s.GozRecetesi).Include(s => s.Kalemler).Single();
        Assert.NotNull(sale.GozRecetesi);
        Assert.Equal(8040m, sale.ToplamTutar);
        Assert.Equal(sale.ToplamTutar, sale.Kalemler.Sum(k => k.SatirToplami));
        Assert.DoesNotContain("GozRecetesiId1", _db.Model.FindEntityType(typeof(SatisKaydi)).GetProperties().Select(p => p.Name));
        var service = new SatisServisi(_db);
        Assert.Equal(8040m, service.ToplamCiroGetir(DateTime.MinValue));
        Assert.Equal(0m, service.ToplamCiroGetir(DateTime.Now.AddDays(1)));
        Assert.Equal(8040m, service.KategoriBazliCiroGetir().Values.Sum());
        Assert.Equal(61, new UrunYonetimServisi(_db).KategoriStokOzetiGetir().Values.Sum());
    }

    [Fact]
    public void SeedDoesNotReinsertSamplesIntoAnExistingPartialDatabase()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = new OptikDbContext(new DbContextOptionsBuilder<OptikDbContext>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        db.Musteriler.Add(new Musteri
        {
            TcKimlikNo = "11111111111",
            AdSoyad = "Existing Customer",
            Telefon = "05000000000"
        });
        db.SaveChanges();

        VeritabaniBaslatici.BaslatVeOrnekVeriEkle(db);

        Assert.Single(db.Musteriler);
        Assert.Empty(db.Urunler);
        Assert.Empty(db.Satislar);
    }

    [Fact]
    public void SalePersistsTaxDiscountAndStockTogether()
    {
        var product = _db.Cerceveler.Single();
        var customer = _db.Receteler.Single().MusteriId;
        new SatisServisi(_db).SatisOlustur(customer, _db.Receteler.Single().Id, "Nakit", new() { (product.Id, 2, 10m) });
        _db.ChangeTracker.Clear();
        var sale = _db.Satislar.Include(s => s.Kalemler).OrderBy(s => s.Id).Last();
        Assert.Equal(9720m, sale.ToplamTutar);
        Assert.Equal(4860m, Assert.Single(sale.Kalemler).BirimSatisFiyati);
        Assert.Equal(7, _db.Cerceveler.Single().StokAdedi);
    }

    [Fact]
    public void FailedMultiLineSaleRestoresTrackedStockAndCanBeRetried()
    {
        var product = _db.Cerceveler.Single();
        int stock = product.StokAdedi;
        var service = new SatisServisi(_db);
        int customer = _db.Musteriler.First().Id;
        Assert.Throws<YetersizStokException>(() => service.SatisOlustur(customer, null, "Nakit", new() { (product.Id, 1, 0m), (product.Id, stock, 0m) }));
        Assert.Equal(stock, product.StokAdedi);
        Assert.Single(_db.Satislar);
        service.SatisOlustur(customer, null, "Nakit", new() { (product.Id, 1, 0m) });
        _db.ChangeTracker.Clear();
        Assert.Equal(stock - 1, _db.Cerceveler.Single().StokAdedi);
        Assert.Equal(2, _db.Satislar.Count());
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public void InvalidCartDoesNotChangeStock(int quantity, int discount)
    {
        var product = _db.Cerceveler.Single();
        int stock = product.StokAdedi;
        Assert.Throws<GecersizVeriException>(() => new SatisServisi(_db).SatisOlustur(_db.Musteriler.First().Id, null, "Nakit", new() { (product.Id, quantity, discount) }));
        Assert.Equal(stock, product.StokAdedi);
        Assert.Single(_db.Satislar);
    }

    [Fact]
    public void MissingCustomerOrForeignPrescriptionIsRejected()
    {
        var prescription = _db.Receteler.Single();
        int otherCustomer = _db.Musteriler.Single(m => m.Id != prescription.MusteriId).Id;
        int product = _db.Urunler.First().Id;
        var service = new SatisServisi(_db);
        Assert.Throws<GecersizVeriException>(() => service.SatisOlustur(999, null, "Nakit", new() { (product, 1, 0m) }));
        Assert.Throws<GecersizVeriException>(() => service.SatisOlustur(otherCustomer, prescription.Id, "Nakit", new() { (product, 1, 0m) }));
        Assert.Throws<GecersizVeriException>(() => service.SatisOlustur(otherCustomer, null, "Nakit", new()));
        Assert.Single(_db.Satislar);
    }

    [Fact]
    public void SoldProductCannotBeDeletedAndNewProductCanBeUpdatedAndDeleted()
    {
        var service = new UrunYonetimServisi(_db);
        Assert.Throws<GecersizVeriException>(() => service.UrunSil(_db.Cerceveler.Single().Id));
        var product = new GozlukCamiUrunu { Barkod = "TEST", Marka = "Test", ModelAdi = "Lens", CamIndeksi = 1.74, BirimFiyat = 100m, StokAdedi = 4 };
        service.UrunEkle(product);
        product.StokAdedi = 8;
        service.UrunGuncelle(product);
        Assert.Equal(8, _db.Urunler.AsNoTracking().Single(p => p.Id == product.Id).StokAdedi);
        service.UrunSil(product.Id);
        Assert.False(_db.Urunler.Any(p => p.Id == product.Id));
    }

    [Fact]
    public void DuplicateBarcodeOrSameBrandModelInCategoryIsRejected()
    {
        var service = new UrunYonetimServisi(_db);
        // Case-insensitive barcode conflict
        var dupBarcode = new GunesGozluguUrunu
        {
            Barkod = " 868003 ", Marka = "Persol", ModelAdi = "PO0714",
            BirimFiyat = 5000m, StokAdedi = 5, PolarizeMi = true, UvKorumaSeviyesi = "UV400"
        };
        Assert.Throws<GecersizVeriException>(() => service.UrunEkle(dupBarcode));

        // Same category + brand + model with a different barcode (the Oakley Holbrook bug)
        var dupProduct = new GunesGozluguUrunu
        {
            Barkod = "BRK-8D29E", Marka = "oakley", ModelAdi = " holbrook ",
            BirimFiyat = 1500m, StokAdedi = 10, PolarizeMi = true, UvKorumaSeviyesi = "UV400"
        };
        var ex = Assert.Throws<GecersizVeriException>(() => service.UrunEkle(dupProduct));
        Assert.Contains("868003", ex.Message);

        // Existing duplicate inserted directly into SQL is surfaced by MukerrerGruplariGetir
        _db.Database.ExecuteSqlRaw(
            "INSERT INTO Urunler (OlusturmaTarihi, Barkod, Marka, ModelAdi, BirimFiyat, StokAdedi, KategoriAdi, UrunTipi, PolarizeMi, UvKorumaSeviyesi) " +
            "VALUES ('2026-12-24 11:37:57', 'BRK-8D29E', 'Oakley', 'Holbrook', 1500.0, 10, 'Gunes Gozlugu', 'GunesGozlugu', 1, 'UV400')");
        var gruplar = service.MukerrerGruplariGetir();
        Assert.Single(gruplar);
        Assert.Equal(2, gruplar[0].Count);
    }

    [Fact]
    public void StaleStockCausesConcurrencyFailureWithoutSavingSale()
    {
        var product = _db.Cerceveler.Single();
        int originalStock = product.StokAdedi;
        _db.Database.ExecuteSqlInterpolated($"UPDATE Urunler SET StokAdedi = 1 WHERE Id = {product.Id}");
        Assert.Throws<DbUpdateConcurrencyException>(() => new SatisServisi(_db).SatisOlustur(_db.Musteriler.First().Id, null, "Nakit", new() { (product.Id, 2, 0m) }));
        Assert.Equal(originalStock, product.StokAdedi);
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
        Assert.Equal(1, _db.Cerceveler.Single().StokAdedi);
        Assert.Single(_db.Satislar);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
