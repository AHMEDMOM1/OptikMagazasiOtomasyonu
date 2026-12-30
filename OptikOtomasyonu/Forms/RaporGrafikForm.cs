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
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Mağaza performans verilerini, Stitch renk paletli grafikleri ve zorunlu PDF rapor çıktısını sunar.
    /// </summary>
    public partial class RaporGrafikForm : XtraForm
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

        public RaporGrafikForm()
        {
            InitializeComponent();
        }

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

            // 1. Üst Başlık ve Aksiyon Butonları
            var btnPdf = new SimpleButton { Text = "PDF Raporu İndir (.pdf)", Width = 192, Height = 38 };
            StitchTemaYonetici.BirincilButonStille(btnPdf);
            btnPdf.Click += PdfIndir_Click;

            var btnYenile = new SimpleButton { Text = "Yenile", Width = 100, Height = 38 };
            StitchTemaYonetici.IkincilButonStille(btnYenile);
            btnYenile.Click += (_, _) => VerileriYukle();

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Raporlar ve Analitik",
                "Kategori bazlı ciro, stok dağılımı, kritik stoklar ve PDF rapor dışa aktarımı",
                btnPdf, btnYenile);
            header.Dock = DockStyle.Fill;
            root.Controls.Add(header, 0, 0);

            // 2. Grafikler
            _chartCiro = new ChartControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            _chartCiro.Titles.Add(new ChartTitle { Text = "Kategoriye Göre Ciro (₺)", Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            _chartCiro.Legend.Visibility = DefaultBoolean.False;
            
            var ciroSeries = new Series("Ciro", ViewType.Bar);
            ciroSeries.Label.TextPattern = "{V:N2} ₺";
            _chartCiro.Series.Add(ciroSeries);

            _chartStok = new ChartControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            _chartStok.Titles.Add(new ChartTitle { Text = "Kategoriye Göre Stok Dağılımı", Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            
            var stokSeries = new Series("Stok", ViewType.Pie);
            stokSeries.Label.TextPattern = "{A}: {V} adet ({VP:P0})";
            _chartStok.Series.Add(stokSeries);

            var grafikSatiri = IkiGrafikKarti(_chartCiro, _chartStok);
            root.Controls.Add(grafikSatiri, 0, 1);

            // 3. Tablolar
            _gridKritikStok = new GridControl();
            _viewKritikStok = new GridView(_gridKritikStok);
            _gridKritikStok.MainView = _viewKritikStok;
            StitchTemaYonetici.GridStille(_viewKritikStok);

            _gridSonSatislar = new GridControl();
            _viewSonSatislar = new GridView(_gridSonSatislar);
            _gridSonSatislar.MainView = _viewSonSatislar;
            StitchTemaYonetici.GridStille(_viewSonSatislar);

            var tabloSatiri = IkiTabloKarti(
                "Kritik Stoklar (Eşik ≤ 5 Adet)", _gridKritikStok,
                "Son 10 Satış Kaydı", _gridSonSatislar);
            root.Controls.Add(tabloSatiri, 0, 2);

            Controls.Add(root);
        }

        private Control IkiGrafikKarti(Control sol, Control sag)
        {
            var panel = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 10) };
            StitchTemaYonetici.KartPanelStille(panel);
            
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            
            layout.Controls.Add(sol, 0, 0);
            layout.Controls.Add(sag, 1, 0);
            panel.Controls.Add(layout);
            return panel;
        }

        private Control IkiTabloKarti(string solBaslik, Control solGrid, string sagBaslik, Control sagGrid)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            layout.Controls.Add(TekTabloKarti(solBaslik, solGrid), 0, 0);
            layout.Controls.Add(TekTabloKarti(sagBaslik, sagGrid), 1, 0);
            return layout;
        }

        private Control TekTabloKarti(string baslik, Control grid)
        {
            var panel = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(5) };
            StitchTemaYonetici.KartPanelStille(panel);

            var lbl = new LabelControl 
            { 
                Text = baslik, 
                Dock = DockStyle.Top, 
                Padding = new Padding(10, 5, 0, 5),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu
            };
            
            grid.Dock = DockStyle.Fill;
            panel.Controls.Add(grid);
            panel.Controls.Add(lbl);
            return panel;
        }

        private void VerileriYukle()
        {
            try
            {
                // Ciro Grafiği
                var ciroVerisi = _satisServis.KategoriBazliCiroGetir();
                _chartCiro.Series[0].Points.Clear();
                foreach (var kvp in ciroVerisi)
                    _chartCiro.Series[0].Points.Add(new SeriesPoint(kvp.Key, kvp.Value));

                // Stok Grafiği
                var stokOzeti = _urunServis.KategoriStokOzetiGetir();
                _chartStok.Series[0].Points.Clear();
                foreach (var kvp in stokOzeti)
                    _chartStok.Series[0].Points.Add(new SeriesPoint(kvp.Key, kvp.Value));

                // Kritik Stok Tablosu
                var kritikUrunler = _urunServis.KritikStokUrunleriGetir(5);
                _gridKritikStok.DataSource = kritikUrunler.Select(u => new
                {
                    u.Barkod,
                    u.Marka,
                    u.ModelAdi,
                    Kategori = u.KategoriAdi,
                    Stok = u.StokAdedi,
                    Fiyat = u.BirimFiyat.ToString("C2")
                }).ToList();

                // Son Satışlar Tablosu
                var sonSatislar = _satisServis.TumSatislariGetir()
                    .OrderByDescending(s => s.SatisTarihi)
                    .Take(10)
                    .Select(s => new
                    {
                        Tarih = s.SatisTarihi.ToString("g"),
                        Musteri = s.Musteri?.AdSoyad ?? "Genel Müşteri",
                        Odeme = s.OdemeTipi,
                        Tutar = s.ToplamTutar.ToString("C2")
                    }).ToList();
                _gridSonSatislar.DataSource = sonSatislar;

                _viewKritikStok.BestFitColumns();
                _viewSonSatislar.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Veriler yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PdfIndir_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                Title = "Raporu Kaydet",
                FileName = $"Optik_Magaza_Raporu_{DateTime.Now:yyyyMMdd}.pdf"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var kritikUrunler = _urunServis.KritikStokUrunleriGetir(5);
                    var satislar = _satisServis.TumSatislariGetir();
                    
                    StitchPdfRaporUretici.SatisVeOperasyonRaporuKaydet(
                        sfd.FileName, 
                        _chartCiro, 
                        _chartStok, 
                        kritikUrunler, 
                        satislar, 
                        5);

                    XtraMessageBox.Show("PDF Raporu başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"PDF oluşturma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
