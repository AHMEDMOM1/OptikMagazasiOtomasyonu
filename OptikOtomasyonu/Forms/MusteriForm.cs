using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.UI;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms;

public class MusteriForm : XtraForm
{
	private readonly OptikDbContext _db;

	private readonly GridControl _grid = new GridControl();

	private readonly GridView _view = new GridView();

	private readonly TextEdit _arama = new TextEdit();

	private readonly TextEdit _tc = new TextEdit();

	private readonly TextEdit _adSoyad = new TextEdit();

	private readonly TextEdit _telefon = new TextEdit();

	private readonly TextEdit _eposta = new TextEdit();

	private readonly ComboBoxEdit _yuzSekli = new ComboBoxEdit();

	private LabelControl _toplamDeger;

	private LabelControl _receteliDeger;

	private LabelControl _buAyDeger;

	private LabelControl _siparisDeger;

	private LabelControl _bosDurum;

	private List<Musteri> _musteriler = new List<Musteri>();

	public MusteriForm(OptikDbContext db)
	{
		_db = db ?? throw new ArgumentNullException("db");
		InitializeUi();
		Yukle();
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Müşteriler");
		MinimumSize = new Size(1000, 680);
		base.Size = new Size(1280, 820);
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
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 148f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		PanelControl header = StitchTemaYonetici.UstBaslikOlustur("Müşteriler", "Müşteri kayıtlarını, yüz tiplerini ve optik geçmişini yönetin");
		header.Dock = DockStyle.Fill;
		_arama.Properties.NullValuePrompt = "Müşteri adı, telefon veya T.C. kimlik no ile ara…";
		_arama.Properties.NullValuePromptShowForEmptyValue = true;
		_arama.Properties.BorderStyle = BorderStyles.Simple;
		_arama.Properties.Appearance.BorderColor = StitchTemaYonetici.KenarlikGri;
		_arama.Size = new Size(320, 34);
		_arama.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		_arama.EditValueChanged += delegate
		{
			GridFiltrele();
		};
		header.Controls.Add(_arama);
		header.Resize += delegate
		{
			_arama.Location = new Point(Math.Max(260, header.ClientSize.Width - _arama.Width - 20), 28);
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
		KpiEkle(tableLayoutPanel2, 0, "Toplam Müşteri", "0", "KAYITLI", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _toplamDeger);
		KpiEkle(tableLayoutPanel2, 1, "Reçeteli Müşteri", "0", "OPTİK GEÇMİŞ", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _receteliDeger);
		KpiEkle(tableLayoutPanel2, 2, "Bu Ay Yeni", "0", "YENİ KAYIT", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out _buAyDeger);
		KpiEkle(tableLayoutPanel2, 3, "Toplam Sipariş", "0", "SATIŞ ADEDİ", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _siparisDeger);
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
		PanelControl panelControl = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(16, 12, 16, 12),
			Margin = new Padding(0, 0, 0, 12)
		};
		StitchTemaYonetici.KartPanelStille(panelControl);
		TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 64,
			ColumnCount = 5,
			RowCount = 1,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18f));
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18f));
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		_tc.Properties.MaxLength = 11;
		ComboBoxItemCollection items = _yuzSekli.Properties.Items;
		object[] items2 = new string[5] { "Oval", "Yuvarlak", "Kare", "Kalp", "Uzun" };
		items.AddRange(items2);
		_yuzSekli.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
		_yuzSekli.SelectedIndex = 0;
		tableLayoutPanel3.Controls.Add(AlanOlustur("T.C. Kimlik No *", _tc), 0, 0);
		tableLayoutPanel3.Controls.Add(AlanOlustur("Ad Soyad *", _adSoyad), 1, 0);
		tableLayoutPanel3.Controls.Add(AlanOlustur("Telefon *", _telefon), 2, 0);
		tableLayoutPanel3.Controls.Add(AlanOlustur("E-posta", _eposta), 3, 0);
		tableLayoutPanel3.Controls.Add(AlanOlustur("Yüz Şekli", _yuzSekli), 4, 0);
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Bottom,
			Height = 42,
			FlowDirection = FlowDirection.RightToLeft,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Padding = new Padding(0, 4, 0, 0)
		};
		SimpleButton simpleButton = new SimpleButton
		{
			Text = "Sil",
			Width = 94,
			Height = 36,
			Margin = new Padding(8, 0, 0, 0)
		};
		SimpleButton simpleButton2 = new SimpleButton
		{
			Text = "Güncelle",
			Width = 108,
			Height = 36,
			Margin = new Padding(8, 0, 0, 0)
		};
		SimpleButton simpleButton3 = new SimpleButton
		{
			Text = "+ Yeni Ekle",
			Width = 116,
			Height = 36,
			Margin = new Padding(8, 0, 0, 0)
		};
		SimpleButton simpleButton4 = new SimpleButton
		{
			Text = "Temizle",
			Width = 94,
			Height = 36,
			Margin = Padding.Empty
		};
		StitchTemaYonetici.TehlikeButonStille(simpleButton);
		StitchTemaYonetici.IkincilButonStille(simpleButton2);
		StitchTemaYonetici.BirincilButonStille(simpleButton3);
		StitchTemaYonetici.IkincilButonStille(simpleButton4);
		simpleButton.Click += delegate
		{
			Sil();
		};
		simpleButton2.Click += delegate
		{
			Guncelle();
		};
		simpleButton3.Click += delegate
		{
			Ekle();
		};
		simpleButton4.Click += delegate
		{
			FormuTemizle();
		};
		flowLayoutPanel.Controls.AddRange(new Control[4] { simpleButton, simpleButton2, simpleButton3, simpleButton4 });
		panelControl.Controls.Add(tableLayoutPanel3);
		panelControl.Controls.Add(flowLayoutPanel);
		tableLayoutPanel.Controls.Add(panelControl, 0, 2);
		PanelControl panelControl2 = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(14)
		};
		StitchTemaYonetici.KartPanelStille(panelControl2);
		_grid.Dock = DockStyle.Fill;
		_grid.MainView = _view;
		_grid.ViewCollection.Add(_view);
		StitchTemaYonetici.GridStille(_view);
		_view.OptionsView.ColumnAutoWidth = false;
		_view.FocusedRowChanged += delegate
		{
			SeciliKaydiFormaYukle();
		};
		Panel gridHost = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		_bosDurum = StitchTemaYonetici.BosDurumOlustur("Henüz müşteri kaydı yok veya aramanızla eşleşen kayıt bulunamadı.");
		gridHost.Controls.Add(_grid);
		gridHost.Controls.Add(_bosDurum);
		panelControl2.Controls.Add(gridHost);
		tableLayoutPanel.Controls.Add(panelControl2, 0, 3);
		base.Controls.Add(tableLayoutPanel);
		StitchTemaYonetici.KontrolleriStille(this);
	}

	private static void KpiEkle(TableLayoutPanel panel, int col, string baslik, string deger, string rozet, Color rozetBg, Color rozetYazi, out LabelControl degerLabel)
	{
		PanelControl panelControl = StitchTemaYonetici.KpiKartiOlustur(baslik, deger, rozet, rozetBg, rozetYazi, out degerLabel);
		panelControl.Dock = DockStyle.Fill;
		panelControl.Margin = new Padding((col != 0) ? 7 : 0, 0, (col != 3) ? 7 : 0, 0);
		panel.Controls.Add(panelControl, col, 0);
	}

	private static Control AlanOlustur(string baslik, Control editor)
	{
		Panel obj = new Panel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(0, 0, 10, 0),
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		editor.Dock = DockStyle.Top;
		LabelControl labelControl = new LabelControl
		{
			Text = baslik,
			Dock = DockStyle.Top,
			Height = 22,
			AutoSizeMode = LabelAutoSizeMode.None
		};
		labelControl.Appearance.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
		labelControl.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
		labelControl.Appearance.Options.UseFont = true;
		labelControl.Appearance.Options.UseForeColor = true;
		obj.Controls.Add(editor);
		obj.Controls.Add(labelControl);
		return obj;
	}

	private void Yukle()
	{
		try
		{
			_musteriler = (from m in _db.Musteriler.AsNoTracking().Include((Musteri m) => m.Receteler).Include((Musteri m) => m.Satislar)
				orderby m.AdSoyad
				select m).ToList();
			_toplamDeger.Text = _musteriler.Count.ToString();
			_receteliDeger.Text = _musteriler.Count((Musteri m) => m.Receteler?.Any() ?? false).ToString();
			_buAyDeger.Text = _musteriler.Count((Musteri m) => m.OlusturmaTarihi.Year == DateTime.Today.Year && m.OlusturmaTarihi.Month == DateTime.Today.Month).ToString();
			_siparisDeger.Text = _musteriler.Sum((Musteri m) => m.Satislar?.Count ?? 0).ToString();
			GridFiltrele();
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show(this, "Müşteriler yüklenemedi: " + ex.Message, "Veri Hatası");
		}
	}

	private void GridFiltrele()
	{
		string arama = _arama.Text?.Trim() ?? string.Empty;
		var dataSource = (from m in _musteriler
			where string.IsNullOrEmpty(arama) || (m.AdSoyad ?? string.Empty).Contains(arama, StringComparison.CurrentCultureIgnoreCase) || (m.Telefon ?? string.Empty).Contains(arama, StringComparison.CurrentCultureIgnoreCase) || (m.TcKimlikNo ?? string.Empty).Contains(arama, StringComparison.CurrentCultureIgnoreCase)
			select new
			{
				Id = m.Id,
				TcKimlikNo = m.TcKimlikNo,
				AdSoyad = m.AdSoyad,
				Telefon = m.Telefon,
				Eposta = m.Eposta,
				YuzSekli = OptikTema.DisplayFaceShape(m.YuzSekli),
				ReceteSayisi = (m.Receteler?.Count ?? 0),
				SiparisSayisi = (m.Satislar?.Count ?? 0)
			}).ToList();
		_grid.DataSource = dataSource;
		OptikTema.SetColumnCaptions(_view, ("TcKimlikNo", "T.C. Kimlik No"), ("AdSoyad", "Ad Soyad"), ("Telefon", "Telefon"), ("Eposta", "E-posta"), ("YuzSekli", "Yüz Şekli"), ("ReceteSayisi", "Reçete Sayısı"), ("SiparisSayisi", "Sipariş Sayısı"));
		if (_view.Columns["Id"] != null)
		{
			_view.Columns["Id"].Visible = false;
		}
		_view.BestFitColumns();
		if (_view.Columns["TcKimlikNo"] != null) _view.Columns["TcKimlikNo"].Width = 125;
		if (_view.Columns["AdSoyad"] != null) _view.Columns["AdSoyad"].Width = 170;
		if (_view.Columns["Telefon"] != null) _view.Columns["Telefon"].Width = 120;
		if (_view.Columns["Eposta"] != null) _view.Columns["Eposta"].Width = 190;
		if (_view.Columns["YuzSekli"] != null) _view.Columns["YuzSekli"].Width = 100;
		if (_view.Columns["ReceteSayisi"] != null) _view.Columns["ReceteSayisi"].Width = 105;
		if (_view.Columns["SiparisSayisi"] != null) _view.Columns["SiparisSayisi"].Width = 105;
		if (_bosDurum != null)
		{
			_bosDurum.Visible = dataSource.Count == 0;
			if (_bosDurum.Visible) _bosDurum.BringToFront();
		}
	}

	private void Ekle()
	{
		try
		{
			if (FormGecerli())
			{
				string tc = _tc.Text.Trim();
				if (_db.Musteriler.Any((Musteri m) => m.TcKimlikNo == tc))
				{
					XtraMessageBox.Show(this, "Bu T.C. Kimlik Numarası zaten kayıtlı.", "Mükerrer Kayıt");
					return;
				}
				_db.Musteriler.Add(new Musteri
				{
					TcKimlikNo = tc,
					AdSoyad = _adSoyad.Text.Trim(),
					Telefon = _telefon.Text.Trim(),
					Eposta = _eposta.Text.Trim(),
					YuzSekli = OptikTema.StoredFaceShape(_yuzSekli.Text)
				});
				_db.SaveChanges();
				FormuTemizle();
				Yukle();
			}
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show(this, "Müşteri eklenemedi: " + ex.Message, "Kayıt Hatası");
		}
	}

	private void Guncelle()
	{
		try
		{
			if (!FormGecerli() || !SeciliId(out var id))
			{
				return;
			}
			string tc = _tc.Text.Trim();
			if (_db.Musteriler.Any((Musteri m) => m.TcKimlikNo == tc && m.Id != id))
			{
				XtraMessageBox.Show(this, "Bu T.C. Kimlik Numarası başka bir müşteriye ait.", "Mükerrer Kayıt");
				return;
			}
			Musteri musteri = _db.Musteriler.Find(id);
			if (musteri == null)
			{
				XtraMessageBox.Show(this, "Güncellenecek müşteri bulunamadı.", "Kayıt Bulunamadı");
				return;
			}
			musteri.TcKimlikNo = tc;
			musteri.AdSoyad = _adSoyad.Text.Trim();
			musteri.Telefon = _telefon.Text.Trim();
			musteri.Eposta = _eposta.Text.Trim();
			musteri.YuzSekli = OptikTema.StoredFaceShape(_yuzSekli.Text);
			_db.SaveChanges();
			Yukle();
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show(this, "Müşteri güncellenemedi: " + ex.Message, "Kayıt Hatası");
		}
	}

	private void Sil()
	{
		try
		{
			if (!SeciliId(out var id))
			{
				return;
			}
			if (_db.Satislar.Any((SatisKaydi s) => s.MusteriId == id))
			{
				XtraMessageBox.Show(this, "Satış geçmişi bulunan bir müşteri silinemez.", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			else if (XtraMessageBox.Show(this, "Seçili müşteri ve bağlı reçeteleri silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				Musteri musteri = _db.Musteriler.Find(id);
				if (musteri == null)
				{
					XtraMessageBox.Show(this, "Silinecek müşteri bulunamadı.", "Kayıt Bulunamadı");
					return;
				}
				_db.Musteriler.Remove(musteri);
				_db.SaveChanges();
				FormuTemizle();
				Yukle();
			}
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show(this, "Müşteri silinemedi. İlişkili kayıtları kontrol edin: " + ex.Message, "Silme Hatası");
		}
	}

	private bool FormGecerli()
	{
		string text = _tc.Text?.Trim() ?? string.Empty;
		if (text.Length != 11 || !text.All(char.IsDigit))
		{
			XtraMessageBox.Show(this, "T.C. Kimlik No 11 rakamdan oluşmalıdır.", "Eksik veya Hatalı Bilgi");
			_tc.Focus();
			return false;
		}
		if (string.IsNullOrWhiteSpace(_adSoyad.Text))
		{
			XtraMessageBox.Show(this, "Ad Soyad alanı zorunludur.", "Eksik Bilgi");
			_adSoyad.Focus();
			return false;
		}
		if (string.IsNullOrWhiteSpace(_telefon.Text))
		{
			XtraMessageBox.Show(this, "Telefon alanı zorunludur.", "Eksik Bilgi");
			_telefon.Focus();
			return false;
		}
		return true;
	}

	private bool SeciliId(out int id)
	{
		id = 0;
		object focusedRowCellValue = _view.GetFocusedRowCellValue("Id");
		if (focusedRowCellValue == null || focusedRowCellValue == DBNull.Value || !int.TryParse(focusedRowCellValue.ToString(), out id))
		{
			XtraMessageBox.Show(this, "Önce listeden bir müşteri seçin.", "Seçim Gerekli");
			return false;
		}
		return true;
	}

	private void SeciliKaydiFormaYukle()
	{
		object focusedRowCellValue = _view.GetFocusedRowCellValue("Id");
		if (focusedRowCellValue != null && focusedRowCellValue != DBNull.Value && int.TryParse(focusedRowCellValue.ToString(), out var id))
		{
			Musteri musteri = _musteriler.FirstOrDefault((Musteri m) => m.Id == id);
			if (musteri != null)
			{
				_tc.Text = musteri.TcKimlikNo;
				_adSoyad.Text = musteri.AdSoyad;
				_telefon.Text = musteri.Telefon;
				_eposta.Text = musteri.Eposta;
				_yuzSekli.Text = OptikTema.DisplayFaceShape(musteri.YuzSekli);
			}
		}
	}

	private void FormuTemizle()
	{
		_tc.Text = string.Empty;
		_adSoyad.Text = string.Empty;
		_telefon.Text = string.Empty;
		_eposta.Text = string.Empty;
		_yuzSekli.SelectedIndex = 0;
	}
}
