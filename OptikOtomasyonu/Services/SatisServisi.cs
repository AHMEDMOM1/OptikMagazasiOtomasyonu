using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Services;

public class SatisServisi
{
	private readonly OptikDbContext _db;

	public SatisServisi(OptikDbContext db)
	{
		_db = db;
	}

	public void SatisOlustur(int musteriId, int? receteId, string odemeTipi, List<(int urunId, int adet, decimal indirimYuzdesi)> sepet)
	{
		if (sepet == null || !sepet.Any())
		{
			throw new GecersizVeriException("The cart cannot be empty.");
		}
		using IDbContextTransaction dbContextTransaction = _db.Database.BeginTransaction();
		Dictionary<OptikUrun, (int, bool)> dictionary = new Dictionary<OptikUrun, (int, bool)>();
		SatisKaydi satisKaydi = null;
		try
		{
			if (!_db.Musteriler.Any((Musteri m) => m.Id == musteriId))
			{
				throw new GecersizVeriException("Customer not found.");
			}
			if (receteId.HasValue && !_db.Receteler.Any((GozRecetesi r) => (int?)r.Id == receteId && r.MusteriId == musteriId))
			{
				throw new GecersizVeriException("The prescription must belong to the selected customer.");
			}
			if (sepet.Any(((int urunId, int adet, decimal indirimYuzdesi) i) => i.adet <= 0 || i.indirimYuzdesi < 0m || i.indirimYuzdesi > 100m))
			{
				throw new GecersizVeriException("Quantity must be positive and discount must be between 0 and 100.");
			}
			satisKaydi = new SatisKaydi
			{
				MusteriId = musteriId,
				GozRecetesiId = receteId,
				OdemeTipi = odemeTipi,
				SatisTarihi = DateTime.Now,
				OlusturmaTarihi = DateTime.Now,
				Kalemler = new List<SatisKalemi>()
			};
			decimal toplamTutar = default(decimal);
			foreach (var item2 in sepet)
			{
				OptikUrun optikUrun = _db.Urunler.Find(item2.urunId);
				if (optikUrun == null)
				{
					throw new GecersizVeriException($"Product {item2.urunId} was not found.");
				}
				dictionary.TryAdd(optikUrun, (optikUrun.StokAdedi, _db.Entry(optikUrun).Property((OptikUrun u) => u.StokAdedi).IsModified));
				if (optikUrun.StokAdedi < item2.adet)
				{
					throw new YetersizStokException(optikUrun.Marka + " " + optikUrun.ModelAdi, optikUrun.StokAdedi);
				}
				decimal num = optikUrun.IndirimliFiyatHesapla(item2.indirimYuzdesi);
				decimal num2 = num * (decimal)item2.adet;
				SatisKalemi item = new SatisKalemi
				{
					OptikUrunId = optikUrun.Id,
					Adet = item2.adet,
					BirimSatisFiyati = num,
					SatirToplami = num2
				};
				optikUrun.StokAdedi -= item2.adet;
				satisKaydi.Kalemler.Add(item);
				toplamTutar += num2;
			}
			satisKaydi.ToplamTutar = toplamTutar;
			_db.Satislar.Add(satisKaydi);
			_db.SaveChanges();
			dbContextTransaction.Commit();
		}
		catch (Exception)
		{
			dbContextTransaction.Rollback();
			if (satisKaydi != null)
			{
				foreach (SatisKalemi item3 in satisKaydi.Kalemler.ToList())
				{
					_db.Entry(item3).State = EntityState.Detached;
				}
				_db.Entry(satisKaydi).State = EntityState.Detached;
			}
			foreach (KeyValuePair<OptikUrun, (int, bool)> item4 in dictionary)
			{
				item4.Key.StokAdedi = item4.Value.Item1;
				_db.Entry(item4.Key).Property((OptikUrun u) => u.StokAdedi).IsModified = item4.Value.Item2;
			}
			throw;
		}
	}

	public List<SatisKaydi> TumSatislariGetir()
	{
		return (from s in _db.Satislar.Include((SatisKaydi s) => s.Musteri).Include((SatisKaydi s) => s.Kalemler).ThenInclude((SatisKalemi k) => k.OptikUrun)
			orderby s.SatisTarihi descending
			select s).ToList();
	}

	public Dictionary<string, decimal> KategoriBazliCiroGetir()
	{
		return (from k in _db.SatisKalemleri.Include((SatisKalemi k) => k.OptikUrun).AsEnumerable()
			group k by k.OptikUrun.KategoriAdi).ToDictionary((IGrouping<string, SatisKalemi> g) => g.Key, (IGrouping<string, SatisKalemi> g) => g.Sum((SatisKalemi k) => k.SatirToplami));
	}

	public decimal ToplamCiroGetir(DateTime baslangicTarihi)
	{
		return (from s in _db.Satislar
			where s.SatisTarihi >= baslangicTarihi
			select s.ToplamTutar).AsEnumerable().Sum();
	}
}
