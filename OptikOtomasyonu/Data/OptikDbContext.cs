using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Data;

public class OptikDbContext : DbContext
{
	public DbSet<Musteri> Musteriler { get; set; }

	public DbSet<GozRecetesi> Receteler { get; set; }

	public DbSet<OptikUrun> Urunler { get; set; }

	public DbSet<CerceveUrunu> Cerceveler { get; set; }

	public DbSet<GozlukCamiUrunu> GozlukCamlari { get; set; }

	public DbSet<GunesGozluguUrunu> GunesGozlukleri { get; set; }

	public DbSet<SatisKaydi> Satislar { get; set; }

	public DbSet<SatisKalemi> SatisKalemleri { get; set; }

	public OptikDbContext()
	{
	}

	public OptikDbContext(DbContextOptions<OptikDbContext> options)
		: base(options)
	{
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		if (!optionsBuilder.IsConfigured)
		{
			optionsBuilder.UseSqlite("Data Source=optik_magaza.db");
		}
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.Entity<OptikUrun>().HasDiscriminator<string>("UrunTipi").HasValue<CerceveUrunu>("Cerceve")
			.HasValue<GozlukCamiUrunu>("GozlukCami")
			.HasValue<GunesGozluguUrunu>("GunesGozlugu");
		modelBuilder.Entity<GozRecetesi>().HasOne((GozRecetesi r) => r.Musteri).WithMany((Musteri m) => m.Receteler)
			.HasForeignKey((GozRecetesi r) => r.MusteriId)
			.OnDelete(DeleteBehavior.Cascade);
		modelBuilder.Entity<SatisKaydi>().HasOne((SatisKaydi s) => s.Musteri).WithMany((Musteri m) => m.Satislar)
			.HasForeignKey((SatisKaydi s) => s.MusteriId)
			.OnDelete(DeleteBehavior.Restrict);
		modelBuilder.Entity<SatisKaydi>().HasOne((SatisKaydi s) => s.GozRecetesi).WithMany()
			.HasForeignKey((SatisKaydi s) => s.GozRecetesiId)
			.IsRequired(required: false)
			.OnDelete(DeleteBehavior.SetNull);
		modelBuilder.Entity<SatisKalemi>().HasOne((SatisKalemi sk) => sk.SatisKaydi).WithMany((SatisKaydi s) => s.Kalemler)
			.HasForeignKey((SatisKalemi sk) => sk.SatisKaydiId)
			.OnDelete(DeleteBehavior.Cascade);
		modelBuilder.Entity<SatisKalemi>().HasOne((SatisKalemi sk) => sk.OptikUrun).WithMany()
			.HasForeignKey((SatisKalemi sk) => sk.OptikUrunId)
			.OnDelete(DeleteBehavior.Restrict);
		modelBuilder.Entity<Musteri>().Property((Musteri m) => m.TcKimlikNo).HasMaxLength(11)
			.IsRequired();
		modelBuilder.Entity<OptikUrun>().Property((OptikUrun u) => u.Barkod).IsRequired();
		modelBuilder.Entity<OptikUrun>().Property((OptikUrun u) => u.StokAdedi).IsConcurrencyToken();
		modelBuilder.Entity<OptikUrun>().Property((OptikUrun u) => u.BirimFiyat).HasConversion<double>();
		modelBuilder.Entity<SatisKaydi>().Property((SatisKaydi s) => s.ToplamTutar).HasConversion<double>();
		modelBuilder.Entity<SatisKalemi>().Property((SatisKalemi sk) => sk.BirimSatisFiyati).HasConversion<double>();
		modelBuilder.Entity<SatisKalemi>().Property((SatisKalemi sk) => sk.SatirToplami).HasConversion<double>();
	}
}
