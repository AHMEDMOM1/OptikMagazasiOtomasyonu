using System;

namespace OptikOtomasyonu.Entities;

public class GunesGozluguUrunu : OptikUrun
{
	private bool _polarizeMi;

	private string _uvKorumaSeviyesi;

	public bool PolarizeMi
	{
		get
		{
			return _polarizeMi;
		}
		set
		{
			_polarizeMi = value;
		}
	}

	public string UvKorumaSeviyesi
	{
		get
		{
			return _uvKorumaSeviyesi;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("UV protection level is required.");
			}
			_uvKorumaSeviyesi = value;
		}
	}

	public GunesGozluguUrunu()
	{
		base.KategoriAdi = "Gunes Gozlugu";
		base.OlusturmaTarihi = DateTime.Now;
	}

	public override decimal KdvDahilFiyatHesapla()
	{
		return Math.Round(base.BirimFiyat * 1.20m, 2);
	}

	public override string TeknikDetayGetir()
	{
		string text = (PolarizeMi ? "Polarize Cam" : "Standart Cam");
		return "Güneş Gözlüğü Özellikleri: " + text + ", Koruma: " + UvKorumaSeviyesi;
	}

	public override string OzetBilgiGetir()
	{
		return $"{base.Marka} {base.ModelAdi} - {UvKorumaSeviyesi} Koruma (Stok: {base.StokAdedi})";
	}

	public override decimal IndirimliFiyatHesapla(decimal indirimYuzdesi)
	{
		if (indirimYuzdesi < 0m || indirimYuzdesi > 100m)
		{
			throw new GecersizVeriException("Discount must be between 0 and 100.");
		}
		return base.IndirimliFiyatHesapla(indirimYuzdesi);
	}
}
