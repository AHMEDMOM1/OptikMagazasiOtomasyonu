using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OptikOtomasyonu.Entities
{
    /// <summary>
    /// Bir satış kaydı içerisindeki her bir ürün satırını temsil eden sınıftır.
    /// OOP Prensipleri: Kompozisyon (SatisKaydi ile ilişkili) ve İlişkisel Veri Modelleme.
    /// </summary>
    public class SatisKalemi
    {
        // Birincil Anahtar
        [Key]
        public int Id { get; set; }

        // Satış Kaydı İlişkisi (Foreign Key)
        public int SatisKaydiId { get; set; }
        
        [ForeignKey("SatisKaydiId")]
        public virtual SatisKaydi SatisKaydi { get; set; }

        // Ürün İlişkisi (Foreign Key)
        public int OptikUrunId { get; set; }
        
        [ForeignKey("OptikUrunId")]
        public virtual OptikUrun OptikUrun { get; set; }

        private int _adet;
        /// <summary>
        /// Satılan ürün adedi. Negatif veya sıfır değer alamaz.
        /// </summary>
        public int Adet
        {
            get => _adet;
            set
            {
                if (value <= 0)
                    throw new GecersizVeriException("Sale quantity must be at least 1.");
                _adet = value;
            }
        }

        private decimal _birimSatisFiyati;
        /// <summary>
        /// Satış anındaki birim fiyat (KDV dahil ve indirim uygulanmış hali).
        /// </summary>
        public decimal BirimSatisFiyati
        {
            get => _birimSatisFiyati;
            set
            {
                if (value < 0)
                    throw new GecersizVeriException("Unit sale price cannot be negative.");
                _birimSatisFiyati = value;
            }
        }

        private decimal _satirToplami;
        /// <summary>
        /// Satır toplam tutarı (Adet * BirimSatisFiyati).
        /// Raporlama performansı için veritabanında saklanır.
        /// </summary>
        public decimal SatirToplami 
        { 
            get => _satirToplami; 
            set
            {
                if (value < 0)
                    throw new GecersizVeriException("Line total cannot be negative.");
                _satirToplami = value;
            }
        }

        /// <summary>
        /// Parametresiz yapıcı metot (EF Core ve Serileştirme işlemleri için gereklidir).
        /// </summary>
        public SatisKalemi() { }

        /// <summary>
        /// Yeni bir satış kalemi oluştururken kullanılan yapıcı metot.
        /// </summary>
        /// <param name="urun">Satılan optik ürün nesnesi</param>
        /// <param name="adet">Satış miktarı</param>
        /// <param name="indirimYuzdesi">Uygulanacak indirim oranı (0-100 arası)</param>
        public SatisKalemi(OptikUrun urun, int adet, decimal indirimYuzdesi = 0)
        {
            if (urun == null) 
                throw new GecersizVeriException("Select a product for the sale line.");
            
            if (adet > urun.StokAdedi)
                throw new YetersizStokException(urun.Marka + " " + urun.ModelAdi, urun.StokAdedi);

            this.OptikUrunId = urun.Id;
            this.OptikUrun = urun;
            this.Adet = adet;
            
            // Ürünün o anki KDV dahil fiyatı üzerinden indirimli fiyatı hesaplanır
            // IFiyatHesaplanabilir arayüzünden gelen metot kullanılır.
            this.BirimSatisFiyati = urun.IndirimliFiyatHesapla(indirimYuzdesi);
            
            // Satır toplamı hesaplanır ve yuvarlanır
            this.SatirToplami = Math.Round(this.BirimSatisFiyati * adet, 2);
        }

        /// <summary>
        /// Kalem bilgilerini kullanıcıya gösterilecek özet metin olarak döner.
        /// </summary>
        public override string ToString()
        {
            string urunBilgi = OptikUrun != null ? $"{OptikUrun.Marka} {OptikUrun.ModelAdi}" : "Ürün Bilgisi Yok";
            return $"{urunBilgi} | {Adet} Adet x {BirimSatisFiyati:N2} TL = {SatirToplami:N2} TL";
        }
    }
}
