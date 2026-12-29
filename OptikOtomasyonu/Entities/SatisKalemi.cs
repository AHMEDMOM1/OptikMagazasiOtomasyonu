using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OptikOtomasyonu.Entities;

public class SatisKalemi
{
	private int _adet;

	private decimal _birimSatisFiyati;

	private decimal _satirToplami;

	[Key]
	public int Id { get; set; }

	public int SatisKaydiId { get; set; }

	[ForeignKey("SatisKaydiId")]
	public virtual SatisKaydi SatisKaydi { get; set; }

	public int OptikUrunId { get; set; }

	[ForeignKey("OptikUrunId")]
	public virtual OptikUrun OptikUrun { get; set; }

	public int Adet
	{
		get
		{
			return _adet;
		}
		set
		{
			if (value <= 0)
			{
				throw new GecersizVeriException("Sale quantity must be at least 1.");
			}
			_adet = value;
		}
	}

	public decimal BirimSatisFiyati
	{
		get
		{
			return _birimSatisFiyati;
		}
		set
		{
			if (value < 0m)
			{
				throw new GecersizVeriException("Unit sale price cannot be negative.");
			}
			_birimSatisFiyati = value;
		}
	}

	public decimal SatirToplami
	{
		get
		{
			return _satirToplami;
		}
		set
		{
			if (value < 0m)
			{
				throw new GecersizVeriException("Line total cannot be negative.");
			}
			_satirToplami = value;
		}
	}

	public SatisKalemi()
	{
	}

	public SatisKalemi(OptikUrun urun, int adet, decimal indirimYuzdesi = 0m)
	{
		if (urun == null)
		{
			throw new GecersizVeriException("Select a product for the sale line.");
		}
		if (adet > urun.StokAdedi)
		{
			throw new YetersizStokException(urun.Marka + " " + urun.ModelAdi, urun.StokAdedi);
		}
		OptikUrunId = urun.Id;
		OptikUrun = urun;
		Adet = adet;
		BirimSatisFiyati = urun.IndirimliFiyatHesapla(indirimYuzdesi);
		SatirToplami = Math.Round(BirimSatisFiyati * (decimal)adet, 2);
	}

	public override string ToString()
	{
		string value = ((OptikUrun != null) ? (OptikUrun.Marka + " " + OptikUrun.ModelAdi) : "Ürün Bilgisi Yok");
		return $"{value} | {Adet} Adet x {BirimSatisFiyati:N2} TL = {SatirToplami:N2} TL";
	}
}
