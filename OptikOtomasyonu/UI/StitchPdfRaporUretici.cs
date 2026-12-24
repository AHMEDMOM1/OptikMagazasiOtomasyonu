using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// DevExpress'in klasik gri tablo çıktısı yerine Google Stitch Luxury-Clinical kimliğinde,
    /// yatay A4, yüksek çözünürlüklü logolu, KPI kartlı, satır kaydırmalı ve vektör metinli PDF rapor üreticisi.
    /// </summary>
    public static class StitchPdfRaporUretici
    {
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
        private const float SayfaGenislikPx = 1044f; // A4 yatay kullanılabilir genişlik (36px kenar boşluklu)
        private const float DokumanOlcegi = 3.125f;  // 300 dpi / 96 dpi

        private static readonly Color KoyuLacivert = Color.FromArgb(15, 23, 42);
        private static readonly Color Turkuaz = Color.FromArgb(13, 148, 136);
        private static readonly Color TurkuazAcik = Color.FromArgb(45, 212, 191);
        private static readonly Color TurkuazYumusak = Color.FromArgb(240, 253, 250);
        private static readonly Color TurkuazKenar = Color.FromArgb(153, 246, 228);
        private static readonly Color GriBaslikBg = Color.FromArgb(241, 245, 249);
        private static readonly Color ZebraBg = Color.FromArgb(248, 250, 252);
        private static readonly Color Kenarlik = Color.FromArgb(226, 232, 240);
        private static readonly Color MetinKoyu = Color.FromArgb(15, 23, 42);
        private static readonly Color MetinOrta = Color.FromArgb(51, 65, 85);
        private static readonly Color MetinSoluk = Color.FromArgb(100, 116, 139);
        private static readonly Color KritikBg = Color.FromArgb(254, 242, 242);
        private static readonly Color KritikYazi = Color.FromArgb(185, 28, 28);
        private static readonly Color KritikRozetBg = Color.FromArgb(254, 226, 226);
        private static readonly Color YesilBg = Color.FromArgb(220, 252, 231);
        private static readonly Color YesilYazi = Color.FromArgb(21, 128, 61);
        private static readonly Color AltinBg = Color.FromArgb(254, 243, 199);
        private static readonly Color AltinYazi = Color.FromArgb(180, 83, 9);
        private static readonly Color IndigoBg = Color.FromArgb(224, 231, 255);
        private static readonly Color IndigoYazi = Color.FromArgb(67, 56, 202);

        private sealed record KpiVeri(string Baslik, string Deger, string Rozet, Color VurguRenk, Color RozetBg, Color RozetYazi);
        private sealed record SutunTanimi(string Baslik, float GenislikPx, bool SagaHizali = false, bool Kalin = false);

        /// <summary>
        /// Ürün ve stok listesi için modern Google Stitch PDF envanter raporu oluşturur.
        /// </summary>
        public static void StokRaporuKaydet(
            string dosyaYolu,
            IReadOnlyList<OptikUrun> urunler,
            int kritikEsik = 5,
            string filtreBilgisi = null)
        {
            using var ps = StokRaporuOlustur(urunler, kritikEsik, filtreBilgisi, out var copResimler);
            try
            {
                PdfAktar(ps, dosyaYolu);
            }
            finally
            {
                ResimleriTemizle(copResimler);
            }
        }

        internal static void StokRaporuOnizle(
            string pdfYolu,
            string pngYolu,
            IReadOnlyList<OptikUrun> urunler,
            int kritikEsik = 5,
            string filtreBilgisi = null)
        {
            using var ps = StokRaporuOlustur(urunler, kritikEsik, filtreBilgisi, out var copResimler);
            try
            {
                PdfAktar(ps, pdfYolu);
                ps.ExportToImage(pngYolu, new ImageExportOptions(DXImageFormat.Png) { Resolution = 150 });
            }
            finally
            {
                ResimleriTemizle(copResimler);
            }
        }

        private static PrintingSystem StokRaporuOlustur(
            IReadOnlyList<OptikUrun> urunler,
            int kritikEsik,
            string filtreBilgisi,
            out List<Image> copResimler)
        {
            var liste = urunler ?? Array.Empty<OptikUrun>();
            int cesit = liste.Count;
            int toplamAdet = liste.Sum(u => u.StokAdedi);
            int kritikSayisi = liste.Count(u => u.StokAdedi <= kritikEsik);
            decimal toplamDeger = liste.Sum(u => u.BirimFiyat * u.StokAdedi);
            decimal toplamKdvDahil = liste.Sum(u => u.KdvDahilFiyatHesapla() * u.StokAdedi);

            var kpis = new[]
            {
                new KpiVeri("Ürün Çeşidi", cesit.ToString("N0", Tr), "KATALOG", Color.FromArgb(71, 85, 105), GriBaslikBg, MetinSoluk),
                new KpiVeri("Toplam Stok", $"{toplamAdet:N0} adet", "ENVANTER", Turkuaz, Color.FromArgb(204, 251, 241), Color.FromArgb(15, 118, 110)),
                new KpiVeri($"Kritik Stok (≤ {kritikEsik})", kritikSayisi.ToString("N0", Tr), kritikSayisi > 0 ? "ACİL TAKİP" : "NORMAL",
                    kritikSayisi > 0 ? KritikYazi : YesilYazi,
                    kritikSayisi > 0 ? KritikRozetBg : YesilBg,
                    kritikSayisi > 0 ? KritikYazi : YesilYazi),
                new KpiVeri("Envanter Değeri", OptikTema.FormatMoney(toplamDeger), "KDV HARİÇ", AltinYazi, AltinBg, AltinYazi)
            };

            string altBaslik = string.IsNullOrWhiteSpace(filtreBilgisi)
                ? "Çerçeve, numaralı cam ve güneş gözlüğü envanter özeti"
                : $"Filtrelenmiş envanter özeti  •  {filtreBilgisi}";

            var ps = SistemOlustur(out copResimler);
            float y = 0;
            y = UstBannerCiz(ps.Graph, copResimler, "Ürün ve Stok Envanter Raporu", altBaslik, y);
            y += 14;
            y = KpiKartlariCiz(ps.Graph, copResimler, kpis, y);
            y += 16;
            y = BolumBasligiCiz(ps.Graph, "Envanter Listesi", $"{cesit} ürün çeşidi  •  Toplam {toplamAdet} adet", Turkuaz, y);
            y += 6;

            var sutunlar = new[]
            {
                new SutunTanimi("Barkod", 90f, Kalin: true),
                new SutunTanimi("Kategori", 102f),
                new SutunTanimi("Marka", 66f, Kalin: true),
                new SutunTanimi("Model", 92f),
                new SutunTanimi("Stok", 68f, SagaHizali: true, Kalin: true),
                new SutunTanimi("Durum", 68f, Kalin: true),
                new SutunTanimi("Birim Fiyat", 88f, SagaHizali: true),
                new SutunTanimi("KDV Dahil", 82f, SagaHizali: true),
                new SutunTanimi("Teknik Detaylar", 312f),
                new SutunTanimi("Eklenme", 76f, SagaHizali: true)
            };

            var satirlar = liste.Select(u => new
            {
                Kritik = u.StokAdedi <= kritikEsik,
                Hucreler = new[]
                {
                    u.Barkod ?? "-",
                    OptikTema.DisplayCategory(u.KategoriAdi),
                    u.Marka ?? "-",
                    u.ModelAdi ?? "-",
                    $"{u.StokAdedi} adet",
                    u.StokAdedi <= 0 ? "Tükendi" : (u.StokAdedi <= kritikEsik ? "Kritik" : "Stokta"),
                    OptikTema.FormatMoney(u.BirimFiyat),
                    OptikTema.FormatMoney(u.KdvDahilFiyatHesapla()),
                    OptikTema.ProductDetails(u),
                    u.OlusturmaTarihi.ToString("dd.MM.yyyy", Tr)
                }
            }).ToList();

            y = TabloCiz(ps, sutunlar, satirlar.Select(s => (s.Hucreler, s.Kritik)).ToList(), y,
                "Seçili filtreye uygun ürün kaydı bulunmamaktadır.");
            y += 14;

            OzetSeritCiz(ps.Graph, copResimler, y,
                $"Toplam {cesit} ürün çeşidi  •  {toplamAdet} adet stok  •  {kritikSayisi} kritik ürün",
                $"KDV Hariç: {OptikTema.FormatMoney(toplamDeger)}    |    KDV Dahil: {OptikTema.FormatMoney(toplamKdvDahil)}");

            AltBilgiEkle(ps);
            ps.End();
            return ps;
        }

        /// <summary>
        /// Raporlar ve Analitik ekranı için grafikli, KPI kartlı modern Google Stitch PDF raporu oluşturur.
        /// </summary>
        public static void SatisVeOperasyonRaporuKaydet(
            string dosyaYolu,
            ChartControl chartCiro,
            ChartControl chartStok,
            IReadOnlyList<OptikUrun> kritikUrunler,
            IReadOnlyList<SatisKaydi> tumSatislar,
            int kritikEsik = 5)
        {
            using var ps = SatisVeOperasyonRaporuOlustur(chartCiro, chartStok, kritikUrunler, tumSatislar, kritikEsik, out var copResimler);
            try
            {
                PdfAktar(ps, dosyaYolu);
            }
            finally
            {
                ResimleriTemizle(copResimler);
            }
        }

        internal static void SatisVeOperasyonRaporuOnizle(
            string pdfYolu,
            string pngYolu,
            ChartControl chartCiro,
            ChartControl chartStok,
            IReadOnlyList<OptikUrun> kritikUrunler,
            IReadOnlyList<SatisKaydi> tumSatislar,
            int kritikEsik = 5)
        {
            using var ps = SatisVeOperasyonRaporuOlustur(chartCiro, chartStok, kritikUrunler, tumSatislar, kritikEsik, out var copResimler);
            try
            {
                PdfAktar(ps, pdfYolu);
                ps.ExportToImage(pngYolu, new ImageExportOptions(DXImageFormat.Png) { Resolution = 150 });
            }
            finally
            {
                ResimleriTemizle(copResimler);
            }
        }

        private static PrintingSystem SatisVeOperasyonRaporuOlustur(
            ChartControl chartCiro,
            ChartControl chartStok,
            IReadOnlyList<OptikUrun> kritikUrunler,
            IReadOnlyList<SatisKaydi> tumSatislar,
            int kritikEsik,
            out List<Image> copResimler)
        {
            var satislar = (tumSatislar ?? Array.Empty<SatisKaydi>())
                .OrderByDescending(s => s.SatisTarihi)
                .ToList();
            var kritikler = kritikUrunler ?? Array.Empty<OptikUrun>();

            decimal toplamCiro = satislar.Sum(s => s.ToplamTutar);
            decimal ortalamaSepet = satislar.Count > 0 ? toplamCiro / satislar.Count : 0m;

            var kpis = new[]
            {
                new KpiVeri("Toplam Satış", satislar.Count.ToString("N0", Tr), "İŞLEM", IndigoYazi, IndigoBg, IndigoYazi),
                new KpiVeri("Toplam Ciro", OptikTema.FormatMoney(toplamCiro), "KDV DAHİL", Turkuaz, Color.FromArgb(204, 251, 241), Color.FromArgb(15, 118, 110)),
                new KpiVeri("Ortalama Sepet", OptikTema.FormatMoney(ortalamaSepet), "ORTALAMA", AltinYazi, AltinBg, AltinYazi),
                new KpiVeri($"Kritik Stok (≤ {kritikEsik})", kritikler.Count.ToString("N0", Tr), kritikler.Count > 0 ? "ACİL TAKİP" : "NORMAL",
                    kritikler.Count > 0 ? KritikYazi : YesilYazi,
                    kritikler.Count > 0 ? KritikRozetBg : YesilBg,
                    kritikler.Count > 0 ? KritikYazi : YesilYazi)
            };

            var ps = SistemOlustur(out copResimler);
            float y = 0;
            y = UstBannerCiz(ps.Graph, copResimler, "Satış ve Operasyon Raporu",
                "Kategori bazlı ciro, stok dağılımı, kritik stok uyarıları ve son satış işlemleri", y);
            y += 14;
            y = KpiKartlariCiz(ps.Graph, copResimler, kpis, y);
            y += 16;

            // Canlı grafik kartları (varsa)
            if (chartCiro != null && chartStok != null)
            {
                y = GrafikSatiriCiz(ps.Graph, copResimler, chartCiro, chartStok, y);
                y += 16;
            }

            // Son 10 satış tablosu
            var sonSatislar = satislar.Take(10).ToList();
            y = BolumBasligiCiz(ps.Graph, "Son Satış Kayıtları",
                $"Toplam {satislar.Count} kayıttan son {sonSatislar.Count} işlem gösteriliyor", Turkuaz, y);
            y += 6;

            var satisSutunlari = new[]
            {
                new SutunTanimi("Tarih ve Saat", 160f),
                new SutunTanimi("Müşteri", 310f, Kalin: true),
                new SutunTanimi("Ödeme Tipi", 190f),
                new SutunTanimi("Durum", 144f),
                new SutunTanimi("Toplam Tutar", 240f, SagaHizali: true, Kalin: true)
            };
            var satisSatirlari = sonSatislar.Select(s => (new[]
            {
                s.SatisTarihi.ToString("dd.MM.yyyy HH:mm", Tr),
                s.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş",
                OptikTema.DisplayPayment(s.OdemeTipi),
                "Tamamlandı",
                OptikTema.FormatMoney(s.ToplamTutar)
            }, false)).ToList();

            y = TabloCiz(ps, satisSutunlari, satisSatirlari, y, "Henüz kayıtlı satış işlemi bulunmamaktadır.");
            y += 18;

            // Kritik stoklar bölümü (gerekirse sonraki sayfaya otomatik geçer)
            if (y + 130 > SayfaIcerikYuksekligi(ps))
            {
                ps.InsertPageBreak(D(y));
                y += 4;
            }

            y = BolumBasligiCiz(ps.Graph, $"Kritik Stok Uyarıları (Eşik ≤ {kritikEsik} Adet)",
                kritikler.Count > 0 ? $"{kritikler.Count} ürün yeniden tedarik bekliyor" : "Tüm ürün stokları güvenli seviyede",
                kritikler.Count > 0 ? KritikYazi : YesilYazi, y);
            y += 6;

            var kritikSutunlari = new[]
            {
                new SutunTanimi("Barkod", 110f, Kalin: true),
                new SutunTanimi("Marka", 136f, Kalin: true),
                new SutunTanimi("Model", 214f),
                new SutunTanimi("Kategori", 174f),
                new SutunTanimi("Durum", 106f, Kalin: true),
                new SutunTanimi("Kalan Stok", 124f, SagaHizali: true, Kalin: true),
                new SutunTanimi("Birim Fiyat", 180f, SagaHizali: true)
            };
            var kritikSatirlari = kritikler.Select(u => (new[]
            {
                u.Barkod ?? "-",
                u.Marka ?? "-",
                u.ModelAdi ?? "-",
                OptikTema.DisplayCategory(u.KategoriAdi),
                u.StokAdedi <= 0 ? "Tükendi" : "Kritik",
                $"{u.StokAdedi} adet",
                OptikTema.FormatMoney(u.BirimFiyat)
            }, true)).ToList();

            y = TabloCiz(ps, kritikSutunlari, kritikSatirlari, y, "Kritik stok seviyesinde ürün bulunmamaktadır.");
            y += 14;

            OzetSeritCiz(ps.Graph, copResimler, y,
                $"Toplam {satislar.Count} satış  •  {kritikler.Count} kritik stok uyarısı",
                $"Toplam Ciro (KDV Dahil): {OptikTema.FormatMoney(toplamCiro)}");

            AltBilgiEkle(ps);
            ps.End();
            return ps;
        }

        private static PrintingSystem SistemOlustur(out List<Image> copResimler)
        {
            copResimler = new List<Image>();
            var ps = new PrintingSystem();
            ps.PageSettings.PaperKind = DXPaperKind.A4;
            ps.PageSettings.Landscape = true;
            ps.PageSettings.LeftMargin = 38;
            ps.PageSettings.RightMargin = 38;
            ps.PageSettings.TopMargin = 32;
            ps.PageSettings.BottomMargin = 42;
            ps.ShowMarginsWarning = false;
            ps.ShowPrintStatusDialog = false;

            ps.Begin();
            ps.Graph.PageUnit = DXGraphicsUnit.Document;
            ps.Graph.Modifier = BrickModifier.Detail;
            ps.Graph.BorderWidth = 0;
            ps.Graph.BackColor = Color.Transparent;
            return ps;
        }

        private static float D(float px) => px * DokumanOlcegi;
        private static RectangleF Dr(float x, float y, float w, float h) => new(D(x), D(y), D(w), D(h));

        private static float SayfaIcerikYuksekligi(PrintingSystem ps)
        {
            float usableDocH = ps.PageSettings.UsablePageSizeInPixels.Height * (300f / 96f);
            return usableDocH > 0 ? usableDocH / DokumanOlcegi : 700f;
        }

        private static float UstBannerCiz(BrickGraphics g, List<Image> cop, string baslik, string altBaslik, float y)
        {
            const float h = 88f;
            var bannerImg = YuksekCozunurlukBannerOlustur((int)SayfaGenislikPx, (int)h);
            cop.Add(bannerImg);
            g.DrawImage(bannerImg, Dr(0, y, SayfaGenislikPx, h), BorderSide.None, Color.Transparent);

            // Vektör metinler (seçilebilir ve her yakınlaştırmada keskin)
            MetinCiz(g, "OPTIKA  •  MAĞAZA YÖNETİMİ", new Font("Segoe UI", 8.5f, FontStyle.Bold),
                TurkuazAcik, Color.Transparent, Dr(82, y + 14, 650, 18), HorzAlignment.Near, VertAlignment.Center);

            MetinCiz(g, baslik, new Font("Segoe UI", 17.5f, FontStyle.Bold),
                Color.White, Color.Transparent, Dr(82, y + 32, 690, 30), HorzAlignment.Near, VertAlignment.Center);

            MetinCiz(g, altBaslik, new Font("Segoe UI", 9.0f, FontStyle.Regular),
                Color.FromArgb(203, 213, 225), Color.Transparent, Dr(82, y + 61, 690, 18), HorzAlignment.Near, VertAlignment.Center);

            // Sağ tarih ve oturum etiketi
            MetinCiz(g, "RAPOR TARİHİ", new Font("Segoe UI", 7.6f, FontStyle.Bold),
                Color.FromArgb(148, 163, 184), Color.Transparent, Dr(780, y + 20, 240, 15), HorzAlignment.Far, VertAlignment.Center);
            MetinCiz(g, DateTime.Now.ToString("d MMMM yyyy • HH:mm", Tr), new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Color.White, Color.Transparent, Dr(780, y + 36, 240, 22), HorzAlignment.Far, VertAlignment.Center);
            MetinCiz(g, "Yerel SQLite Veri Deposu", new Font("Segoe UI", 8.1f, FontStyle.Regular),
                TurkuazAcik, Color.Transparent, Dr(780, y + 59, 240, 17), HorzAlignment.Far, VertAlignment.Center);

            return y + h;
        }

        private static float KpiKartlariCiz(BrickGraphics g, List<Image> cop, KpiVeri[] kpis, float y)
        {
            const float gap = 12f;
            const float h = 76f;
            float w = (SayfaGenislikPx - gap * (kpis.Length - 1)) / kpis.Length;

            for (int i = 0; i < kpis.Length; i++)
            {
                var k = kpis[i];
                float x = i * (w + gap);

                var kartImg = YuvarlakKartBgOlustur((int)Math.Ceiling(w), (int)h, 11f, Color.White, Kenarlik, k.VurguRenk, k.Rozet, k.RozetBg, k.RozetYazi);
                cop.Add(kartImg);
                g.DrawImage(kartImg, Dr(x, y, w, h), BorderSide.None, Color.Transparent);

                MetinCiz(g, k.Baslik, new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    MetinSoluk, Color.Transparent, Dr(x + 16, y + 14, w - 32, 18), HorzAlignment.Near, VertAlignment.Center);

                float pt = k.Deger.Length >= 13 ? 13.5f : (k.Deger.Length >= 10 ? 15.0f : 16.5f);
                MetinCiz(g, k.Deger, new Font("Segoe UI", pt, FontStyle.Bold),
                    MetinKoyu, Color.Transparent, Dr(x + 16, y + 36, w - 102, 28), HorzAlignment.Near, VertAlignment.Center);
            }
            return y + h;
        }

        private static float GrafikSatiriCiz(BrickGraphics g, List<Image> cop, ChartControl chartCiro, ChartControl chartStok, float y)
        {
            const float gap = 14f;
            const float h = 216f;
            float w = (SayfaGenislikPx - gap) / 2f;

            ChartKartCiz(g, cop, chartCiro, 0, y, w, h);
            ChartKartCiz(g, cop, chartStok, w + gap, y, w, h);
            return y + h;
        }

        private static void ChartKartCiz(BrickGraphics g, List<Image> cop, ChartControl chart, float x, float y, float w, float h)
        {
            var kartBg = YuvarlakKartBgOlustur((int)Math.Ceiling(w), (int)h, 11f, Color.White, Kenarlik, null, null, Color.Transparent, Color.Transparent);
            cop.Add(kartBg);
            g.DrawImage(kartBg, Dr(x, y, w, h), BorderSide.None, Color.Transparent);

            string tmpChart = Path.Combine(Path.GetTempPath(), $"optika_chart_{Guid.NewGuid():N}.png");
            Bitmap chartImg;
            try
            {
                chart.ExportToImage(tmpChart, DXImageFormat.Png);
                using var fs = new FileStream(tmpChart, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var rawChart = Image.FromStream(fs);
                chartImg = new Bitmap(rawChart);
            }
            finally
            {
                try { if (File.Exists(tmpChart)) File.Delete(tmpChart); } catch { }
            }
            cop.Add(chartImg);

            // Orantılı yerleştir
            float pad = 10f;
            float maxW = w - pad * 2;
            float maxH = h - pad * 2;
            float ratio = Math.Min(maxW / Math.Max(1, chartImg.Width), maxH / Math.Max(1, chartImg.Height));
            float drawW = chartImg.Width * ratio;
            float drawH = chartImg.Height * ratio;
            float drawX = x + (w - drawW) / 2f;
            float drawY = y + (h - drawH) / 2f;
            g.DrawImage(chartImg, Dr(drawX, drawY, drawW, drawH), BorderSide.None, Color.Transparent);
        }

        private static float BolumBasligiCiz(BrickGraphics g, string baslik, string sagMetin, Color vurgu, float y)
        {
            g.DrawRect(Dr(0, y + 4, 4, 18), BorderSide.None, vurgu, Color.Transparent);
            MetinCiz(g, baslik, new Font("Segoe UI", 11.2f, FontStyle.Bold),
                MetinKoyu, Color.Transparent, Dr(12, y, 620, 26), HorzAlignment.Near, VertAlignment.Center);
            MetinCiz(g, sagMetin, new Font("Segoe UI", 8.5f, FontStyle.Regular),
                MetinSoluk, Color.Transparent, Dr(620, y, SayfaGenislikPx - 620, 26), HorzAlignment.Far, VertAlignment.Center);
            return y + 26;
        }

        private static float TabloCiz(
            PrintingSystem ps,
            SutunTanimi[] sutunlar,
            List<(string[] Hucreler, bool Kritik)> satirlar,
            float baslangicY,
            string bosMesaj)
        {
            BrickGraphics g = ps.Graph;
            float y = baslangicY;
            float sayfaSonu = SayfaIcerikYuksekligi(ps) - 18f;

            void HeaderCiz()
            {
                const float hdrH = 32f;
                g.DrawRect(Dr(0, y, SayfaGenislikPx, hdrH), BorderSide.Bottom, GriBaslikBg, Color.FromArgb(203, 213, 225));
                float hx = 0;
                foreach (var s in sutunlar)
                {
                    MetinCiz(g, s.Baslik.ToUpper(Tr), new Font("Segoe UI", 7.6f, FontStyle.Bold),
                        Color.FromArgb(71, 85, 105), Color.Transparent,
                        Dr(hx + 8, y, s.GenislikPx - 16, hdrH),
                        s.SagaHizali ? HorzAlignment.Far : HorzAlignment.Near, VertAlignment.Center);
                    hx += s.GenislikPx;
                }
                y += hdrH;
            }

            HeaderCiz();

            if (satirlar.Count == 0)
            {
                g.DrawRect(Dr(0, y, SayfaGenislikPx, 42f), BorderSide.Bottom, Color.White, Kenarlik);
                MetinCiz(g, bosMesaj, new Font("Segoe UI", 9.2f, FontStyle.Italic),
                    MetinSoluk, Color.Transparent, Dr(12, y, SayfaGenislikPx - 24, 42f), HorzAlignment.Center, VertAlignment.Center);
                return y + 42f;
            }

            using var olcumBmp = new Bitmap(1, 1);
            using var olcumG = Graphics.FromImage(olcumBmp);
            using var bodyFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            using var boldFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            for (int r = 0; r < satirlar.Count; r++)
            {
                var (hucreler, kritik) = satirlar[r];
                float rowH = 30f;

                for (int c = 0; c < sutunlar.Length && c < hucreler.Length; c++)
                {
                    var text = hucreler[c] ?? string.Empty;
                    float availW = Math.Max(20f, sutunlar[c].GenislikPx - 16f);
                    var measured = olcumG.MeasureString(text, sutunlar[c].Kalin ? boldFont : bodyFont, (int)Math.Floor(availW));
                    rowH = Math.Max(rowH, (float)Math.Ceiling(measured.Height) + 14f);
                }

                if (y + rowH > sayfaSonu && y > 120f)
                {
                    ps.InsertPageBreak(D(y));
                    y += 4;
                    HeaderCiz();
                }

                bool tukendiSatir = kritik && hucreler.Any(h => h == "Tükendi");
                Color bg = tukendiSatir ? Color.FromArgb(254, 226, 226)
                    : (kritik ? Color.FromArgb(254, 243, 199) : (r % 2 == 1 ? ZebraBg : Color.White));
                g.DrawRect(Dr(0, y, SayfaGenislikPx, rowH), BorderSide.Bottom, bg, Color.FromArgb(226, 232, 240));

                float cx = 0;
                for (int c = 0; c < sutunlar.Length && c < hucreler.Length; c++)
                {
                    var s = sutunlar[c];
                    string text = hucreler[c] ?? string.Empty;
                    Color fg = tukendiSatir ? Color.FromArgb(153, 27, 27)
                        : (kritik ? Color.FromArgb(146, 64, 14) : (s.Kalin ? MetinKoyu : MetinOrta));
                    bool kalin = s.Kalin || kritik && (s.Baslik.Contains("Stok") || s.Baslik == "Durum");

                    MetinCiz(g, text, new Font("Segoe UI", 8.5f, kalin ? FontStyle.Bold : FontStyle.Regular),
                        fg, Color.Transparent,
                        Dr(cx + 8, y + 3, s.GenislikPx - 16, rowH - 6),
                        s.SagaHizali ? HorzAlignment.Far : HorzAlignment.Near, VertAlignment.Center, sar: true);
                    cx += s.GenislikPx;
                }
                y += rowH;
            }
            return y;
        }

        private static void OzetSeritCiz(BrickGraphics g, List<Image> cop, float y, string solMetin, string sagMetin)
        {
            const float h = 44f;
            var img = YuvarlakKartBgOlustur((int)SayfaGenislikPx, (int)h, 10f, TurkuazYumusak, TurkuazKenar, Turkuaz, null, Color.Transparent, Color.Transparent);
            cop.Add(img);
            g.DrawImage(img, Dr(0, y, SayfaGenislikPx, h), BorderSide.None, Color.Transparent);

            MetinCiz(g, solMetin, new Font("Segoe UI", 9.0f, FontStyle.Bold),
                Color.FromArgb(15, 118, 110), Color.Transparent, Dr(18, y, 520, h), HorzAlignment.Near, VertAlignment.Center);
            MetinCiz(g, sagMetin, new Font("Segoe UI", 10.0f, FontStyle.Bold),
                MetinKoyu, Color.Transparent, Dr(520, y, SayfaGenislikPx - 538, h), HorzAlignment.Far, VertAlignment.Center);
        }

        private static void AltBilgiEkle(PrintingSystem ps)
        {
            var g = ps.Graph;
            g.Modifier = BrickModifier.MarginalFooter;
            g.DrawRect(Dr(0, 0, SayfaGenislikPx, 1f), BorderSide.None, Kenarlik, Color.Transparent);

            var solBrick = new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, MetinSoluk)
            {
                Text = "OPTIKA Mağaza Yönetimi  •  Yerel SQLite Raporu  •  Tüm tutarlar Türk Lirası (₺) cinsindendir",
                Font = new Font("Segoe UI", 7.8f, FontStyle.Regular),
                HorzAlignment = HorzAlignment.Near,
                VertAlignment = VertAlignment.Center
            };
            g.DrawBrick(solBrick, Dr(0, 6, 700, 20));

            var sayfaBrick = g.DrawPageInfo(
                PageInfo.NumberOfTotal,
                "Sayfa {0} / {1}",
                MetinSoluk,
                Dr(844, 6, SayfaGenislikPx - 844, 20),
                BorderSide.None);
            sayfaBrick.Font = new Font("Segoe UI", 7.8f, FontStyle.Bold);
            sayfaBrick.BackColor = Color.Transparent;
            sayfaBrick.AutoWidth = false;
            sayfaBrick.HorzAlignment = HorzAlignment.Far;
            sayfaBrick.VertAlignment = VertAlignment.Center;
            sayfaBrick.Alignment = BrickAlignment.Far;
            g.Modifier = BrickModifier.Detail;
        }

        private static void MetinCiz(
            BrickGraphics g,
            string metin,
            Font font,
            Color foreColor,
            Color backColor,
            RectangleF rect,
            HorzAlignment hAlign,
            VertAlignment vAlign,
            bool sar = false)
        {
            var hsa = hAlign == HorzAlignment.Far ? DXStringAlignment.Far : (hAlign == HorzAlignment.Center ? DXStringAlignment.Center : DXStringAlignment.Near);
            var vsa = vAlign == VertAlignment.Center ? DXStringAlignment.Center : DXStringAlignment.Near;
            var flags = sar ? (DXStringFormatFlags)0 : DXStringFormatFlags.NoWrap;
            var brick = new TextBrick(BorderSide.None, 0, Color.Transparent, backColor, foreColor)
            {
                Text = metin ?? string.Empty,
                Font = font,
                HorzAlignment = hAlign,
                VertAlignment = vAlign,
                StringFormat = new BrickStringFormat(flags, hsa, vsa)
            };
            g.DrawBrick(brick, rect);
        }

        private static Bitmap YuksekCozunurlukBannerOlustur(int width, int height)
        {
            const int s = 3;
            var bmp = new Bitmap(width * s, height * s, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            g.ScaleTransform(s, s);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var rect = new RectangleF(0.5f, 0.5f, width - 1f, height - 1f);
            using var path = YuvarlakKartPanel.YuvarlakYol(rect, 13f);
            using (var bgBrush = new LinearGradientBrush(rect, KoyuLacivert, Color.FromArgb(20, 36, 58), 18f))
                g.FillPath(bgBrush, path);

            // Alt kısımda ince turkuaz vurgu şeridi (yuvarlak klip içinde)
            g.SetClip(path);
            using (var accent = new SolidBrush(Turkuaz))
                g.FillRectangle(accent, 0, height - 4, width, 4);
            using (var glow = new SolidBrush(Color.FromArgb(24, 45, 212, 191)))
                g.FillEllipse(glow, width - 260, -80, 340, 220);
            g.ResetClip();

            // OPTIKA Turkuaz Göz Logosu
            var logoBox = new RectangleF(20, (height - 46) / 2f - 1, 46, 46);
            using (var lp = YuvarlakKartPanel.YuvarlakYol(logoBox, 12f))
            using (var lb = new SolidBrush(Turkuaz))
                g.FillPath(lb, lp);

            float cx = logoBox.X + logoBox.Width / 2f;
            float cy = logoBox.Y + logoBox.Height / 2f;
            using (var eyePen = new Pen(Color.White, 2.5f) { LineJoin = LineJoin.Round })
            {
                using var eyePath = new GraphicsPath();
                eyePath.AddBezier(cx - 13, cy, cx - 7, cy - 9, cx + 7, cy - 9, cx + 13, cy);
                eyePath.AddBezier(cx + 13, cy, cx + 7, cy + 9, cx - 7, cy + 9, cx - 13, cy);
                g.DrawPath(eyePen, eyePath);
            }
            using (var pupil = new SolidBrush(Color.White))
                g.FillEllipse(pupil, cx - 4.2f, cy - 4.2f, 8.4f, 8.4f);

            return bmp;
        }

        private static Bitmap YuvarlakKartBgOlustur(
            int width, int height, float radius,
            Color bg, Color border, Color? vurgu,
            string rozetMetni, Color rozetBg, Color rozetYazi)
        {
            const int s = 3;
            var bmp = new Bitmap(width * s, height * s, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            g.ScaleTransform(s, s);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var rect = new RectangleF(0.6f, 0.6f, width - 1.2f, height - 1.2f);
            using var path = YuvarlakKartPanel.YuvarlakYol(rect, radius);
            using (var fill = new SolidBrush(bg))
                g.FillPath(fill, path);

            if (vurgu.HasValue)
            {
                g.SetClip(path);
                using var ab = new SolidBrush(vurgu.Value);
                g.FillRectangle(ab, 0, 0, 4.5f, height);
                g.ResetClip();
            }

            using (var pen = new Pen(border, 1f))
                g.DrawPath(pen, path);

            if (!string.IsNullOrWhiteSpace(rozetMetni))
            {
                using var rf = new Font("Segoe UI", 6.8f, FontStyle.Bold);
                var sz = g.MeasureString(rozetMetni, rf);
                float bw = Math.Max(46f, sz.Width + 14f);
                float bh = 18f;
                var br = new RectangleF(width - bw - 12f, height - bh - 12f, bw, bh);
                using var bp = YuvarlakKartPanel.YuvarlakYol(br, bh / 2f);
                using (var bb = new SolidBrush(rozetBg))
                    g.FillPath(bb, bp);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var tb = new SolidBrush(rozetYazi);
                g.DrawString(rozetMetni, rf, tb, br, sf);
            }

            return bmp;
        }

        private static void PdfAktar(PrintingSystem ps, string dosyaYolu)
        {
            var opts = new PdfExportOptions
            {
                Compressed = true,
                ImageQuality = PdfJpegImageQuality.Highest,
                NeverEmbeddedFonts = string.Empty,
                DocumentOptions =
                {
                    Application = "OPTIKA Mağaza Yönetimi",
                    Author = "OPTIKA",
                    Title = Path.GetFileNameWithoutExtension(dosyaYolu)
                }
            };
            ps.ExportToPdf(dosyaYolu, opts);
        }

        private static void ResimleriTemizle(List<Image> resimler)
        {
            foreach (var img in resimler)
                img?.Dispose();
            resimler.Clear();
        }
    }
}
