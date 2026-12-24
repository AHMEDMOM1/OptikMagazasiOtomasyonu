using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Mağaza performans verilerini, Stitch renk paletli grafikleri ve zorunlu PDF rapor çıktısını sunar.
    /// </summary>
    public class RaporGrafikForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;
        private readonly SatisServisi _satisServis;

        private ChartControl _chartCiro;
        private ChartControl _chartStok;
        private GridControl _gridKritikStok;
        private GridView _viewKritikStok;
        private GridControl _gridSonSatislar;
        private GridView _viewSonSatislar;

        public RaporGrafikForm(OptikDbContext db, UrunYonetimServisi urunServis, SatisServisi satisServis)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _urunServis = urunServis ?? throw new ArgumentNullException(nameof(urunServis));
            _satisServis = satisServis ?? throw new ArgumentNullException(nameof(satisServis));

            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Raporlar");
            Size = new Size(1240, 820);
            MinimumSize = new Size(1040, 700);
            StartPosition = FormStartPosition.CenterParent;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 18, 22, 20),
                ColumnCount = 1,
                RowCount = 3,
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            // 1. Çakışmasız yuvarlak başlık + PDF İndir + Yenile
            var btnPdf = new StitchButon { Text = "PDF Raporu İndir (.pdf)", Width = 192, Height = 38, KoseYaricapi = 10, Margin = new Padding(0, 0, 8, 0) };
            StitchTemaYonetici.BirincilButonStille(btnPdf);
            btnPdf.Click += PdfIndir_Click;

            var btnYenile = new StitchButon { Text = string.Empty, VektorIkon = StitchIkonTuru.Yenile, Width = 38, Height = 38, KoseYaricapi = 10, Margin = Padding.Empty };
            btnYenile.ToolTip = "Raporları yenile";
            StitchTemaYonetici.IkincilButonStille(btnYenile);
            btnYenile.Click += (_, _) => VerileriYukle();

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Raporlar ve Analitik",
                "Kategori bazlı ciro, stok dağılımı, kritik stoklar ve PDF rapor dışa aktarımı",
                btnPdf, btnYenile);
            header.Dock = DockStyle.Fill;
            root.Controls.Add(header, 0, 0);

            // 2. Stitch Paletli Grafikler (İki ayrı yuvarlak gölgeli kart)
            _chartCiro = new ChartControl { Dock = DockStyle.Fill };
            _chartCiro.Titles.Add(new ChartTitle { Text = "Kategoriye Göre Ciro (₺)" });
            _chartCiro.Legend.Visibility = DefaultBoolean.False;
            _chartCiro.CrosshairOptions.ShowArgumentLine = false;
            _chartCiro.CrosshairOptions.ShowValueLine = false;
            var ciroSeries = new Series("Ciro", ViewType.Bar)
            {
                LabelsVisibility = DefaultBoolean.True
            };
            ciroSeries.Label.TextPattern = "{V:N0} ₺";
            _chartCiro.Series.Add(ciroSeries);
            OptikTema.ApplyChart(_chartCiro);

            _chartStok = new ChartControl { Dock = DockStyle.Fill };
            _chartStok.Titles.Add(new ChartTitle { Text = "Kategoriye Göre Stok Dağılımı" });
            var stokSeries = new Series("Stok", ViewType.Pie);
            stokSeries.Label.TextPattern = "{A}: {V} adet ({VP:P0})";
            _chartStok.Series.Add(stokSeries);
            OptikTema.ApplyChart(_chartStok);

            var grafikSatiri = IkiYuvarlakGrafikKarti(_chartCiro, _chartStok, new Padding(0, 14, 0, 14));
            root.Controls.Add(grafikSatiri, 0, 1);

            // 3. Modern Başlıklı & Yuvarlak Tablo Kartları (Klasik gri ViewCaption çubuğu yok!)
            _gridKritikStok = new GridControl();
            _viewKritikStok = new GridView(_gridKritikStok);
            _gridKritikStok.MainView = _viewKritikStok;
            StitchTemaYonetici.GridStille(_viewKritikStok);
            _viewKritikStok.OptionsView.ShowViewCaption = false;

            _gridSonSatislar = new GridControl();
            _viewSonSatislar = new GridView(_gridSonSatislar);
            _gridSonSatislar.MainView = _viewSonSatislar;
            StitchTemaYonetici.GridStille(_viewSonSatislar);
            _viewSonSatislar.OptionsView.ShowViewCaption = false;

            var tabloSatiri = IkiYuvarlakTabloKarti(
                "Kritik Stoklar (Eşik ≤ 5 Adet)", _gridKritikStok,
                "Son 10 Satış Kaydı", _gridSonSatislar);
            root.Controls.Add(tabloSatiri, 0, 2);

            Controls.Add(root);
        }

        private static Control IkiYuvarlakGrafikKarti(Control sol, Control sag, Padding margin)
        {
            var kart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16),
                Margin = margin
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Margin = Padding.Empty
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 25));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var ayrac = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Margin = Padding.Empty
            };
            ayrac.Paint += (_, e) =>
            {
                int x = ayrac.Width / 2;
                using var pen = new Pen(StitchTemaYonetici.KenarlikGri, 1f);
                e.Graphics.DrawLine(pen, x, 10, x, Math.Max(10, ayrac.Height - 10));
            };

            sol.Margin = Padding.Empty;
            sag.Margin = Padding.Empty;
            grid.Controls.Add(sol, 0, 0);
            grid.Controls.Add(ayrac, 1, 0);
            grid.Controls.Add(sag, 2, 0);
            kart.Controls.Add(grid);
            return kart;
        }

        private static Control IkiYuvarlakTabloKarti(string solBaslik, Control solGrid, string sagBaslik, Control sagGrid)
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Margin = Padding.Empty
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            grid.Controls.Add(TekTabloKarti(solBaslik, solGrid, new Padding(0, 0, 8, 0)), 0, 0);
            grid.Controls.Add(TekTabloKarti(sagBaslik, sagGrid, new Padding(8, 0, 0, 0)), 1, 0);
            return grid;
        }

        private static YuvarlakKartPanel TekTabloKarti(string baslik, Control grid, Padding margin)
        {
            var kart = new YuvarlakKartPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 14, 16, 14), Margin = margin };
            var lbl = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu,
                UseMnemonic = false
            };
            var bosluk = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = StitchTemaYonetici.KartBeyaz };
            kart.Controls.Add(StitchTemaYonetici.YuvarlakTabloKapsayiciOlustur(grid, 10));
            kart.Controls.Add(bosluk);
            kart.Controls.Add(lbl);
            return kart;
        }

        private void VerileriYukle()
        {
            try
            {
                var ciroVerisi = _satisServis.KategoriBazliCiroGetir();
                _chartCiro.Series[0].Points.Clear();
                if (ciroVerisi != null)
                {
                    foreach (var kvp in ciroVerisi)
                        _chartCiro.Series[0].Points.Add(new SeriesPoint(OptikTema.DisplayCategory(kvp.Key), kvp.Value));
                }

                var stokOzeti = _urunServis.KategoriStokOzetiGetir();
                _chartStok.Series[0].Points.Clear();
                if (stokOzeti != null)
                {
                    foreach (var kvp in stokOzeti)
                        _chartStok.Series[0].Points.Add(new SeriesPoint(OptikTema.DisplayCategory(kvp.Key), kvp.Value));
                }

                var kritikUrunler = _urunServis.KritikStokUrunleriGetir(5);
                _gridKritikStok.DataSource = kritikUrunler.Select(u => new
                {
                    u.Barkod,
                    u.Marka,
                    u.ModelAdi,
                    KategoriAdi = OptikTema.DisplayCategory(u.KategoriAdi),
                    Stok = u.StokAdedi,
                    BirimFiyat = OptikTema.FormatMoney(u.BirimFiyat)
                }).ToList();

                var sonSatislar = _satisServis.TumSatislariGetir()
                    .OrderByDescending(s => s.SatisTarihi)
                    .Take(10)
                    .Select(s => new
                    {
                        Tarih = s.SatisTarihi.ToString("dd.MM.yyyy HH:mm"),
                        Musteri = s.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş",
                        Odeme = OptikTema.DisplayPayment(s.OdemeTipi),
                        Tutar = OptikTema.FormatMoney(s.ToplamTutar)
                    }).ToList();
                _gridSonSatislar.DataSource = sonSatislar;

                _gridKritikStok.ForceInitialize();
                _gridSonSatislar.ForceInitialize();

                OptikTema.SetColumnCaptions(_viewKritikStok,
                    ("Barkod", "Barkod"), ("Marka", "Marka"), ("ModelAdi", "Model"),
                    ("KategoriAdi", "Kategori"), ("Stok", "Stok"), ("BirimFiyat", "Birim Fiyat"));
                if (_viewKritikStok.Columns["KategoriAdi"] is { } katCol) katCol.Width = 126;
                if (_viewKritikStok.Columns["Stok"] is { } stokCol)
                {
                    stokCol.Width = 54;
                    stokCol.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
                    stokCol.AppearanceHeader.Options.UseTextOptions = true;
                    stokCol.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                    stokCol.AppearanceCell.Options.UseTextOptions = true;
                }
                if (_viewKritikStok.Columns["BirimFiyat"] is { } fiyatCol)
                {
                    fiyatCol.Width = 96;
                    fiyatCol.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
                    fiyatCol.AppearanceHeader.Options.UseTextOptions = true;
                    fiyatCol.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                    fiyatCol.AppearanceCell.Options.UseTextOptions = true;
                }
                OptikTema.SetColumnCaptions(_viewSonSatislar,
                    ("Tarih", "Tarih"), ("Musteri", "Müşteri"), ("Odeme", "Ödeme"), ("Tutar", "Toplam"));
                if (_viewSonSatislar.Columns["Tutar"] is { } tutarCol)
                {
                    tutarCol.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
                    tutarCol.AppearanceHeader.Options.UseTextOptions = true;
                    tutarCol.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                    tutarCol.AppearanceCell.Options.UseTextOptions = true;
                }
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show($"Rapor verileri hazırlanamadı:\n{ex.Message}", "Rapor hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PdfIndir_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                Title = "Satış ve Operasyon Raporunu PDF Olarak Kaydet",
                FileName = $"OPTIKA_Satis_Raporu_{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                var kritikUrunler = _urunServis.KritikStokUrunleriGetir(5);
                var satislar = _satisServis.TumSatislariGetir();
                StitchPdfRaporUretici.SatisVeOperasyonRaporuKaydet(
                    sfd.FileName, _chartCiro, _chartStok, kritikUrunler, satislar, 5);
                StitchMesajKutusu.Show(this, $"Modern PDF raporu başarıyla oluşturuldu:\n{sfd.FileName}", "PDF Raporu Hazır", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(this, "PDF raporu dışa aktarılamadı:\n" + ex.Message, "PDF Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
