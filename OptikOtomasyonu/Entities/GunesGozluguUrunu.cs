namespace OptikOtomasyonu.Entities;

/// <summary>
/// Güneş gözlüğü ürünlerini temsil eden varlık sınıfıdır.
/// OptikUrun soyut sınıfından türetilmiştir.
/// </summary>
public class GunesGozluguUrunu : OptikUrun
{
    private bool _polarizeMi;
    private string _uvKorumaSeviyesi;

    /// <summary>
    /// Parametresiz yapıcı metot. Kategori adını otomatik olarak belirler.
    /// </summary>
    public GunesGozluguUrunu()
    {
        KategoriAdi = "Gunes Gozlugu";
        OlusturmaTarihi = DateTime.Now;
    }

    /// <summary>
    /// Gözlüğün polarize cam özelliğine sahip olup olmadığını belirtir.
    /// </summary>
    public bool PolarizeMi
    {
        get => _polarizeMi;
        set => _polarizeMi = value;
    }

    /// <summary>
    /// Gözlüğün UV koruma seviyesini (örn: UV400, Cat 3) belirtir.
    /// </summary>
    public string UvKorumaSeviyesi
    {
        get => _uvKorumaSeviyesi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException("UV koruma seviyesi bilgisi boş bırakılamaz.");
            
            _uvKorumaSeviyesi = value;
        }
    }

    /// <summary>
    /// Güneş gözlükleri için KDV dahil fiyatı hesaplar.
    /// Güneş gözlüklerinde standart KDV oranı %20 olarak uygulanmaktadır.
    /// </summary>
    /// <returns>KDV dahil birim fiyat</returns>
    public override decimal KdvDahilFiyatHesapla()
    {
        // Birim fiyat üzerinden %20 KDV eklenir.
        decimal kdvliFiyat = BirimFiyat * 1.20m;
        return Math.Round(kdvliFiyat, 2);
    }

    /// <summary>
    /// Güneş gözlüğüne özgü teknik detayları döndürür.
    /// </summary>
    /// <returns>Teknik özellik metni</returns>
    public override string TeknikDetayGetir()
    {
        string polarizeBilgisi = PolarizeMi ? "Polarize Cam" : "Standart Cam";
        return $"Güneş Gözlüğü Özellikleri: {polarizeBilgisi}, Koruma: {UvKorumaSeviyesi}";
    }

    /// <summary>
    /// Ürünün kısa özet bilgisini döndürür.
    /// </summary>
    /// <returns>Marka, Model ve UV bilgisi içeren özet</returns>
    public override string OzetBilgiGetir()
    {
        return $"{Marka} {ModelAdi} - {UvKorumaSeviyesi} Koruma (Stok: {StokAdedi})";
    }

    /// <summary>
    /// Güneş gözlüklerine özel kampanya indirimi uygulanabilir.
    /// Base sınıftaki indirim hesaplamasını kullanır ancak gerekirse özelleştirilebilir.
    /// </summary>
    /// <param name="indirimYuzdesi">Uygulanacak indirim oranı (0-100)</param>
    /// <returns>İndirimli KDV dahil fiyat</returns>
    public override decimal IndirimliFiyatHesapla(decimal indirimYuzdesi)
    {
        if (indirimYuzdesi < 0 || indirimYuzdesi > 100)
            throw new GecersizVeriException("İndirim yüzdesi 0 ile 100 arasında olmalıdır.");

        return base.IndirimliFiyatHesapla(indirimYuzdesi);
    }
}
