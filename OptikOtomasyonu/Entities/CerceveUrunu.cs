using System;

namespace OptikOtomasyonu.Entities;

public class CerceveUrunu : OptikUrun
{
	private string _malzemeTipi;

	private string _yuzTipiUyumu;

	private int _ekartmanOlcusu;

	public string MalzemeTipi
	{
		get
		{
			return _malzemeTipi;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Frame material is required.");
			}
			_malzemeTipi = value;
		}
	}

	public string YuzTipiUyumu
	{
		get
		{
			return _yuzTipiUyumu;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Face-shape compatibility is required.");
			}
			_yuzTipiUyumu = value;
		}
	}

	public int EkartmanOlcusu
	{
		get
		{
			return _ekartmanOlcusu;
		}
		set
		{
			if (value <= 0)
			{
				throw new GecersizVeriException("Lens width must be a positive whole number.");
			}
			_ekartmanOlcusu = value;
		}
	}

	public CerceveUrunu()
	{
		base.KategoriAdi = "Cerceve";
		base.OlusturmaTarihi = DateTime.Now;
	}

	public override decimal KdvDahilFiyatHesapla()
	{
		return Math.Round(base.BirimFiyat * 1.20m, 2);
	}

	public override string TeknikDetayGetir()
	{
		return $"Malzeme: {MalzemeTipi} | Yüz Uyumu: {YuzTipiUyumu} | Ekartman: {EkartmanOlcusu}mm";
	}

	public override string OzetBilgiGetir()
	{
		return $"{base.Marka} {base.ModelAdi} [{MalzemeTipi}] - Stok: {base.StokAdedi} Adet";
	}
}
