using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OptikOtomasyonu.Entities
{
    /// <summary>
    /// Müşterinin göz muayenesi sonucunda aldığı reçete bilgilerini temsil eden varlık sınıfı.
    /// OOP Prensipleri: Encapsulation (Kapsülleme) ve Interface Implementation (Arayüz Uygulama).
    /// </summary>
    public class GozRecetesi : IKayitVarligi
    {
        [Key]
        public int Id { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // İlişkisel Özellikler (Navigation Properties)
        [Required]
        public int MusteriId { get; set; }
        
        [ForeignKey("MusteriId")]
        public virtual Musteri Musteri { get; set; }

        // Reçete Üst Bilgileri
        private string _receteNo;
        [Required]
        [StringLength(20)]
        public string ReceteNo
        {
            get => _receteNo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizVeriException("Reçete numarası boş bırakılamaz.");
                _receteNo = value;
            }
        }

        private string _doktorAdi;
        [Required]
        [StringLength(100)]
        public string DoktorAdi
        {
            get => _doktorAdi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizVeriException("Doktor adı boş bırakılamaz.");
                _doktorAdi = value;
            }
        }

        public DateTime MuayeneTarihi { get; set; }

        // Sağ Göz Değerleri (SPH: Sferik, CYL: Silindirik, AKS: Aks)
        public double SagSph { get; set; }
        public double SagCyl { get; set; }
        public int SagAks { get; set; }

        // Sol Göz Değerleri
        public double SolSph { get; set; }
        public double SolCyl { get; set; }
        public int SolAks { get; set; }

        // PD (Pupillary Distance) - Gözbebekleri Arası Mesafe
        private double _pdMesafesi;
        public double PdMesafesi
        {
            get => _pdMesafesi;
            set
            {
                if (value < 0) 
                    throw new GecersizVeriException("PD (Gözbebeği mesafesi) negatif bir değer olamaz.");
                _pdMesafesi = value;
            }
        }

        public string Notlar { get; set; }

        /// <summary>
        /// IKayitVarligi arayüzünden gelen özet bilgi metodunun uygulaması.
        /// </summary>
        public string OzetBilgiGetir()
        {
            return $"No: {ReceteNo} | Dr: {DoktorAdi} | Tarih: {MuayeneTarihi.ToShortDateString()} | PD: {PdMesafesi}mm";
        }

        /// <summary>
        /// Reçete değerlerini optik standartlarda (SPH/CYL x AKS) formatlayarak döndürür.
        /// </summary>
        public string TeknikDetayGetir()
        {
            return $"SAĞ: {SagSph:+0.00;-0.00;0.00} / {SagCyl:+0.00;-0.00;0.00} x {SagAks}° | " +
                   $"SOL: {SolSph:+0.00;-0.00;0.00} / {SolCyl:+0.00;-0.00;0.00} x {SolAks}°";
        }

        /// <summary>
        /// Reçetenin yasal geçerlilik süresini (Türkiye'de genellikle 1 yıl) kontrol eder.
        /// </summary>
        public bool GecerliMi()
        {
            // Reçeteler genellikle 1 yıl geçerlidir.
            return MuayeneTarihi.AddYears(1) >= DateTime.Now;
        }
    }
}
