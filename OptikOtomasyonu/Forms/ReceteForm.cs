using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms;

public class ReceteForm : XtraForm
{
	private const string OneriAciklamasi = "AI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez.";

	private readonly OptikDbContext _db;

	private readonly GeminiOptikAsistanServisi _aiServis;

	private readonly LookUpEdit _musteri = new LookUpEdit();

	private readonly TextEdit _receteNo = new TextEdit();

	private readonly TextEdit _doktor = new TextEdit();

	private readonly DateEdit _tarih = new DateEdit();

	private readonly SpinEdit _sagSph = new SpinEdit();

	private readonly SpinEdit _sagCyl = new SpinEdit();

	private readonly SpinEdit _sagAks = new SpinEdit();

	private readonly SpinEdit _solSph = new SpinEdit();

	private readonly SpinEdit _solCyl = new SpinEdit();

	private readonly SpinEdit _solAks = new SpinEdit();

	private readonly SpinEdit _pd = new SpinEdit();

	private readonly MemoEdit _notlar = new MemoEdit();

	private readonly MemoEdit _oneri = new MemoEdit();

	private readonly GridControl _grid = new GridControl();

	private readonly GridView _view;

	private LabelControl _bosDurum;

	private readonly LabelControl[] _kpi = new LabelControl[4];

	private readonly SimpleButton _ai = new SimpleButton
	{
		Text = "AI ile optik öneri al",
		Dock = DockStyle.Fill
	};

	private readonly SimpleButton _kaydet = new SimpleButton
	{
		Text = "Kaydet"
	};

	private readonly SimpleButton _sil = new SimpleButton
	{
		Text = "Sil"
	};

	private int _seciliId;

	private bool _yukleniyor;

	private bool _aiCalisiyor;

	private long _formSurumu;

	public ReceteForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis)
	{
		_db = db ?? throw new ArgumentNullException("db");
		_aiServis = aiServis ?? throw new ArgumentNullException("aiServis");
		_view = new GridView(_grid);
		InitializeUi();
		base.Load += FormYuklendi;
	}

	private void FormYuklendi(object sender, EventArgs e)
	{
		try
		{
			VerileriYukle();
			YeniKayit();
		}
		catch (Exception ex)
		{
			Hata(ex);
		}
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Reçeteler");
		MinimumSize = new Size(1120, 820);
		base.ClientSize = new Size(1360, 900);
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(20),
			ColumnCount = 1,
			RowCount = 3,
			BackColor = StitchTemaYonetici.TuvalArkaPlan
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 148f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		base.Controls.Add(tableLayoutPanel);
		PanelControl panelControl = StitchTemaYonetici.UstBaslikOlustur("Reçeteler", "Klinik ölçümler, müşteri kayıtları ve kişiselleştirilmiş optik öneriler");
		panelControl.Dock = DockStyle.Fill;
		tableLayoutPanel.Controls.Add(panelControl, 0, 0);
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 4,
			RowCount = 1,
			Margin = Padding.Empty
		};
		tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		string[] array = new string[4] { "Toplam Reçete", "Miyop (-)", "Hipermetrop (+)", "Astigmat" };
		for (int i = 0; i < array.Length; i++)
		{
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
			PanelControl panelControl2 = StitchTemaYonetici.KpiKartiOlustur(array[i], "0", (i == 0) ? "Tüm kayıtlar" : "En az bir göz", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _kpi[i]);
			panelControl2.Dock = DockStyle.Fill;
			panelControl2.Margin = new Padding(0, 8, (i != 3) ? 12 : 0, 12);
			tableLayoutPanel2.Controls.Add(panelControl2, i, 0);
		}
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
		TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1,
			Margin = Padding.Empty
		};
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47f));
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel.Controls.Add(tableLayoutPanel3, 0, 2);
		PanelControl panelControl3 = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(16),
			Margin = new Padding(0, 0, 16, 0)
		};
		StitchTemaYonetici.KartPanelStille(panelControl3);
		tableLayoutPanel3.Controls.Add(panelControl3, 0, 0);
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		panelControl3.Controls.Add(panel);
		TableLayoutPanel tableLayoutPanel4 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 10,
			MinimumSize = new Size(0, 560),
			Margin = Padding.Empty
		};
		tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105f));
		tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		float[] array2 = new float[9] { 32f, 38f, 38f, 38f, 38f, 116f, 38f, 70f, 44f };
		foreach (float height in array2)
		{
			tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
		}
		tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		panel.Controls.Add(tableLayoutPanel4);
		LabelControl labelControl = new LabelControl
		{
			Text = "Klinik reçete • OD / OS",
			Dock = DockStyle.Fill
		};
		labelControl.Appearance.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
		labelControl.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
		tableLayoutPanel4.Controls.Add(labelControl, 0, 0);
		tableLayoutPanel4.SetColumnSpan(labelControl, 2);
		AddField(tableLayoutPanel4, "Müşteri", _musteri, 1);
		AddField(tableLayoutPanel4, "Reçete no", _receteNo, 2);
		AddField(tableLayoutPanel4, "Doktor", _doktor, 3);
		AddField(tableLayoutPanel4, "Muayene tarihi", _tarih, 4);
		_musteri.Properties.DisplayMember = "AdSoyad";
		_musteri.Properties.ValueMember = "Id";
		_musteri.Properties.NullText = "Müşteri seçiniz";
		_musteri.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Müşteri"));
		_musteri.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
		_tarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
		_tarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
		_tarih.Properties.EditFormat.FormatString = "dd.MM.yyyy";
		_tarih.Properties.EditFormat.FormatType = FormatType.DateTime;
		_tarih.Properties.Mask.EditMask = "dd.MM.yyyy";
		_tarih.Properties.Mask.UseMaskAsDisplayFormat = true;
		TableLayoutPanel tableLayoutPanel5 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 4,
			RowCount = 3
		};
		for (int k = 0; k < 4; k++)
		{
			tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
		}
		tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));
		tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
		tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
		string[] array3 = new string[4] { "Göz", "SPH (D)", "CYL (D)", "AX (°)" };
		for (int l = 0; l < array3.Length; l++)
		{
			tableLayoutPanel5.Controls.Add(new LabelControl
			{
				Text = array3[l],
				Dock = DockStyle.Fill
			}, l, 0);
		}
		tableLayoutPanel5.Controls.Add(new LabelControl
		{
			Text = "OD • Sağ",
			Dock = DockStyle.Fill
		}, 0, 1);
		tableLayoutPanel5.Controls.Add(new LabelControl
		{
			Text = "OS • Sol",
			Dock = DockStyle.Fill
		}, 0, 2);
		SpinEdit[] array4 = new SpinEdit[6] { _sagSph, _sagCyl, _sagAks, _solSph, _solCyl, _solAks };
		for (int m = 0; m < array4.Length; m++)
		{
			bool flag = m % 3 == 2;
			ConfigureSpin(array4[m], (!flag) ? (-30) : 0, flag ? 180 : 30, flag);
			tableLayoutPanel5.Controls.Add(array4[m], m % 3 + 1, m / 3 + 1);
		}
		tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 5);
		tableLayoutPanel4.SetColumnSpan(tableLayoutPanel5, 2);
		ConfigureSpin(_pd, 40m, 80m, integer: false);
		_pd.Properties.NullValuePrompt = "Örn. 62,00";
		_pd.Properties.NullValuePromptShowForEmptyValue = true;
		AddField(tableLayoutPanel4, "PD toplamı (mm)", _pd, 6);
		AddField(tableLayoutPanel4, "Klinik notlar", _notlar, 7);
		StitchTemaYonetici.BirincilButonStille(_ai);
		tableLayoutPanel4.Controls.Add(_ai, 0, 8);
		tableLayoutPanel4.SetColumnSpan(_ai, 2);
		_oneri.Properties.ReadOnly = true;
		_oneri.Properties.WordWrap = true;
		_oneri.Dock = DockStyle.Fill;
		_oneri.Text = "AI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez.";
		tableLayoutPanel4.Controls.Add(_oneri, 0, 9);
		tableLayoutPanel4.SetColumnSpan(_oneri, 2);
		PanelControl panelControl4 = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(12),
			Margin = Padding.Empty
		};
		StitchTemaYonetici.KartPanelStille(panelControl4);
		tableLayoutPanel3.Controls.Add(panelControl4, 1, 0);
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 48,
			WrapContents = false,
			AutoScroll = true
		};
		SimpleButton simpleButton = new SimpleButton
		{
			Text = "Yeni reçete",
			CausesValidation = false
		};
		_sil.CausesValidation = false;
		_sil.Enabled = false;
		SimpleButton[] array5 = new SimpleButton[3] { simpleButton, _kaydet, _sil };
		foreach (SimpleButton simpleButton2 in array5)
		{
			simpleButton2.Size = new Size(115, 36);
			flowLayoutPanel.Controls.Add(simpleButton2);
		}
		StitchTemaYonetici.IkincilButonStille(simpleButton);
		StitchTemaYonetici.BirincilButonStille(_kaydet);
		StitchTemaYonetici.TehlikeButonStille(_sil);
		_grid.Dock = DockStyle.Fill;
		_grid.MainView = _view;
		Panel gridHost = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		_bosDurum = StitchTemaYonetici.BosDurumOlustur("Henüz reçete kaydı yok. Yeni reçete düğmesiyle ilk kaydı oluşturun.");
		gridHost.Controls.Add(_grid);
		gridHost.Controls.Add(_bosDurum);
		panelControl4.Controls.Add(gridHost);
		panelControl4.Controls.Add(flowLayoutPanel);
		StitchTemaYonetici.GridStille(_view);
		_view.OptionsBehavior.Editable = false;
		_view.OptionsBehavior.AutoPopulateColumns = false;
		_view.OptionsView.ShowGroupPanel = false;
		_view.OptionsView.ColumnAutoWidth = false;
		_view.OptionsFind.AlwaysVisible = false;
		_view.RowHeight = 40;
		string[] array6 = new string[6] { "ReceteNo", "Musteri.AdSoyad", "MuayeneTarihi", "SagSph", "SolSph", "DoktorAdi" };
		string[] array7 = new string[6] { "Reçete no", "Müşteri", "Muayene", "OD SPH", "OS SPH", "Doktor" };
		for (int n = 0; n < array6.Length; n++)
		{
			_view.Columns.AddVisible(array6[n], array7[n]);
		}
		GridColumn gridColumn = _view.Columns["MuayeneTarihi"];
		gridColumn.DisplayFormat.FormatType = FormatType.DateTime;
		gridColumn.DisplayFormat.FormatString = "dd.MM.yyyy";
		string[] array8 = new string[2] { "SagSph", "SolSph" };
		foreach (string fieldName in array8)
		{
			_view.Columns[fieldName].DisplayFormat.FormatType = FormatType.Numeric;
			_view.Columns[fieldName].DisplayFormat.FormatString = "0.00";
		}
		_view.Columns["ReceteNo"].Width = 110;
		_view.Columns["Musteri.AdSoyad"].Width = 170;
		_view.Columns["MuayeneTarihi"].Width = 105;
		_view.Columns["SagSph"].Width = 82;
		_view.Columns["SolSph"].Width = 82;
		_view.Columns["DoktorAdi"].Width = 150;
		simpleButton.Click += delegate
		{
			YeniKayit();
		};
		_kaydet.Click += Kaydet;
		_sil.Click += Sil;
		_ai.Click += AiOneriAl;
		_view.FocusedRowChanged += delegate
		{
			SecimiYukle();
		};
		_view.RowClick += delegate(object _, RowClickEventArgs e)
		{
			if (_view.IsDataRow(e.RowHandle) && _view.GetRow(e.RowHandle) is GozRecetesi gozRecetesi && gozRecetesi.Id != _seciliId)
			{
				SecimiYukle();
			}
		};
		BaseEdit[] array9 = new BaseEdit[12]
		{
			_musteri, _receteNo, _doktor, _tarih, _sagSph, _sagCyl, _sagAks, _solSph, _solCyl, _solAks,
			_pd, _notlar
		};
		for (int j = 0; j < array9.Length; j++)
		{
			array9[j].EditValueChanged += delegate
			{
				OneriyiGecersizKil();
			};
		}
		StitchTemaYonetici.KontrolleriStille(this);
	}

	private static void AddField(TableLayoutPanel panel, string caption, Control control, int row)
	{
		panel.Controls.Add(new LabelControl
		{
			Text = caption,
			Dock = DockStyle.Fill
		}, 0, row);
		control.Dock = DockStyle.Fill;
		control.Margin = new Padding(3, 4, 3, 4);
		panel.Controls.Add(control, 1, row);
	}

	private static void ConfigureSpin(SpinEdit spin, decimal min, decimal max, bool integer)
	{
		spin.Dock = DockStyle.Fill;
		spin.Properties.MinValue = min;
		spin.Properties.MaxValue = max;
		spin.Properties.IsFloatValue = !integer;
		spin.Properties.Increment = (integer ? 1m : 0.25m);
		spin.Properties.Mask.EditMask = (integer ? "n0" : "n2");
		spin.Properties.Mask.UseMaskAsDisplayFormat = true;
		spin.Properties.Appearance.Font = new Font("Consolas", 10f);
	}

	private void VerileriYukle()
	{
		List<Musteri> dataSource = (from x in _db.Musteriler.AsNoTracking()
			orderby x.AdSoyad
			select x).ToList();
		List<GozRecetesi> list = (from x in _db.Receteler.AsNoTracking().Include((GozRecetesi x) => x.Musteri)
			orderby x.MuayeneTarihi descending, x.Id descending
			select x).ToList();
		_yukleniyor = true;
		try
		{
			_musteri.Properties.DataSource = dataSource;
			_grid.DataSource = list;
			if (_bosDurum != null)
			{
				_bosDurum.Visible = list.Count == 0;
				if (_bosDurum.Visible) _bosDurum.BringToFront();
			}
		}
		finally
		{
			_yukleniyor = false;
		}
		int[] array = new int[4]
		{
			list.Count,
			list.Count((GozRecetesi x) => x.SagSph < 0.0 || x.SolSph < 0.0),
			list.Count((GozRecetesi x) => x.SagSph > 0.0 || x.SolSph > 0.0),
			list.Count((GozRecetesi x) => x.SagCyl != 0.0 || x.SolCyl != 0.0)
		};
		for (int num = 0; num < array.Length; num++)
		{
			_kpi[num].Text = array[num].ToString("N0");
		}
	}

	private void OneriyiGecersizKil()
	{
		_formSurumu++;
		_oneri.Text = "AI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez.";
	}

	private void YeniKayit()
	{
		_seciliId = 0;
		_musteri.EditValue = null;
		_receteNo.Text = string.Empty;
		_doktor.Text = string.Empty;
		_tarih.DateTime = DateTime.Today;
		SpinEdit[] array = new SpinEdit[6] { _sagSph, _sagCyl, _sagAks, _solSph, _solCyl, _solAks };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Value = 0m;
		}
		_pd.EditValue = null;
		_notlar.Text = string.Empty;
		_sil.Enabled = false;
		_kaydet.Text = "Kaydet";
		OneriyiGecersizKil();
	}

	private void SecimiYukle()
	{
		if (_yukleniyor || !(_view.GetFocusedRow() is GozRecetesi gozRecetesi))
		{
			return;
		}
		try
		{
			_musteri.EditValue = gozRecetesi.MusteriId;
			_receteNo.Text = gozRecetesi.ReceteNo ?? string.Empty;
			_doktor.Text = gozRecetesi.DoktorAdi ?? string.Empty;
			_tarih.DateTime = gozRecetesi.MuayeneTarihi;
			_sagSph.Value = (decimal)gozRecetesi.SagSph;
			_sagCyl.Value = (decimal)gozRecetesi.SagCyl;
			_sagAks.Value = gozRecetesi.SagAks;
			_solSph.Value = (decimal)gozRecetesi.SolSph;
			_solCyl.Value = (decimal)gozRecetesi.SolCyl;
			_solAks.Value = gozRecetesi.SolAks;
			_pd.Value = (decimal)gozRecetesi.PdMesafesi;
			_notlar.Text = gozRecetesi.Notlar ?? string.Empty;
			_seciliId = gozRecetesi.Id;
			_sil.Enabled = true;
			_kaydet.Text = "Güncelle";
			OneriyiGecersizKil();
		}
		catch (Exception ex)
		{
			YeniKayit();
			Hata(ex);
		}
	}

	private static decimal OlcumOku(SpinEdit spin, string alanAdi, bool tamSayi = false)
	{
		if (spin.EditValue == null || spin.EditValue == DBNull.Value || string.IsNullOrWhiteSpace(spin.Text))
		{
			throw new GecersizVeriException(alanAdi + " boş bırakılamaz.");
		}
		decimal value = spin.Value;
		if (value < spin.Properties.MinValue || value > spin.Properties.MaxValue)
		{
			throw new GecersizVeriException($"{alanAdi}, {spin.Properties.MinValue} ile {spin.Properties.MaxValue} arasında olmalıdır.");
		}
		if (tamSayi && value != decimal.Truncate(value))
		{
			throw new GecersizVeriException(alanAdi + " tam sayı olmalıdır.");
		}
		return value;
	}

	private GozRecetesi FormdanOku()
	{
		if (!ValidateChildren())
		{
			throw new GecersizVeriException("Lütfen geçersiz alanları düzeltiniz.");
		}
		if (_musteri.EditValue == null || _musteri.EditValue == DBNull.Value || !int.TryParse(_musteri.EditValue.ToString(), out var result) || result <= 0 || string.IsNullOrWhiteSpace(_receteNo.Text) || string.IsNullOrWhiteSpace(_doktor.Text))
		{
			throw new GecersizVeriException("Müşteri, reçete numarası ve doktor zorunludur.");
		}
		if (!(_tarih.EditValue is DateTime dateTime) || dateTime.Date == DateTime.MinValue.Date || dateTime.Date > DateTime.Today)
		{
			throw new GecersizVeriException("Geçerli, ileri tarihli olmayan bir muayene tarihi seçiniz.");
		}
		return new GozRecetesi
		{
			Id = _seciliId,
			MusteriId = result,
			ReceteNo = _receteNo.Text.Trim(),
			DoktorAdi = _doktor.Text.Trim(),
			MuayeneTarihi = dateTime.Date,
			SagSph = (double)OlcumOku(_sagSph, "Sağ SPH"),
			SagCyl = (double)OlcumOku(_sagCyl, "Sağ CYL"),
			SagAks = (int)OlcumOku(_sagAks, "Sağ AX", tamSayi: true),
			SolSph = (double)OlcumOku(_solSph, "Sol SPH"),
			SolCyl = (double)OlcumOku(_solCyl, "Sol CYL"),
			SolAks = (int)OlcumOku(_solAks, "Sol AX", tamSayi: true),
			PdMesafesi = (double)OlcumOku(_pd, "PD"),
			Notlar = _notlar.Text.Trim()
		};
	}

	private void Kaydet(object sender, EventArgs e)
	{
		try
		{
			GozRecetesi draft = FormdanOku();
			if (!_db.Musteriler.Any((Musteri x) => x.Id == draft.MusteriId))
			{
				throw new GecersizVeriException("Seçilen müşteri bulunamadı.");
			}
			if (_db.Receteler.Any((GozRecetesi x) => x.ReceteNo == draft.ReceteNo && x.Id != draft.Id))
			{
				throw new GecersizVeriException("Bu reçete numarası zaten kayıtlı.");
			}
			bool flag = draft.Id == 0;
			GozRecetesi gozRecetesi = (flag ? draft : (_db.Receteler.Find(draft.Id) ?? throw new GecersizVeriException("Kayıt bulunamadı.")));
			if (!flag && gozRecetesi.MusteriId != draft.MusteriId && _db.Satislar.Any((SatisKaydi x) => x.GozRecetesiId == (int?)draft.Id))
			{
				throw new GecersizVeriException("Satışta kullanılan reçetenin müşterisi değiştirilemez.");
			}
			EntityEntry<GozRecetesi> entityEntry = _db.Entry(gozRecetesi);
			if (!flag && entityEntry.State != EntityState.Unchanged)
			{
				throw new GecersizVeriException("Bu reçetede bekleyen başka bir işlem var. Önce o işlemi tamamlayınız.");
			}
			PropertyValues values = entityEntry.CurrentValues.Clone();
			try
			{
				if (flag)
				{
					gozRecetesi.OlusturmaTarihi = DateTime.Now;
					_db.Receteler.Add(gozRecetesi);
				}
				else
				{
					draft.OlusturmaTarihi = gozRecetesi.OlusturmaTarihi;
					entityEntry.CurrentValues.SetValues(draft);
				}
				_db.SaveChanges();
			}
			catch
			{
				if (flag)
				{
					entityEntry.State = EntityState.Detached;
				}
				else
				{
					entityEntry.CurrentValues.SetValues(values);
					entityEntry.State = EntityState.Unchanged;
				}
				throw;
			}
			YeniKayit();
			VerileriYukle();
		}
		catch (Exception ex)
		{
			Hata(ex);
		}
	}

	private void Sil(object sender, EventArgs e)
	{
		try
		{
			if (_seciliId != 0 && XtraMessageBox.Show(this, "Seçili reçete silinsin mi? Bu işlem geri alınamaz.", "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				if (_db.Satislar.Any((SatisKaydi x) => x.GozRecetesiId == (int?)_seciliId))
				{
					throw new GecersizVeriException("Satışta kullanılan reçete silinemez.");
				}
				GozRecetesi entity = _db.Receteler.Find(_seciliId) ?? throw new GecersizVeriException("Kayıt bulunamadı.");
				EntityEntry<GozRecetesi> entityEntry = _db.Entry(entity);
				if (entityEntry.State != EntityState.Unchanged)
				{
					throw new GecersizVeriException("Bu reçetede bekleyen başka bir işlem var. Önce o işlemi tamamlayınız.");
				}
				try
				{
					_db.Receteler.Remove(entity);
					_db.SaveChanges();
				}
				catch
				{
					entityEntry.State = EntityState.Unchanged;
					throw;
				}
				YeniKayit();
				VerileriYukle();
			}
		}
		catch (Exception ex)
		{
			Hata(ex);
		}
	}

	private async void AiOneriAl(object sender, EventArgs e)
	{
		if (_aiCalisiyor)
		{
			return;
		}
		try
		{
			GozRecetesi prescription = FormdanOku();
			Musteri musteri = _db.Musteriler.AsNoTracking().FirstOrDefault((Musteri x) => x.Id == prescription.MusteriId) ?? throw new GecersizVeriException("Müşteri bulunamadı.");
			long requestVersion = _formSurumu;
			_aiCalisiyor = true;
			_ai.Enabled = false;
			_ai.Text = "Öneri hazırlanıyor…";
			_oneri.Text = "Optik öneri hazırlanıyor. AI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez.";
			string value = await _aiServis.ReceteyeGoreOneriAlAsync(prescription, musteri.YuzSekli ?? string.Empty);
			if (!base.IsDisposed && !base.Disposing && requestVersion == _formSurumu)
			{
				_oneri.Text = (string.IsNullOrWhiteSpace(value) ? "Öneri alınamadı. Lütfen tekrar deneyiniz.\r\n\r\nAI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez." : $"Reçete: {prescription.ReceteNo}\r\n{value}\r\n\r\n{"AI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez."}");
			}
		}
		catch (Exception ex)
		{
			if (!base.IsDisposed && !base.Disposing)
			{
				_oneri.Text = "AI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez.";
				Hata(ex);
			}
		}
		finally
		{
			_aiCalisiyor = false;
			if (!base.IsDisposed && !base.Disposing)
			{
				_ai.Enabled = true;
				_ai.Text = "AI ile optik öneri al";
			}
		}
	}

	private void Hata(Exception ex)
	{
		string text = ((ex is GecersizVeriException) ? ex.Message : "İşlem tamamlanamadı. Verileri ve bağlantıyı kontrol ederek tekrar deneyiniz.");
		XtraMessageBox.Show(this, text, "Reçeteler", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}
}
