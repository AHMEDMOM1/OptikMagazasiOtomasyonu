using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms;

public class AyarlarForm : XtraForm
{
	private readonly OptikDbContext _db;

	private LabelControl _veritabaniDurumLabel;

	private LabelControl _veritabaniOzetLabel;

	private SimpleButton _yenileButton;

	public AyarlarForm(OptikDbContext db)
	{
		_db = db ?? throw new ArgumentNullException("db");
		InitializeUi();
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Ayarlar");
		Text = "Ayarlar";
		base.StartPosition = FormStartPosition.CenterParent;
		MinimumSize = new Size(920, 620);
		base.Size = new Size(1080, 720);
		BackColor = StitchTemaYonetici.TuvalArkaPlan;
		PanelControl panelControl = StitchTemaYonetici.UstBaslikOlustur("Ayarlar", "Mağaza, Optisyen, Veritabanı ve Yapay Zeka Yapılandırması");
		panelControl.Dock = DockStyle.Top;
		panelControl.Height = 92;
		PanelControl panelControl2 = new PanelControl
		{
			Dock = DockStyle.Fill,
			BorderStyle = BorderStyles.NoBorder,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			Padding = new Padding(24, 18, 24, 24)
		};
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			ColumnCount = 1,
			RowCount = 2
		};
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 220f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			ColumnCount = 3,
			RowCount = 1,
			Padding = new Padding(0, 0, 0, 14)
		};
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
		PanelControl panelControl3 = BilgiKartiOlustur("Mağaza Bilgileri", "Satış ve operasyon merkezi");
		EtiketEkle(panelControl3, "OPTIKA • Yerel Mağaza", 20, 78, 11f, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
		EtiketEkle(panelControl3, "Premium optik danışmanlığı ve klinik ölçüm hizmeti", 20, 112, 9.5f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);
		EtiketEkle(panelControl3, "Çalışma durumu: Açık", 20, 158, 9.5f, FontStyle.Bold, StitchTemaYonetici.YesilTamamYazi);
		PanelControl panelControl4 = BilgiKartiOlustur("Optisyen Profili", "Mağaza yetkilisi");
		EtiketEkle(panelControl4, StitchTemaYonetici.KullaniciAdi + " • " + StitchTemaYonetici.KullaniciRol, 20, 78, 11f, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
		EtiketEkle(panelControl4, "Uzmanlık: Reçeteli gözlük ve kontakt lens", 20, 112, 9.5f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);
		EtiketEkle(panelControl4, "Yetki seviyesi: Yönetici", 20, 158, 9.5f, FontStyle.Bold, StitchTemaYonetici.AltinVipYazi);
		PanelControl panelControl5 = BilgiKartiOlustur("Yapay Zeka Motoru", "Optik ve reçete danışmanlığı");
		string text = "Yapılandırılmadı";
		string text2 = "Yapılandırılmadı";
		try
		{
			text = AyarMetniniGuvenliGetir(AppAyarlar.AiModelAdiGetir());
			text2 = UcNoktayiGuvenliGetir(AppAyarlar.AiBaseUrlGetir());
		}
		catch
		{
			text = "Yapılandırılmadı";
			text2 = "Yapılandırılmadı";
		}
		bool flag = (!string.IsNullOrWhiteSpace(AppAyarlar.AiApiAnahtariGetir()) || !string.IsNullOrWhiteSpace(AppAyarlar.GeminiApiAnahtariGetir())) && text != "Yapılandırılmadı" && text2 != "Yapılandırılmadı";
		LabelControl labelControl = EtiketEkle(panelControl5, flag ? "● Aktif motor" : "● Yapılandırma bekleniyor", 20, 76, 9.5f, FontStyle.Bold, flag ? StitchTemaYonetici.YesilTamamYazi : StitchTemaYonetici.AltinVipYazi, 170);
		labelControl.BackColor = (flag ? StitchTemaYonetici.YesilTamamBg : StitchTemaYonetici.AltinVipBg);
		labelControl.Padding = new Padding(7, 3, 7, 3);
		EtiketEkle(panelControl5, "Model: " + text, 20, 116, 9.5f, FontStyle.Bold, StitchTemaYonetici.MetinKoyu, 290);
		EtiketEkle(panelControl5, "Uç nokta: " + text2, 20, 151, 8.5f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk, 290);
		tableLayoutPanel2.Controls.Add(panelControl3, 0, 0);
		tableLayoutPanel2.Controls.Add(panelControl4, 1, 0);
		tableLayoutPanel2.Controls.Add(panelControl5, 2, 0);
		PanelControl databaseKarti = BilgiKartiOlustur("Veritabanı Durumu", "SQLite yerel veri deposu ve kayıt özeti");
		_yenileButton = new SimpleButton
		{
			Text = "Veritabanını Yenile",
			Width = 170,
			Height = 36,
			Anchor = (AnchorStyles.Top | AnchorStyles.Right)
		};
		StitchTemaYonetici.IkincilButonStille(_yenileButton);
		_yenileButton.Click += YenileButton_Click;
		databaseKarti.Controls.Add(_yenileButton);
		databaseKarti.Resize += delegate
		{
			_yenileButton.Location = new Point(databaseKarti.ClientSize.Width - _yenileButton.Width - 20, 18);
		};
		_veritabaniDurumLabel = EtiketEkle(databaseKarti, "● SQLite bağlantısı bekleniyor", 20, 76, 9.5f, FontStyle.Bold, StitchTemaYonetici.MetinSoluk, 300);
		_veritabaniOzetLabel = EtiketEkle(databaseKarti, "Kayıt sayıları yükleniyor...", 20, 108, 10f, FontStyle.Regular, StitchTemaYonetici.MetinKoyu, 700);
		EtiketEkle(databaseKarti, "Müşteriler, reçeteler, ürünler, satışlar ve satış kalemleri", 20, 145, 9.5f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk, 700);
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 0);
		tableLayoutPanel.Controls.Add(databaseKarti, 0, 1);
		panelControl2.Controls.Add(tableLayoutPanel);
		base.Controls.Add(panelControl2);
		base.Controls.Add(panelControl);
		try
		{
			VeritabaniBilgileriniYukle();
		}
		catch (Exception ex)
		{
			VeritabaniHatasiGoster(ex);
		}
		StitchTemaYonetici.KontrolleriStille(this);
	}

	private PanelControl BilgiKartiOlustur(string baslik, string altBaslik)
	{
		PanelControl panelControl = new PanelControl
		{
			Dock = DockStyle.Fill,
			Margin = new Padding(0, 0, 12, 0),
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		StitchTemaYonetici.KartPanelStille(panelControl);
		EtiketEkle(panelControl, baslik, 20, 18, 11f, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
		EtiketEkle(panelControl, altBaslik, 20, 45, 9f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk, 300);
		return panelControl;
	}

	private LabelControl EtiketEkle(Control parent, string metin, int x, int y, float boyut, FontStyle stil, Color renk, int genislik = 330)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		LabelControl labelControl = new LabelControl
		{
			Text = (metin ?? string.Empty),
			Location = new Point(x, y),
			Width = genislik,
			AutoSizeMode = LabelAutoSizeMode.None,
			Height = 24,
			Font = new Font("Segoe UI", boyut, stil),
			ForeColor = renk,
			BackColor = Color.Transparent
		};
		parent.Controls.Add(labelControl);
		return labelControl;
	}

	private void VeritabaniBilgileriniYukle()
	{
		int value = _db.Musteriler.Count();
		int value2 = _db.Receteler.Count();
		int value3 = _db.Urunler.Count();
		int value4 = _db.Satislar.Count();
		int value5 = _db.SatisKalemleri.Count();
		_veritabaniDurumLabel.Text = "● SQLite bağlantısı aktif";
		_veritabaniDurumLabel.ForeColor = StitchTemaYonetici.YesilTamamYazi;
		_veritabaniDurumLabel.BackColor = StitchTemaYonetici.YesilTamamBg;
		_veritabaniOzetLabel.Text = $"Müşteriler: {value:N0}   •   Reçeteler: {value2:N0}   •   Ürünler: {value3:N0}   •   Satışlar: {value4:N0}   •   Satış Kalemleri: {value5:N0}";
	}

	private void YenileButton_Click(object sender, EventArgs e)
	{
		try
		{
			VeritabaniBilgileriniYukle();
			XtraMessageBox.Show(this, "Veritabanı kayıtları güncellendi.", "Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			VeritabaniHatasiGoster(ex);
		}
	}

	private void VeritabaniHatasiGoster(Exception ex)
	{
		_veritabaniDurumLabel.Text = "● Veritabanı bağlantısı kontrol edilemedi";
		_veritabaniDurumLabel.ForeColor = StitchTemaYonetici.KirmiziKritikYazi;
		_veritabaniDurumLabel.BackColor = StitchTemaYonetici.KirmiziKritikBg;
		_veritabaniOzetLabel.Text = "Kayıt bilgileri alınamadı.";
		string text = ((ex == null || string.IsNullOrWhiteSpace(ex.Message)) ? "Veritabanı bilgileri alınırken bilinmeyen bir hata oluştu." : ("Veritabanı bilgileri alınırken hata oluştu:\n" + ex.Message));
		XtraMessageBox.Show(this, text, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	private string AyarMetniniGuvenliGetir(string deger)
	{
		if (!string.IsNullOrWhiteSpace(deger))
		{
			return deger.Trim();
		}
		return "Yapılandırılmadı";
	}

	private string UcNoktayiGuvenliGetir(string baseUrl)
	{
		string text = AyarMetniniGuvenliGetir(baseUrl);
		if (text == "Yapılandırılmadı")
		{
			return text;
		}
		int num = text.IndexOf('?');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		int num2 = text.IndexOf('#');
		if (num2 >= 0)
		{
			text = text.Substring(0, num2);
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text.TrimEnd('/');
		}
		return "Yapılandırılmadı";
	}
}
