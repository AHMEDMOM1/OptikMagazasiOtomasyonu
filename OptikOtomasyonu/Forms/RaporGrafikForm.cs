using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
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
    /// Mağaza performans verilerini, ciro dağılımını, stok durumunu ve zorunlu PDF rapor çıktısını yöneten ekran.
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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 46));

            // 1. Üst Başlık ve Zorunlu PDF Raporu İndir (.pdf) Butonu
            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Raporlar ve Analitik",
                "Kategori bazlı ciro, stok dağılımı, kritik stoklar ve PDF rapor dışa aktarımı");
            header.Dock = DockStyle.Fill;

            var eylemler = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var btnPdf = new StitchButon { Text = "PDF Raporu İndir (.pdf)", Width = 186, Height = 38, KoseYaricapi = 10, Margin = new Padding(0, 0, 8, 0) };
            StitchTemaYonetici.BirincilButonStille(btnPdf);
            btnPdf.Click += PdfIndir_Click;

            var btnYenile = new StitchButon { Text = "↻ Yenile", Width = 98, Height = 38, KoseYaricapi = 10, Margin = Padding.Empty };
            StitchTemaYonetici.IkincilButonStille(btnYenile);
            btnYenile.Click += (_, _) => VerileriYukle();

            eylemler.Controls.AddRange(new Control[] { btnPdf, btnYenile });
            header.Controls.Add(eylemler);
            header.Resize += (_, _) => eylemler.Location = new Point(Math.Max(300, header.ClientSize.Width - eylemler.Width - 20), 26);
            root.Controls.Add(header, 0, 0);

            // 2. Grafikler Satırı
            _chartCiro = new ChartControl { Dock = DockStyle.Fill };
            _chartCiro.Titles.Add(new ChartTitle { Text = "Kategoriye Göre Ciro (₺)" });
            _chartCiro.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            var ciroSeries = new Series("Ciro", ViewType.Bar)
            {
                LabelsVisibility = DevExpress.Utils.DefaultBoolean.True
            };
            _chartCiro.Series.Add(ciroSeries);

            _chartStok = new ChartControl { Dock = DockStyle.Fill };
            _chartStok.Titles.Add(new ChartTitle { Text = "Kategoriye Göre Stok Dağılımı" });
            var stokSeries = new Series("Stok", ViewType.Pie);
            stokSeries.Label.TextPattern = "{A}: {V} adet ({VP:P0})";
            _chartStok.Series.Add(stokSeries);

            OptikTema.ApplyChart(_chartCiro);
            OptikTema.ApplyChart(_chartStok);

            var grafikSatiri = IkiSutunKartOlustur(_chartCiro, _chartStok, new Padding(0, 14, 0, 12));
            root.Controls.Add(grafikSatiri, 0, 1);

            // 3. Operasyon Tabloları Satırı
            _gridKritikStok = new GridControl { Dock = DockStyle.Fill };
            _viewKritikStok = new GridView(_gridKritikStok);
            _gridKritikStok.MainView = _viewKritikStok;
            StitchTemaYonetici.GridStille(_viewKritikStok);
            _viewKritikStok.ViewCaption = "Kritik Stoklar (Eşik ≤ 5 Adet)";
            _viewKritikStok.OptionsView.ShowViewCaption = true;

            _gridSonSatislar = new GridControl { Dock = DockStyle.Fill };
            _viewSonSatislar = new GridView(_gridSonSatislar);
            _gridSonSatislar.MainView = _viewSonSatislar;
            StitchTemaYonetici.GridStille(_viewSonSatislar);
            _viewSonSatislar.ViewCaption = "Son 10 Satış Kaydı";
            _viewSonSatislar.OptionsView.ShowViewCaption = true;

            var tabloSatiri = IkiSutunKartOlustur(_gridKritikStok, _gridSonSatislar, Padding.Empty);
            root.Controls.Add(tabloSatiri, 0, 2);

            Controls.Add(root);
        }

        private static Control IkiSutunKartOlustur(Control sol, Control sag, Padding margin)
        {
            var kart = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                Margin = margin
            };
            StitchTemaYonetici.KartPanelStille(kart);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Margin = Padding.Empty
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            sol.Margin = new Padding(0, 0, 8, 0);
            sag.Margin = new Padding(8, 0, 0, 0);
            grid.Controls.Add(sol, 0, 0);
            grid.Controls.Add(sag, 1, 0);
            kart.Controls.Add(grid);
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

                OptikTema.SetColumnCaptions(_viewKritikStok,
                    ("Barkod", "Barkod"), ("Marka", "Marka"), ("ModelAdi", "Model"),
                    ("KategoriAdi", "Kategori"), ("Stok", "Stok Adedi"), ("BirimFiyat", "Birim Fiyat"));
                OptikTema.SetColumnCaptions(_viewSonSatislar,
                    ("Tarih", "Tarih"), ("Musteri", "Müşteri"), ("Odeme", "Ödeme"), ("Tutar", "Toplam"));

                _viewKritikStok.BestFitColumns();
                _viewSonSatislar.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Rapor verileri hazırlanamadı:\n{ex.Message}",
                    "Rapor hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
                _gridSonSatislar.ExportToPdf(sfd.FileName);
                XtraMessageBox.Show(
                    this,
                    $"PDF raporu başarıyla oluşturuldu:\n{sfd.FileName}",
                    "PDF Raporu Hazır",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    this,
                    "PDF raporu dışa aktarılamadı:\n" + ex.Message,
                    "PDF Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _viewKritikStok.BestFitColumns();
            _viewSonSatislar.BestFitColumns();
        }
    }
}
