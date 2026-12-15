namespace OptikOtomasyonu.Entities;

/// <summary>
/// Gözlük camı ürünlerini temsil eden varlık sınıfı.
/// OptikUrun sınıfından türetilmiştir ve cam spesifik özelliklerini içerir.
/// </summary>
public class GozlukCamiUrunu : OptikUrun
{
    private double _camIndeksi;

    /// <summary>
    /// Camın incelik oranını belirten indeks değeri (Örn: 1.5, 1.6, 1.67, 1.74).
    /// </summary>
    public double CamIndeksi
    {
        get => _camIndeksi;
        set
        {
            if (value < 1.0 || value > 2.0)
                throw new GecersizVeriException("Cam indeksi geçerli bir aralıkta olmalıdır (1.0 - 2.0).");
            _camIndeksi = value;
        }
    }

    /// <summary>
    /// Camın dijital ekranlardan gelen mavi ışığı filtreleme özelliği olup olmadığı.
    /// </summary>
    public bool MaviIsikFiltreli { get; set; }

    /// <summary>
    /// Camın yansımaları önleyici antirefle kaplamaya sahip olup olmadığı.
    /// </summary>
    public bool AntirefleKaplama { get; set; }

    /// <summary>
    /// Parametresiz constructor - Entity Framework Core gereksinimi.
    /// Kategori adını üst sınıftaki korumalı set özelliğine atar.
    /// </summary>
    public GozlukCamiUrunu()
    {
        KategoriAdi = "Gozluk Cami";
    }

    /// <summary>
    /// Gözlük camı için KDV dahil fiyat hesaplaması.
    /// Optik camlarda genellikle %10 KDV oranı uygulanmaktadır.
    /// </summary>
    /// <returns>KDV eklenmiş birim fiyat.</returns>
    public override decimal KdvDahilFiyatHesapla()
    {
        // Gözlük camları için %10 KDV uygulanır
        const decimal kdvOrani = 1.10m;
        return Math.Round(BirimFiyat * kdvOrani, 2);
    }

    /// <summary>
    /// Camın teknik özelliklerini metin olarak döndürür.
    /// </summary>
    /// <returns>Teknik detay özeti.</returns>
    public override string TeknikDetayGetir()
    {
        string maviIsik = MaviIsikFiltreli ? "Mavi Işık Korumalı" : "Standart";
        string kaplama = AntirefleKaplama ? "Antirefle Kaplamalı" : "Kaplamasız";
        
        return $"İndeks: {CamIndeksi:N2} | {maviIsik} | {kaplama}";
    }

    /// <summary>
    /// Ürünün genel özet bilgisini üst sınıftan alarak cam detaylarıyla birleştirir.
    /// </summary>
    /// <returns>Kısa özet bilgi.</returns>
    public override string OzetBilgiGetir()
    {
        return $"{base.OzetBilgiGetir()} (İndeks: {CamIndeksi})";
    }

    /// <summary>
    /// Gözlük camlarına özel indirim mantığı. 
    /// Eğer cam yüksek indeksli (1.67 ve üzeri) ise üretim maliyeti nedeniyle indirim kısıtlanır.
    /// </summary>
    /// <param name="indirimYuzdesi">Uygulanmak istenen indirim yüzdesi.</param>
    /// <returns>Hesaplanan indirimli fiyat.</returns>
    public override decimal IndirimliFiyatHesapla(decimal indirimYuzdesi)
    {
        if (indirimYuzdesi < 0 || indirimYuzdesi > 100)
            throw new GecersizVeriException("Discount must be between 0 and 100.");

        if (CamIndeksi >= 1.67)
        {
            // Yüksek indeksli camlarda maksimum indirim %15 ile sınırlandırılır
            decimal uygulananIndirim = Math.Min(indirimYuzdesi, 15m);
            return base.IndirimliFiyatHesapla(uygulananIndirim);
        }

        return base.IndirimliFiyatHesapla(indirimYuzdesi);
    }
}
