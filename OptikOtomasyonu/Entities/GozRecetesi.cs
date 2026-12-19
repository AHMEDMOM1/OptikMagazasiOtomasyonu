using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OptikOtomasyonu.Entities;

public class GozRecetesi : IKayitVarligi
{
	private string _receteNo;

	private string _doktorAdi;

	private double _pdMesafesi;

	[Key]
	public int Id { get; set; }

	public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

	[Required]
	public int MusteriId { get; set; }

	[ForeignKey("MusteriId")]
	public virtual Musteri Musteri { get; set; }

	[Required]
	[StringLength(20)]
	public string ReceteNo
	{
		get
		{
			return _receteNo;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Prescription number is required.");
			}
			_receteNo = value;
		}
	}

	[Required]
	[StringLength(100)]
	public string DoktorAdi
	{
		get
		{
			return _doktorAdi;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new GecersizVeriException("Doctor name is required.");
			}
			_doktorAdi = value;
		}
	}

	public DateTime MuayeneTarihi { get; set; }

	public double SagSph { get; set; }

	public double SagCyl { get; set; }

	public int SagAks { get; set; }

	public double SolSph { get; set; }

	public double SolCyl { get; set; }

	public int SolAks { get; set; }

	public double PdMesafesi
	{
		get
		{
			return _pdMesafesi;
		}
		set
		{
			if (value < 0.0)
			{
				throw new GecersizVeriException("Pupillary distance cannot be negative.");
			}
			_pdMesafesi = value;
		}
	}

	public string Notlar { get; set; }

	public string OzetBilgiGetir()
	{
		return $"No: {ReceteNo} | Dr: {DoktorAdi} | Tarih: {MuayeneTarihi.ToShortDateString()} | PD: {PdMesafesi}mm";
	}

	public string TeknikDetayGetir()
	{
		return $"SAĞ: {SagSph:+0.00;-0.00;0.00} / {SagCyl:+0.00;-0.00;0.00} x {SagAks}° | SOL: {SolSph:+0.00;-0.00;0.00} / {SolCyl:+0.00;-0.00;0.00} x {SolAks}°";
	}

	public bool GecerliMi()
	{
		return MuayeneTarihi.AddYears(1) >= DateTime.Now;
	}
}
