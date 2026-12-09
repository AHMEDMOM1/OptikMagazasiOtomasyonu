using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OptikOtomasyonu.Entities;

/// <summary>
/// Optik mağazasındaki müşteri bilgilerini, iletişim detaylarını ve 
/// geçmişe dönük reçete/satış kayıtlarını tutan temel varlık sınıfı.
/// </summary>
public class Musteri : IKayitVarligi
{
    private string _tcKimlikNo;
    private string _adSoyad;
    private string _telefon;

    [Key]
    public int Id { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// 11 haneli TC Kimlik Numarası. 
    /// Set edilirken 11 hane ve sadece rakam kontrolü yapar, aksi halde GecersizVeriException fırlatır.
    /// </summary>
    [Required]
    [StringLength(11, MinimumLength = 11)]
    public string TcKimlikNo
    {
        get => _tcKimlikNo;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 11 || !value.All(char.IsDigit))
                throw new GecersizVeriException("TC Kimlik No tam olarak 11 haneli rakamlardan oluşmalıdır.");
            _tcKimlikNo = value;
        }
    }

    [Required]
    [StringLength(100)]
    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException("Müşteri adı ve soyadı boş bırakılamaz.");
            _adSoyad = value;
        }
    }

    [Required]
    [StringLength(20)]
    public string Telefon
    {
        get => _telefon;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizVeriException("Telefon numarası boş bırakılamaz.");
            _telefon = value;
        }
    }

    [StringLength(150)]
    public string Eposta { get; set; }

    /// <summary>
    /// AI asistanının (Gemini/Nemotron) çerçeve önerisi yapabilmesi için kullanılan morfolojik bilgi.
    /// </summary>
    [StringLength(50)]
    public string YuzSekli { get; set; } // Örn: Oval, Kare, Yuvarlak, Kalp, Dikdörtgen

    // --- Navigation Properties (Entity Framework Core İlişkileri) ---
    
    /// <summary>
    /// Müşteriye ait tüm göz muayene ve reçete kayıtları.
    /// </summary>
    public virtual List<GozRecetesi> Receteler { get; set; } = new List<GozRecetesi>();

    /// <summary>
    /// Müşterinin mağazadan yaptığı tüm alışverişlerin geçmişi.
    /// </summary>
    public virtual List<SatisKaydi> Satislar { get; set; } = new List<SatisKaydi>();

    // --- IKayitVarligi Arayüz Uygulaması ---

    /// <summary>
    /// DevExpress GridControl ve ComboBoxEdit gibi kontrollerde gösterilecek özet metin.
    /// </summary>
    public string OzetBilgiGetir()
    {
        return $"{AdSoyad} (TC: {TcKimlikNo}) - Tel: {Telefon}";
    }

    // --- Yardımcı Özellikler (Veritabanına Kaydedilmez) ---

    /// <summary>
    /// Müşterinin en güncel reçetesini tarih sırasına göre getirir.
    /// </summary>
    [NotMapped]
    public GozRecetesi SonRecete => Receteler?.OrderByDescending(r => r.MuayeneTarihi).FirstOrDefault();

    /// <summary>
    /// Müşterinin mağazaya kazandırdığı toplam ciro bilgisini hesaplar.
    /// </summary>
    [NotMapped]
    public decimal ToplamHarcama => Satislar?.Sum(s => s.ToplamTutar) ?? 0m;

    /// <summary>
    /// Nesne referansı yazdırıldığında veya UI kontrollerinde varsayılan olarak Ad Soyad döner.
    /// </summary>
    public override string ToString() => AdSoyad;
}
