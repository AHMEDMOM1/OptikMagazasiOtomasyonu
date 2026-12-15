using OptikOtomasyonu.Entities;
using Xunit;

namespace OptikOtomasyonu.Tests;

public class PricingTests
{
    [Fact]
    public void ProductTypesApplyTheirTaxRatesAndLensDiscountCap()
    {
        var frame = new CerceveUrunu { BirimFiyat = 100m };
        var sunglasses = new GunesGozluguUrunu { BirimFiyat = 100m };
        var lens = new GozlukCamiUrunu { BirimFiyat = 100m, CamIndeksi = 1.74 };
        Assert.Equal(120m, frame.KdvDahilFiyatHesapla());
        Assert.Equal(120m, sunglasses.KdvDahilFiyatHesapla());
        Assert.Equal(110m, lens.KdvDahilFiyatHesapla());
        Assert.Equal(93.5m, lens.IndirimliFiyatHesapla(30m));
        Assert.Throws<GecersizVeriException>(() => lens.IndirimliFiyatHesapla(101m));
        Assert.Throws<GecersizVeriException>(() => lens.IndirimliFiyatHesapla(-1m));
        lens.CamIndeksi = 1.61;
        Assert.Equal(77m, lens.IndirimliFiyatHesapla(30m));
    }
}
