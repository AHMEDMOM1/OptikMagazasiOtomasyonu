namespace OptikOtomasyonu.Entities;

public interface IFiyatHesaplanabilir
{
	decimal KdvDahilFiyatHesapla();

	decimal IndirimliFiyatHesapla(decimal indirimYuzdesi);
}
