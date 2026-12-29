using System;

namespace OptikOtomasyonu.Entities;

public class GozlukCamiUrunu : OptikUrun
{
	private double _camIndeksi;

	public double CamIndeksi
	{
		get
		{
			return _camIndeksi;
		}
		set
		{
			if (value < 1.0 || value > 2.0)
			{
				throw new GecersizVeriException("Lens index must be between 1.0 and 2.0.");
			}
			_camIndeksi = value;
		}
	}

	public bool MaviIsikFiltreli { get; set; }

	public bool AntirefleKaplama { get; set; }

	public GozlukCamiUrunu()
	{
		base.KategoriAdi = "Gozluk Cami";
	}

	public override decimal KdvDahilFiyatHesapla()
	{
		return Math.Round(base.BirimFiyat * 1.10m, 2);
	}

	public override string TeknikDetayGetir()
	{
		string value = (MaviIsikFiltreli ? "Mavi Işık Korumalı" : "Standart");
		string value2 = (AntirefleKaplama ? "Antirefle Kaplamalı" : "Kaplamasız");
		return $"İndeks: {CamIndeksi:N2} | {value} | {value2}";
	}

	public override string OzetBilgiGetir()
	{
		return $"{base.OzetBilgiGetir()} (İndeks: {CamIndeksi})";
	}

	public override decimal IndirimliFiyatHesapla(decimal indirimYuzdesi)
	{
		if (indirimYuzdesi < 0m || indirimYuzdesi > 100m)
		{
			throw new GecersizVeriException("Discount must be between 0 and 100.");
		}
		if (CamIndeksi >= 1.67)
		{
			decimal indirimYuzdesi2 = Math.Min(indirimYuzdesi, 15m);
			return base.IndirimliFiyatHesapla(indirimYuzdesi2);
		}
		return base.IndirimliFiyatHesapla(indirimYuzdesi);
	}
}
