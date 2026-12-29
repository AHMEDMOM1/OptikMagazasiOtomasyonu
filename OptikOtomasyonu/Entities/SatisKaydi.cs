using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OptikOtomasyonu.Entities;

public class SatisKaydi : IKayitVarligi
{
	private string _odemeTipi;

	private decimal _toplamTutar;

	[Key]
	public int Id { get; set; }

	public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

	[Required]
	public int MusteriId { get; set; }

	public int? GozRecetesiId { get; set; }

	[Required]
	public DateTime SatisTarihi { get; set; } = DateTime.Now;

	[Required]
	public string OdemeTipi
	{
		get
		{
			return _odemeTipi;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Payment method is required.");
			}
			_odemeTipi = value;
		}
	}

	[Required]
	public decimal ToplamTutar
	{
		get
		{
			return _toplamTutar;
		}
		set
		{
			if (value < 0m)
			{
				throw new GecersizVeriException("Sale total cannot be negative.");
			}
			_toplamTutar = value;
		}
	}

	[ForeignKey("MusteriId")]
	public virtual Musteri Musteri { get; set; }

	[ForeignKey("GozRecetesiId")]
	public virtual GozRecetesi GozRecetesi { get; set; }

	public virtual List<SatisKalemi> Kalemler { get; set; } = new List<SatisKalemi>();

	public string OzetBilgiGetir()
	{
		string value = ((Musteri != null) ? Musteri.AdSoyad : "Bilinmeyen Müşteri");
		return $"Fiş No: {Id} | Tarih: {SatisTarihi:dd.MM.yyyy} | Müşteri: {value} | Toplam: {ToplamTutar:C2}";
	}

	public void ToplamTutariHesapla()
	{
		decimal d = default(decimal);
		if (Kalemler != null)
		{
			foreach (SatisKalemi item in Kalemler)
			{
				d += item.SatirToplami;
			}
		}
		ToplamTutar = Math.Round(d, 2);
	}
}
