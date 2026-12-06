namespace OptikOtomasyonu.Entities;

/// <summary>
/// Optik otomasyon sistemindeki tüm veritabanı varlıkları (Entities) için temel arayüzdür.
/// Nesne Yönelimli Programlama (OOP) prensiplerinden 'Interface' (Arayüz) kullanımına örnektir.
/// Bu arayüz, sistemdeki her kaydın ortak özelliklerini ve davranışlarını tanımlar.
/// </summary>
public interface IKayitVarligi
{
    /// <summary>
    /// Veritabanındaki benzersiz kayıt numarası (Primary Key).
    /// Her varlığın sistemde tekil olarak tanımlanmasını sağlar.
    /// </summary>
    int Id { get; set; }

    /// <summary>
    /// Kaydın sisteme ilk eklendiği tarih ve saat bilgisi.
    /// Raporlama ve takip işlemleri için kullanılır.
    /// </summary>
    DateTime OlusturmaTarihi { get; set; }

    /// <summary>
    /// Nesneye ait temel bilgileri (örneğin isim, barkod veya numara) tek bir metin olarak döndürür.
    /// Polymorphism (Çok Biçimlilik) sayesinde her sınıf bu metodu kendine özgü şekilde doldurur.
    /// </summary>
    /// <returns>Nesnenin kullanıcıya gösterilecek kısa özeti.</returns>
    string OzetBilgiGetir();
}

/// <summary>
/// Finansal hesaplama gerektiren ürünler için kullanılan arayüzdür.
/// KDV ve indirim hesaplama mantığını standartlaştırır.
/// </summary>
public interface IFiyatHesaplanabilir
{
    /// <summary>
    /// Ürünün birim fiyatı üzerinden KDV dahil nihai satış fiyatını hesaplar.
    /// </summary>
    /// <returns>KDV dahil fiyat.</returns>
    decimal KdvDahilFiyatHesapla();

    /// <summary>
    /// Belirli bir yüzde oranında indirim uygulandıktan sonraki fiyatı hesaplar.
    /// </summary>
    /// <param name="indirimYuzdesi">Uygulanacak indirim oranı (Örn: 10.00).</param>
    /// <returns>İndirimli satış fiyatı.</returns>
    decimal IndirimliFiyatHesapla(decimal indirimYuzdesi);
}
