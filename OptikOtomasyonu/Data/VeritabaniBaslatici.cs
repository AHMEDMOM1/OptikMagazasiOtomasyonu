using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore.Storage;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data;

public static class VeritabaniBaslatici
{
	public static void BaslatVeOrnekVeriEkle(OptikDbContext db)
	{
		try
		{
			db.Database.EnsureCreated();
			if (db.Musteriler.Any() || db.Receteler.Any() || db.Urunler.Any() || db.Satislar.Any() || db.SatisKalemleri.Any())
			{
				return;
			}
			using IDbContextTransaction dbContextTransaction = db.Database.BeginTransaction();
			Musteri musteri = new Musteri
			{
				TcKimlikNo = "12345678901",
				AdSoyad = "Ahmed Al Hamed",
				Telefon = "05551112233",
				Eposta = "ahmed@example.com",
				YuzSekli = "Oval",
				OlusturmaTarihi = DateTime.Now.AddDays(-30.0)
			};
			Musteri musteri2 = new Musteri
			{
				TcKimlikNo = "98765432109",
				AdSoyad = "Ayşe Yılmaz",
				Telefon = "05442223344",
				Eposta = "ayse@example.com",
				YuzSekli = "Kare",
				OlusturmaTarihi = DateTime.Now.AddDays(-20.0)
			};
			db.Musteriler.AddRange(musteri, musteri2);
			db.SaveChanges();
			GozRecetesi gozRecetesi = new GozRecetesi
			{
				MusteriId = musteri.Id,
				ReceteNo = "REC-001",
				DoktorAdi = "Dr. Mehmet Öz",
				MuayeneTarihi = DateTime.Now.AddDays(-5.0),
				SagSph = -1.25,
				SagCyl = -0.5,
				SagAks = 180,
				SolSph = -1.5,
				SolCyl = -0.75,
				SolAks = 175,
				PdMesafesi = 64.0,
				Notlar = "Blue-light filtering lenses recommended.",
				OlusturmaTarihi = DateTime.Now.AddDays(-5.0)
			};
			db.Receteler.Add(gozRecetesi);
			CerceveUrunu cerceveUrunu = new CerceveUrunu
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
			GozlukCamiUrunu gozlukCamiUrunu = new GozlukCamiUrunu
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
			GunesGozluguUrunu gunesGozluguUrunu = new GunesGozluguUrunu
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
			db.Urunler.AddRange(cerceveUrunu, gozlukCamiUrunu, gunesGozluguUrunu);
			db.SaveChanges();
			SatisKaydi satisKaydi = new SatisKaydi
			{
				MusteriId = musteri.Id,
				GozRecetesiId = gozRecetesi.Id,
				SatisTarihi = DateTime.Now,
				OdemeTipi = "Kredi Kartı",
				OlusturmaTarihi = DateTime.Now,
				Kalemler = new List<SatisKalemi>()
			};
			SatisKalemi item = new SatisKalemi
			{
				OptikUrunId = cerceveUrunu.Id,
				Adet = 1,
				BirimSatisFiyati = cerceveUrunu.KdvDahilFiyatHesapla(),
				SatirToplami = 1m * cerceveUrunu.KdvDahilFiyatHesapla()
			};
			SatisKalemi item2 = new SatisKalemi
			{
				OptikUrunId = gozlukCamiUrunu.Id,
				Adet = 2,
				BirimSatisFiyati = gozlukCamiUrunu.KdvDahilFiyatHesapla(),
				SatirToplami = 2m * gozlukCamiUrunu.KdvDahilFiyatHesapla()
			};
			satisKaydi.Kalemler.Add(item);
			satisKaydi.Kalemler.Add(item2);
			satisKaydi.ToplamTutar = satisKaydi.Kalemler.Sum((SatisKalemi k) => k.SatirToplami);
			if (cerceveUrunu.StokAdedi >= 1)
			{
				cerceveUrunu.StokAdedi--;
			}
			if (gozlukCamiUrunu.StokAdedi >= 2)
			{
				gozlukCamiUrunu.StokAdedi -= 2;
			}
			db.Satislar.Add(satisKaydi);
			db.SaveChanges();
			dbContextTransaction.Commit();
		}
		catch (GecersizVeriException ex)
		{
			throw new Exception("Sample data could not be created because of a database constraint: " + ex.Message, ex);
		}
		catch (Exception ex2)
		{
			throw new Exception("Database initialization failed: " + ex2.Message, ex2);
		}
	}
}
