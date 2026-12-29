using System;

namespace OptikOtomasyonu.Entities;

public abstract class OptikUrun : IKayitVarligi, IFiyatHesaplanabilir
{
	private string _barkod;

	private string _marka;

	private string _modelAdi;

	private decimal _birimFiyat;

	private int _stokAdedi;

	public int Id { get; set; }

	public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

	public string Barkod
	{
		get
		{
			return _barkod;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Barcode is required.");
			}
			_barkod = value;
		}
	}

	public string Marka
	{
		get
		{
			return _marka;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Brand is required.");
			}
			_marka = value;
		}
	}

	public string ModelAdi
	{
		get
		{
			return _modelAdi;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Model name is required.");
			}
			_modelAdi = value;
		}
	}

	public decimal BirimFiyat
	{
		get
		{
			return _birimFiyat;
		}
		set
		{
			if (value < 0m)
			{
				throw new GecersizVeriException("Unit price cannot be negative.");
			}
			_birimFiyat = value;
		}
	}

	public int StokAdedi
	{
		get
		{
			return _stokAdedi;
		}
		set
		{
			if (value < 0)
			{
				throw new GecersizVeriException("Stock quantity cannot be negative.");
			}
			_stokAdedi = value;
		}
	}

	public string KategoriAdi { get; protected set; }

	public abstract decimal KdvDahilFiyatHesapla();

	public abstract string TeknikDetayGetir();

	public virtual decimal IndirimliFiyatHesapla(decimal indirimYuzdesi)
	{
		if (indirimYuzdesi < 0m || indirimYuzdesi > 100m)
		{
			throw new GecersizVeriException("Discount must be between 0 and 100.");
		}
		return Math.Round(KdvDahilFiyatHesapla() * (1m - indirimYuzdesi / 100m), 2);
	}

	public virtual string OzetBilgiGetir()
	{
		return $"[{KategoriAdi}] {Marka} {ModelAdi} - Barkod: {Barkod} - Stok: {StokAdedi}";
	}
}
