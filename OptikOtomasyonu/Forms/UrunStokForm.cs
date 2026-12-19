using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms;

public class UrunStokForm : XtraForm
{
	private const int KritikStokEsigi = 5;

	private readonly OptikDbContext _db;

	private readonly UrunYonetimServisi _urunServis;

	private GridControl gcUrunler;

	private GridView gvUrunler;

	private TextEdit _aramaKutusu;

	private LabelControl _kpiCesit;

	private LabelControl _kpiToplamStok;

	private LabelControl _kpiKritik;

	private LabelControl _kpiDeger;

	private LabelControl _bosDurum;

	private List<OptikUrun> _tumUrunler = new List<OptikUrun>();

	private string _aktifKategori = "Tumu";

	private readonly Dictionary<string, SimpleButton> _kategoriButonlari = new Dictionary<string, SimpleButton>();

	public UrunStokForm(OptikDbContext db, UrunYonetimServisi urunServis)
	{
		_db = db ?? throw new ArgumentNullException("db");
		_urunServis = urunServis ?? throw new ArgumentNullException("urunServis");
		InitializeUi();
		VerileriYukle();
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Ürün ve Stok");
		base.Size = new Size(1240, 780);
		MinimumSize = new Size(1040, 640);
		base.StartPosition = FormStartPosition.CenterScreen;
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(22, 18, 22, 20),
			ColumnCount = 1,
			RowCount = 4,
			BackColor = StitchTemaYonetici.TuvalArkaPlan
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 148f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		PanelControl header = StitchTemaYonetici.UstBaslikOlustur("Ürün ve Stok Yönetimi", "Çerçeve, numaralı cam ve güneş gözlüğü envanteri ile kritik stok takibi");
		header.Dock = DockStyle.Fill;
		FlowLayoutPanel ustButonlar = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Anchor = (AnchorStyles.Top | AnchorStyles.Right)
		};
		SimpleButton simpleButton = new SimpleButton
		{
			Text = "PDF / Excel Dışa Aktar",
			Width = 175,
			Height = 38,
			Margin = new Padding(0, 0, 8, 0)
		};
		StitchTemaYonetici.BirincilButonStille(simpleButton);
		simpleButton.Click += DisaAktar_Click;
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
		ustButonlar.Controls.AddRange(new Control[2] { simpleButton, simpleButton2 });
		header.Controls.Add(ustButonlar);
		header.Resize += delegate
		{
			ustButonlar.Location = new Point(Math.Max(300, header.ClientSize.Width - ustButonlar.Width - 20), 26);
		};
		tableLayoutPanel.Controls.Add(header, 0, 0);
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 4,
			RowCount = 1,
			Padding = new Padding(0, 12, 0, 12),
			BackColor = StitchTemaYonetici.TuvalArkaPlan
		};
		for (int num = 0; num < 4; num++)
		{
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
		}
		tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		KpiEkle(tableLayoutPanel2, 0, "Ürün Çeşidi", "0", "KATALOG", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _kpiCesit);
		KpiEkle(tableLayoutPanel2, 1, "Toplam Stok", "0", "ADET", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _kpiToplamStok);
		KpiEkle(tableLayoutPanel2, 2, "Kritik Stok", "0", $"EŞİK ≤ {5}", StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, out _kpiKritik);
		KpiEkle(tableLayoutPanel2, 3, "Envanter Değeri", "₺0,00", "KDV HARİÇ", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out _kpiDeger);
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
		PanelControl panelControl = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(12, 10, 12, 10),
			Margin = new Padding(0, 0, 0, 10)
		};
		StitchTemaYonetici.KartPanelStille(panelControl);
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Left,
			AutoSize = true,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		SimpleButton simpleButton3 = new SimpleButton
		{
			Text = "+ Çerçeve",
			Width = 104,
			Height = 34,
			Margin = new Padding(0, 0, 8, 0)
		};
		SimpleButton simpleButton4 = new SimpleButton
		{
			Text = "+ Cam",
			Width = 90,
			Height = 34,
			Margin = new Padding(0, 0, 8, 0)
		};
		SimpleButton simpleButton5 = new SimpleButton
		{
			Text = "+ Güneş Gözlüğü",
			Width = 136,
			Height = 34,
			Margin = new Padding(0, 0, 12, 0)
		};
		SimpleButton simpleButton6 = new SimpleButton
		{
			Text = "Stok Güncelle",
			Width = 118,
			Height = 34,
			Margin = new Padding(0, 0, 8, 0)
		};
		SimpleButton simpleButton7 = new SimpleButton
		{
			Text = "Seçileni Sil",
			Width = 102,
			Height = 34,
			Margin = Padding.Empty
		};
		StitchTemaYonetici.BirincilButonStille(simpleButton3);
		StitchTemaYonetici.BirincilButonStille(simpleButton4);
		StitchTemaYonetici.BirincilButonStille(simpleButton5);
		StitchTemaYonetici.IkincilButonStille(simpleButton6);
		StitchTemaYonetici.TehlikeButonStille(simpleButton7);
		simpleButton3.Click += async delegate
		{
			await UrunEkleAsync("Cerceve");
		};
		simpleButton4.Click += async delegate
		{
			await UrunEkleAsync("Cam");
		};
		simpleButton5.Click += async delegate
		{
			await UrunEkleAsync("Gunes");
		};
		simpleButton6.Click += async delegate
		{
			await StokGuncelleAsync();
		};
		simpleButton7.Click += async delegate
		{
			await UrunSilAsync();
		};
		flowLayoutPanel.Controls.AddRange(new Control[5] { simpleButton3, simpleButton4, simpleButton5, simpleButton6, simpleButton7 });
		panelControl.Controls.Add(flowLayoutPanel);
		tableLayoutPanel.Controls.Add(panelControl, 0, 2);
		PanelControl panelControl2 = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(16, 14, 16, 14)
		};
		StitchTemaYonetici.KartPanelStille(panelControl2);
		TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 42,
			ColumnCount = 2,
			RowCount = 1,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Padding = new Padding(0, 0, 0, 8)
		};
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		_aramaKutusu = new TextEdit
		{
			Dock = DockStyle.Fill
		};
		_aramaKutusu.Properties.NullValuePrompt = "Barkod, marka, model veya teknik detay ile ara…";
		_aramaKutusu.Properties.NullValuePromptShowForEmptyValue = true;
		_aramaKutusu.Properties.BorderStyle = BorderStyles.Simple;
		_aramaKutusu.Properties.Appearance.BorderColor = StitchTemaYonetici.KenarlikGri;
		_aramaKutusu.EditValueChanged += delegate
		{
			TabloyuFiltrele();
		};
		FlowLayoutPanel flowLayoutPanel2 = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Padding = new Padding(10, 0, 0, 0)
		};
		KategoriFiltreEkle(flowLayoutPanel2, "Tumu", "Tümü");
		KategoriFiltreEkle(flowLayoutPanel2, "Cerceve", "Çerçeve");
		KategoriFiltreEkle(flowLayoutPanel2, "Gozluk Cami", "Cam");
		KategoriFiltreEkle(flowLayoutPanel2, "Gunes Gozlugu", "Güneş Gözlüğü");
		tableLayoutPanel3.Controls.Add(_aramaKutusu, 0, 0);
		tableLayoutPanel3.Controls.Add(flowLayoutPanel2, 1, 0);
		gcUrunler = new GridControl
		{
			Dock = DockStyle.Fill
		};
		gvUrunler = new GridView(gcUrunler);
		gcUrunler.MainView = gvUrunler;
		StitchTemaYonetici.GridStille(gvUrunler);
		gvUrunler.OptionsView.ColumnAutoWidth = false;
		gvUrunler.OptionsView.ShowFooter = true;
		gvUrunler.RowStyle += delegate(object _, RowStyleEventArgs e)
		{
			if (e.RowHandle >= 0)
			{
				object rowCellValue = gvUrunler.GetRowCellValue(e.RowHandle, "Stok");
				if (rowCellValue != null && int.TryParse(rowCellValue.ToString(), out var result) && result <= 5)
				{
					e.Appearance.BackColor = StitchTemaYonetici.KirmiziKritikBg;
					e.Appearance.ForeColor = StitchTemaYonetici.KirmiziKritikYazi;
					e.HighPriority = true;
				}
			}
		};
		Panel gridHost = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		_bosDurum = StitchTemaYonetici.BosDurumOlustur("Bu filtreye uygun ürün bulunamadı. Arama metnini veya kategori filtresini değiştirin.");
		gridHost.Controls.Add(gcUrunler);
		gridHost.Controls.Add(_bosDurum);
		panelControl2.Controls.Add(gridHost);
		panelControl2.Controls.Add(tableLayoutPanel3);
		tableLayoutPanel.Controls.Add(panelControl2, 0, 3);
		base.Controls.Add(tableLayoutPanel);
		StitchTemaYonetici.KontrolleriStille(this);
		KategoriButonlariniGuncelle();
	}

	private void KategoriFiltreEkle(FlowLayoutPanel panel, string anahtar, string etiket)
	{
		SimpleButton simpleButton = new SimpleButton
		{
			Text = etiket,
			Height = 30,
			AutoWidthInLayoutControl = true,
			Width = ((etiket.Length > 10) ? 116 : 80),
			Margin = new Padding(4, 0, 0, 0)
		};
		simpleButton.Click += delegate
		{
			_aktifKategori = anahtar;
			KategoriButonlariniGuncelle();
			TabloyuFiltrele();
		};
		panel.Controls.Add(simpleButton);
		_kategoriButonlari[anahtar] = simpleButton;
	}

	private void KategoriButonlariniGuncelle()
	{
		foreach (KeyValuePair<string, SimpleButton> item in _kategoriButonlari)
		{
			if (item.Key == _aktifKategori)
			{
				StitchTemaYonetici.BirincilButonStille(item.Value);
			}
			else
			{
				StitchTemaYonetici.IkincilButonStille(item.Value);
			}
		}
	}

	private static void KpiEkle(TableLayoutPanel panel, int col, string baslik, string deger, string rozet, Color rozetBg, Color rozetYazi, out LabelControl degerLabel)
	{
		PanelControl panelControl = StitchTemaYonetici.KpiKartiOlustur(baslik, deger, rozet, rozetBg, rozetYazi, out degerLabel);
		panelControl.Dock = DockStyle.Fill;
		panelControl.Margin = new Padding((col != 0) ? 7 : 0, 0, (col != 3) ? 7 : 0, 0);
		panel.Controls.Add(panelControl, col, 0);
	}

	private void VerileriYukle()
	{
		try
		{
			_tumUrunler = _urunServis.TumUrunleriGetir() ?? new List<OptikUrun>();
			_kpiCesit.Text = _tumUrunler.Count.ToString();
			_kpiToplamStok.Text = _tumUrunler.Sum((OptikUrun u) => u.StokAdedi).ToString();
			_kpiKritik.Text = _tumUrunler.Count((OptikUrun u) => u.StokAdedi <= 5).ToString();
			_kpiDeger.Text = OptikTema.FormatMoney(_tumUrunler.Sum((OptikUrun u) => u.BirimFiyat * (decimal)u.StokAdedi));
			TabloyuFiltrele();
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Ürün listesi yüklenemedi: " + ex.Message, "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void TabloyuFiltrele()
	{
		string arama = _aramaKutusu.Text?.Trim() ?? string.Empty;
		var dataSource = (from u in _tumUrunler
			where _aktifKategori == "Tumu" || string.Equals(u.KategoriAdi, _aktifKategori, StringComparison.OrdinalIgnoreCase)
			where string.IsNullOrEmpty(arama) || u.Barkod.Contains(arama, StringComparison.CurrentCultureIgnoreCase) || u.Marka.Contains(arama, StringComparison.CurrentCultureIgnoreCase) || u.ModelAdi.Contains(arama, StringComparison.CurrentCultureIgnoreCase) || OptikTema.ProductDetails(u).Contains(arama, StringComparison.CurrentCultureIgnoreCase)
			select new
			{
				Id = u.Id,
				Barkod = u.Barkod,
				Kategori = OptikTema.DisplayCategory(u.KategoriAdi),
				Marka = u.Marka,
				Model = u.ModelAdi,
				Stok = u.StokAdedi,
				BirimFiyat = OptikTema.FormatMoney(u.BirimFiyat),
				KdvDahilFiyat = OptikTema.FormatMoney(u.KdvDahilFiyatHesapla()),
				TeknikDetaylar = OptikTema.ProductDetails(u),
				Tarih = u.OlusturmaTarihi.ToString("dd.MM.yyyy")
			}).ToList();
		gcUrunler.DataSource = dataSource;
		OptikTema.SetColumnCaptions(gvUrunler, ("Barkod", "Barkod"), ("Kategori", "Kategori"), ("Marka", "Marka"), ("Model", "Model"), ("Stok", "Stok Adedi"), ("BirimFiyat", "Birim Fiyat"), ("KdvDahilFiyat", "KDV Dahil Fiyat"), ("TeknikDetaylar", "Teknik Detaylar"), ("Tarih", "Eklenme Tarihi"));
		if (gvUrunler.Columns["Id"] != null)
		{
			gvUrunler.Columns["Id"].Visible = false;
		}
		gvUrunler.OptionsView.RowAutoHeight = true;
		gvUrunler.Appearance.Row.TextOptions.WordWrap = WordWrap.Wrap;
		gvUrunler.Appearance.Row.Options.UseTextOptions = true;
		gvUrunler.BestFitColumns();
		if (gvUrunler.Columns["Barkod"] != null) gvUrunler.Columns["Barkod"].Width = 110;
		if (gvUrunler.Columns["Kategori"] != null) gvUrunler.Columns["Kategori"].Width = 120;
		if (gvUrunler.Columns["Marka"] != null) gvUrunler.Columns["Marka"].Width = 110;
		if (gvUrunler.Columns["Model"] != null) gvUrunler.Columns["Model"].Width = 150;
		if (gvUrunler.Columns["Stok"] != null) gvUrunler.Columns["Stok"].Width = 82;
		if (gvUrunler.Columns["BirimFiyat"] != null) gvUrunler.Columns["BirimFiyat"].Width = 112;
		if (gvUrunler.Columns["KdvDahilFiyat"] != null) gvUrunler.Columns["KdvDahilFiyat"].Width = 125;
		if (gvUrunler.Columns["TeknikDetaylar"] != null) gvUrunler.Columns["TeknikDetaylar"].Width = 250;
		if (gvUrunler.Columns["Tarih"] != null) gvUrunler.Columns["Tarih"].Width = 105;
		if (gvUrunler.Columns["Stok"] != null)
		{
			gvUrunler.Columns["Stok"].Summary.Clear();
			gvUrunler.Columns["Stok"].Summary.Add(SummaryItemType.Sum, "Stok", "Toplam stok: {0:N0}");
		}
		if (_bosDurum != null)
		{
			_bosDurum.Visible = dataSource.Count == 0;
			if (_bosDurum.Visible) _bosDurum.BringToFront();
		}
	}

	private async Task UrunEkleAsync(string tip)
	{
		try
		{
			string text = XtraInputBox.Show("Ürün barkodunu girin:", "Yeni ürün", "BRK-" + Guid.NewGuid().ToString().Substring(0, 5)
				.ToUpper());
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			string text2 = XtraInputBox.Show("Markayı girin:", "Yeni ürün", "Ray-Ban");
			if (string.IsNullOrWhiteSpace(text2))
			{
				return;
			}
			string text3 = XtraInputBox.Show("Modeli girin:", "Yeni ürün", "Aviator");
			if (string.IsNullOrWhiteSpace(text3))
			{
				return;
			}
			string text4 = XtraInputBox.Show("Birim fiyat (₺):", "Yeni ürün", "1500");
			if (text4 == null)
			{
				return;
			}
			if (!decimal.TryParse(text4, out var result) || result < 0m)
			{
				throw new GecersizVeriException("Sıfır veya daha yüksek geçerli bir fiyat girin.");
			}
			string text5 = XtraInputBox.Show("Başlangıç stok adedi:", "Yeni ürün", "10");
			if (text5 == null)
			{
				return;
			}
			if (!int.TryParse(text5, out var result2) || result2 < 0)
			{
				throw new GecersizVeriException("Sıfır veya daha yüksek geçerli bir stok adedi girin.");
			}
			OptikUrun optikUrun = tip switch
			{
				"Cerceve" => new CerceveUrunu
				{
					Barkod = text.Trim(),
					Marka = text2.Trim(),
					ModelAdi = text3.Trim(),
					BirimFiyat = result,
					StokAdedi = result2,
					MalzemeTipi = "Asetat",
					YuzTipiUyumu = "Oval",
					EkartmanOlcusu = 54
				}, 
				"Cam" => new GozlukCamiUrunu
				{
					Barkod = text.Trim(),
					Marka = text2.Trim(),
					ModelAdi = text3.Trim(),
					BirimFiyat = result,
					StokAdedi = result2,
					CamIndeksi = 1.61,
					MaviIsikFiltreli = true,
					AntirefleKaplama = true
				}, 
				"Gunes" => new GunesGozluguUrunu
				{
					Barkod = text.Trim(),
					Marka = text2.Trim(),
					ModelAdi = text3.Trim(),
					BirimFiyat = result,
					StokAdedi = result2,
					PolarizeMi = true,
					UvKorumaSeviyesi = "UV400"
				}, 
				_ => null, 
			};
			if (optikUrun != null)
			{
				_urunServis.UrunEkle(optikUrun);
				VerileriYukle();
				XtraMessageBox.Show(tip switch
				{
					"Cerceve" => "Çerçeve", 
					"Cam" => "Cam", 
					"Gunes" => "Güneş gözlüğü", 
					_ => "Ürün", 
				} + " başarıyla eklendi.", "Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Ürün eklenemedi: " + ex.Message, "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		await Task.CompletedTask;
	}

	private async Task StokGuncelleAsync()
	{
		if (gvUrunler.GetFocusedRow() == null)
		{
			return;
		}
		try
		{
			int num = (int)gvUrunler.GetFocusedRowCellValue("Id");
			OptikUrun optikUrun = _db.Urunler.Find(num);
			if (optikUrun != null)
			{
				string text = XtraInputBox.Show(optikUrun.Marka + " " + optikUrun.ModelAdi + " için yeni stok adedi:", "Stok güncelle", optikUrun.StokAdedi.ToString());
				if (text == null)
				{
					return;
				}
				if (!int.TryParse(text, out var result) || result < 0)
				{
					throw new GecersizVeriException("Sıfır veya daha yüksek bir stok adedi girin.");
				}
				optikUrun.StokAdedi = result;
				_urunServis.UrunGuncelle(optikUrun);
				VerileriYukle();
			}
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Stok güncellenemedi: " + ex.Message, "Güncelleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		await Task.CompletedTask;
	}

	private async Task UrunSilAsync()
	{
		if (gvUrunler.GetFocusedRow() == null)
		{
			return;
		}
		int id = (int)gvUrunler.GetFocusedRowCellValue("Id");
		string text = gvUrunler.GetFocusedRowCellValue("Marka")?.ToString() ?? string.Empty;
		string text2 = gvUrunler.GetFocusedRowCellValue("Model")?.ToString() ?? string.Empty;
		if (XtraMessageBox.Show(text + " " + text2 + " stoktan silinsin mi?", "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			try
			{
				_urunServis.UrunSil(id);
				VerileriYukle();
				XtraMessageBox.Show("Ürün stoktan silindi.", "Silindi", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				XtraMessageBox.Show("Ürün silinemedi: " + ex.Message, "Silme hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		await Task.CompletedTask;
	}

	private void DisaAktar_Click(object sender, EventArgs e)
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "PDF dosyası|*.pdf|Excel dosyası|*.xlsx",
			Title = "Ürün ve stok raporunu dışa aktar",
			FileName = $"OPTIKA_Stok_Raporu_{DateTime.Now:yyyyMMdd}.pdf"
		};
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			if (saveFileDialog.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
			{
				gcUrunler.ExportToXlsx(saveFileDialog.FileName);
			}
			else
			{
				gcUrunler.ExportToPdf(saveFileDialog.FileName);
			}
			XtraMessageBox.Show("Ürün raporu başarıyla dışa aktarıldı.", "Dışa aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Dışa aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}
}
