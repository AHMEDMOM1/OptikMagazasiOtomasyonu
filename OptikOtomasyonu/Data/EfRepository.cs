using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data
{
    /// <summary>
    /// Entity Framework Core kullanarak veritabanı işlemlerini gerçekleştiren generic repository sınıfı.
    /// IRepository arayüzünü uygulayarak tüm varlıklar (Entities) için standart CRUD işlemlerini yönetir.
    /// </summary>
    /// <typeparam name="T">IKayitVarligi arayüzünü uygulayan bir sınıf tipi.</typeparam>
    public class EfRepository<T> : IRepository<T> where T : class, IKayitVarligi
    {
        private readonly OptikDbContext _context;

        /// <summary>
        /// EfRepository yapılandırıcısı.
        /// </summary>
        /// <param name="context">Veritabanı bağlam nesnesi (Dependency Injection ile sağlanır).</param>
        public EfRepository(OptikDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Veritabanındaki ilgili tabloya ait tüm kayıtları liste olarak döner.
        /// Performans için AsNoTracking kullanılarak takip (tracking) maliyeti düşürülmüştür.
        /// </summary>
        public List<T> TumunuGetir()
        {
            try
            {
                return _context.Set<T>().AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"{typeof(T).Name} listesi yüklenirken bir hata oluştu: " + ex.Message);
            }
        }

        /// <summary>
        /// Birincil anahtar (ID) değerine göre tek bir kayıt getirir.
        /// </summary>
        public T IdIleGetir(int id)
        {
            try
            {
                var entity = _context.Set<T>().Find(id);
                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"{id} ID'li {typeof(T).Name} kaydı aranırken hata oluştu: " + ex.Message);
            }
        }

        /// <summary>
        /// Yeni bir varlığı veritabanına ekler. 
        /// Eğer OlusturmaTarihi belirtilmemişse otomatik olarak şu anki zamanı atar.
        /// </summary>
        public void Ekle(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity), "Eklenecek veri boş olamaz.");

            try
            {
                // IKayitVarligi arayüzünden gelen OlusturmaTarihi kontrolü
                if (entity.OlusturmaTarihi == default)
                {
                    entity.OlusturmaTarihi = DateTime.Now;
                }

                _context.Set<T>().Add(entity);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"{typeof(T).Name} eklenirken bir hata oluştu: " + ex.Message);
            }
        }

        /// <summary>
        /// Mevcut bir varlığı günceller.
        /// Entity State'i Modified olarak işaretleyerek tüm alanların güncellenmesini sağlar.
        /// </summary>
        public void Guncelle(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity), "Güncellenecek veri boş olamaz.");

            try
            {
                _context.Entry(entity).State = EntityState.Modified;
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"{typeof(T).Name} güncellenirken bir hata oluştu: " + ex.Message);
            }
        }

        /// <summary>
        /// Belirtilen ID'ye sahip kaydı veritabanından siler.
        /// Kayıt bulunamazsa hata fırlatır.
        /// </summary>
        public void Sil(int id)
        {
            try
            {
                var entity = _context.Set<T>().Find(id);
                if (entity != null)
                {
                    _context.Set<T>().Remove(entity);
                    _context.SaveChanges();
                }
                else
                {
                    throw new Exception($"{id} ID'li silinecek kayıt veritabanında bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{id} ID'li {typeof(T).Name} silinirken bir hata oluştu: " + ex.Message);
            }
        }
    }
}
