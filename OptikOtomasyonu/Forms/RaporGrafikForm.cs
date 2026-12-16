using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Mağaza performans verilerini, ciro dağılımını ve stok durumunu görselleştiren raporlama ekranı.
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
            _db = db;
            _urunServis = urunServis;
            _satisServis = satisServis;

            this.Text = "Reports and analytics | OPTIKA";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(1080, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.IconOptions.Image = null; // Gerekirse ikon eklenebilir

            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            this.Controls.Add(layout);

            // 1. Ciro Grafiği (Bar Chart)
            _chartCiro = new ChartControl { Dock = DockStyle.Fill };
            _chartCiro.Titles.Add(new ChartTitle { Text = "Revenue by category (TRY)" });
            _chartCiro.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            Series ciroSeries = new Series("Revenue", ViewType.Bar);
            ciroSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            _chartCiro.Series.Add(ciroSeries);

            // 2. Stok Grafiği (Pie Chart)
            _chartStok = new ChartControl { Dock = DockStyle.Fill };
            _chartStok.Titles.Add(new ChartTitle { Text = "Inventory by category" });
            Series stokSeries = new Series("Stock", ViewType.Pie);
            stokSeries.Label.TextPattern = "{A}: {V} units ({VP:P0})";
            _chartStok.Series.Add(stokSeries);

            // 3. Kritik Stok Izgarası
            _gridKritikStok = new GridControl { Dock = DockStyle.Fill };
            _viewKritikStok = new GridView(_gridKritikStok);
            _gridKritikStok.MainView = _viewKritikStok;
            _viewKritikStok.OptionsBehavior.Editable = false;
            _viewKritikStok.OptionsView.ShowGroupPanel = false;
            _viewKritikStok.ViewCaption = "Low stock • 5 units or fewer";
            _viewKritikStok.OptionsView.ShowViewCaption = true;

            // 4. Son Satışlar Izgarası
            _gridSonSatislar = new GridControl { Dock = DockStyle.Fill };
            _viewSonSatislar = new GridView(_gridSonSatislar);
            _gridSonSatislar.MainView = _viewSonSatislar;
            _viewSonSatislar.OptionsBehavior.Editable = false;
            _viewSonSatislar.OptionsView.ShowGroupPanel = false;
            _viewSonSatislar.ViewCaption = "10 most recent sales";
            _viewSonSatislar.OptionsView.ShowViewCaption = true;

            layout.Controls.Add(BuildReportGroup("Revenue and inventory", _chartCiro, _chartStok), 0, 0);
            layout.Controls.Add(BuildReportGroup("Operational details", _gridKritikStok, _gridSonSatislar), 0, 1);

            OptikTema.FrameWorkspace(this, "Reports and analytics", "Revenue trends, inventory health and recent sales");
            OptikTema.ApplyChart(_chartCiro);
            OptikTema.ApplyChart(_chartStok);
        }

        private static Control BuildReportGroup(string title, Control left, Control right)
        {
            var group = new GroupControl { Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) };
            var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            columns.Controls.Add(left, 0, 0);
            columns.Controls.Add(right, 1, 0);
            group.Controls.Add(columns);
            return group;
        }

        private void VerileriYukle()
        {
            try
            {
                // 1. Ciro Verilerini Yükle
                var ciroVerisi = _satisServis.KategoriBazliCiroGetir();
                _chartCiro.Series[0].Points.Clear();
                if (ciroVerisi != null)
                {
                    foreach (var kvp in ciroVerisi)
                    {
                        _chartCiro.Series[0].Points.Add(new SeriesPoint(OptikTema.DisplayCategory(kvp.Key), kvp.Value));
                    }
                }

                // 2. Stok Özetini Yükle
                var stokOzeti = _urunServis.KategoriStokOzetiGetir();
                _chartStok.Series[0].Points.Clear();
                if (stokOzeti != null)
                {
                    foreach (var kvp in stokOzeti)
                    {
                        _chartStok.Series[0].Points.Add(new SeriesPoint(OptikTema.DisplayCategory(kvp.Key), kvp.Value));
                    }
                }

                // 3. Kritik Stok Listesini Yükle (Eşik: 5)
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

                // 4. Son Satışları Yükle
                var sonSatislar = _satisServis.TumSatislariGetir()
                    .OrderByDescending(s => s.SatisTarihi)
                    .Take(10)
                    .Select(s => new
                    {
                        Tarih = s.SatisTarihi.ToString("g"),
                        Musteri = s.Musteri?.AdSoyad ?? "Walk-in customer",
                        Odeme = OptikTema.DisplayPayment(s.OdemeTipi),
                        Tutar = OptikTema.FormatMoney(s.ToplamTutar)
                    }).ToList();
                _gridSonSatislar.DataSource = sonSatislar;
                OptikTema.SetColumnCaptions(_viewKritikStok,
                    ("Barkod", "Barcode"), ("Marka", "Brand"), ("ModelAdi", "Model"),
                    ("KategoriAdi", "Category"), ("Stok", "Units"), ("BirimFiyat", "Unit price"));
                OptikTema.SetColumnCaptions(_viewSonSatislar,
                    ("Tarih", "Date"), ("Musteri", "Customer"), ("Odeme", "Payment"), ("Tutar", "Total"));

                // Görünüm İyileştirmeleri
                _viewKritikStok.BestFitColumns();
                _viewSonSatislar.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"The report data could not be prepared:\n{ex.Message}",
                    "Report error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Form açıldığında sütun genişliklerini tekrar ayarla
            _viewKritikStok.BestFitColumns();
            _viewSonSatislar.BestFitColumns();
        }
    }
}
