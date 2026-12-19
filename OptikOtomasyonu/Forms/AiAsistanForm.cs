using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms;

public class AiAsistanForm : XtraForm
{
	private readonly OptikDbContext _db;

	private readonly GeminiOptikAsistanServisi _aiServis;

	private readonly SatisServisi _satisServis;

	private LookUpEdit lueReceteler;

	private MemoEdit meAiCevap;

	private MemoEdit meSoru;

	private SimpleButton btnOneriGetir;

	private SimpleButton btnSoruSor;

	private LabelControl lblDurum;

	public AiAsistanForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis, SatisServisi satisServis)
	{
		_db = db ?? throw new ArgumentNullException("db");
		_aiServis = aiServis ?? throw new ArgumentNullException("aiServis");
		_satisServis = satisServis ?? throw new ArgumentNullException("satisServis");
		InitializeUi();
		VerileriYukle();
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Yapay Zekâ Optik Asistanı");
		base.Size = new Size(1180, 820);
		MinimumSize = new Size(980, 700);
		base.StartPosition = FormStartPosition.CenterParent;
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(22, 18, 22, 20),
			ColumnCount = 1,
			RowCount = 2,
			BackColor = StitchTemaYonetici.TuvalArkaPlan
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		PanelControl panelControl = StitchTemaYonetici.UstBaslikOlustur("Yapay Zekâ Optik Asistanı", "Reçeteye göre cam indeksi, çerçeve stili önerileri ve mağaza veri analizi");
		panelControl.Dock = DockStyle.Fill;
		tableLayoutPanel.Controls.Add(panelControl, 0, 0);
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			Padding = new Padding(0, 14, 0, 0)
		};
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
		tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		PanelControl panelControl2 = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(18),
			Margin = new Padding(0, 0, 12, 0)
		};
		StitchTemaYonetici.KartPanelStille(panelControl2);
		TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 1,
			RowCount = 7,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
		LabelControl control = BaslikOlustur("1. Reçete ve Yüz Tipi Analizi");
		lueReceteler = new LookUpEdit
		{
			Dock = DockStyle.Fill
		};
		lueReceteler.Properties.DisplayMember = "ReceteNo";
		lueReceteler.Properties.ValueMember = "Id";
		lueReceteler.Properties.NullText = "Analiz için kayıtlı bir reçete seçin…";
		lueReceteler.Properties.Columns.Add(new LookUpColumnInfo("ReceteNo", "Reçete No", 40));
		lueReceteler.Properties.Columns.Add(new LookUpColumnInfo("Musteri.AdSoyad", "Müşteri", 60));
		btnOneriGetir = new SimpleButton
		{
			Text = "AI önerisi al",
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 4, 0, 4)
		};
		StitchTemaYonetici.BirincilButonStille(btnOneriGetir);
		btnOneriGetir.Click += BtnOneriGetir_Click;
		LabelControl control2 = BaslikOlustur("2. Mağaza Verileri Hakkında Soru Sor");
		MemoEdit memoEdit = new MemoEdit();
		memoEdit.Dock = DockStyle.Fill;
		memoEdit.Properties.NullValuePrompt = "Örn: Kritik stoktaki ürünler için hangi sipariş önceliğini önerirsin?";
		meSoru = memoEdit;
		meSoru.Properties.NullValuePromptShowForEmptyValue = true;
		btnSoruSor = new SimpleButton
		{
			Text = "Mağaza verilerini analiz et",
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 8, 0, 0)
		};
		StitchTemaYonetici.IkincilButonStille(btnSoruSor);
		btnSoruSor.Click += BtnSoruSor_Click;
		tableLayoutPanel3.Controls.Add(control, 0, 0);
		tableLayoutPanel3.Controls.Add(lueReceteler, 0, 1);
		tableLayoutPanel3.Controls.Add(btnOneriGetir, 0, 2);
		FlowLayoutPanel hizliSorular = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz,
			WrapContents = false,
			FlowDirection = FlowDirection.LeftToRight,
			Padding = new Padding(0, 5, 0, 3)
		};
		LabelControl hizliSoruBaslik = BaslikOlustur("Örnek sorular:");
		hizliSoruBaslik.Width = 105;
		hizliSoruBaslik.Margin = new Padding(0, 3, 4, 0);
		hizliSorular.Controls.Add(hizliSoruBaslik);
		SimpleButton stokSorusu = new SimpleButton
		{
			Text = "Kritik stok",
			Width = 92,
			Height = 30,
			Margin = new Padding(0, 0, 4, 0)
		};
		StitchTemaYonetici.IkincilButonStille(stokSorusu);
		stokSorusu.Click += delegate
		{
			meSoru.Text = "Kritik stoktaki ürünleri ve sipariş önceliğini özetler misin?";
		};
		hizliSorular.Controls.Add(stokSorusu);
		SimpleButton ciroSorusu = new SimpleButton
		{
			Text = "Ciro özeti",
			Width = 82,
			Height = 30
		};
		StitchTemaYonetici.IkincilButonStille(ciroSorusu);
		ciroSorusu.Click += delegate
		{
			meSoru.Text = "Kategori bazında ciroyu ve mağaza için önerini özetler misin?";
		};
		hizliSorular.Controls.Add(ciroSorusu);
		tableLayoutPanel3.Controls.Add(hizliSorular, 0, 3);
		tableLayoutPanel3.Controls.Add(control2, 0, 4);
		tableLayoutPanel3.Controls.Add(meSoru, 0, 5);
		tableLayoutPanel3.Controls.Add(btnSoruSor, 0, 6);
		panelControl2.Controls.Add(tableLayoutPanel3);
		PanelControl panelControl3 = new PanelControl
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(18),
			Margin = new Padding(0)
		};
		StitchTemaYonetici.KartPanelStille(panelControl3);
		LabelControl labelControl = BaslikOlustur("Yapay Zekâ Klinik Öneri ve Analiz Yanıtı");
		labelControl.Dock = DockStyle.Top;
		labelControl.Height = 32;
		meAiCevap = new MemoEdit
		{
			ReadOnly = true,
			Dock = DockStyle.Fill
		};
		meAiCevap.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
		meAiCevap.Properties.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
		meAiCevap.Properties.Appearance.BackColor = StitchTemaYonetici.TuvalArkaPlan;
		meAiCevap.Properties.Appearance.Options.UseFont = true;
		meAiCevap.Properties.Appearance.Options.UseForeColor = true;
		meAiCevap.Properties.Appearance.Options.UseBackColor = true;
		meAiCevap.Text = "Bir reçete seçin veya mağazayla ilgili bir soru yazın. Yanıt burada görünecek.";
		lblDurum = new LabelControl
		{
			Text = "AI önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez.",
			Dock = DockStyle.Bottom,
			Height = 26,
			AutoSizeMode = LabelAutoSizeMode.None
		};
		lblDurum.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
		lblDurum.Appearance.Font = new Font("Segoe UI", 8.8f, FontStyle.Italic);
		lblDurum.Appearance.Options.UseForeColor = true;
		lblDurum.Appearance.Options.UseFont = true;
		panelControl3.Controls.Add(meAiCevap);
		panelControl3.Controls.Add(lblDurum);
		panelControl3.Controls.Add(labelControl);
		tableLayoutPanel2.Controls.Add(panelControl2, 0, 0);
		tableLayoutPanel2.Controls.Add(panelControl3, 1, 0);
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 1);
		base.Controls.Add(tableLayoutPanel);
		StitchTemaYonetici.KontrolleriStille(this);
	}

	private static LabelControl BaslikOlustur(string metin)
	{
		LabelControl labelControl = new LabelControl();
		labelControl.Text = metin;
		labelControl.Dock = DockStyle.Fill;
		labelControl.AutoSizeMode = LabelAutoSizeMode.None;
		labelControl.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
		labelControl.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
		labelControl.Appearance.Options.UseFont = true;
		labelControl.Appearance.Options.UseForeColor = true;
		return labelControl;
	}

	private void VerileriYukle()
	{
		try
		{
			List<GozRecetesi> dataSource = (from r in _db.Receteler.Include((GozRecetesi r) => r.Musteri)
				orderby r.MuayeneTarihi descending
				select r).ToList();
			lueReceteler.Properties.DataSource = dataSource;
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Asistan verileri yüklenemedi: " + ex.Message, "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private async void BtnOneriGetir_Click(object sender, EventArgs e)
	{
		if (lueReceteler.EditValue == null)
		{
			XtraMessageBox.Show("Öneri istemeden önce bir reçete seçin.", "Seçim gerekli", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		try
		{
			SetUiState(isEnabled: false, "Reçete ve yüz şekli analiz ediliyor…");
			int receteId = (int)lueReceteler.EditValue;
			GozRecetesi gozRecetesi = _db.Receteler.Include((GozRecetesi r) => r.Musteri).FirstOrDefault((GozRecetesi r) => r.Id == receteId);
			if (gozRecetesi != null)
			{
				string yuzSekli = OptikTema.DisplayFaceShape(gozRecetesi.Musteri?.YuzSekli) ?? "Belirtilmedi";
				string text = await _aiServis.ReceteyeGoreOneriAlAsync(gozRecetesi, yuzSekli);
				meAiCevap.Text = text;
			}
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Reçete analiz edilemedi: " + ex.Message, "Asistan hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			SetUiState(isEnabled: true, "Analiz tamamlandı.");
		}
	}

	private async void BtnSoruSor_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(meSoru.Text))
		{
			XtraMessageBox.Show("Mağaza hakkında bir soru yazın.", "Soru gerekli", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		try
		{
			SetUiState(isEnabled: false, "Mağaza verileri toplanıyor ve yanıt hazırlanıyor…");
			Dictionary<string, decimal> dictionary = _satisServis.KategoriBazliCiroGetir();
			var source = (from u in _db.Urunler
				group u by u.KategoriAdi into g
				select new
				{
					Kategori = g.Key,
					ToplamStok = g.Sum((OptikUrun x) => x.StokAdedi)
				}).ToList();
			decimal amount = dictionary.Values.Sum();
			string value = string.Join(", ", source.Select(s => $"{OptikTema.DisplayCategory(s.Kategori)}: {s.ToplamStok} adet"));
			string magazaOzeti = $"Toplam mağaza cirosu: {OptikTema.FormatMoney(amount)}. Kategoriye göre stok: {value}. Toplam müşteri: {_db.Musteriler.Count()}.";
			string text = await _aiServis.MagazaSorusuSorAsync(meSoru.Text, magazaOzeti);
			meAiCevap.Text = text;
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show("Mağaza analizi başarısız oldu: " + ex.Message, "Asistan hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			SetUiState(isEnabled: true, "Yanıt hazır.");
		}
	}

	private void SetUiState(bool isEnabled, string statusText)
	{
		btnOneriGetir.Enabled = isEnabled;
		btnSoruSor.Enabled = isEnabled;
		lueReceteler.Enabled = isEnabled;
		meSoru.Enabled = isEnabled;
		lblDurum.Text = statusText;
		Cursor = (isEnabled ? Cursors.Default : Cursors.WaitCursor);
		if (!isEnabled)
		{
			meAiCevap.Text = "Asistan yanıt hazırlıyor…";
		}
	}
}
