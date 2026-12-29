using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data;

public class EfRepository<T> : IRepository<T> where T : class, IKayitVarligi
{
	private readonly OptikDbContext _context;

	public EfRepository(OptikDbContext context)
	{
		_context = context;
	}

	public List<T> TumunuGetir()
	{
		try
		{
			return _context.Set<T>().AsNoTracking().ToList();
		}
		catch (Exception ex)
		{
			throw new Exception(typeof(T).Name + " listesi yüklenirken bir hata oluştu: " + ex.Message);
		}
	}

	public T IdIleGetir(int id)
	{
		try
		{
			return _context.Set<T>().Find(id);
		}
		catch (Exception ex)
		{
			throw new Exception($"{id} ID'li {typeof(T).Name} kaydı aranırken hata oluştu: " + ex.Message);
		}
	}

	public void Ekle(T entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity", "Eklenecek veri boş olamaz.");
		}
		try
		{
			if (entity.OlusturmaTarihi == default(DateTime))
			{
				entity.OlusturmaTarihi = DateTime.Now;
			}
			_context.Set<T>().Add(entity);
			_context.SaveChanges();
		}
		catch (Exception ex)
		{
			throw new Exception(typeof(T).Name + " eklenirken bir hata oluştu: " + ex.Message);
		}
	}

	public void Guncelle(T entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity", "Güncellenecek veri boş olamaz.");
		}
		try
		{
			_context.Entry(entity).State = EntityState.Modified;
			_context.SaveChanges();
		}
		catch (Exception ex)
		{
			throw new Exception(typeof(T).Name + " güncellenirken bir hata oluştu: " + ex.Message);
		}
	}

	public void Sil(int id)
	{
		try
		{
			T val = _context.Set<T>().Find(id);
			if (val != null)
			{
				_context.Set<T>().Remove(val);
				_context.SaveChanges();
				return;
			}
			throw new Exception($"{id} ID'li silinecek kayıt veritabanında bulunamadı.");
		}
		catch (Exception ex)
		{
			throw new Exception($"{id} ID'li {typeof(T).Name} silinirken bir hata oluştu: " + ex.Message);
		}
	}
}
