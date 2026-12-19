using System.Collections.Generic;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data;

public interface IRepository<T> where T : class, IKayitVarligi
{
	List<T> TumunuGetir();

	T IdIleGetir(int id);

	void Ekle(T entity);

	void Guncelle(T entity);

	void Sil(int id);
}
