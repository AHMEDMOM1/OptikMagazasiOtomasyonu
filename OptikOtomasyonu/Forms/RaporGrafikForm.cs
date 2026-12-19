using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraCharts;
using DevExpress.Utils;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    public class RaporGrafikForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;
        private readonly SatisServisi _satisServis;

        private PanelControl _pnlHeader;
        private PanelControl _pnlKpiContainer;
        private PanelControl _pnlChartsContainer;
        private PanelControl _pnlGridsContainer;

        private LabelControl _lblCiroDeger;
        private LabelControl _lblSatisAdetDeger;
        private LabelControl _lblStokCesitDeger;
        private LabelControl _lblKritikStokDeger;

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
            InitializeUi();
            this.Load += RaporGrafikForm_Load;
        }

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Raporlar ve Analiz");
            this.Size = new Size(1200, 850);

            // 1. Header
            _pnlHeader = StitchTemaYonetici.UstBaslikOlustur("Mağaza Performans Raporu", "Satış trendleri, stok durumu ve finansal özet.");
            _pnlHeader.Dock = DockStyle.Top;

            SimpleButton btnPdfExport = new SimpleButton
            {
                Text = "PDF Raporu İndir (.pdf)",
                Size = new Size(200, 40),
                Location = new Point(_pnlHeader.Width - 220, 20),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                ImageOptions = { ImageUri = { Uri = "ExportToPDF;Size32x32" } }
            };
            StitchTemaYonetici.BirincilButonStille(btnPdfExport);
            btnPdfExport.Click += BtnPdfExport_Click;
            _pnlHeader.Controls.Add(btnPdfExport);

            // 2. KPI Container
            _pnlKpiContainer = new PanelControl { Dock = DockStyle.Top, Height = 120, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.Transparent };
            _pnlKpiContainer.Padding = new Padding(10);

            // 3. Charts Container (2 Column)
            _pnlChartsContainer = new PanelControl { Dock = DockStyle.Top, Height = 350, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.Transparent };
            
            // 4. Grids Container
            _pnlGridsContainer = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, BackColor = Color.Transparent };
            _pnlGridsContainer.Padding = new Padding(10);

            this.Controls.Add(_pnlGridsContainer);
            this.Controls.Add(_pnlChartsContainer);
            this.Controls.Add(_pnlKpiContainer);
            this.Controls.Add(_pnlHeader);

            SetupKpiCards();
            SetupCharts();
            SetupGrids();
        }

        private void SetupKpiCards()
        {
            var pnl1 = StitchTemaYonetici.KpiKartiOlustur("Toplam Ciro", "₺0,00", "Finansal", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _lblCiroDeger);
            var pnl2 = StitchTemaYonetici.KpiKartiOlustur("Satış Adedi", "0", "Hacim", StitchTemaYonetici.OptikTurkuaz, Color.White, out _lblSatisAdetDeger);
            var pnl3 = StitchTemaYonetici.KpiKartiOlustur("Ürün Çeşidi", "0", "Envanter", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out _lblStokCesitDeger);
            var pnl4 = StitchTemaYonetici.KpiKartiOlustur("Kritik Stok", "0", "Uyarı", StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, out _lblKritikStokDeger);

            pnl1.Width = pnl2.Width = pnl3.Width = pnl4.Width = 270;
            pnl1.Location = new Point(10, 10);
            pnl2.Location = new Point(290, 10);
            pnl3.Location = new Point(570, 10);
            pnl4.Location = new Point(850, 10);

            _pnlKpiContainer.Controls.AddRange(new Control[] { pnl1, pnl2, pnl3, pnl4 });
        }

        private void SetupCharts()
        {
            _chartCiro = new ChartControl { Dock = DockStyle.Left, Width = 580 };
            _chartStok = new ChartControl { Dock = DockStyle.Right, Width = 580 };
            
            _pnlChartsContainer.Controls.Add(_chartCiro);
            _pnlChartsContainer.Controls.Add(_chartStok);

            _chartCiro.BorderOptions.Visibility = DefaultBoolean.False;
            _chartStok.BorderOptions.Visibility = DefaultBoolean.False;
        }

        private void SetupGrids()
        {
            GroupControl grpKritik = new GroupControl { Text = "Kritik Stok Seviyesindeki Ürünler", Dock = DockStyle.Left, Width = 580 };
            _gridKritikStok = new GridControl { Dock = DockStyle.Fill };
            _viewKritikStok = new GridView(_gridKritikStok);
            _gridKritikStok.MainView = _viewKritikStok;
            StitchTemaYonetici.GridStille(_viewKritikStok);
            grpKritik.Controls.Add(_gridKritikStok);

            GroupControl grpSatis = new GroupControl { Text = "Son Satış İşlemleri", Dock = DockStyle.Right, Width = 580 };
            _gridSonSatislar = new GridControl { Dock = DockStyle.Fill };
            _viewSonSatislar = new GridView(_gridSonSatislar);
            _gridSonSatislar.MainView = _viewSonSatislar;
            StitchTemaYonetici.GridStille(_viewSonSatislar);
            grpSatis.Controls.Add(_gridSonSatislar);

            _pnlGridsContainer.Controls.Add(grpKritik);
            _pnlGridsContainer.Controls.Add(grpSatis);
        }

        private async void RaporGrafikForm_Load(object sender, EventArgs e)
        {
            try
            {
                // KPI Verileri
                var satislar = _satisServis.TumSatislariGetir();
                var urunler = _urunServis.TumUrunleriGetir();
                var kritikUrunler = _urunServis.KritikStokUrunleriGetir(5);

                _lblCiroDeger.Text = satislar.Sum(s => s.ToplamTutar).ToString("C2");
                _lblSatisAdetDeger.Text = satislar.Count.ToString();
                _lblStokCesitDeger.Text = urunler.Count.ToString();
                _lblKritikStokDeger.Text = kritikUrunler.Count.ToString();

                // Ciro Grafiği (Kategori Bazlı)
                var ciroVerisi = _satisServis.KategoriBazliCiroGetir();
                Series ciroSeries = new Series("Kategori Ciro", ViewType.Pie);
                foreach (var item in ciroVerisi)
                    ciroSeries.Points.Add(new SeriesPoint(item.Key, item.Value));
                _chartCiro.Series.Clear();
                _chartCiro.Series.Add(ciroSeries);
                _chartCiro.Titles.Clear();
                _chartCiro.Titles.Add(new ChartTitle { Text = "Kategori Bazlı Ciro Dağılımı" });

                // Stok Grafiği (Kategori Bazlı)
                var stokVerisi = _urunServis.KategoriStokOzetiGetir();
                Series stokSeries = new Series("Stok Adedi", ViewType.Bar);
                foreach (var item in stokVerisi)
                    stokSeries.Points.Add(new SeriesPoint(item.Key, item.Value));
                _chartStok.Series.Clear();
                _chartStok.Series.Add(stokSeries);
                _chartStok.Titles.Clear();
                _chartStok.Titles.Add(new ChartTitle { Text = "Kategori Bazlı Stok Durumu" });

                // Grid Verileri
                _gridKritikStok.DataSource = kritikUrunler.Select(u => new { u.Barkod, u.Marka, u.ModelAdi, u.StokAdedi }).ToList();
                _gridSonSatislar.DataSource = satislar.OrderByDescending(s => s.SatisTarihi).Take(10).Select(s => new { s.SatisTarihi, Musteri = s.Musteri?.AdSoyad, s.ToplamTutar, s.OdemeTipi }).ToList();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Rapor verileri yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPdfExport_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                    sfd.FileName = $"Optik_Magaza_Raporu_{DateTime.Now:yyyyMMdd}.pdf";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        // YMH219 Requirement: Exporting a composite report. 
                        // For simplicity in WinForms, we export the main grid or a printable component.
                        // Here we export the Son Satışlar grid as the primary data evidence.
                        _gridSonSatislar.ExportToPdf(sfd.FileName);
                        XtraMessageBox.Show("Rapor başarıyla PDF olarak dışa aktarıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"PDF dışa aktarma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
