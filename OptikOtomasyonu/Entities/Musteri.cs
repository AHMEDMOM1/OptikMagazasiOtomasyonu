using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace OptikOtomasyonu.Entities;

public class Musteri : IKayitVarligi
{
	private string _tcKimlikNo;

	private string _adSoyad;

	private string _telefon;

	[Key]
	public int Id { get; set; }

	public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

	[Required]
	[StringLength(11, MinimumLength = 11)]
	public string TcKimlikNo
	{
		get
		{
			return _tcKimlikNo;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value) || value.Length != 11 || !value.All(char.IsDigit))
			{
				throw new GecersizVeriException("Identity number must contain exactly 11 digits.");
			}
			_tcKimlikNo = value;
		}
	}

	[Required]
	[StringLength(100)]
	public string AdSoyad
	{
		get
		{
			return _adSoyad;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Customer name is required.");
			}
			_adSoyad = value;
		}
	}

	[Required]
	[StringLength(20)]
	public string Telefon
	{
		get
		{
			return _telefon;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Phone number is required.");
			}
			_telefon = value;
		}
	}

	[StringLength(150)]
	public string Eposta { get; set; }

	[StringLength(50)]
	public string YuzSekli { get; set; }

	public virtual List<GozRecetesi> Receteler { get; set; } = new List<GozRecetesi>();

	public virtual List<SatisKaydi> Satislar { get; set; } = new List<SatisKaydi>();

	[NotMapped]
	public GozRecetesi SonRecete => Receteler?.OrderByDescending((GozRecetesi r) => r.MuayeneTarihi).FirstOrDefault();

	[NotMapped]
	public decimal ToplamHarcama => Satislar?.Sum((SatisKaydi s) => s.ToplamTutar) ?? 0m;

	public string OzetBilgiGetir()
	{
		return $"{AdSoyad} (TC: {TcKimlikNo}) - Tel: {Telefon}";
	}

	public override string ToString()
	{
		return AdSoyad;
	}
}
