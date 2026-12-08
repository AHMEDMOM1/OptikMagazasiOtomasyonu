namespace OptikOtomasyonu.Entities;

/// <summary>
/// Optik mağazasındaki gözlük çerçevesi ürünlerini temsil eden varlık sınıfı.
/// OptikUrun sınıfından türetilmiştir ve çerçeveye özgü teknik özellikleri barındırır.
/// </summary>
public class CerceveUrunu : OptikUrun
{
    private string _malzemeTipi;
    private string _yuzTipiUyumu;
    private int _ekartmanOlcusu;

    /// <summary>
    /// CerceveUrunu sınıfı için varsayılan yapıcı metot.
    /// TPH (Table-per-Hierarchy) yapısı için kategori adını sabitler.
    /// </summary>
    public CerceveUrunu()
    {
        KategoriAdi = "Cerceve";
        OlusturmaTarihi = DateTime.Now;
    }

    /// <summary>
    /// Çerçevenin üretildiği malzeme (Örn: Titanyum, Kemik, Metal, Asetat).
    /// </summary>
    public string MalzemeTipi
    {
        get => _malzemeTipi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException("Malzeme tipi bilgisi boş bırakılamaz.");
            _malzemeTipi = value;
        }
    }

    /// <summary>
    /// Çerçevenin estetik olarak en uygun olduğu yüz şekli (Örn: Oval, Kare, Kalp).
    /// </summary>
    public string YuzTipiUyumu
    {
        get => _yuzTipiUyumu;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException("Yüz tipi uyumu bilgisi boş bırakılamaz.");
            _yuzTipiUyumu = value;
        }
    }

    /// <summary>
    /// Çerçevenin ekartman (cam genişliği) ölçüsü (mm).
    /// </summary>
    public int EkartmanOlcusu
    {
        get => _ekartmanOlcusu;
        set
        {
            if (value <= 0)
                throw new GecersizVeriException("Ekartman ölçüsü pozitif bir tam sayı olmalıdır.");
            _ekartmanOlcusu = value;
        }
    }

    /// <summary>
    /// Çerçeve ürünleri için %20 KDV oranı uygulanarak hesaplama yapılır.
    /// </summary>
    /// <returns>KDV dahil birim fiyat.</returns>
    public override decimal KdvDahilFiyatHesapla()
    {
        // Genel KDV oranı %20 olarak baz alınmıştır.
        const decimal kdvOrani = 1.20m;
        return Math.Round(BirimFiyat * kdvOrani, 2);
    }

    /// <summary>
    /// Çerçeveye özgü teknik detayları formatlı bir metin olarak döndürür.
    /// </summary>
    public override string TeknikDetayGetir()
    {
        return $"Malzeme: {MalzemeTipi} | Yüz Uyumu: {YuzTipiUyumu} | Ekartman: {EkartmanOlcusu}mm";
    }

    /// <summary>
    /// Ürünün temel bilgilerini ve stok durumunu içeren özet bilgiyi döndürür.
    /// </summary>
    public override string OzetBilgiGetir()
    {
        return $"{Marka} {ModelAdi} [{MalzemeTipi}] - Stok: {StokAdedi} Adet";
    }
}
