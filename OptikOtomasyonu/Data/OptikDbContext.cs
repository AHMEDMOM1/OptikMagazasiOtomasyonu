using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data
{
    /// <summary>
    /// Optik Mağazası Otomasyonu Veritabanı Bağlam Sınıfı.
    /// Entity Framework Core kullanarak SQLite veritabanı yönetimini ve TPH kalıtım modelini yapılandırır.
    /// </summary>
    public class OptikDbContext : DbContext
    {
        // Veritabanı Tabloları (DbSets)
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<GozRecetesi> Receteler { get; set; }
        public DbSet<OptikUrun> Urunler { get; set; }
        public DbSet<CerceveUrunu> Cerceveler { get; set; }
        public DbSet<GozlukCamiUrunu> GozlukCamlari { get; set; }
        public DbSet<GunesGozluguUrunu> GunesGozlukleri { get; set; }
        public DbSet<SatisKaydi> Satislar { get; set; }
        public DbSet<SatisKalemi> SatisKalemleri { get; set; }

        public OptikDbContext() : base() { }

        public OptikDbContext(DbContextOptions<OptikDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // SQLite veritabanı dosyasını proje ana dizininde 'optik_magaza.db' adıyla oluşturur.
                optionsBuilder.UseSqlite("Data Source=optik_magaza.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- TPH (Table-Per-Hierarchy) Yapılandırması ---
            // Tüm ürün tipleri (Çerçeve, Cam, Güneş Gözlüğü) tek bir 'Urunler' tablosunda tutulur.
            // 'UrunTipi' kolonu (Discriminator) hangi satırın hangi sınıfa ait olduğunu belirler.
            modelBuilder.Entity<OptikUrun>()
                .HasDiscriminator<string>("UrunTipi")
                .HasValue<CerceveUrunu>("Cerceve")
                .HasValue<GozlukCamiUrunu>("GozlukCami")
                .HasValue<GunesGozluguUrunu>("GunesGozlugu");

            // --- İlişki Tanımlamaları (Fluent API) ---

            // Müşteri -> Reçeteler (1:N)
            modelBuilder.Entity<GozRecetesi>()
                .HasOne(r => r.Musteri)
                .WithMany(m => m.Receteler)
                .HasForeignKey(r => r.MusteriId)
                .OnDelete(DeleteBehavior.Cascade);

            // Müşteri -> Satışlar (1:N)
            modelBuilder.Entity<SatisKaydi>()
                .HasOne(s => s.Musteri)
                .WithMany(m => m.Satislar)
                .HasForeignKey(s => s.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);

            // Satış -> Reçete (Opsiyonel İlişki 0..1 : N)
            // Bir satış bir reçeteye bağlı olabilir (Numaralı gözlük) veya olmayabilir (Güneş gözlüğü).
            modelBuilder.Entity<SatisKaydi>()
                .HasOne(s => s.GozRecetesi)
                .WithMany()
                .HasForeignKey(s => s.GozRecetesiId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Satış -> Satış Kalemleri (1:N)
            modelBuilder.Entity<SatisKalemi>()
                .HasOne(sk => sk.SatisKaydi)
                .WithMany(s => s.Kalemler)
                .HasForeignKey(sk => sk.SatisKaydiId)
                .OnDelete(DeleteBehavior.Cascade);

            // Satış Kalemi -> Ürün (N:1)
            // Ürün silindiğinde geçmiş satış verilerinin bozulmaması için Restrict kullanıldı.
            modelBuilder.Entity<SatisKalemi>()
                .HasOne(sk => sk.OptikUrun)
                .WithMany()
                .HasForeignKey(sk => sk.OptikUrunId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Veri Kısıtlamaları ve Tip Dönüşümleri ---
            
            modelBuilder.Entity<Musteri>()
                .Property(m => m.TcKimlikNo)
                .HasMaxLength(11)
                .IsRequired();
            modelBuilder.Entity<Musteri>()
                .HasIndex(m => m.TcKimlikNo)
                .IsUnique();

            modelBuilder.Entity<GozRecetesi>()
                .HasIndex(r => r.ReceteNo)
                .IsUnique();

            modelBuilder.Entity<OptikUrun>()
                .Property(u => u.Barkod)
                .IsRequired();
            modelBuilder.Entity<OptikUrun>()
                .HasIndex(u => u.Barkod)
                .IsUnique();

            // Reject sales based on stock values changed by another connection.
            modelBuilder.Entity<OptikUrun>()
                .Property(u => u.StokAdedi)
                .IsConcurrencyToken();

            // SQLite 'decimal' tipini tam desteklemediği için double dönüşümü yapılır.
            // Bu işlem finansal hesaplamaların veritabanında saklanabilmesini sağlar.
            modelBuilder.Entity<OptikUrun>()
                .Property(u => u.BirimFiyat)
                .HasConversion<double>();

            modelBuilder.Entity<SatisKaydi>()
                .Property(s => s.ToplamTutar)
                .HasConversion<double>();

            modelBuilder.Entity<SatisKalemi>()
                .Property(sk => sk.BirimSatisFiyati)
                .HasConversion<double>();

            modelBuilder.Entity<SatisKalemi>()
                .Property(sk => sk.SatirToplami)
                .HasConversion<double>();
        }
    }
}
