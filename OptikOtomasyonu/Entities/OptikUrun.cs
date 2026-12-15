using System;

namespace OptikOtomasyonu.Entities
{
    /// <summary>
    /// Optik mağazasındaki tüm ürünlerin temel özelliklerini içeren soyut sınıftır.
    /// IKayitVarligi ve IFiyatHesaplanabilir arayüzlerini uygular.
    /// </summary>
    public abstract class OptikUrun : IKayitVarligi, IFiyatHesaplanabilir
    {
        // Backing fields for encapsulation and validation
        private string _barkod;
        private string _marka;
        private string _modelAdi;
        private decimal _birimFiyat;
        private int _stokAdedi;

        // IKayitVarligi implementation
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public string Barkod
        {
            get => _barkod;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizVeriException("Barkod alanı boş bırakılamaz.");
                _barkod = value;
            }
        }

        public string Marka
        {
            get => _marka;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizVeriException("Marka alanı boş bırakılamaz.");
                _marka = value;
            }
        }

        public string ModelAdi
        {
            get => _modelAdi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizVeriException("Model adı boş bırakılamaz.");
                _modelAdi = value;
            }
        }

        public decimal BirimFiyat
        {
            get => _birimFiyat;
            set
            {
                if (value < 0)
                    throw new GecersizVeriException("Birim fiyat negatif bir değer olamaz.");
                _birimFiyat = value;
            }
        }

        public int StokAdedi
        {
            get => _stokAdedi;
            set
            {
                if (value < 0)
                    throw new GecersizVeriException("Stok adedi negatif bir değer olamaz.");
                _stokAdedi = value;
            }
        }

        // Kategori adı sadece türetilmiş sınıflar tarafından set edilebilir (Encapsulation)
        public string KategoriAdi { get; protected set; }

        // IFiyatHesaplanabilir - Soyut metod: Her ürün tipi kendi KDV oranını uygular
        public abstract decimal KdvDahilFiyatHesapla();

        // Ürüne özgü teknik detayları döndüren soyut metod
        public abstract string TeknikDetayGetir();

        // IFiyatHesaplanabilir - Sanal metod: İndirim hesaplama mantığı geneldir, gerekirse override edilebilir
        public virtual decimal IndirimliFiyatHesapla(decimal indirimYuzdesi)
        {
            if (indirimYuzdesi < 0 || indirimYuzdesi > 100)
                throw new GecersizVeriException("İndirim yüzdesi 0 ile 100 arasında olmalıdır.");

            decimal kdvliFiyat = KdvDahilFiyatHesapla();
            return Math.Round(kdvliFiyat * (1 - indirimYuzdesi / 100m), 2);
        }

        // IKayitVarligi - Sanal metod: Ürünün temel bilgilerini özet olarak döner
        public virtual string OzetBilgiGetir()
        {
            return $"[{KategoriAdi}] {Marka} {ModelAdi} - Barkod: {Barkod} - Stok: {StokAdedi}";
        }
    }
}
