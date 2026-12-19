using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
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
using OptikOtomasyonu.Ui;

namespace OptikOtomasyonu.Forms;

public class AnaForm : XtraForm
{
	private sealed record NavOgesi(YuvarlakKartPanel Kapsayici, SimpleButton Buton);

	private sealed class DashboardSatiri
	{
		public DateTime Tarih { get; set; }

		public string Tur { get; set; }

		public string Kisi { get; set; }

		public string Aciklama { get; set; }

		public string Durum { get; set; }

		public string TutarMetni { get; set; }

		public int? ReceteId { get; set; }
	}

	private const int KritikStokEsigi = 5;

	private static readonly Color SidebarArkaPlan = Color.FromArgb(28, 35, 41);

	private static readonly Color SidebarAktifBg = Color.FromArgb(43, 53, 62);

	private static readonly Color SidebarHoverBg = Color.FromArgb(36, 45, 53);

	private readonly OptikDbContext _db;

	private readonly bool _dbDisposible;

	private readonly UrunYonetimServisi _urunServis;

	private readonly SatisServisi _satisServis;

	private readonly GeminiOptikAsistanServisi _aiServis;

	private readonly CultureInfo _trKultur = CultureInfo.GetCultureInfo("tr-TR");

	private readonly Panel _icerikHost = new Panel();

	private readonly Panel _dashboardPanel = new Panel();

	private readonly Dictionary<string, NavOgesi> _navOgeleri = new Dictionary<string, NavOgesi>();

	private readonly GridControl _siparisGrid = new GridControl();

	private readonly GridView _siparisView = new GridView();

	private LabelControl _siparisBosDurum;

	private readonly TextEdit _aramaKutusu = new TextEdit();

	private readonly Dictionary<string, SimpleButton> _filtreButonlari = new Dictionary<string, SimpleButton>();

	private readonly Label _onizlemeAltBaslik = new Label();

	private readonly Label[,] _receteHucreleri = new Label[2, 4];

	private readonly FlowLayoutPanel _kritikStokListePanel = new FlowLayoutPanel();

	private LabelControl _ciroDegeri;

	private LabelControl _siparisDegeri;

	private LabelControl _musteriDegeri;

	private LabelControl _stokDegeri;

	private List<DashboardSatiri> _tumDashboardSatirlari = new List<DashboardSatiri>();

	private string _aktifFiltre = "Tumu";

	private string _aktifSayfa = "Yönetim Paneli";

	private XtraForm _aktifGomuluForm;

	private Control _aktifOzelGorunum;

	public XtraForm AktifGomuluForm => _aktifGomuluForm;

	public string AktifSayfaAdi => _aktifSayfa;

	public AnaForm()
		: this(new OptikDbContext(), dbDisposible: true)
	{
	}

	public AnaForm(OptikDbContext db, bool dbDisposible = false)
	{
		_db = db ?? throw new ArgumentNullException("db");
		_dbDisposible = dbDisposible;
		_urunServis = new UrunYonetimServisi(_db);
		_satisServis = new SatisServisi(_db);
		_aiServis = new GeminiOptikAsistanServisi();
		InitializeUi();
		try
		{
			VeritabaniBaslatici.BaslatVeOrnekVeriEkle(_db);
			VerileriYenile();
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show(this, "Veritabanı başlatılamadı. Uygulama sınırlı verilerle açıldı.\n" + ex.Message, "Başlangıç hatası", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private void InitializeUi()
	{
		StitchTemaYonetici.FormuStille(this, "Yönetim Paneli");
		MinimumSize = new Size(1180, 740);
		base.Size = new Size(1440, 900);
		base.StartPosition = FormStartPosition.CenterScreen;
		try
		{
			base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch
		{
		}
		Panel value = OlusturSolMenu();
		base.Controls.Add(value);
		_icerikHost.Dock = DockStyle.Fill;
		_icerikHost.BackColor = StitchTemaYonetici.TuvalArkaPlan;
		base.Controls.Add(_icerikHost);
		_icerikHost.BringToFront();
		OlusturDashboardGorunumu();
		_icerikHost.Controls.Add(_dashboardPanel);
		StitchTemaYonetici.KontrolleriStille(this);
		AktifMenuyuVurgula("Yönetim Paneli");
	}

	private Panel OlusturSolMenu()
	{
		Panel obj = new Panel
		{
			Dock = DockStyle.Left,
			Width = 236,
			BackColor = SidebarArkaPlan
		};
		Panel panel = new Panel
		{
			Dock = DockStyle.Bottom,
			Height = 76,
			Padding = new Padding(14, 8, 14, 14),
			BackColor = SidebarArkaPlan
		};
		YuvarlakKartPanel yuvarlakKartPanel = new YuvarlakKartPanel
		{
			Dock = DockStyle.Fill,
			KoseYaricapi = 10,
			YuzeyRengi = SidebarAktifBg,
			KenarlikRengi = Color.FromArgb(55, 67, 78),
			GolgeGoster = false,
			Padding = new Padding(12, 8, 10, 8)
		};
		Label value = new Label
		{
			Text = "●  Yerel Mağaza",
			Dock = DockStyle.Top,
			Height = 19,
			ForeColor = Color.FromArgb(45, 212, 191),
			Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
			BackColor = Color.Transparent
		};
		Label value2 = new Label
		{
			Text = "    SQLite Aktif • Hazır",
			Dock = DockStyle.Top,
			Height = 16,
			ForeColor = Color.FromArgb(156, 163, 175),
			Font = new Font("Segoe UI", 7.8f),
			BackColor = Color.Transparent
		};
		yuvarlakKartPanel.Controls.Add(value2);
		yuvarlakKartPanel.Controls.Add(value);
		panel.Controls.Add(yuvarlakKartPanel);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 82,
			BackColor = SidebarArkaPlan
		};
		YuvarlakIkonKutu value3 = new YuvarlakIkonKutu
		{
			IkonTuru = StitchIkonTuru.Logo,
			KutuRengi = StitchTemaYonetici.OptikTurkuaz,
			IkonRengi = Color.White,
			KoseYaricapi = 10,
			Location = new Point(18, 22),
			Size = new Size(38, 38)
		};
		Label value4 = new Label
		{
			Text = "OPTIKA",
			Location = new Point(66, 20),
			Size = new Size(154, 24),
			ForeColor = Color.White,
			Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
			BackColor = Color.Transparent
		};
		Label value5 = new Label
		{
			Text = "Mağaza Yönetimi",
			Location = new Point(67, 44),
			Size = new Size(154, 18),
			ForeColor = Color.FromArgb(148, 163, 184),
			Font = new Font("Segoe UI", 8.5f),
			BackColor = Color.Transparent
		};
		panel2.Controls.Add(value3);
		panel2.Controls.Add(value4);
		panel2.Controls.Add(value5);
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			FlowDirection = FlowDirection.TopDown,
			WrapContents = false,
			AutoScroll = true,
			Padding = new Padding(12, 8, 12, 8),
			BackColor = SidebarArkaPlan
		};
		NavEkle(flowLayoutPanel, "Yönetim Paneli", "⌂", DashboardGoster);
		NavEkle(flowLayoutPanel, "Müşteriler", "◉", delegate
		{
			SayfaGom("Müşteriler", () => new MusteriForm(_db));
		});
		NavEkle(flowLayoutPanel, "Reçeteler", "▤", delegate
		{
			SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis));
		});
		NavEkle(flowLayoutPanel, "Ürün ve Stok", "◈", delegate
		{
			SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis));
		});
		NavEkle(flowLayoutPanel, "Satış ve Kasa", "₺", delegate
		{
			SayfaGom("Satış ve Kasa", () => new SatisForm(_db, _satisServis));
		});
		NavEkle(flowLayoutPanel, "Randevular", "◷", RandevularGorunumunuGoster);
		NavEkle(flowLayoutPanel, "Raporlar", "◩", delegate
		{
			SayfaGom("Raporlar", () => new RaporGrafikForm(_db, _urunServis, _satisServis));
		});
		NavEkle(flowLayoutPanel, "Yapay Zekâ Asistanı", "✦", delegate
		{
			SayfaGom("Yapay Zekâ Asistanı", () => new AiAsistanForm(_db, _aiServis, _satisServis));
		});
		NavEkle(flowLayoutPanel, "Ayarlar", "⚙", delegate
		{
			SayfaGom("Ayarlar", () => new AyarlarForm(_db));
		});
		obj.Controls.Add(flowLayoutPanel);
		obj.Controls.Add(panel2);
		obj.Controls.Add(panel);
		return obj;
	}

	private void NavEkle(FlowLayoutPanel nav, string ad, string ikon, Action eylem)
	{
		YuvarlakKartPanel yuvarlakKartPanel = new YuvarlakKartPanel
		{
			Width = 210,
			Height = 42,
			Margin = new Padding(0, 2, 0, 2),
			KoseYaricapi = 9,
			YuzeyRengi = SidebarArkaPlan,
			KenarlikRengi = SidebarArkaPlan,
			GolgeGoster = false,
			Padding = new Padding(4, 2, 4, 2)
		};
		SimpleButton simpleButton = new SimpleButton
		{
			Text = "  " + ikon + "   " + ad,
			Tag = ad,
			Dock = DockStyle.Fill,
			ButtonStyle = BorderStyles.NoBorder,
			ShowFocusRectangle = DefaultBoolean.False,
			Cursor = Cursors.Hand
		};
		simpleButton.LookAndFeel.UseDefaultLookAndFeel = false;
		simpleButton.LookAndFeel.Style = LookAndFeelStyle.Flat;
		simpleButton.Appearance.BackColor = SidebarArkaPlan;
		simpleButton.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
		simpleButton.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
		simpleButton.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
		simpleButton.Appearance.TextOptions.VAlignment = VertAlignment.Center;
		simpleButton.Appearance.Options.UseBackColor = true;
		simpleButton.Appearance.Options.UseForeColor = true;
		simpleButton.Appearance.Options.UseFont = true;
		simpleButton.Appearance.Options.UseTextOptions = true;
		simpleButton.AppearanceHovered.BackColor = SidebarHoverBg;
		simpleButton.AppearanceHovered.ForeColor = Color.White;
		simpleButton.AppearanceHovered.Options.UseBackColor = true;
		simpleButton.AppearanceHovered.Options.UseForeColor = true;
		simpleButton.Click += delegate
		{
			try
			{
				eylem?.Invoke();
			}
			catch (Exception ex)
			{
				XtraMessageBox.Show(this, "Sayfa açılamadı.\n" + ex.Message, "Gezinme hatası", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		};
		yuvarlakKartPanel.Controls.Add(simpleButton);
		nav.Controls.Add(yuvarlakKartPanel);
		_navOgeleri[ad] = new NavOgesi(yuvarlakKartPanel, simpleButton);
	}

	private void AktifMenuyuVurgula(string sayfaAdi)
	{
		_aktifSayfa = sayfaAdi;
		Text = sayfaAdi + " | OPTIKA";
		foreach (KeyValuePair<string, NavOgesi> item in _navOgeleri)
		{
			bool flag = item.Key == sayfaAdi;
			NavOgesi value = item.Value;
			value.Kapsayici.YuzeyRengi = (flag ? SidebarAktifBg : SidebarArkaPlan);
			value.Kapsayici.KenarlikRengi = (flag ? Color.FromArgb(56, 68, 80) : SidebarArkaPlan);
			value.Kapsayici.Invalidate();
			value.Buton.Appearance.BackColor = (flag ? SidebarAktifBg : SidebarArkaPlan);
			value.Buton.Appearance.ForeColor = (flag ? Color.White : Color.FromArgb(203, 213, 225));
			value.Buton.Appearance.Font = new Font("Segoe UI", 9.5f, flag ? FontStyle.Bold : FontStyle.Regular);
		}
	}

	private void SayfaGom(string sayfaAdi, Func<XtraForm> formOlusturucu)
	{
		_icerikHost.SuspendLayout();
		try
		{
			GomuluGorunumuTemizle();
			_dashboardPanel.Visible = false;
			XtraForm xtraForm = formOlusturucu();
			xtraForm.TopLevel = false;
			xtraForm.FormBorderStyle = FormBorderStyle.None;
			xtraForm.Dock = DockStyle.Fill;
			xtraForm.MinimumSize = Size.Empty;
			_aktifGomuluForm = xtraForm;
			_icerikHost.Controls.Add(xtraForm);
			xtraForm.Show();
			xtraForm.BringToFront();
			AktifMenuyuVurgula(sayfaAdi);
		}
		finally
		{
			_icerikHost.ResumeLayout(performLayout: true);
		}
	}

	private void DashboardGoster()
	{
		_icerikHost.SuspendLayout();
		try
		{
			GomuluGorunumuTemizle();
			_dashboardPanel.Visible = true;
			_dashboardPanel.BringToFront();
			AktifMenuyuVurgula("Yönetim Paneli");
			VerileriYenile();
		}
		finally
		{
			_icerikHost.ResumeLayout(performLayout: true);
		}
	}

	private void GomuluGorunumuTemizle()
	{
		if (_aktifGomuluForm != null)
		{
			XtraForm aktifGomuluForm = _aktifGomuluForm;
			_aktifGomuluForm = null;
			_icerikHost.Controls.Remove(aktifGomuluForm);
			aktifGomuluForm.Close();
			aktifGomuluForm.Dispose();
		}
		if (_aktifOzelGorunum != null)
		{
			Control aktifOzelGorunum = _aktifOzelGorunum;
			_aktifOzelGorunum = null;
			_icerikHost.Controls.Remove(aktifOzelGorunum);
			aktifOzelGorunum.Dispose();
		}
	}

	private void RandevularGorunumunuGoster()
	{
		_icerikHost.SuspendLayout();
		try
		{
			GomuluGorunumuTemizle();
			_dashboardPanel.Visible = false;
			Panel panel = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = StitchTemaYonetici.TuvalArkaPlan,
				Padding = new Padding(24, 18, 24, 22)
			};
			PanelControl ust = StitchTemaYonetici.UstBaslikOlustur("Randevu ve Kontrol Takibi", "Müşteri muayene tarihleri ve yıllık reçete yenileme takvimi");
			ust.Dock = DockStyle.Top;
			SimpleButton hizliReceteBtn = new SimpleButton
			{
				Text = "+ Yeni Muayene / Reçete",
				Width = 185,
				Height = 38,
				Anchor = (AnchorStyles.Top | AnchorStyles.Right)
			};
			StitchTemaYonetici.BirincilButonStille(hizliReceteBtn);
			hizliReceteBtn.Click += delegate
			{
				SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis));
			};
			ust.Controls.Add(hizliReceteBtn);
			ust.Resize += delegate
			{
				hizliReceteBtn.Location = new Point(ust.ClientSize.Width - hizliReceteBtn.Width - 20, 26);
			};
			YuvarlakKartPanel yuvarlakKartPanel = new YuvarlakKartPanel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(18)
			};
			GridControl gridControl = new GridControl
			{
				Dock = DockStyle.Fill
			};
			GridView gridView = (GridView)(gridControl.MainView = new GridView(gridControl));
			StitchTemaYonetici.GridStille(gridView);
			var dataSource = (from r in (from r in _db.Receteler.AsNoTracking().Include((GozRecetesi r) => r.Musteri)
					orderby r.MuayeneTarihi descending
					select r).ToList()
				select new
				{
					Musteri = (r.Musteri?.AdSoyad ?? "Bilinmeyen Müşteri"),
					Telefon = (r.Musteri?.Telefon ?? "—"),
					Doktor = r.DoktorAdi,
					SonMuayene = r.MuayeneTarihi.ToString("dd.MM.yyyy", _trKultur),
					OnerilenKontrol = r.MuayeneTarihi.AddYears(1).ToString("dd.MM.yyyy", _trKultur),
					Durum = (r.GecerliMi() ? $"Reçete geçerli • {(r.MuayeneTarihi.AddYears(1) - DateTime.Today).Days} gün" : "Kontrol zamanı geldi")
				}).ToList();
			gridControl.DataSource = dataSource;
			LabelControl bosDurum = StitchTemaYonetici.BosDurumOlustur("Henüz reçete randevusu bulunamadı. Yeni muayene / reçete düğmesiyle kayıt ekleyin.");
			bosDurum.Visible = dataSource.Count == 0;
			Panel gridHost = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = StitchTemaYonetici.KartBeyaz
			};
			gridHost.Controls.Add(gridControl);
			gridHost.Controls.Add(bosDurum);
			OptikTema.SetColumnCaptions(gridView, ("Musteri", "Müşteri"), ("Telefon", "Telefon"), ("Doktor", "Doktor"), ("SonMuayene", "Son Muayene"), ("OnerilenKontrol", "Önerilen Kontrol"), ("Durum", "Takip Durumu"));
			gridView.BestFitColumns();
			Panel value = new Panel
			{
				Dock = DockStyle.Top,
				Height = 16,
				BackColor = StitchTemaYonetici.TuvalArkaPlan
			};
			yuvarlakKartPanel.Controls.Add(gridHost);
			panel.Controls.Add(yuvarlakKartPanel);
			panel.Controls.Add(value);
			panel.Controls.Add(ust);
			_aktifOzelGorunum = panel;
			_icerikHost.Controls.Add(panel);
			panel.BringToFront();
			AktifMenuyuVurgula("Randevular");
		}
		finally
		{
			_icerikHost.ResumeLayout(performLayout: true);
		}
	}

	private void OlusturDashboardGorunumu()
	{
		_dashboardPanel.Dock = DockStyle.Fill;
		_dashboardPanel.BackColor = StitchTemaYonetici.TuvalArkaPlan;
		Panel topBar = new Panel
		{
			Dock = DockStyle.Top,
			Height = 76,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Padding = new Padding(26, 14, 24, 14)
		};
		topBar.Paint += delegate(object _, PaintEventArgs e)
		{
			using Pen pen = new Pen(StitchTemaYonetici.KenarlikGri);
			e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
		};
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 3,
			RowCount = 1,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Margin = Padding.Empty
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		Panel panel = new Panel
		{
			Width = 205,
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		Label value = new Label
		{
			Text = "Yönetim Paneli",
			Dock = DockStyle.Top,
			Height = 28,
			Font = new Font("Segoe UI", 16f, FontStyle.Bold),
			ForeColor = StitchTemaYonetici.MetinKoyu
		};
		Label value2 = new Label
		{
			Text = DateTime.Now.ToString("d MMMM yyyy", _trKultur),
			Dock = DockStyle.Top,
			Height = 18,
			Font = new Font("Segoe UI", 8.8f),
			ForeColor = StitchTemaYonetici.MetinSoluk
		};
		panel.Controls.Add(value2);
		panel.Controls.Add(value);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(12, 4, 18, 4),
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		YuvarlakKartPanel yuvarlakKartPanel = new YuvarlakKartPanel
		{
			Dock = DockStyle.Fill,
			KoseYaricapi = 10,
			YuzeyRengi = Color.FromArgb(245, 247, 250),
			KenarlikRengi = StitchTemaYonetici.KenarlikGri,
			GolgeGoster = false,
			Padding = new Padding(12, 7, 12, 5)
		};
		_aramaKutusu.Dock = DockStyle.Fill;
		_aramaKutusu.BorderStyle = BorderStyles.NoBorder;
		_aramaKutusu.Properties.Appearance.BackColor = Color.FromArgb(245, 247, 250);
		_aramaKutusu.Properties.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
		_aramaKutusu.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
		_aramaKutusu.Properties.Appearance.Options.UseBackColor = true;
		_aramaKutusu.Properties.Appearance.Options.UseForeColor = true;
		_aramaKutusu.Properties.Appearance.Options.UseFont = true;
		_aramaKutusu.Properties.NullValuePrompt = "\ud83d\udd0d  Müşteri, TC No, reçete veya barkod ara…";
		_aramaKutusu.Properties.NullValuePromptShowForEmptyValue = true;
		_aramaKutusu.EditValueChanged += delegate
		{
			DashboardTablosunuFiltrele();
		};
		yuvarlakKartPanel.Controls.Add(_aramaKutusu);
		panel2.Controls.Add(yuvarlakKartPanel);
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Padding = new Padding(0, 4, 0, 0),
			Margin = Padding.Empty
		};
		SimpleButton simpleButton = new SimpleButton
		{
			Text = "+ Yeni Reçete",
			Width = 122,
			Height = 38,
			Margin = new Padding(0, 0, 8, 0)
		};
		StitchTemaYonetici.IkincilButonStille(simpleButton);
		simpleButton.Click += delegate
		{
			SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis));
		};
		SimpleButton simpleButton2 = new SimpleButton
		{
			Text = "+ Yeni Satış",
			Width = 114,
			Height = 38,
			Margin = new Padding(0, 0, 8, 0)
		};
		StitchTemaYonetici.BirincilButonStille(simpleButton2);
		simpleButton2.Click += delegate
		{
			SayfaGom("Satış ve Kasa", () => new SatisForm(_db, _satisServis));
		};
		SimpleButton simpleButton3 = new SimpleButton
		{
			Text = "↻",
			Width = 38,
			Height = 38,
			Margin = new Padding(0, 0, 14, 0)
		};
		StitchTemaYonetici.IkincilButonStille(simpleButton3);
		simpleButton3.ToolTip = "Verileri yenile";
		simpleButton3.Click += delegate
		{
			VerileriYenile();
		};
		YuvarlakAvatar yuvarlakAvatar = new YuvarlakAvatar
		{
			Text = "AH",
			ArkaPlanRengi = StitchTemaYonetici.OptikTurkuaz,
			Size = new Size(36, 36),
			Margin = new Padding(0, 1, 8, 0)
		};
		Panel panel3 = new Panel
		{
			Width = 118,
			Height = 38,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Margin = Padding.Empty
		};
		panel3.Controls.Add(new Label
		{
				Text = StitchTemaYonetici.KullaniciRol,
			Dock = DockStyle.Bottom,
			Height = 16,
			Font = new Font("Segoe UI", 7.8f),
			ForeColor = StitchTemaYonetici.MetinSoluk
		});
		panel3.Controls.Add(new Label
		{
				Text = StitchTemaYonetici.KullaniciAdi,
			Dock = DockStyle.Top,
			Height = 20,
			Font = new Font("Segoe UI", 9f, FontStyle.Bold),
			ForeColor = StitchTemaYonetici.MetinKoyu
		});
		flowLayoutPanel.Controls.AddRange(new Control[5] { simpleButton, simpleButton2, simpleButton3, yuvarlakAvatar, panel3 });
		tableLayoutPanel.Controls.Add(panel, 0, 0);
		tableLayoutPanel.Controls.Add(panel2, 1, 0);
		tableLayoutPanel.Controls.Add(flowLayoutPanel, 2, 0);
		topBar.Controls.Add(tableLayoutPanel);
		Panel panel4 = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			Padding = new Padding(24, 20, 24, 22)
		};
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 136,
			ColumnCount = 4,
			RowCount = 1,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			Padding = new Padding(0, 0, 0, 16)
		};
		for (int num = 0; num < 4; num++)
		{
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
		}
		tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel2.Controls.Add(StitchKpiKarti("Günlük Ciro", "₺0,00", "BUGÜN", StitchIkonTuru.Kasa, Color.FromArgb(204, 251, 241), StitchTemaYonetici.OptikTurkuaz, StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, new Padding(0, 0, 10, 0), out _ciroDegeri), 0, 0);
		tableLayoutPanel2.Controls.Add(StitchKpiKarti("Günlük Satışlar", "0", "BUGÜNÜN SATIŞI", StitchIkonTuru.Gozluk, Color.FromArgb(224, 231, 255), Color.FromArgb(79, 70, 229), Color.FromArgb(204, 251, 241), StitchTemaYonetici.YesilTamamYazi, new Padding(6, 0, 10, 0), out _siparisDegeri), 1, 0);
		tableLayoutPanel2.Controls.Add(StitchKpiKarti("Kayıtlı Müşteri", "0", "TOPLAM", StitchIkonTuru.Musteriler, Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, new Padding(6, 0, 10, 0), out _musteriDegeri), 2, 0);
		tableLayoutPanel2.Controls.Add(StitchKpiKarti("Kritik Stok", "0 Ürün", "Acil Sipariş", StitchIkonTuru.Uyari, StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, new Padding(6, 0, 0, 0), out _stokDegeri), 3, 0);
		TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			Margin = Padding.Empty
		};
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		BuildOrdersCard(tableLayoutPanel3);
		BuildRightCards(tableLayoutPanel3);
		panel4.Controls.Add(tableLayoutPanel3);
		panel4.Controls.Add(tableLayoutPanel2);
		_dashboardPanel.Controls.Add(panel4);
		_dashboardPanel.Controls.Add(topBar);
	}

	private static YuvarlakKartPanel StitchKpiKarti(string baslik, string deger, string rozetMetni, StitchIkonTuru ikonTuru, Color ikonKutuBg, Color ikonRengi, Color rozetBg, Color rozetYazi, Padding margin, out LabelControl degerLabel)
	{
		YuvarlakKartPanel obj = new YuvarlakKartPanel
		{
			Dock = DockStyle.Fill,
			Margin = margin,
			Padding = new Padding(18, 14, 18, 14)
		};
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 2,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Margin = Padding.Empty
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 46f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 54f));
		Label control = new Label
		{
			Text = baslik,
			Dock = DockStyle.Fill,
			Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
			ForeColor = StitchTemaYonetici.MetinSoluk,
			TextAlign = ContentAlignment.MiddleLeft
		};
		YuvarlakIkonKutu control2 = new YuvarlakIkonKutu
		{
			IkonTuru = ikonTuru,
			KutuRengi = ikonKutuBg,
			IkonRengi = ikonRengi,
			Size = new Size(36, 36),
			Margin = new Padding(4, 0, 0, 0)
		};
		degerLabel = new LabelControl
		{
			Text = deger,
			Dock = DockStyle.Fill,
			AutoSizeMode = LabelAutoSizeMode.None
		};
		degerLabel.Appearance.Font = new Font("Segoe UI", 21f, FontStyle.Bold);
		degerLabel.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
		degerLabel.Appearance.TextOptions.VAlignment = VertAlignment.Bottom;
		degerLabel.Appearance.Options.UseFont = true;
		degerLabel.Appearance.Options.UseForeColor = true;
		degerLabel.Appearance.Options.UseTextOptions = true;
		YuvarlakRozet control3 = new YuvarlakRozet
		{
			Text = rozetMetni,
			ArkaPlanRengi = rozetBg,
			YaziRengi = rozetYazi,
			Anchor = (AnchorStyles.Bottom | AnchorStyles.Right),
			Margin = new Padding(6, 16, 0, 2)
		};
		tableLayoutPanel.Controls.Add(control, 0, 0);
		tableLayoutPanel.Controls.Add(control2, 1, 0);
		tableLayoutPanel.Controls.Add(degerLabel, 0, 1);
		tableLayoutPanel.Controls.Add(control3, 1, 1);
		obj.Controls.Add(tableLayoutPanel);
		return obj;
	}

	private void BuildOrdersCard(TableLayoutPanel workspace)
	{
		YuvarlakKartPanel yuvarlakKartPanel = new YuvarlakKartPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(20, 18, 20, 16),
			Margin = new Padding(0, 0, 16, 0)
		};
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 56,
			ColumnCount = 2,
			RowCount = 1,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Padding = new Padding(0, 0, 0, 10)
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		panel.Controls.Add(new Label
		{
			Text = "Günlük atölye ve teslimat takibi",
			Dock = DockStyle.Bottom,
			Height = 18,
			Font = new Font("Segoe UI", 8.8f),
			ForeColor = StitchTemaYonetici.MetinSoluk
		});
		panel.Controls.Add(new Label
		{
			Text = "Son Siparişler ve Reçeteler",
			Dock = DockStyle.Top,
			Height = 24,
			Font = new Font("Segoe UI", 12f, FontStyle.Bold),
			ForeColor = StitchTemaYonetici.MetinKoyu
		});
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			AutoSize = true,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			BackColor = StitchTemaYonetici.KartBeyaz,
			Padding = new Padding(0, 6, 0, 0)
		};
		FiltreButonuEkle(flowLayoutPanel, "Tumu", "Tümü");
		FiltreButonuEkle(flowLayoutPanel, "Satış", "Satışlar");
		FiltreButonuEkle(flowLayoutPanel, "Reçete", "Reçeteler");
		tableLayoutPanel.Controls.Add(panel, 0, 0);
		tableLayoutPanel.Controls.Add(flowLayoutPanel, 1, 0);
		_siparisGrid.Dock = DockStyle.Fill;
		_siparisGrid.MainView = _siparisView;
		_siparisGrid.ViewCollection.Add(_siparisView);
		StitchTemaYonetici.GridStille(_siparisView);
		_siparisView.RowHeight = 46;
		_siparisView.FocusedRowChanged += delegate
		{
			SeciliSatiriOnizle();
		};
		_siparisView.RowClick += delegate
		{
			SeciliSatiriOnizle();
		};
		_siparisView.RowCellStyle += delegate(object _, RowCellStyleEventArgs e)
		{
			if (e.Column.FieldName == "Durum")
			{
				string text = e.CellValue?.ToString() ?? string.Empty;
				e.Appearance.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
				e.Appearance.ForeColor = ((text == "Tamamlandı") ? StitchTemaYonetici.YesilTamamYazi : Color.FromArgb(67, 56, 202));
			}
			else if (e.Column.FieldName == "TutarMetni")
			{
				e.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
				e.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
			}
		};
		Panel gridHost = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		_siparisBosDurum = StitchTemaYonetici.BosDurumOlustur("Gösterilecek kayıt bulunamadı. Filtreyi veya arama metnini değiştirin.");
		gridHost.Controls.Add(_siparisGrid);
		gridHost.Controls.Add(_siparisBosDurum);
		yuvarlakKartPanel.Controls.Add(gridHost);
		yuvarlakKartPanel.Controls.Add(tableLayoutPanel);
		workspace.Controls.Add(yuvarlakKartPanel, 0, 0);
		FiltreButonlariniGuncelle();
	}

	private void FiltreButonuEkle(FlowLayoutPanel panel, string anahtar, string etiket)
	{
		SimpleButton simpleButton = new SimpleButton
		{
			Text = etiket,
			Width = 82,
			Height = 32,
			Margin = new Padding(6, 0, 0, 0)
		};
		simpleButton.Click += delegate
		{
			_aktifFiltre = anahtar;
			FiltreButonlariniGuncelle();
			DashboardTablosunuFiltrele();
		};
		panel.Controls.Add(simpleButton);
		_filtreButonlari[anahtar] = simpleButton;
	}

	private void FiltreButonlariniGuncelle()
	{
		foreach (KeyValuePair<string, SimpleButton> item in _filtreButonlari)
		{
			if (item.Key == _aktifFiltre)
			{
				StitchTemaYonetici.BirincilButonStille(item.Value);
			}
			else
			{
				StitchTemaYonetici.IkincilButonStille(item.Value);
			}
		}
	}

	private void BuildRightCards(TableLayoutPanel workspace)
	{
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			RowCount = 2,
			ColumnCount = 1,
			BackColor = StitchTemaYonetici.TuvalArkaPlan,
			Padding = Padding.Empty,
			Margin = Padding.Empty
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 232f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		workspace.Controls.Add(tableLayoutPanel, 1, 0);
		YuvarlakKartPanel yuvarlakKartPanel = new YuvarlakKartPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(18, 16, 18, 16),
			Margin = new Padding(0, 0, 0, 14)
		};
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Top,
			Height = 62,
			ColumnCount = 3,
			RowCount = 1,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel2.Controls.Add(new YuvarlakIkonKutu
		{
			IkonTuru = StitchIkonTuru.Gozluk,
			KutuRengi = Color.FromArgb(204, 251, 241),
			IkonRengi = StitchTemaYonetici.OptikTurkuaz,
			Size = new Size(36, 36)
		}, 0, 0);
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		_onizlemeAltBaslik.Dock = DockStyle.Bottom;
		_onizlemeAltBaslik.Height = 34;
		_onizlemeAltBaslik.Font = new Font("Segoe UI", 8.5f);
		_onizlemeAltBaslik.ForeColor = StitchTemaYonetici.MetinSoluk;
		_onizlemeAltBaslik.Text = "Kayıt seçiniz • PD kayıtta toplam mesafe olarak tutulur";
		panel.Controls.Add(_onizlemeAltBaslik);
		panel.Controls.Add(new Label
		{
			Text = "Hızlı Reçete Önizleme",
			Dock = DockStyle.Top,
			Height = 22,
			Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
			ForeColor = StitchTemaYonetici.MetinKoyu
		});
		tableLayoutPanel2.Controls.Add(panel, 1, 0);
		tableLayoutPanel2.Controls.Add(new YuvarlakRozet
		{
			Text = "Uzak",
			ArkaPlanRengi = Color.FromArgb(241, 245, 249),
			YaziRengi = StitchTemaYonetici.MetinSoluk,
			Margin = new Padding(4, 6, 0, 0)
		}, 2, 0);
		YuvarlakKartPanel yuvarlakKartPanel2 = new YuvarlakKartPanel
		{
			Dock = DockStyle.Fill,
			KoseYaricapi = 10,
			YuzeyRengi = StitchTemaYonetici.KartBeyaz,
			KenarlikRengi = StitchTemaYonetici.KenarlikGri,
			GolgeGoster = false,
			Padding = new Padding(8, 6, 8, 6)
		};
		TableLayoutPanel tableLayoutPanel3 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 5,
			RowCount = 3,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));
		for (int i = 1; i < 5; i++)
		{
			tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18f));
		}
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
		tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
		string[] array = new string[5] { "Göz", "SPH", "CYL", "AX", "PD / göz" };
		for (int j = 0; j < 5; j++)
		{
			tableLayoutPanel3.Controls.Add(new Label
			{
				Text = array[j],
				Dock = DockStyle.Fill,
				Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
				ForeColor = StitchTemaYonetici.MetinSoluk,
				BackColor = Color.FromArgb(248, 250, 252),
				TextAlign = ((j == 0) ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter)
			}, j, 0);
		}
		string[] array2 = new string[2] { "OD (Sağ)", "OS (Sol)" };
		for (int k = 0; k < 2; k++)
		{
			tableLayoutPanel3.Controls.Add(new Label
			{
				Text = array2[k],
				Dock = DockStyle.Fill,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold),
				ForeColor = StitchTemaYonetici.OptikTurkuaz,
				TextAlign = ContentAlignment.MiddleLeft
			}, 0, k + 1);
			for (int l = 0; l < 4; l++)
			{
				Label label = new Label
				{
					Text = "—",
					Dock = DockStyle.Fill,
					Font = new Font("Consolas", 9.5f, FontStyle.Regular),
					ForeColor = StitchTemaYonetici.MetinKoyu,
					TextAlign = ContentAlignment.MiddleCenter
				};
				_receteHucreleri[k, l] = label;
				tableLayoutPanel3.Controls.Add(label, l + 1, k + 1);
			}
		}
		yuvarlakKartPanel2.Controls.Add(tableLayoutPanel3);
		Panel value = new Panel
		{
			Dock = DockStyle.Top,
			Height = 10,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		yuvarlakKartPanel.Controls.Add(yuvarlakKartPanel2);
		yuvarlakKartPanel.Controls.Add(value);
		yuvarlakKartPanel.Controls.Add(tableLayoutPanel2);
		YuvarlakKartPanel yuvarlakKartPanel3 = new YuvarlakKartPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(18, 16, 18, 16),
			Margin = Padding.Empty
		};
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Top,
			Height = 32,
			BackColor = StitchTemaYonetici.KartBeyaz
		};
		Label value2 = new Label
		{
			Text = "Kritik Stok Uyarıları",
			Dock = DockStyle.Left,
			AutoSize = true,
			Font = new Font("Segoe UI", 10.8f, FontStyle.Bold),
			ForeColor = StitchTemaYonetici.MetinKoyu
		};
		LinkLabel linkLabel = new LinkLabel
		{
			Text = "Stok Ekle",
			Dock = DockStyle.Right,
			AutoSize = true,
			LinkColor = StitchTemaYonetici.OptikTurkuaz,
			ActiveLinkColor = StitchTemaYonetici.TurkuazKoyu,
			LinkBehavior = LinkBehavior.HoverUnderline,
			Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
			Padding = new Padding(0, 3, 0, 0)
		};
		linkLabel.Click += delegate
		{
			SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis));
		};
		panel2.Controls.Add(linkLabel);
		panel2.Controls.Add(value2);
		_kritikStokListePanel.Dock = DockStyle.Fill;
		_kritikStokListePanel.FlowDirection = FlowDirection.TopDown;
		_kritikStokListePanel.WrapContents = false;
		_kritikStokListePanel.AutoScroll = true;
		_kritikStokListePanel.BackColor = StitchTemaYonetici.KartBeyaz;
		_kritikStokListePanel.Padding = new Padding(0, 6, 0, 0);
		_kritikStokListePanel.Resize += delegate
		{
			foreach (Control control in _kritikStokListePanel.Controls)
			{
				control.Width = Math.Max(180, _kritikStokListePanel.ClientSize.Width - 6);
			}
		};
		yuvarlakKartPanel3.Controls.Add(_kritikStokListePanel);
		yuvarlakKartPanel3.Controls.Add(panel2);
		tableLayoutPanel.Controls.Add(yuvarlakKartPanel, 0, 0);
		tableLayoutPanel.Controls.Add(yuvarlakKartPanel3, 0, 1);
	}

	public void VerileriYenile()
	{
		try
		{
			DateTime bugun = DateTime.Today;
			List<SatisKaydi> list = (from x in _db.Satislar.AsNoTracking()
				where x.SatisTarihi >= bugun
				select x).ToList();
			_ciroDegeri.Text = OptikTema.FormatMoney(list.Sum((SatisKaydi x) => x.ToplamTutar));
			_siparisDegeri.Text = list.Count.ToString(_trKultur);
			_musteriDegeri.Text = _db.Musteriler.Count().ToString(_trKultur);
			List<OptikUrun> list2 = _urunServis.KritikStokUrunleriGetir() ?? new List<OptikUrun>();
			_stokDegeri.Text = $"{list2.Count} Ürün";
			IEnumerable<DashboardSatiri> first = from x in (from x in _db.Satislar.AsNoTracking().Include((SatisKaydi x) => x.Musteri)
					orderby x.SatisTarihi descending
					select x).Take(25).ToList()
				select new DashboardSatiri
				{
					Tarih = x.SatisTarihi,
					Tur = "Satış",
					Kisi = (x.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş"),
					Aciklama = (string.IsNullOrWhiteSpace(x.OdemeTipi) ? "Ödeme bilgisi yok" : OptikTema.DisplayPayment(x.OdemeTipi)),
					Durum = "Tamamlandı",
					TutarMetni = OptikTema.FormatMoney(x.ToplamTutar),
					ReceteId = x.GozRecetesiId
				};
			IEnumerable<DashboardSatiri> second = from x in (from x in _db.Receteler.AsNoTracking().Include((GozRecetesi x) => x.Musteri)
					orderby x.MuayeneTarihi descending
					select x).Take(25).ToList()
				select new DashboardSatiri
				{
					Tarih = x.MuayeneTarihi,
					Tur = "Reçete",
					Kisi = (x.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş"),
					Aciklama = (string.IsNullOrWhiteSpace(x.DoktorAdi) ? "Doktor bilgisi yok" : x.DoktorAdi),
					Durum = (x.GecerliMi() ? "Aktif Reçete" : "Süresi Doldu"),
					TutarMetni = "—",
					ReceteId = x.Id
				};
			_tumDashboardSatirlari = (from x in first.Concat(second)
				orderby x.Tarih descending
				select x).Take(30).ToList();
			DashboardTablosunuFiltrele();
			KritikStokListesiniDoldur(list2);
		}
		catch (Exception ex)
		{
			XtraMessageBox.Show(this, "Gösterge paneli verileri yüklenemedi.\n" + ex.Message, "Veri yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private void KritikStokListesiniDoldur(List<OptikUrun> kritik)
	{
		_kritikStokListePanel.SuspendLayout();
		try
		{
			_kritikStokListePanel.Controls.Clear();
			int width = Math.Max(220, _kritikStokListePanel.ClientSize.Width - 6);
			if (kritik.Count == 0)
			{
				_kritikStokListePanel.Controls.Add(new Label
				{
					Text = $"Tüm ürünlerde stok {5} adedin üzerinde.",
					Width = width,
					Height = 36,
					Font = new Font("Segoe UI", 9.2f),
					ForeColor = StitchTemaYonetici.YesilTamamYazi
				});
				return;
			}
			foreach (OptikUrun item in kritik.Take(5))
			{
				Panel satir = new Panel
				{
					Width = width,
					Height = 56,
					BackColor = StitchTemaYonetici.KartBeyaz,
					Margin = new Padding(0, 0, 0, 4),
					Cursor = Cursors.Hand
				};
				satir.Paint += delegate(object _, PaintEventArgs e)
				{
					using Pen pen = new Pen(Color.FromArgb(241, 245, 249));
					e.Graphics.DrawLine(pen, 0, satir.Height - 1, satir.Width, satir.Height - 1);
				};
				satir.Click += delegate
				{
					SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis));
				};
				YuvarlakRozet value = new YuvarlakRozet
				{
					Text = $"{item.StokAdedi} adet",
					ArkaPlanRengi = StitchTemaYonetici.KirmiziKritikBg,
					YaziRengi = StitchTemaYonetici.KirmiziKritikYazi,
					Dock = DockStyle.Right
				};
				Panel panel = new Panel
				{
					Dock = DockStyle.Right,
					Width = 72,
					Padding = new Padding(0, 14, 0, 14),
					BackColor = StitchTemaYonetici.KartBeyaz
				};
				panel.Controls.Add(value);
				Panel panel2 = new Panel
				{
					Dock = DockStyle.Fill,
					BackColor = StitchTemaYonetici.KartBeyaz,
					Padding = new Padding(0, 6, 8, 6)
				};
				panel2.Controls.Add(new Label
				{
					Text = $"{OptikTema.DisplayCategory(item.KategoriAdi)} • {item.Barkod} • Eşik ≤ {5}",
					Dock = DockStyle.Bottom,
					Height = 18,
					Font = new Font("Segoe UI", 8.2f),
					ForeColor = StitchTemaYonetici.MetinSoluk
				});
				panel2.Controls.Add(new Label
				{
					Text = item.Marka + " " + item.ModelAdi,
					Dock = DockStyle.Top,
					Height = 22,
					Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
					ForeColor = StitchTemaYonetici.MetinKoyu
				});
				satir.Controls.Add(panel2);
				satir.Controls.Add(panel);
				_kritikStokListePanel.Controls.Add(satir);
			}
		}
		finally
		{
			_kritikStokListePanel.ResumeLayout(performLayout: true);
		}
	}

	private void DashboardTablosunuFiltrele()
	{
		string arama = _aramaKutusu.Text?.Trim() ?? string.Empty;
		List<DashboardSatiri> dataSource = (from x in _tumDashboardSatirlari
			where _aktifFiltre == "Tumu" || x.Tur == _aktifFiltre
			where string.IsNullOrEmpty(arama) || x.Kisi.Contains(arama, StringComparison.CurrentCultureIgnoreCase) || x.Aciklama.Contains(arama, StringComparison.CurrentCultureIgnoreCase) || x.Tur.Contains(arama, StringComparison.CurrentCultureIgnoreCase) || x.TutarMetni.Contains(arama, StringComparison.CurrentCultureIgnoreCase)
			select x).ToList();
		_siparisGrid.DataSource = dataSource;
		if (_siparisBosDurum != null)
		{
			_siparisBosDurum.Visible = dataSource.Count == 0;
			if (_siparisBosDurum.Visible) _siparisBosDurum.BringToFront();
		}
		GridKolonlariniAyarla();
		SeciliSatiriOnizle();
	}

	private void GridKolonlariniAyarla()
	{
		GridColumn gridColumn = _siparisView.Columns["Tarih"];
		if (gridColumn != null)
		{
			gridColumn.Caption = "Tarih";
			gridColumn.DisplayFormat.FormatType = FormatType.DateTime;
			gridColumn.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
		}
		GridColumn gridColumn2 = _siparisView.Columns["Tur"];
		if (gridColumn2 != null)
		{
			gridColumn2.Caption = "Tür";
		}
		GridColumn gridColumn3 = _siparisView.Columns["Kisi"];
		if (gridColumn3 != null)
		{
			gridColumn3.Caption = "Müşteri";
		}
		GridColumn gridColumn4 = _siparisView.Columns["Aciklama"];
		if (gridColumn4 != null)
		{
			gridColumn4.Caption = "Açıklama";
		}
		GridColumn gridColumn5 = _siparisView.Columns["Durum"];
		if (gridColumn5 != null)
		{
			gridColumn5.Caption = "Durum";
		}
		GridColumn gridColumn6 = _siparisView.Columns["TutarMetni"];
		if (gridColumn6 != null)
		{
			gridColumn6.Caption = "Tutar";
			gridColumn6.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
			gridColumn6.AppearanceCell.Options.UseTextOptions = true;
		}
		GridColumn gridColumn7 = _siparisView.Columns["ReceteId"];
		if (gridColumn7 != null)
		{
			gridColumn7.Visible = false;
		}
		_siparisView.BestFitColumns();
	}

	private void SeciliSatiriOnizle()
	{
		try
		{
			object focusedRow = _siparisView.GetFocusedRow();
			DashboardSatiri satir = focusedRow as DashboardSatiri;
			if (satir == null)
			{
				Temizle("Tablodan bir kayıt seçin");
				return;
			}
			if (!satir.ReceteId.HasValue)
			{
				Temizle(satir.Kisi + " • Reçetesiz satış");
				return;
			}
			GozRecetesi gozRecetesi = _db.Receteler.AsNoTracking().Include((GozRecetesi x) => x.Musteri).FirstOrDefault((GozRecetesi x) => x.Id == satir.ReceteId.Value);
			if (gozRecetesi == null)
			{
				Temizle(satir.Kisi + " • Reçete bulunamadı");
				return;
			}
			double pdToplam = gozRecetesi.PdMesafesi;
			string pdToplamMetni = pdToplam.ToString("0.0", CultureInfo.InvariantCulture);
			string pdGozeMetni = (pdToplam / 2.0).ToString("0.0", CultureInfo.InvariantCulture);
			_onizlemeAltBaslik.Text = $"{gozRecetesi.Musteri?.AdSoyad ?? satir.Kisi} • {gozRecetesi.DoktorAdi} ({gozRecetesi.MuayeneTarihi:dd.MM.yyyy}) • PD toplamı: {pdToplamMetni} mm / göz başına: {pdGozeMetni} mm";
			_receteHucreleri[0, 0].Text = gozRecetesi.SagSph.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
			_receteHucreleri[0, 1].Text = gozRecetesi.SagCyl.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
			_receteHucreleri[0, 2].Text = $"{gozRecetesi.SagAks}°";
			_receteHucreleri[0, 3].Text = $"{pdGozeMetni} mm";
			_receteHucreleri[1, 0].Text = gozRecetesi.SolSph.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
			_receteHucreleri[1, 1].Text = gozRecetesi.SolCyl.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
			_receteHucreleri[1, 2].Text = $"{gozRecetesi.SolAks}°";
			_receteHucreleri[1, 3].Text = $"{pdGozeMetni} mm";
		}
		catch
		{
			Temizle("Önizleme yüklenemedi");
		}
		void Temizle(string bilgi)
		{
			_onizlemeAltBaslik.Text = bilgi;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					_receteHucreleri[i, j].Text = "—";
				}
			}
		}
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		GomuluGorunumuTemizle();
		_aiServis.Dispose();
		if (_dbDisposible)
		{
			_db.Dispose();
		}
		base.OnFormClosed(e);
	}
}
