using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Services;

public class UrunYonetimServisi
{
	private readonly OptikDbContext _db;

	public UrunYonetimServisi(OptikDbContext db)
	{
		_db = db;
	}

	public List<OptikUrun> TumUrunleriGetir()
	{
		try
		{
			return (from u in _db.Urunler
				orderby u.Marka, u.ModelAdi
				select u).ToList();
		}
		catch (Exception ex)
		{
			throw new Exception("The product list could not be loaded: " + ex.Message);
		}
	}

	public void UrunEkle(OptikUrun urun)
	{
		try
		{
			if (urun == null)
			{
				throw new GecersizVeriException("Product details are required.");
			}
			if (_db.Urunler.Any((OptikUrun u) => u.Barkod == urun.Barkod))
			{
				throw new GecersizVeriException("Barcode " + urun.Barkod + " is already registered.");
			}
			_db.Urunler.Add(urun);
			_db.SaveChanges();
		}
		catch (GecersizVeriException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new Exception("The product could not be added: " + ex2.Message);
		}
	}

	public void UrunGuncelle(OptikUrun urun)
	{
		try
		{
			if (urun == null)
			{
				throw new GecersizVeriException("Product details are required.");
			}
			if (_db.Urunler.AsNoTracking().FirstOrDefault((OptikUrun u) => u.Id == urun.Id) == null)
			{
				throw new GecersizVeriException("The product to update was not found.");
			}
			_db.Urunler.Update(urun);
			_db.SaveChanges();
		}
		catch (GecersizVeriException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new Exception("The product could not be updated: " + ex2.Message);
		}
	}

	public void UrunSil(int id)
	{
		try
		{
			OptikUrun optikUrun = _db.Urunler.Find(id);
			if (optikUrun == null)
			{
				throw new GecersizVeriException("The product to delete was not found.");
			}
			if (_db.SatisKalemleri.Any((SatisKalemi sk) => sk.OptikUrunId == id))
			{
				throw new GecersizVeriException("A product with sales history cannot be deleted. Set its stock to 0 to mark it unavailable.");
			}
			_db.Urunler.Remove(optikUrun);
			_db.SaveChanges();
		}
		catch (GecersizVeriException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new Exception("The product could not be deleted: " + ex2.Message);
		}
	}

	public Dictionary<string, int> KategoriStokOzetiGetir()
	{
		try
		{
			return (from u in _db.Urunler
				group u by u.KategoriAdi into g
				select new
				{
					Kategori = g.Key,
					ToplamStok = g.Sum((OptikUrun u) => u.StokAdedi)
				}).ToDictionary(x => x.Kategori, x => x.ToplamStok);
		}
		catch (Exception ex)
		{
			throw new Exception("The stock summary could not be calculated: " + ex.Message);
		}
	}

	public List<OptikUrun> KritikStokUrunleriGetir(int esik = 5)
	{
		try
		{
			return (from u in _db.Urunler
				where u.StokAdedi <= esik
				orderby u.StokAdedi
				select u).ToList();
		}
		catch (Exception ex)
		{
			throw new Exception("The low-stock report could not be loaded: " + ex.Message);
		}
	}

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
