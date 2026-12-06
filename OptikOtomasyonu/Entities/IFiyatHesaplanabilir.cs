namespace OptikOtomasyonu.Entities;

/// <summary>
/// Optik mağazasındaki ürünlerin fiyat hesaplama işlemlerini standartlaştıran arayüz (Interface).
/// Bu arayüz, farklı ürün kategorilerinin (Çerçeve, Cam, Güneş Gözlüğü) 
/// kendilerine has vergi oranları veya indirim mantıkları olsa dahi 
/// dış dünyadan aynı yöntemle çağrılabilmesini sağlar (Polimorfizm/Çok Biçimlilik).
/// 
/// Öğrenci: Ahmed Al Hamed (225541606)
/// Proje: Optik Mağazası Otomasyonu - Nesne Tabanlı Programlama Dönem Ödevi
/// </summary>
public interface IFiyatHesaplanabilir
{
    /// <summary>
    /// Ürünün ham birim fiyatı üzerine, kategorisine uygun KDV oranını ekleyerek 
    /// nihai satış fiyatını hesaplar.
    /// </summary>
    /// <returns>KDV dahil edilmiş toplam birim fiyat.</returns>
    decimal KdvDahilFiyatHesapla();

    /// <summary>
    /// KDV dahil fiyat üzerinden, parametre olarak gelen yüzde miktarında 
    /// indirim yaparak ödenecek tutarı hesaplar.
    /// </summary>
    /// <param name="indirimYuzdesi">
    /// Uygulanacak indirim oranı (Örn: 10 yazılırsa %10 indirim uygulanır).
    /// </param>
    /// <returns>İndirim sonrası net satış fiyatı.</returns>
    decimal IndirimliFiyatHesapla(decimal indirimYuzdesi);
}

/* 
 * OOP NOTLARI (2. Sınıf Düzeyi):
 * -----------------------------
 * 1. Interface (Arayüz): Sadece metodun imzasını (dönüş tipi, adı ve parametreleri) barındırır.
 *    Gövdesi (kod içeriği) bu arayüzü 'implement' eden sınıflarda yazılır.
 * 
 * 2. Neden Kullanıyoruz?: Satış ekranında sepete eklenen her ürünün (OptikUrun) 
 *    fiyatını hesaplamak için ürünün tipine (Çerçeve mi, Cam mı) bakmaksızın 
 *    'KdvDahilFiyatHesapla()' metodunu çağırabilmek için kullanıyoruz.
 * 
 * 3. Esneklik: Yarın bir gün 'Lens' veya 'Aksesuar' gibi yeni ürün tipleri eklendiğinde,
 *    bu arayüzü uygulamaları yeterli olacaktır; satış sistemi kodunda değişiklik yapmaya gerek kalmaz.
 */
