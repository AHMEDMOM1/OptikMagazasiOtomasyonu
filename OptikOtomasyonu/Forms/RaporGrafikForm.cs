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
using DevExpress.XtraLayout;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;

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

        private LayoutControl _layoutControl;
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

            this.Text = "Mağaza Analiz ve Raporlama Paneli";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.IconOptions.Image = null; // Gerekirse ikon eklenebilir

            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            _layoutControl = new LayoutControl { Dock = DockStyle.Fill };
            this.Controls.Add(_layoutControl);

            // 1. Ciro Grafiği (Bar Chart)
            _chartCiro = new ChartControl();
            _chartCiro.Titles.Add(new ChartTitle { Text = "Kategori Bazlı Toplam Ciro (₺)" });
            _chartCiro.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            Series ciroSeries = new Series("Ciro", ViewType.Bar);
            ciroSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            _chartCiro.Series.Add(ciroSeries);

            // 2. Stok Grafiği (Pie Chart)
            _chartStok = new ChartControl();
            _chartStok.Titles.Add(new ChartTitle { Text = "Kategori Bazlı Stok Dağılımı" });
            Series stokSeries = new Series("Stok", ViewType.Pie);
            stokSeries.Label.TextPattern = "{A}: {V} Adet ({VP:P0})";
            _chartStok.Series.Add(stokSeries);

            // 3. Kritik Stok Izgarası
            _gridKritikStok = new GridControl();
            _viewKritikStok = new GridView(_gridKritikStok);
            _gridKritikStok.MainView = _viewKritikStok;
            _viewKritikStok.OptionsBehavior.Editable = false;
            _viewKritikStok.OptionsView.ShowGroupPanel = false;
            _viewKritikStok.ViewCaption = "Kritik Stok Uyarıları (5 Adet ve Altı)";
            _viewKritikStok.OptionsView.ShowViewCaption = true;

            // 4. Son Satışlar Izgarası
            _gridSonSatislar = new GridControl();
            _viewSonSatislar = new GridView(_gridSonSatislar);
            _gridSonSatislar.MainView = _viewSonSatislar;
            _viewSonSatislar.OptionsBehavior.Editable = false;
            _viewSonSatislar.OptionsView.ShowGroupPanel = false;
            _viewSonSatislar.ViewCaption = "Son Gerçekleşen 10 Satış";
            _viewSonSatislar.OptionsView.ShowViewCaption = true;

            // Layout Grupları ve Yerleşim
            var root = _layoutControl.Root;
            root.LayoutMode = DevExpress.XtraLayout.Utils.LayoutMode.Table;
            root.OptionsTableLayoutGroup.ColumnDefinitions.Add(new ColumnDefinition { SizeType = SizeType.Percent, Width = 100 });
            root.OptionsTableLayoutGroup.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.Percent, Height = 55 });
            root.OptionsTableLayoutGroup.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.Percent, Height = 45 });
            
            var groupGrafikler = root.AddGroup();
            groupGrafikler.Text = "Satış ve Stok Analizi";
            groupGrafikler.LayoutMode = DevExpress.XtraLayout.Utils.LayoutMode.Table;
            groupGrafikler.OptionsTableLayoutGroup.ColumnDefinitions.Add(new ColumnDefinition { SizeType = SizeType.Percent, Width = 50 });
            groupGrafikler.OptionsTableLayoutGroup.ColumnDefinitions.Add(new ColumnDefinition { SizeType = SizeType.Percent, Width = 50 });
            groupGrafikler.OptionsTableLayoutGroup.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.Percent, Height = 100 });
            
            // Grafiklerin yerleşimi (Yan yana)
            var itemCiro = groupGrafikler.AddItem("Ciro Grafiği", _chartCiro);
            itemCiro.TextVisible = false;
            itemCiro.SizeConstraintsType = SizeConstraintsType.Default;

            var itemStok = groupGrafikler.AddItem("Stok Grafiği", _chartStok);
            itemStok.TextVisible = false;
            itemStok.SizeConstraintsType = SizeConstraintsType.Default;
            itemStok.OptionsTableLayoutItem.ColumnIndex = 1;

            var groupTablolar = root.AddGroup();
            groupTablolar.Text = "Operasyonel Detaylar";
            groupTablolar.OptionsTableLayoutItem.RowIndex = 1;
            groupTablolar.LayoutMode = DevExpress.XtraLayout.Utils.LayoutMode.Table;
            groupTablolar.OptionsTableLayoutGroup.ColumnDefinitions.Add(new ColumnDefinition { SizeType = SizeType.Percent, Width = 50 });
            groupTablolar.OptionsTableLayoutGroup.ColumnDefinitions.Add(new ColumnDefinition { SizeType = SizeType.Percent, Width = 50 });
            groupTablolar.OptionsTableLayoutGroup.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.Percent, Height = 100 });

            var itemKritik = groupTablolar.AddItem("Kritik Stok", _gridKritikStok);
            itemKritik.TextVisible = false;
            
            var itemSatislar = groupTablolar.AddItem("Son Satışlar", _gridSonSatislar);
            itemSatislar.TextVisible = false;
            itemSatislar.OptionsTableLayoutItem.ColumnIndex = 1;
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
                        _chartCiro.Series[0].Points.Add(new SeriesPoint(kvp.Key, kvp.Value));
                    }
                }

                // 2. Stok Özetini Yükle
                var stokOzeti = _urunServis.KategoriStokOzetiGetir();
                _chartStok.Series[0].Points.Clear();
                if (stokOzeti != null)
                {
                    foreach (var kvp in stokOzeti)
                    {
                        _chartStok.Series[0].Points.Add(new SeriesPoint(kvp.Key, kvp.Value));
                    }
                }

                // 3. Kritik Stok Listesini Yükle (Eşik: 5)
                var kritikUrunler = _urunServis.KritikStokUrunleriGetir(5);
                _gridKritikStok.DataSource = kritikUrunler.Select(u => new
                {
                    u.Barkod,
                    u.Marka,
                    u.ModelAdi,
                    u.KategoriAdi,
                    Stok = u.StokAdedi,
                    BirimFiyat = u.BirimFiyat.ToString("C2")
                }).ToList();

                // 4. Son Satışları Yükle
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

                // Görünüm İyileştirmeleri
                _viewKritikStok.BestFitColumns();
                _viewSonSatislar.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Rapor verileri hazırlanırken bir hata oluştu:\n{ex.Message}", 
                    "Sistem Hatası", 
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
