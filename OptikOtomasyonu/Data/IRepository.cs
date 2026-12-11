using System;
using System.Collections.Generic;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data
{
    /// <summary>
    /// Veri erişim katmanı için Generic Repository arayüzü.
    /// OOP Prensipleri: Abstraction (Soyutlama) ve Generics (Generic Yapılar) kullanımı.
    /// Bu arayüz, veritabanı işlemlerini standartlaştırarak kod tekrarını önler.
    /// </summary>
    /// <typeparam name="T">IKayitVarligi arayüzünü uygulayan bir referans tipi (class).</typeparam>
    public interface IRepository<T> where T : class, IKayitVarligi
    {
        /// <summary>
        /// İlgili varlık tipindeki tüm kayıtları veritabanından getirir.
        /// </summary>
        /// <returns>Varlıkların listesi</returns>
        List<T> TumunuGetir();

        /// <summary>
        /// Birincil anahtar (ID) değerine göre tek bir kayıt getirir.
        /// </summary>
        /// <param name="id">Aranan kaydın benzersiz kimliği</param>
        /// <returns>Bulunan varlık nesnesi veya null</returns>
        T IdIleGetir(int id);

        /// <summary>
        /// Yeni bir varlık nesnesini veritabanına ekler.
        /// </summary>
        /// <param name="entity">Eklenecek nesne</param>
        void Ekle(T entity);

        /// <summary>
        /// Mevcut bir varlık nesnesindeki değişiklikleri veritabanında günceller.
        /// </summary>
        /// <param name="entity">Güncellenecek nesne</param>
        void Guncelle(T entity);

        /// <summary>
        /// Belirtilen ID değerine sahip kaydı veritabanından siler.
        /// </summary>
        /// <param name="id">Silinecek kaydın kimliği</param>
        void Sil(int id);
    }
}
