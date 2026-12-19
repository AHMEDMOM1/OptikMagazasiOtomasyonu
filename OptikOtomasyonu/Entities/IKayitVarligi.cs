using System;

namespace OptikOtomasyonu.Entities;

public interface IKayitVarligi
{
	int Id { get; set; }

	DateTime OlusturmaTarihi { get; set; }

	string OzetBilgiGetir();
}
