using System;
using System.Collections.Generic;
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
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms;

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
		_db = db ?? throw new ArgumentNullException("db");
		_urunServis = urunServis ?? throw new ArgumentNullException("urunServis");
		_satisServis = satisServis ?? throw new ArgumentNullException("satisServis");
		InitializeUi();
		VerileriYukle();
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Raporlar");
		base.Size = new Size(1240, 820);
		MinimumSize = new Size(1040, 700);
		base.StartPosition = FormStartPosition.CenterParent;
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(22, 18, 22, 20),
			ColumnCount = 1,
			RowCount = 3,
			BackColor = StitchTemaYonetici.TuvalArkaPlan
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 54f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 46f));
		PanelControl header = StitchTemaYonetici.UstBaslikOlustur("Raporlar ve Analitik", "Kategori bazlı ciro, stok dağılımı, kritik stoklar ve PDF rapor dışa aktarımı");
		header.Dock = DockStyle.Fill;
		FlowLayoutPanel eylemler = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Anchor = (AnchorStyles.Top | AnchorStyles.Right)
		};
		SimpleButton simpleButton = new SimpleButton
		{
			Text = "PDF Raporu İndir (.pdf)",
			Width = 178,
			Height = 38,
			Margin = new Padding(0, 0, 8, 0)
		};
		StitchTemaYonetici.BirincilButonStille(simpleButton);
		simpleButton.Click += PdfIndir_Click;
		SimpleButton simpleButton2 = new SimpleButton
		{
			Text = "↻ Yenile",
			Width = 96,
			Height = 38,
			Margin = Padding.Empty
		};
		StitchTemaYonetici.IkincilButonStille(simpleButton2);
		simpleButton2.Click += delegate
		{
			VerileriYukle();
		};
		eylemler.Controls.AddRange(new Control[2] { simpleButton, simpleButton2 });
		header.Controls.Add(eylemler);
		header.Resize += delegate
		{
			eylemler.Location = new Point(Math.Max(300, header.ClientSize.Width - eylemler.Width - 20), 26);
		};
		tableLayoutPanel.Controls.Add(header, 0, 0);
		_chartCiro = new ChartControl
		{
			Dock = DockStyle.Fill
		};
		_chartCiro.Titles.Add(new ChartTitle
		{
			Text = "Kategoriye Göre Ciro (₺)"
		});
		_chartCiro.Legend.Visibility = DefaultBoolean.False;
		Series series = new Series("Ciro", ViewType.Bar)
		{
			LabelsVisibility = DefaultBoolean.True
		};
		series.Label.TextPattern = "{V:n2} ₺";
		_chartCiro.Series.Add(series);
		_chartStok = new ChartControl
		{
			Dock = DockStyle.Fill
		};
		_chartStok.Titles.Add(new ChartTitle
		{
			Text = "Kategoriye Göre Stok Dağılımı"
		});
		Series series2 = new Series("Stok", ViewType.Pie);
		series2.Label.TextPattern = "{A}: {V} adet ({VP:P0})";
		_chartStok.Series.Add(series2);
		OptikTema.ApplyChart(_chartCiro);
		OptikTema.ApplyChart(_chartStok);
		Control control = IkiSutunKartOlustur(_chartCiro, _chartStok, new Padding(0, 14, 0, 12));
		tableLayoutPanel.Controls.Add(control, 0, 1);
		_gridKritikStok = new GridControl
		{
			Dock = DockStyle.Fill
		};
		_viewKritikStok = new GridView(_gridKritikStok);
		_gridKritikStok.MainView = _viewKritikStok;
		StitchTemaYonetici.GridStille(_viewKritikStok);
		_viewKritikStok.ViewCaption = "Kritik Stoklar (Eşik ≤ 5 Adet)";
		_viewKritikStok.OptionsView.ShowViewCaption = true;
		_gridSonSatislar = new GridControl
		{
			Dock = DockStyle.Fill
		};
		_viewSonSatislar = new GridView(_gridSonSatislar);
		_gridSonSatislar.MainView = _viewSonSatislar;
		StitchTemaYonetici.GridStille(_viewSonSatislar);
		_viewSonSatislar.ViewCaption = "Son 10 Satış Kaydı";
		_viewSonSatislar.OptionsView.ShowViewCaption = true;
		Control control2 = IkiSutunKartOlustur(_gridKritikStok, _gridSonSatislar, Padding.Empty);
		tableLayoutPanel.Controls.Add(control2, 0, 2);
		base.Controls.Add(tableLayoutPanel);
		StitchTemaYonetici.KontrolleriStille(this);
	}

	private static Control IkiSutunKartOlustur(Control sol, Control sag, Padding margin)
	{
		PanelControl obj = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(12),
			Margin = margin
		};
		StitchTemaYonetici.KartPanelStille(obj);
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Margin = Padding.Empty
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		sol.Margin = new Padding(0, 0, 8, 0);
		sag.Margin = new Padding(8, 0, 0, 0);
		tableLayoutPanel.Controls.Add(sol, 0, 0);
		tableLayoutPanel.Controls.Add(sag, 1, 0);
		obj.Controls.Add(tableLayoutPanel);
		return obj;
	}

	private void VerileriYukle()
	{
		try
		{
			Dictionary<string, decimal> dictionary = _satisServis.KategoriBazliCiroGetir();
			_chartCiro.Series[0].Points.Clear();
			if (dictionary != null)
			{
				foreach (KeyValuePair<string, decimal> item in dictionary)
				{
					_chartCiro.Series[0].Points.Add(new SeriesPoint(OptikTema.DisplayCategory(item.Key), item.Value));
				}
			}
			Dictionary<string, int> dictionary2 = _urunServis.KategoriStokOzetiGetir();
			_chartStok.Series[0].Points.Clear();
			if (dictionary2 != null)
			{
				foreach (KeyValuePair<string, int> item2 in dictionary2)
				{
					_chartStok.Series[0].Points.Add(new SeriesPoint(OptikTema.DisplayCategory(item2.Key), item2.Value));
				}
			}
			List<OptikUrun> source = _urunServis.KritikStokUrunleriGetir();
			_gridKritikStok.DataSource = source.Select((OptikUrun u) => new
			{
				Barkod = u.Barkod,
				Marka = u.Marka,
				ModelAdi = u.ModelAdi,
				KategoriAdi = OptikTema.DisplayCategory(u.KategoriAdi),
				Stok = u.StokAdedi,
				BirimFiyat = OptikTema.FormatMoney(u.BirimFiyat)
			}).ToList();
			var dataSource = (from s in (from s in _satisServis.TumSatislariGetir()
					orderby s.SatisTarihi descending
					select s).Take(10)
				select new
				{
					Tarih = s.SatisTarihi.ToString("dd.MM.yyyy HH:mm"),
					Musteri = (s.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş"),
					Odeme = OptikTema.DisplayPayment(s.OdemeTipi),
					Tutar = OptikTema.FormatMoney(s.ToplamTutar)
				}).ToList();
			_gridSonSatislar.DataSource = dataSource;
			OptikTema.SetColumnCaptions(_viewKritikStok, ("Barkod", "Barkod"), ("Marka", "Marka"), ("ModelAdi", "Model"), ("KategoriAdi", "Kategori"), ("Stok", "Stok Adedi"), ("BirimFiyat", "Birim Fiyat"));
			OptikTema.SetColumnCaptions(_viewSonSatislar, ("Tarih", "Tarih"), ("Musteri", "Müşteri"), ("Odeme", "Ödeme"), ("Tutar", "Toplam"));
			_viewKritikStok.BestFitColumns();
			_viewSonSatislar.BestFitColumns();
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Rapor verileri hazırlanamadı:\n" + ex.Message, "Rapor hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void PdfIndir_Click(object sender, EventArgs e)
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "PDF Dosyası (*.pdf)|*.pdf",
			Title = "Satış ve Operasyon Raporunu PDF Olarak Kaydet",
			FileName = $"OPTIKA_Satis_Raporu_{DateTime.Now:yyyyMMdd}.pdf"
		};
		if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		try
		{
			_gridSonSatislar.ExportToPdf(saveFileDialog.FileName);
			XtraMessageBox.Show(this, "PDF raporu başarıyla oluşturuldu:\n" + saveFileDialog.FileName, "PDF Raporu Hazır", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show(this, "PDF raporu dışa aktarılamadı:\n" + ex.Message, "PDF Hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		_viewKritikStok.BestFitColumns();
		_viewSonSatislar.BestFitColumns();
	}
}
