using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms;

public class SatisForm : XtraForm
{
	public sealed class SepetSatiri
	{
		public int UrunId { get; set; }

		public string UrunAdi { get; set; } = string.Empty;

		public int Adet { get; set; }

		public decimal IndirimYuzdesi { get; set; }

		public decimal AraToplam { get; set; }

		public decimal Toplam { get; set; }
	}

	private readonly OptikDbContext _db;

	private readonly SatisServisi _satisServis;

	private readonly BindingList<SepetSatiri> _sepet = new BindingList<SepetSatiri>();

	private readonly CultureInfo _kultur = CultureInfo.GetCultureInfo("tr-TR");

	private readonly LookUpEdit _musteri = new LookUpEdit();

	private readonly LookUpEdit _recete = new LookUpEdit();

	private readonly LookUpEdit _urun = new LookUpEdit();

	private readonly SpinEdit _adet = new SpinEdit();

	private readonly SpinEdit _indirim = new SpinEdit();

	private readonly ComboBoxEdit _odeme = new ComboBoxEdit();

	private readonly GridControl _grid = new GridControl();

	private readonly GridView _view = new GridView();

	private readonly LabelControl _araToplam = new LabelControl();

	private readonly LabelControl _genelToplam = new LabelControl();

	private readonly LabelControl _sepetBilgi = new LabelControl();

	private LabelControl _sepetBosDurum;

	private readonly SimpleButton _tamamla = new SimpleButton();

	private List<OptikUrun> _urunler = new List<OptikUrun>();

	private bool _islemSuruyor;

	public SatisForm(OptikDbContext db, SatisServisi satisServis)
	{
		_db = db ?? throw new ArgumentNullException("db");
		_satisServis = satisServis ?? throw new ArgumentNullException("satisServis");
		InitializeUi();
		base.Shown += delegate
		{
			GuvenliCalistir(VerileriYukle);
		};
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Satış ve Kasa");
		MinimumSize = new Size(1080, 720);
		base.Size = new Size(1280, 800);
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(24),
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			ColumnCount = 1,
			RowCount = 2
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		PanelControl panelControl = StitchTemaYonetici.UstBaslikOlustur("Satış ve Kasa", "Yeni satış oluşturun, sepeti kontrol edin ve ödemeyi tamamlayın.");
		panelControl.Dock = DockStyle.Fill;
		tableLayoutPanel.Controls.Add(panelControl, 0, 0);
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Margin = Padding.Empty,
			ColumnCount = 2,
			RowCount = 1
		};
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
		tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
		base.Controls.Add(tableLayoutPanel);
		PanelControl panelControl2 = KartOlustur();
		panelControl2.Margin = new Padding(0, 16, 12, 0);
		PanelControl panelControl3 = KartOlustur();
		panelControl3.Margin = new Padding(12, 16, 0, 0);
		tableLayoutPanel2.Controls.Add(panelControl2, 0, 0);
		tableLayoutPanel2.Controls.Add(panelControl3, 1, 0);
		TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 1,
			RowCount = 5
		};
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		int[] array = new int[3] { 80, 80, 54 };
		foreach (int num in array)
		{
			tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, num));
		}
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
		panelControl2.Controls.Add(tableLayoutPanel3);
		TableLayoutPanel tableLayoutPanel4 = SatirOlustur(46f, 34f, 20f);
		LookupHazirla(_musteri, "Müşteri seçin");
		LookupHazirla(_recete, "Reçetesiz satış");
		_recete.Enabled = false;
		_recete.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear));
		_recete.ButtonClick += delegate(object _, ButtonPressedEventArgs e)
		{
			if (e.Button.Kind == ButtonPredefines.Clear)
			{
				_recete.EditValue = null;
			}
		};
		_musteri.EditValueChanged += delegate
		{
			GuvenliCalistir(ReceteleriYukle);
		};
		tableLayoutPanel4.Controls.Add(AlanOlustur("Müşteri *", _musteri), 0, 0);
		tableLayoutPanel4.Controls.Add(AlanOlustur("Reçete • isteğe bağlı", _recete), 1, 0);
		SimpleButton hizliMusteri = new SimpleButton
		{
			Text = "+ Müşteri",
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 20, 0, 8)
		};
		StitchTemaYonetici.IkincilButonStille(hizliMusteri);
		hizliMusteri.Click += delegate
		{
			GuvenliCalistir(HizliMusteriEkle);
		};
		tableLayoutPanel4.Controls.Add(hizliMusteri, 2, 0);
		tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 0);
		TableLayoutPanel tableLayoutPanel5 = SatirOlustur(56f, 20f, 24f);
		LookupHazirla(_urun, "Barkod, marka veya model seçin");
		_adet.Properties.MinValue = 1m;
		_adet.Properties.MaxValue = 100000m;
		_adet.Properties.IsFloatValue = false;
		_adet.Properties.EditMask = "n0";
		_adet.Value = 1m;
		_indirim.Properties.MinValue = 0m;
		_indirim.Properties.MaxValue = 100m;
		_indirim.Properties.EditMask = "n2";
		tableLayoutPanel5.Controls.Add(AlanOlustur("Ürün", _urun), 0, 0);
		tableLayoutPanel5.Controls.Add(AlanOlustur("Adet", _adet), 1, 0);
		tableLayoutPanel5.Controls.Add(AlanOlustur("İndirim (%)", _indirim), 2, 0);
		tableLayoutPanel3.Controls.Add(tableLayoutPanel5, 0, 1);
		SimpleButton simpleButton = new SimpleButton
		{
			Text = "Sepete Ekle",
			Dock = DockStyle.Right,
			Width = 160,
			Margin = new Padding(0, 6, 0, 8)
		};
		StitchTemaYonetici.BirincilButonStille(simpleButton);
		simpleButton.Click += delegate
		{
			GuvenliCalistir(SepeteEkle);
		};
		tableLayoutPanel3.Controls.Add(simpleButton, 0, 2);
		_grid.Dock = DockStyle.Fill;
		_grid.MainView = _view;
		_grid.ViewCollection.Add(_view);
		StitchTemaYonetici.GridStille(_view);
		_view.OptionsBehavior.Editable = false;
		_view.OptionsBehavior.AutoPopulateColumns = false;
		_view.OptionsView.ShowGroupPanel = false;
		_view.OptionsView.ShowIndicator = false;
		_view.RowHeight = 40;
		(string, string)[] array2 = new(string, string)[4]
		{
			("UrunAdi", "Ürün"),
			("Adet", "Adet"),
			("IndirimYuzdesi", "İndirim %"),
			("Toplam", "KDV Dahil Tutar")
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			GridColumn gridColumn = _view.Columns.AddVisible(tuple.Item1, tuple.Item2);
			if (tuple.Item1 == "Toplam")
			{
				gridColumn.DisplayFormat.FormatType = FormatType.Numeric;
				gridColumn.DisplayFormat.FormatString = "n2 '₺'";
			}
			else if (tuple.Item1 == "IndirimYuzdesi")
			{
				gridColumn.DisplayFormat.FormatType = FormatType.Numeric;
				gridColumn.DisplayFormat.FormatString = "n2";
			}
		}
		_grid.DataSource = _sepet;
		Panel sepetHost = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		_sepetBosDurum = StitchTemaYonetici.BosDurumOlustur("Sepetiniz boş. Ürün seçin ve Sepete Ekle düğmesine basın.");
		sepetHost.Controls.Add(_grid);
		sepetHost.Controls.Add(_sepetBosDurum);
		tableLayoutPanel3.Controls.Add(sepetHost, 0, 3);
		SimpleButton simpleButton2 = new SimpleButton
		{
			Text = "Seçili Satırı Kaldır",
			Dock = DockStyle.Left,
			Width = 170
		};
		StitchTemaYonetici.TehlikeButonStille(simpleButton2);
		simpleButton2.Click += delegate
		{
			GuvenliCalistir(delegate
			{
				if (_view.GetFocusedRow() is SepetSatiri item)
				{
					_sepet.Remove(item);
					ToplamlariGuncelle();
				}
			});
		};
		tableLayoutPanel3.Controls.Add(simpleButton2, 0, 4);
		TableLayoutPanel tableLayoutPanel6 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			ColumnCount = 1,
			RowCount = 9
		};
		tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		array = new int[8] { 64, 44, 36, 48, 36, 62, 88, 64 };
		foreach (int num2 in array)
		{
			tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, num2));
		}
		tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		panelControl3.Controls.Add(tableLayoutPanel6);
		tableLayoutPanel6.Controls.Add(Yazi("Sipariş Özeti ve Ödeme", 11f, FontStyle.Bold), 0, 0);
		_sepetBilgi.Dock = DockStyle.Fill;
		_sepetBilgi.AutoSizeMode = LabelAutoSizeMode.None;
		_sepetBilgi.Appearance.Font = new Font("Segoe UI", 9.5f);
		_sepetBilgi.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
		tableLayoutPanel6.Controls.Add(_sepetBilgi, 0, 1);
		tableLayoutPanel6.Controls.Add(Yazi("Ara Toplam • indirim sonrası, KDV hariç"), 0, 2);
		tableLayoutPanel6.Controls.Add(_araToplam, 0, 3);
		tableLayoutPanel6.Controls.Add(Yazi("KDV Dahil Genel Toplam"), 0, 4);
		tableLayoutPanel6.Controls.Add(_genelToplam, 0, 5);
		LabelControl[] array3 = new LabelControl[2] { _araToplam, _genelToplam };
		foreach (LabelControl obj in array3)
		{
			obj.AutoSizeMode = LabelAutoSizeMode.None;
			obj.Dock = DockStyle.Fill;
			obj.Appearance.Font = new Font("Consolas", 20f, FontStyle.Bold);
			obj.Appearance.ForeColor = StitchTemaYonetici.OptikTurkuaz;
		}
		_odeme.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
		ComboBoxItemCollection items = _odeme.Properties.Items;
		object[] items2 = new string[3] { "Nakit", "Kredi Karti", "Havale/EFT" };
		items.AddRange(items2);
		_odeme.SelectedIndex = 0;
		tableLayoutPanel6.Controls.Add(AlanOlustur("Ödeme Tipi", _odeme), 0, 6);
		_tamamla.Text = "Satışı Tamamla";
		_tamamla.Dock = DockStyle.Fill;
		StitchTemaYonetici.BirincilButonStille(_tamamla);
		_tamamla.Click += SatisiTamamla;
		tableLayoutPanel6.Controls.Add(_tamamla, 0, 7);
		ToplamlariGuncelle();
		StitchTemaYonetici.KontrolleriStille(this);
	}

	private void VerileriYukle()
	{
		_musteri.Properties.DataSource = (from m in _db.Musteriler.AsNoTracking()
			orderby m.AdSoyad
			select new
			{
				Id = m.Id,
				Ad = m.AdSoyad
			}).ToList();
		_urunler = (from u in _db.Urunler.AsNoTracking()
			orderby u.Marka, u.ModelAdi
			select u).ToList();
		_urun.Properties.DataSource = _urunler.Select((OptikUrun u) => new
		{
			Id = u.Id,
			Ad = $"{u.Barkod} • {u.Marka} {u.ModelAdi} • Stok: {u.StokAdedi}"
		}).ToList();
		ReceteleriYukle();
	}

	private void HizliMusteriEkle()
	{
		string ad = XtraInputBox.Show("Müşteri adını ve soyadını girin:", "Hızlı müşteri ekle", string.Empty);
		if (string.IsNullOrWhiteSpace(ad))
		{
			return;
		}
		string telefon = XtraInputBox.Show("Telefon numarasını girin:", "Hızlı müşteri ekle", string.Empty);
		if (string.IsNullOrWhiteSpace(telefon))
		{
			return;
		}
		string tc = XtraInputBox.Show("T.C. Kimlik No (11 rakam):", "Hızlı müşteri ekle", string.Empty);
		if (string.IsNullOrWhiteSpace(tc))
		{
			return;
		}
		tc = tc.Trim();
		if (tc.Length != 11 || !tc.All(char.IsDigit))
		{
			throw new GecersizVeriException("T.C. Kimlik No 11 rakamdan oluşmalıdır.");
		}
		if (_db.Musteriler.Any(m => m.TcKimlikNo == tc))
		{
			throw new GecersizVeriException("Bu T.C. Kimlik Numarası zaten kayıtlı.");
		}
		Musteri musteri = new Musteri
		{
			TcKimlikNo = tc,
			AdSoyad = ad.Trim(),
			Telefon = telefon.Trim(),
			YuzSekli = "Oval"
		};
		_db.Musteriler.Add(musteri);
		_db.SaveChanges();
		VerileriYukle();
		_musteri.EditValue = musteri.Id;
	}

	private void ReceteleriYukle()
	{
		_recete.EditValue = null;
		_recete.Properties.DataSource = null;
		_recete.Enabled = false;
		object editValue = _musteri.EditValue;
		if (!(editValue is int))
		{
			return;
		}
		int id = (int)editValue;
		if (id > 0)
		{
			_recete.Properties.DataSource = (from r in _db.Receteler.AsNoTracking()
				where r.MusteriId == id
				orderby r.MuayeneTarihi descending
				select new
				{
					Id = r.Id,
					Ad = string.Concat(r.ReceteNo + " • ", r.DoktorAdi)
				}).ToList();
			_recete.Enabled = true;
		}
	}

	private void SepeteEkle()
	{
		object editValue = _urun.EditValue;
		if (editValue is int)
		{
			int id = (int)editValue;
			OptikUrun optikUrun = _db.Urunler.Find(id) ?? throw new GecersizVeriException("Ürün bulunamadı. Ekranı yenileyip yeniden deneyin.");
			int num = _urunler.FindIndex((OptikUrun u) => u.Id == id);
			if (num >= 0)
			{
				_urunler[num] = optikUrun;
			}
			if (_adet.EditValue == null || _adet.Value < 1m || _adet.Value > _adet.Properties.MaxValue || decimal.Truncate(_adet.Value) != _adet.Value)
			{
				throw new GecersizVeriException("Adet, 1 ile 100.000 arasında bir tam sayı olmalıdır.");
			}
			if (_indirim.EditValue == null || _indirim.Value < 0m || _indirim.Value > 100m)
			{
				throw new GecersizVeriException("İndirim yüzdesi 0 ile 100 arasında olmalıdır.");
			}
			int num2 = decimal.ToInt32(_adet.Value);
			if (_sepet.Where((SepetSatiri s) => s.UrunId == id).Sum((Func<SepetSatiri, long>)((SepetSatiri s) => s.Adet)) + num2 > optikUrun.StokAdedi)
			{
				throw new YetersizStokException(optikUrun.ModelAdi, optikUrun.StokAdedi);
			}
			decimal num3 = decimal.Round(optikUrun.IndirimliFiyatHesapla(_indirim.Value) * (decimal)num2, 2);
			decimal num4 = decimal.Round(optikUrun.BirimFiyat * (1m - _indirim.Value / 100m) * (decimal)num2, 2);
			if (num4 < 0m || num3 < 0m)
			{
				throw new GecersizVeriException("Ürün fiyatı geçersiz. Ürün kaydını kontrol edin.");
			}
			_sepet.Add(new SepetSatiri
			{
				UrunId = id,
				UrunAdi = optikUrun.Marka + " " + optikUrun.ModelAdi,
				Adet = num2,
				IndirimYuzdesi = _indirim.Value,
				AraToplam = num4,
				Toplam = num3
			});
			ToplamlariGuncelle();
			return;
		}
		throw new GecersizVeriException("Lütfen listeden bir ürün seçin.");
	}

	private void SatisiTamamla(object sender, EventArgs e)
	{
		if (_islemSuruyor)
		{
			return;
		}
		_islemSuruyor = true;
		_tamamla.Enabled = false;
		try
		{
			object editValue = _musteri.EditValue;
			int id;
			int? receteId;
			if (editValue is int)
			{
				id = (int)editValue;
				if (id > 0 && _sepet.Count != 0)
				{
					if (_odeme.SelectedIndex < 0 || string.IsNullOrWhiteSpace(_odeme.Text))
					{
						throw new GecersizVeriException("Ödeme tipini seçin.");
					}
					receteId = null;
					if (_recete.EditValue != null && _recete.EditValue != DBNull.Value)
					{
						editValue = _recete.EditValue;
						if (editValue is int)
						{
							int seciliReceteId = (int)editValue;
							if (_db.Receteler.AsNoTracking().Any((GozRecetesi r) => r.Id == seciliReceteId && r.MusteriId == id))
							{
								receteId = seciliReceteId;
								goto IL_01a8;
							}
						}
						throw new GecersizVeriException("Seçili reçete müşteriye ait değil veya artık mevcut değil.");
					}
					goto IL_01a8;
				}
			}
			throw new GecersizVeriException("Müşteri seçin ve sepete en az bir ürün ekleyin.");
			IL_01a8:
			_satisServis.SatisOlustur(id, receteId, _odeme.Text, _sepet.Select((SepetSatiri s) => (urunId: s.UrunId, adet: s.Adet, indirimYuzdesi: s.IndirimYuzdesi)).ToList());
			_sepet.Clear();
			_urun.EditValue = null;
			_recete.EditValue = null;
			_adet.Value = 1m;
			_indirim.Value = 0m;
			ToplamlariGuncelle();
			XtraMessageBox.Show(this, "Satış başarıyla tamamlandı.", "Satış ve Kasa", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			try
			{
				VerileriYukle();
			}
			catch (Exception)
			{
				HataGoster("Satış kaydedildi; seçim listeleri yenilenemedi. Yeni satıştan önce ekranı yeniden açın.");
			}
		}
		catch (YetersizStokException ex2)
		{
			HataGoster(ex2.Message);
		}
		catch (GecersizVeriException ex3)
		{
			HataGoster(ex3.Message);
		}
		catch (Exception)
		{
			HataGoster("Satış tamamlanamadı. Yeniden denemeden önce satış kayıtlarını ve veritabanı bağlantısını kontrol edin.");
		}
		finally
		{
			_islemSuruyor = false;
			ToplamlariGuncelle();
		}
	}

	private void ToplamlariGuncelle()
	{
		_araToplam.Text = _sepet.Sum((SepetSatiri s) => s.AraToplam).ToString("C2", _kultur);
		_genelToplam.Text = _sepet.Sum((SepetSatiri s) => s.Toplam).ToString("C2", _kultur);
		_sepetBilgi.Text = $"{_sepet.Count} satır • {((IEnumerable<SepetSatiri>)_sepet).Sum((Func<SepetSatiri, long>)((SepetSatiri s) => s.Adet))} ürün";
		_tamamla.Enabled = !_islemSuruyor && _sepet.Count > 0;
		if (_sepetBosDurum != null)
		{
			_sepetBosDurum.Visible = _sepet.Count == 0;
			if (_sepetBosDurum.Visible)
			{
				_sepetBosDurum.BringToFront();
			}
		}
	}

	private void GuvenliCalistir(Action action)
	{
		try
		{
			action();
		}
		catch (YetersizStokException ex)
		{
			HataGoster(ex.Message);
		}
		catch (GecersizVeriException ex2)
		{
			HataGoster(ex2.Message);
		}
		catch (Exception)
		{
			HataGoster("İşlem gerçekleştirilemedi. Verileri ve veritabanı bağlantısını kontrol edin.");
		}
	}

	private void HataGoster(string mesaj)
	{
		XtraMessageBox.Show(this, mesaj, "Satış ve Kasa", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	private static PanelControl KartOlustur()
	{
		PanelControl obj = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(16)
		};
		StitchTemaYonetici.KartPanelStille(obj);
		return obj;
	}

	private static LabelControl Yazi(string text, float size = 9.5f, FontStyle style = FontStyle.Regular)
	{
		LabelControl labelControl = new LabelControl();
		labelControl.Text = text;
		labelControl.Dock = DockStyle.Fill;
		labelControl.AutoSizeMode = LabelAutoSizeMode.None;
		labelControl.Appearance.Font = new Font("Segoe UI", size, style);
		labelControl.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
		labelControl.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
		return labelControl;
	}

	private static TableLayoutPanel SatirOlustur(params float[] widths)
	{
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = widths.Length,
			RowCount = 1
		};
		foreach (float width in widths)
		{
			tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
		}
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		return tableLayoutPanel;
	}

	private static Control AlanOlustur(string title, Control editor)
	{
		Panel obj = new Panel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(0, 0, 8, 8)
		};
		editor.Dock = DockStyle.Top;
		LabelControl labelControl = Yazi(title);
		labelControl.Dock = DockStyle.Top;
		labelControl.Height = 26;
		obj.Controls.Add(editor);
		obj.Controls.Add(labelControl);
		return obj;
	}

	private static void LookupHazirla(LookUpEdit edit, string prompt)
	{
		edit.Properties.DisplayMember = "Ad";
		edit.Properties.ValueMember = "Id";
		edit.Properties.NullText = prompt;
		edit.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Seçim"));
		edit.Properties.SearchMode = SearchMode.AutoFilter;
		edit.Properties.TextEditStyle = TextEditStyles.Standard;
	}
}
