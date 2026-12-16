namespace OptikOtomasyonu.Entities;

/* 
 * NESNE TABANLI PROGRAMLAMA DERSİ TERM PROJESİ
 * ÖZEL HATA SINIFLARI (CUSTOM EXCEPTIONS)
 * 
 * Bu dosya, uygulama içerisinde karşılaşılabilecek mantıksal hataları 
 * ve iş kuralı ihlallerini (Validation & Business Rules) daha anlamlı 
 * hale getirmek için Exception sınıfından türetilen özel hata sınıflarını barındırır.
 */

/// <summary>
/// Kullanıcı tarafından girilen verilerin (fiyat, stok, kimlik no vb.) 
/// iş kurallarına uymaması durumunda fırlatılan istisna sınıfıdır.
/// </summary>
public class GecersizVeriException : Exception
{
    /// <summary>
    /// Belirli bir hata mesajı ile yeni bir GecersizVeriException örneği oluşturur.
    /// </summary>
    /// <param name="mesaj">Hata detayını içeren açıklama metni.</param>
    public GecersizVeriException(string mesaj) : base(mesaj)
    {
    }
}

/// <summary>
/// Satış işlemi sırasında, talep edilen ürün miktarının mevcut stoktan 
/// fazla olması durumunda fırlatılan istisna sınıfıdır.
/// </summary>
public class YetersizStokException : Exception
{
    /// <summary>
    /// Ürün adı ve mevcut stok miktarını alarak kullanıcıya anlamlı bir hata mesajı döner.
    /// </summary>
    /// <param name="urunAdi">Stoku yetersiz olan ürünün adı.</param>
    /// <param name="mevcutStok">Depoda bulunan güncel miktar.</param>
    public YetersizStokException(string urunAdi, int mevcutStok) 
        : base("Not enough stock for " + urunAdi + ". Available: " + mevcutStok)
    {
    }
}
