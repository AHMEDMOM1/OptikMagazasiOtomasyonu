using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OptikOtomasyonu.Entities
{
    /// <summary>
    /// Mağazada gerçekleştirilen bir satış işlemini temsil eden ana sınıf.
    /// OOP İlkeleri: Encapsulation (Kapsülleme) ve Interface Implementation (Arayüz Uygulama).
    /// </summary>
    public class SatisKaydi : IKayitVarligi
    {
        // IKayitVarligi Arayüzü Uygulaması
        [Key]
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // İlişkisel Özellikler (Foreign Keys)
        [Required]
        public int MusteriId { get; set; }

        // Reçeteli satış zorunlu değildir, bu yüzden Nullable (int?)
        public int? GozRecetesiId { get; set; }

        // Satış Detayları
        [Required]
        public DateTime SatisTarihi { get; set; } = DateTime.Now;

        private string _odemeTipi;
        [Required]
        public string OdemeTipi
        {
            get => _odemeTipi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizVeriException("Ödeme tipi boş bırakılamaz (Nakit, Kredi Kartı vb.).");
                _odemeTipi = value;
            }
        }

        private decimal _toplamTutar;
        [Required]
        public decimal ToplamTutar
        {
            get => _toplamTutar;
            set
            {
                if (value < 0)
                    throw new GecersizVeriException("Satış toplam tutarı negatif olamaz.");
                _toplamTutar = value;
            }
        }

        // Navigation Properties (EF Core İlişkileri)
        [ForeignKey("MusteriId")]
        public virtual Musteri Musteri { get; set; }

        [ForeignKey("GozRecetesiId")]
        public virtual GozRecetesi GozRecetesi { get; set; }

        /// <summary>
        /// Composition (Kompozisyon): Bir satış kaydı birden fazla satış kaleminden oluşur.
        /// </summary>
        public virtual List<SatisKalemi> Kalemler { get; set; } = new List<SatisKalemi>();

        // IKayitVarligi Metot Uygulaması
        public string OzetBilgiGetir()
        {
            string musteriBilgisi = Musteri != null ? Musteri.AdSoyad : "Bilinmeyen Müşteri";
            return $"Fiş No: {Id} | Tarih: {SatisTarihi:dd.MM.yyyy} | Müşteri: {musteriBilgisi} | Toplam: {ToplamTutar:C2}";
        }

        /// <summary>
        /// Satış kalemlerini döngü ile dönerek toplam tutarı hesaplar ve günceller.
        /// </summary>
        public void ToplamTutariHesapla()
        {
            decimal toplam = 0;
            if (Kalemler != null)
            {
                foreach (var kalem in Kalemler)
                {
                    toplam += kalem.SatirToplami;
                }
            }
            this.ToplamTutar = Math.Round(toplam, 2);
        }
    }

    /// <summary>
    /// Satış faturasındaki her bir ürün satırını temsil eden sınıf.
    /// </summary>
    public class SatisKalemi
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SatisKaydiId { get; set; }

        [Required]
        public int OptikUrunId { get; set; }

        private int _adet;
        [Required]
        public int Adet
        {
            get => _adet;
            set
            {
                if (value <= 0)
                    throw new GecersizVeriException("Satış adedi en az 1 olmalıdır.");
                _adet = value;
            }
        }

        private decimal _birimSatisFiyati;
        [Required]
        public decimal BirimSatisFiyati
        {
            get => _birimSatisFiyati;
            set
            {
                if (value < 0)
                    throw new GecersizVeriException("Birim satış fiyatı negatif olamaz.");
                _birimSatisFiyati = value;
            }
        }

        /// <summary>
        /// Read-only Property: Adet ve Birim Fiyat çarpımı ile otomatik hesaplanır.
        /// </summary>
        public decimal SatirToplami => Math.Round(Adet * BirimSatisFiyati, 2);

        // Navigation Properties
        [ForeignKey("SatisKaydiId")]
        public virtual SatisKaydi SatisKaydi { get; set; }

        [ForeignKey("OptikUrunId")]
        public virtual OptikUrun OptikUrun { get; set; }
    }
}
