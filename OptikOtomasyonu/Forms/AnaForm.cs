using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Google Stitch Luxury-Clinical tasarımına birebir uyumlu, tek pencereli (Single-Window)
    /// ana çalışma alanı kabuğu. Sol menüdeki her ekran pop-up açmadan doğrudan gömülür.
    /// </summary>
    public partial class AnaForm : XtraForm
    {
        private const int KritikStokEsigi = 5;
        private static readonly Color SidebarArkaPlan = Color.FromArgb(28, 35, 41);     // #1C2329 (Stitch dark slate)
        private static readonly Color SidebarAktifBg = Color.FromArgb(43, 53, 62);      // #2B353E
        private static readonly Color SidebarHoverBg = Color.FromArgb(36, 45, 53);      // #242D35

        private readonly OptikDbContext _db;
        private readonly bool _dbDisposible;
        private readonly UrunYonetimServisi _urunServis;
        private readonly SatisServisi _satisServis;
        private readonly GeminiOptikAsistanServisi _aiServis;
        private readonly CultureInfo _trKultur = CultureInfo.GetCultureInfo("tr-TR");

        private readonly Panel _icerikHost = new();
        private readonly Panel _dashboardPanel = new();
        private readonly Dictionary<string, NavOgesi> _navOgeleri = new();

        private readonly GridControl _siparisGrid = new();
        private readonly GridView _siparisView = new();
        private readonly StitchAramaKutusu _aramaKutusu = new();
        private readonly Dictionary<string, StitchButon> _filtreButonlari = new();

        private readonly Label _onizlemeAltBaslik = new();
        private readonly Label[,] _receteHucreleri = new Label[2, 4];
        private readonly FlowLayoutPanel _kritikStokListePanel = new();

        private LabelControl _ciroDegeri;
        private LabelControl _siparisDegeri;
        private LabelControl _musteriDegeri;
        private LabelControl _stokDegeri;

        private List<DashboardSatiri> _tumDashboardSatirlari = new();
        private string _aktifFiltre = "Tumu";
        private string _aktifSayfa = "Yönetim Paneli";
        private XtraForm _aktifGomuluForm;
        private Control _aktifOzelGorunum;

        public AnaForm()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            _db = new OptikDbContext();
            _dbDisposible = true;
            _urunServis = new UrunYonetimServisi(_db);
            _satisServis = new SatisServisi(_db);
            _aiServis = new GeminiOptikAsistanServisi();

            Controls.Clear();
            InitializeUi();

            try
            {
                VeritabaniBaslatici.BaslatVeOrnekVeriEkle(_db);
                VerileriYenile();
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(
                    this,
                    "Veritabanı başlatılamadı. Uygulama sınırlı verilerle açıldı.\n" + ex.Message,
                    "Başlangıç hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        public AnaForm(OptikDbContext db, bool dbDisposible = false)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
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
                StitchMesajKutusu.Show(
                    this,
                    "Veritabanı başlatılamadı. Uygulama sınırlı verilerle açıldı.\n" + ex.Message,
                    "Başlangıç hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        public XtraForm AktifGomuluForm => _aktifGomuluForm;
        public string AktifSayfaAdi => _aktifSayfa;

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Yönetim Paneli");
            MinimumSize = new Size(1180, 740);
            Size = new Size(1440, 900);
            StartPosition = FormStartPosition.CenterScreen;
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }

            var sidebar = OlusturSolMenu();
            Controls.Add(sidebar);

            _icerikHost.Dock = DockStyle.Fill;
            _icerikHost.BackColor = StitchTemaYonetici.TuvalArkaPlan;
            Controls.Add(_icerikHost);
            _icerikHost.BringToFront();

            OlusturDashboardGorunumu();
            _icerikHost.Controls.Add(_dashboardPanel);
            AktifMenuyuVurgula("Yönetim Paneli");
        }

        private Panel OlusturSolMenu()
        {
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 236,
                BackColor = SidebarArkaPlan
            };

            // Alt Şube / SQLite Durum Kartı (Yuvarlak koyu kart + yeşil nokta)
            var altKapsayici = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 76,
                Padding = new Padding(14, 8, 14, 14),
                BackColor = SidebarArkaPlan
            };

            var altKart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 10,
                YuzeyRengi = SidebarAktifBg,
                KenarlikRengi = Color.FromArgb(55, 67, 78),
                GolgeGoster = false,
                Padding = new Padding(12, 8, 10, 8)
            };

            var durum1 = new Label
            {
                Text = "●  Yerel Mağaza",
                Dock = DockStyle.Top,
                Height = 19,
                ForeColor = Color.FromArgb(45, 212, 191),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                BackColor = Color.Transparent
            };
            var durum2 = new Label
            {
                Text = "    SQLite Aktif • Hazır",
                Dock = DockStyle.Top,
                Height = 16,
                ForeColor = Color.FromArgb(156, 163, 175),
                Font = new Font("Segoe UI", 7.8F),
                BackColor = Color.Transparent
            };
            altKart.Controls.Add(durum2);
            altKart.Controls.Add(durum1);
            altKapsayici.Controls.Add(altKart);

            // Marka Başlığı (Stitch tarzı turkuaz yuvarlak ikon kutusu + OPTIKA)
            var markaPaneli = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = SidebarArkaPlan
            };

            var logoKutu = new YuvarlakIkonKutu
            {
                IkonTuru = StitchIkonTuru.Logo,
                KutuRengi = StitchTemaYonetici.OptikTurkuaz,
                IkonRengi = Color.White,
                KoseYaricapi = 10,
                Location = new Point(18, 22),
                Size = new Size(38, 38)
            };

            var markaAdi = new Label
            {
                Text = "OPTIKA",
                Location = new Point(66, 20),
                Size = new Size(154, 24),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                BackColor = Color.Transparent
            };

            var markaAlt = new Label
            {
                Text = "Mağaza Yönetimi",
                Location = new Point(67, 44),
                Size = new Size(154, 18),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5F),
                BackColor = Color.Transparent
            };

            markaPaneli.Controls.Add(logoKutu);
            markaPaneli.Controls.Add(markaAdi);
            markaPaneli.Controls.Add(markaAlt);

            var nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12, 8, 12, 8),
                BackColor = SidebarArkaPlan
            };

            NavEkle(nav, "Yönetim Paneli", "⌂", DashboardGoster);
            NavEkle(nav, "Müşteriler", "◉", () => SayfaGom("Müşteriler", () => new MusteriForm(_db)));
            NavEkle(nav, "Reçeteler", "▤", () => SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis)));
            NavEkle(nav, "Ürün ve Stok", "◈", () => SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis)));
            NavEkle(nav, "Satış ve Kasa", "₺", () => SayfaGom("Satış ve Kasa", () => new SatisForm(_db, _satisServis)));
            NavEkle(nav, "Randevular", "◷", RandevularGorunumunuGoster);
            NavEkle(nav, "Raporlar", "◩", () => SayfaGom("Raporlar", () => new RaporGrafikForm(_db, _urunServis, _satisServis)));
            NavEkle(nav, "Yapay Zekâ Asistanı", "✦", () => SayfaGom("Yapay Zekâ Asistanı", () => new AiAsistanForm(_db, _aiServis, _satisServis)));
            NavEkle(nav, "Ayarlar", "⚙", () => SayfaGom("Ayarlar", () => new AyarlarForm(_db)));

            sidebar.Controls.Add(nav);
            sidebar.Controls.Add(markaPaneli);
            sidebar.Controls.Add(altKapsayici);
            return sidebar;
        }

        private void NavEkle(FlowLayoutPanel nav, string ad, string ikon, Action eylem)
        {
            var buton = new StitchButon
            {
                Text = $"{ikon}   {ad}",
                Tag = ad,
                Width = 210,
                Height = 42,
                Margin = new Padding(0, 2, 0, 2),
                KoseYaricapi = 10,
                MetinHizalama = ContentAlignment.MiddleLeft,
                YatayBosluk = 14,
                NormalArkaPlan = SidebarArkaPlan,
                HoverArkaPlan = SidebarHoverBg,
                BasiliArkaPlan = SidebarAktifBg,
                KenarlikGoster = false,
                KenarlikRengi = Color.FromArgb(56, 68, 80),
                HoverKenarlikRengi = Color.FromArgb(71, 85, 105),
                YaziRengi = Color.FromArgb(203, 213, 225),
                HoverYaziRengi = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };

            buton.Click += (_, _) =>
            {
                try { eylem?.Invoke(); }
                catch (Exception ex)
                {
                    StitchMesajKutusu.Show(this, "Sayfa açılamadı.\n" + ex.Message, "Gezinme hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            nav.Controls.Add(buton);
            _navOgeleri[ad] = new NavOgesi(buton);
        }

        private void AktifMenuyuVurgula(string sayfaAdi)
        {
            _aktifSayfa = sayfaAdi;
            Text = $"{sayfaAdi} | OPTIKA";

            foreach (var kvp in _navOgeleri)
            {
                bool aktif = kvp.Key == sayfaAdi;
                var buton = kvp.Value.Buton;
                buton.NormalArkaPlan = aktif ? SidebarAktifBg : SidebarArkaPlan;
                buton.HoverArkaPlan = aktif ? SidebarAktifBg : SidebarHoverBg;
                buton.KenarlikGoster = aktif;
                buton.KenarlikRengi = Color.FromArgb(62, 76, 90);
                buton.HoverKenarlikRengi = Color.FromArgb(75, 92, 108);
                buton.YaziRengi = aktif ? Color.White : Color.FromArgb(203, 213, 225);
                buton.HoverYaziRengi = Color.White;
                buton.Font = new Font("Segoe UI", 9.5F, aktif ? FontStyle.Bold : FontStyle.Regular);
                buton.Invalidate();
            }
        }

        private void SayfaGom(string sayfaAdi, Func<XtraForm> formOlusturucu)
        {
            _icerikHost.SuspendLayout();
            try
            {
                GomuluGorunumuTemizle();
                _dashboardPanel.Visible = false;

                var form = formOlusturucu();
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                form.MinimumSize = Size.Empty;

                _aktifGomuluForm = form;
                _icerikHost.Controls.Add(form);
                form.Show();
                form.BringToFront();
                AktifMenuyuVurgula(sayfaAdi);
            }
            finally
            {
                _icerikHost.ResumeLayout(true);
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
                _icerikHost.ResumeLayout(true);
            }
        }

        private void GomuluGorunumuTemizle()
        {
            if (_aktifGomuluForm != null)
            {
                var eski = _aktifGomuluForm;
                _aktifGomuluForm = null;
                _icerikHost.Controls.Remove(eski);
                eski.Close();
                eski.Dispose();
            }

            if (_aktifOzelGorunum != null)
            {
                var eskiKontrol = _aktifOzelGorunum;
                _aktifOzelGorunum = null;
                _icerikHost.Controls.Remove(eskiKontrol);
                eskiKontrol.Dispose();
            }
        }

        private void RandevularGorunumunuGoster()
        {
            _icerikHost.SuspendLayout();
            try
            {
                GomuluGorunumuTemizle();
                _dashboardPanel.Visible = false;

                var panel = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = StitchTemaYonetici.TuvalArkaPlan,
                    Padding = new Padding(24, 18, 24, 22)
                };

                var hizliReceteBtn = new StitchButon
                {
                    Text = "+ Yeni Muayene / Reçete",
                    Width = 198,
                    Height = 38,
                    KoseYaricapi = 10
                };
                StitchTemaYonetici.BirincilButonStille(hizliReceteBtn);
                hizliReceteBtn.Click += (_, _) => SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis));

                var ust = StitchTemaYonetici.UstBaslikOlustur(
                    "Randevu ve Kontrol Takibi",
                    "Müşteri muayene tarihleri ve yıllık reçete yenileme takvimi",
                    hizliReceteBtn);
                ust.Dock = DockStyle.Top;

                var kart = new YuvarlakKartPanel { Dock = DockStyle.Fill, Padding = new Padding(18) };
                var grid = new GridControl();
                var view = new GridView(grid);
                grid.MainView = view;
                StitchTemaYonetici.GridStille(view);

                var kayitlar = _db.Receteler
                    .AsNoTracking()
                    .Include(r => r.Musteri)
                    .OrderByDescending(r => r.MuayeneTarihi)
                    .ToList()
                    .Select(r => new
                    {
                        Musteri = r.Musteri?.AdSoyad ?? "Bilinmeyen Müşteri",
                        Telefon = r.Musteri?.Telefon ?? "—",
                        Doktor = r.DoktorAdi,
                        SonMuayene = r.MuayeneTarihi.ToString("dd.MM.yyyy", _trKultur),
                        OnerilenKontrol = r.MuayeneTarihi.AddYears(1).ToString("dd.MM.yyyy", _trKultur),
                        Durum = r.GecerliMi() ? "Reçete Geçerli" : "Kontrol Zamanı Geldi"
                    })
                    .ToList();

                grid.DataSource = kayitlar;

                var bosluk = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = StitchTemaYonetici.TuvalArkaPlan };
                kart.Controls.Add(StitchTemaYonetici.YuvarlakTabloKapsayiciOlustur(grid, 11));
                panel.Controls.Add(kart);
                panel.Controls.Add(bosluk);
                panel.Controls.Add(ust);

                _aktifOzelGorunum = panel;
                _icerikHost.Controls.Add(panel);
                panel.BringToFront();

                // Kontrol ağaca eklendikten sonra sütunları oluştur; başlıklar her zaman eksiksiz görünür.
                grid.ForceInitialize();
                view.PopulateColumns();
                OptikTema.SetColumnCaptions(view,
                    ("Musteri", "Müşteri"), ("Telefon", "Telefon"), ("Doktor", "Doktor"),
                    ("SonMuayene", "Son Muayene"), ("OnerilenKontrol", "Önerilen Kontrol"), ("Durum", "Takip Durumu"));
                view.RowCellStyle += (_, e) =>
                {
                    if (e.Column.FieldName == "Durum")
                    {
                        bool gecerli = string.Equals(e.CellValue?.ToString(), "Reçete Geçerli", StringComparison.Ordinal);
                        e.Appearance.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
                        e.Appearance.ForeColor = gecerli ? StitchTemaYonetici.YesilTamamYazi : StitchTemaYonetici.AltinVipYazi;
                    }
                };
                AktifMenuyuVurgula("Randevular");
            }
            finally
            {
                _icerikHost.ResumeLayout(true);
            }
        }

        private void OlusturDashboardGorunumu()
        {
            _dashboardPanel.Dock = DockStyle.Fill;
            _dashboardPanel.BackColor = StitchTemaYonetici.TuvalArkaPlan;

            // 1. Tam Genişlikte Beyaz Stitch Üst Çubuk (Başlık + Orta Arama + Sağ Butonlar + Profil)
            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(26, 14, 24, 14)
            };
            topBar.Paint += (_, e) =>
            {
                using var pen = new Pen(StitchTemaYonetici.KenarlikGri);
                e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };

            var topGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Margin = Padding.Empty
            };
            topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            topGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Sol Başlık
            var baslikKutu = new Panel { Width = 205, Dock = DockStyle.Fill, BackColor = StitchTemaYonetici.KartBeyaz };
            var sayfaBaslik = new Label
            {
                Text = "Yönetim Paneli",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu
            };
            var tarihEtiketi = new Label
            {
                Text = DateTime.Now.ToString("d MMMM yyyy", _trKultur),
                Dock = DockStyle.Top,
                Height = 18,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = StitchTemaYonetici.MetinSoluk
            };
            baslikKutu.Controls.Add(tarihEtiketi);
            baslikKutu.Controls.Add(sayfaBaslik);

            // Orta Yuvarlak Arama Çubuğu (İç içe beyaz kutu olmadan, vektör büyüteç ikonlu)
            var aramaKapsayici = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 4, 18, 4),
                BackColor = StitchTemaYonetici.KartBeyaz
            };
            _aramaKutusu.Dock = DockStyle.Fill;
            _aramaKutusu.KoseYaricapi = 12;
            _aramaKutusu.PlaceholderText = "Müşteri, TC No, reçete veya barkod ara...";
            _aramaKutusu.AramaDegisti += (_, _) => DashboardTablosunuFiltrele();
            aramaKapsayici.Controls.Add(_aramaKutusu);

            // Sağ Eylem Butonları + Profil
            var sagPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 4, 0, 0),
                Margin = Padding.Empty
            };

            var yeniReceteBtn = new StitchButon { Text = "+ Yeni Reçete", Width = 126, Height = 38, KoseYaricapi = 10, Margin = new Padding(0, 0, 8, 0) };
            StitchTemaYonetici.IkincilButonStille(yeniReceteBtn);
            yeniReceteBtn.Click += (_, _) => SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis));

            var yeniSatisBtn = new StitchButon { Text = "+ Yeni Satış", Width = 118, Height = 38, KoseYaricapi = 10, Margin = new Padding(0, 0, 8, 0) };
            StitchTemaYonetici.BirincilButonStille(yeniSatisBtn);
            yeniSatisBtn.Click += (_, _) => SayfaGom("Satış ve Kasa", () => new SatisForm(_db, _satisServis));

            var yenileBtn = new StitchButon { Text = string.Empty, VektorIkon = StitchIkonTuru.Yenile, Width = 38, Height = 38, KoseYaricapi = 10, Margin = new Padding(0, 0, 14, 0) };
            StitchTemaYonetici.IkincilButonStille(yenileBtn);
            yenileBtn.ToolTip = "Verileri yenile";
            yenileBtn.Click += (_, _) => VerileriYenile();

            var avatar = new YuvarlakAvatar
            {
                Text = "AH",
                ArkaPlanRengi = StitchTemaYonetici.OptikTurkuaz,
                Size = new Size(36, 36),
                Margin = new Padding(0, 1, 8, 0)
            };

            var profilMetin = new Panel { Width = 118, Height = 38, BackColor = StitchTemaYonetici.KartBeyaz, Margin = Padding.Empty };
            profilMetin.Controls.Add(new Label
            {
                Text = "Mağaza Yöneticisi",
                Dock = DockStyle.Bottom,
                Height = 16,
                Font = new Font("Segoe UI", 7.8F),
                ForeColor = StitchTemaYonetici.MetinSoluk
            });
            profilMetin.Controls.Add(new Label
            {
                Text = "Ahmed Al Hamed",
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu
            });

            sagPanel.Controls.AddRange(new Control[] { yeniReceteBtn, yeniSatisBtn, yenileBtn, avatar, profilMetin });

            topGrid.Controls.Add(baslikKutu, 0, 0);
            topGrid.Controls.Add(aramaKapsayici, 1, 0);
            topGrid.Controls.Add(sagPanel, 2, 0);
            topBar.Controls.Add(topGrid);

            // Ana İçerik Tuvali
            var body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = new Padding(24, 20, 24, 22)
            };

            // 2. Dört Yuvarlak Stitch KPI Kartı
            var kpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 136,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = new Padding(0, 0, 0, 16)
            };
            for (int i = 0; i < 4; i++)
                kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            kpis.Controls.Add(StitchKpiKarti(
                "Günlük Ciro", "₺0,00", "BUGÜN",
                StitchIkonTuru.Kasa, Color.FromArgb(204, 251, 241), StitchTemaYonetici.OptikTurkuaz,
                StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi,
                new Padding(0, 0, 10, 0), out _ciroDegeri), 0, 0);

            kpis.Controls.Add(StitchKpiKarti(
                "Günlük Satışlar", "0", "BUGÜNÜN SATIŞI",
                StitchIkonTuru.Gozluk, Color.FromArgb(224, 231, 255), Color.FromArgb(79, 70, 229),
                Color.FromArgb(204, 251, 241), StitchTemaYonetici.YesilTamamYazi,
                new Padding(6, 0, 10, 0), out _siparisDegeri), 1, 0);

            kpis.Controls.Add(StitchKpiKarti(
                "Kayıtlı Müşteri", "0", "TOPLAM",
                StitchIkonTuru.Musteriler, Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk,
                Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk,
                new Padding(6, 0, 10, 0), out _musteriDegeri), 2, 0);

            kpis.Controls.Add(StitchKpiKarti(
                "Kritik Stok", "0 Ürün", "Acil Sipariş",
                StitchIkonTuru.Uyari, StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi,
                StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi,
                new Padding(6, 0, 0, 0), out _stokDegeri), 3, 0);

            // 3. Alt 2 Sütunlu Çalışma Alanı (Sol %66 Tablo + Sağ %34 Reçete Önizleme & Stok)
            var workspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Margin = Padding.Empty
            };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            BuildOrdersCard(workspace);
            BuildRightCards(workspace);

            body.Controls.Add(workspace);
            body.Controls.Add(kpis);

            _dashboardPanel.Controls.Add(body);
            _dashboardPanel.Controls.Add(topBar);
        }

        private static YuvarlakKartPanel StitchKpiKarti(
            string baslik,
            string deger,
            string rozetMetni,
            StitchIkonTuru ikonTuru,
            Color ikonKutuBg,
            Color ikonRengi,
            Color rozetBg,
            Color rozetYazi,
            Padding margin,
            out LabelControl degerLabel)
        {
            var kart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                Padding = new Padding(18, 14, 18, 14)
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Margin = Padding.Empty
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 54));

            var lblBaslik = new Label
            {
                Text = baslik,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = StitchTemaYonetici.MetinSoluk,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var ikon = new YuvarlakIkonKutu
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
            degerLabel.Appearance.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            degerLabel.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
            degerLabel.Appearance.TextOptions.VAlignment = VertAlignment.Bottom;
            degerLabel.Appearance.Options.UseFont = true;
            degerLabel.Appearance.Options.UseForeColor = true;
            degerLabel.Appearance.Options.UseTextOptions = true;

            var rozet = new YuvarlakRozet
            {
                Text = rozetMetni,
                ArkaPlanRengi = rozetBg,
                YaziRengi = rozetYazi,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Margin = new Padding(6, 16, 0, 2)
            };

            grid.Controls.Add(lblBaslik, 0, 0);
            grid.Controls.Add(ikon, 1, 0);
            grid.Controls.Add(degerLabel, 0, 1);
            grid.Controls.Add(rozet, 1, 1);
            kart.Controls.Add(grid);
            return kart;
        }

        private void BuildOrdersCard(TableLayoutPanel workspace)
        {
            var card = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 18, 20, 16),
                Margin = new Padding(0, 0, 16, 0)
            };

            var ustBar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 0, 0, 12),
                Margin = Padding.Empty
            };
            ustBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ustBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ustBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var baslikStack = new Panel { Dock = DockStyle.Fill, BackColor = StitchTemaYonetici.KartBeyaz };
            baslikStack.Controls.Add(new Label
            {
                Text = "Günlük atölye ve teslimat takibi",
                Dock = DockStyle.Bottom,
                Height = 18,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = StitchTemaYonetici.MetinSoluk
            });
            baslikStack.Controls.Add(new Label
            {
                Text = "Son Siparişler ve Reçeteler",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu
            });

            var filtrePaneli = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 7, 2, 2),
                Margin = Padding.Empty
            };
            FiltreButonuEkle(filtrePaneli, "Tumu", "Tümü", 76);
            FiltreButonuEkle(filtrePaneli, "Satış", "Satışlar", 86);
            FiltreButonuEkle(filtrePaneli, "Reçete", "Reçeteler", 98);

            ustBar.Controls.Add(baslikStack, 0, 0);
            ustBar.Controls.Add(filtrePaneli, 1, 0);

            var gridCerceve = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 12,
                YuzeyRengi = StitchTemaYonetici.KartBeyaz,
                KenarlikRengi = Color.FromArgb(241, 245, 249),
                GolgeGoster = false,
                Padding = new Padding(1, 1, 1, 1)
            };

            _siparisGrid.Dock = DockStyle.Fill;
            _siparisGrid.MainView = _siparisView;
            _siparisGrid.ViewCollection.Add(_siparisView);
            StitchTemaYonetici.GridStille(_siparisView);
            _siparisView.OptionsView.ColumnAutoWidth = true;
            _siparisView.ColumnPanelRowHeight = 40;
            _siparisView.RowHeight = 48;
            StitchTemaYonetici.YuvarlakBolgeBagla(_siparisGrid, 11);

            _siparisView.FocusedRowChanged += (_, _) => SeciliSatiriOnizle();
            _siparisView.RowClick += (_, _) => SeciliSatiriOnizle();
            _siparisView.CustomDrawColumnHeader += (_, e) =>
            {
                if (e.Column == null) return;
                e.Handled = true;
                using (var bg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                    e.Graphics.FillRectangle(bg, e.Bounds);

                bool saga = e.Column.FieldName == nameof(DashboardSatiri.TutarMetni);
                var rect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 28), e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    e.Column.Caption,
                    new Font("Segoe UI", 9F, FontStyle.Bold),
                    rect,
                    StitchTemaYonetici.MetinSoluk,
                    (saga ? TextFormatFlags.Right : TextFormatFlags.Left) | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };
            _siparisView.CustomDrawCell += (_, e) =>
            {
                if (e.Column.FieldName != nameof(DashboardSatiri.Tarih) && e.Column.FieldName != nameof(DashboardSatiri.TutarMetni))
                    return;

                bool saga = e.Column.FieldName == nameof(DashboardSatiri.TutarMetni);
                e.Handled = true;
                using (var bg = new SolidBrush(e.Appearance.BackColor))
                    e.Graphics.FillRectangle(bg, e.Bounds);

                var rect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 28), e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    e.DisplayText ?? string.Empty,
                    e.Appearance.Font,
                    rect,
                    e.Appearance.ForeColor,
                    (saga ? TextFormatFlags.Right : TextFormatFlags.Left) | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };
            _siparisView.RowCellStyle += (_, e) =>
            {
                if (e.Column.FieldName == nameof(DashboardSatiri.Durum))
                {
                    string val = e.CellValue?.ToString() ?? string.Empty;
                    e.Appearance.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
                    e.Appearance.ForeColor = val == "Tamamlandı"
                        ? StitchTemaYonetici.YesilTamamYazi
                        : Color.FromArgb(67, 56, 202);
                }
                else if (e.Column.FieldName == nameof(DashboardSatiri.TutarMetni))
                {
                    e.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    e.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
                }
            };

            gridCerceve.Controls.Add(_siparisGrid);
            card.Controls.Add(gridCerceve);
            card.Controls.Add(ustBar);
            workspace.Controls.Add(card, 0, 0);
            FiltreButonlariniGuncelle();
        }

        private void FiltreButonuEkle(FlowLayoutPanel panel, string anahtar, string etiket, int genislik)
        {
            var btn = new StitchButon
            {
                Text = etiket,
                Width = genislik,
                Height = 32,
                TamYuvarlak = true,
                YatayBosluk = 12,
                Margin = new Padding(8, 0, 0, 0)
            };
            btn.Click += (_, _) =>
            {
                _aktifFiltre = anahtar;
                FiltreButonlariniGuncelle();
                DashboardTablosunuFiltrele();
            };
            panel.Controls.Add(btn);
            _filtreButonlari[anahtar] = btn;
        }

        private void FiltreButonlariniGuncelle()
        {
            foreach (var kvp in _filtreButonlari)
            {
                if (kvp.Key == _aktifFiltre)
                    StitchTemaYonetici.BirincilButonStille(kvp.Value);
                else
                    StitchTemaYonetici.IkincilButonStille(kvp.Value);
            }
        }

        private void BuildRightCards(TableLayoutPanel workspace)
        {
            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 232));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            workspace.Controls.Add(stack, 1, 0);

            // SAĞ ÜST KART: Stitch Hızlı Reçete Önizleme (Mini Klinik Tablo)
            var onizlemeKart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16),
                Margin = new Padding(0, 0, 0, 14)
            };

            var onizlemeUst = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz
            };
            onizlemeUst.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));
            onizlemeUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            onizlemeUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            onizlemeUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            onizlemeUst.Controls.Add(new YuvarlakIkonKutu
            {
                IkonTuru = StitchIkonTuru.Gozluk,
                KutuRengi = Color.FromArgb(204, 251, 241),
                IkonRengi = StitchTemaYonetici.OptikTurkuaz,
                Size = new Size(36, 36)
            }, 0, 0);

            var onizlemeBaslikPanel = new Panel { Dock = DockStyle.Fill, BackColor = StitchTemaYonetici.KartBeyaz };
            _onizlemeAltBaslik.Dock = DockStyle.Bottom;
            _onizlemeAltBaslik.Height = 18;
            _onizlemeAltBaslik.Font = new Font("Segoe UI", 8.5F);
            _onizlemeAltBaslik.ForeColor = StitchTemaYonetici.MetinSoluk;
            _onizlemeAltBaslik.Text = "Kayıt seçiniz";
            onizlemeBaslikPanel.Controls.Add(_onizlemeAltBaslik);
            onizlemeBaslikPanel.Controls.Add(new Label
            {
                Text = "Hızlı Reçete Önizleme",
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu
            });
            onizlemeUst.Controls.Add(onizlemeBaslikPanel, 1, 0);

            onizlemeUst.Controls.Add(new YuvarlakRozet
            {
                Text = "Uzak",
                ArkaPlanRengi = Color.FromArgb(241, 245, 249),
                YaziRengi = StitchTemaYonetici.MetinSoluk,
                Margin = new Padding(4, 6, 0, 0)
            }, 2, 0);

            // Mini Klinik Tablo (Göz | SPH | CYL | AX | PD)
            var tabloKutu = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 10,
                YuzeyRengi = StitchTemaYonetici.KartBeyaz,
                KenarlikRengi = StitchTemaYonetici.KenarlikGri,
                GolgeGoster = false,
                Padding = new Padding(8, 6, 8, 6)
            };

            var miniTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 3,
                BackColor = StitchTemaYonetici.KartBeyaz
            };
            miniTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            for (int c = 1; c < 5; c++)
                miniTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            miniTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            miniTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            miniTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            string[] basliklar = { "Göz", "SPH", "CYL", "AX", "PD" };
            for (int c = 0; c < 5; c++)
            {
                miniTablo.Controls.Add(new Label
                {
                    Text = basliklar[c],
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = StitchTemaYonetici.MetinSoluk,
                    BackColor = Color.FromArgb(248, 250, 252),
                    TextAlign = c == 0 ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter
                }, c, 0);
            }

            string[] gozAdlari = { "OD (Sağ)", "OS (Sol)" };
            for (int r = 0; r < 2; r++)
            {
                miniTablo.Controls.Add(new Label
                {
                    Text = gozAdlari[r],
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = StitchTemaYonetici.OptikTurkuaz,
                    TextAlign = ContentAlignment.MiddleLeft
                }, 0, r + 1);

                for (int c = 0; c < 4; c++)
                {
                    var hucre = new Label
                    {
                        Text = "—",
                        Dock = DockStyle.Fill,
                        Font = new Font("Consolas", 9.5F, FontStyle.Regular),
                        ForeColor = StitchTemaYonetici.MetinKoyu,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    _receteHucreleri[r, c] = hucre;
                    miniTablo.Controls.Add(hucre, c + 1, r + 1);
                }
            }

            tabloKutu.Controls.Add(miniTablo);
            StitchTemaYonetici.YuvarlakBolgeBagla(miniTablo, 8);
            var araBosluk = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = StitchTemaYonetici.KartBeyaz };
            onizlemeKart.Controls.Add(tabloKutu);
            onizlemeKart.Controls.Add(araBosluk);
            onizlemeKart.Controls.Add(onizlemeUst);

            // SAĞ ALT KART: Stitch Kritik Stok Uyarıları (Temiz Satırlar + Sağda Kırmızı Adet Rozeti)
            var stokKart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16),
                Margin = Padding.Empty
            };

            var stokUst = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = StitchTemaYonetici.KartBeyaz };
            var stokBaslik = new Label
            {
                Text = "Kritik Stok Uyarıları",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = new Font("Segoe UI", 10.8F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu
            };
            var stokEkleLink = new LinkLabel
            {
                Text = "Stok Ekle",
                Dock = DockStyle.Right,
                AutoSize = true,
                LinkColor = StitchTemaYonetici.OptikTurkuaz,
                ActiveLinkColor = StitchTemaYonetici.TurkuazKoyu,
                LinkBehavior = LinkBehavior.HoverUnderline,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                Padding = new Padding(0, 3, 0, 0)
            };
            stokEkleLink.Click += (_, _) => SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis));
            stokUst.Controls.Add(stokEkleLink);
            stokUst.Controls.Add(stokBaslik);

            _kritikStokListePanel.Dock = DockStyle.Fill;
            _kritikStokListePanel.FlowDirection = FlowDirection.TopDown;
            _kritikStokListePanel.WrapContents = false;
            _kritikStokListePanel.AutoScroll = true;
            _kritikStokListePanel.BackColor = StitchTemaYonetici.KartBeyaz;
            _kritikStokListePanel.Padding = new Padding(0, 6, 0, 0);
            _kritikStokListePanel.Resize += (_, _) =>
            {
                foreach (Control c in _kritikStokListePanel.Controls)
                    c.Width = Math.Max(180, _kritikStokListePanel.ClientSize.Width - 6);
            };

            stokKart.Controls.Add(_kritikStokListePanel);
            stokKart.Controls.Add(stokUst);

            stack.Controls.Add(onizlemeKart, 0, 0);
            stack.Controls.Add(stokKart, 0, 1);
        }

        public void VerileriYenile()
        {
            try
            {
                var bugun = DateTime.Today;
                var gunlukSatislar = _db.Satislar.AsNoTracking().Where(x => x.SatisTarihi >= bugun).ToList();

                _ciroDegeri.Text = OptikTema.FormatMoney(gunlukSatislar.Sum(x => x.ToplamTutar));
                _siparisDegeri.Text = gunlukSatislar.Count.ToString(_trKultur);
                _musteriDegeri.Text = _db.Musteriler.Count().ToString(_trKultur);

                var kritik = _urunServis.KritikStokUrunleriGetir(KritikStokEsigi) ?? new List<OptikUrun>();
                _stokDegeri.Text = $"{kritik.Count} Ürün";

                var satisSatirlari = _db.Satislar
                    .AsNoTracking()
                    .Include(x => x.Musteri)
                    .OrderByDescending(x => x.SatisTarihi)
                    .Take(25)
                    .ToList()
                    .Select(x => new DashboardSatiri
                    {
                        Tarih = x.SatisTarihi,
                        Tur = "Satış",
                        Kisi = x.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş",
                        Aciklama = string.IsNullOrWhiteSpace(x.OdemeTipi) ? "Ödeme bilgisi yok" : OptikTema.DisplayPayment(x.OdemeTipi),
                        Durum = "Tamamlandı",
                        TutarMetni = OptikTema.FormatMoney(x.ToplamTutar),
                        ReceteId = x.GozRecetesiId
                    });

                var receteSatirlari = _db.Receteler
                    .AsNoTracking()
                    .Include(x => x.Musteri)
                    .OrderByDescending(x => x.MuayeneTarihi)
                    .Take(25)
                    .ToList()
                    .Select(x => new DashboardSatiri
                    {
                        Tarih = x.MuayeneTarihi,
                        Tur = "Reçete",
                        Kisi = x.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş",
                        Aciklama = string.IsNullOrWhiteSpace(x.DoktorAdi) ? "Doktor bilgisi yok" : x.DoktorAdi,
                        Durum = x.GecerliMi() ? "Aktif Reçete" : "Süresi Doldu",
                        TutarMetni = "—",
                        ReceteId = x.Id
                    });

                _tumDashboardSatirlari = satisSatirlari
                    .Concat(receteSatirlari)
                    .OrderByDescending(x => x.Tarih)
                    .Take(30)
                    .ToList();

                DashboardTablosunuFiltrele();
                KritikStokListesiniDoldur(kritik);
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(this, "Gösterge paneli verileri yüklenemedi.\n" + ex.Message, "Veri yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void KritikStokListesiniDoldur(List<OptikUrun> kritik)
        {
            _kritikStokListePanel.SuspendLayout();
            try
            {
                _kritikStokListePanel.Controls.Clear();
                int satirGenislik = Math.Max(220, _kritikStokListePanel.ClientSize.Width - 6);

                if (kritik.Count == 0)
                {
                    _kritikStokListePanel.Controls.Add(new Label
                    {
                        Text = $"Tüm ürünlerde stok {KritikStokEsigi} adedin üzerinde.",
                        Width = satirGenislik,
                        Height = 36,
                        Font = new Font("Segoe UI", 9.2F),
                        ForeColor = StitchTemaYonetici.YesilTamamYazi
                    });
                    return;
                }

                foreach (var urun in kritik.Take(5))
                {
                    var satir = new Panel
                    {
                        Width = satirGenislik,
                        Height = 56,
                        BackColor = StitchTemaYonetici.KartBeyaz,
                        Margin = new Padding(0, 0, 0, 4),
                        Cursor = Cursors.Hand
                    };
                    satir.Paint += (_, e) =>
                    {
                        using var pen = new Pen(Color.FromArgb(241, 245, 249));
                        e.Graphics.DrawLine(pen, 0, satir.Height - 1, satir.Width, satir.Height - 1);
                    };
                    satir.Click += (_, _) => SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis));

                    bool tukendi = urun.StokAdedi <= 0;
                    var rozet = new YuvarlakRozet
                    {
                        Text = tukendi ? "Tükendi" : $"{urun.StokAdedi} adet",
                        ArkaPlanRengi = tukendi ? Color.FromArgb(254, 226, 226) : Color.FromArgb(254, 243, 199),
                        YaziRengi = tukendi ? Color.FromArgb(153, 27, 27) : Color.FromArgb(146, 64, 14),
                        Dock = DockStyle.Right
                    };

                    var rozetSarici = new Panel { Dock = DockStyle.Right, Width = 84, Padding = new Padding(0, 14, 0, 14), BackColor = StitchTemaYonetici.KartBeyaz };
                    rozetSarici.Controls.Add(rozet);

                    var solMetin = new Panel { Dock = DockStyle.Fill, BackColor = StitchTemaYonetici.KartBeyaz, Padding = new Padding(0, 6, 8, 6) };
                    solMetin.Controls.Add(new Label
                    {
                        Text = $"{OptikTema.DisplayCategory(urun.KategoriAdi)} • {urun.Barkod} • Eşik ≤ {KritikStokEsigi}",
                        Dock = DockStyle.Bottom,
                        Height = 18,
                        Font = new Font("Segoe UI", 8.2F),
                        ForeColor = StitchTemaYonetici.MetinSoluk
                    });
                    solMetin.Controls.Add(new Label
                    {
                        Text = $"{urun.Marka} {urun.ModelAdi}",
                        Dock = DockStyle.Top,
                        Height = 22,
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        ForeColor = StitchTemaYonetici.MetinKoyu
                    });

                    satir.Controls.Add(solMetin);
                    satir.Controls.Add(rozetSarici);
                    _kritikStokListePanel.Controls.Add(satir);
                }
            }
            finally
            {
                _kritikStokListePanel.ResumeLayout(true);
            }
        }

        private void DashboardTablosunuFiltrele()
        {
            string arama = _aramaKutusu.Text?.Trim() ?? string.Empty;
            var filtrelenmis = _tumDashboardSatirlari
                .Where(x => _aktifFiltre == "Tumu" || x.Tur == _aktifFiltre)
                .Where(x => string.IsNullOrEmpty(arama) ||
                            x.Kisi.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            x.Aciklama.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            x.Tur.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            x.TutarMetni.Contains(arama, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

            _siparisGrid.DataSource = filtrelenmis;
            GridKolonlariniAyarla();
            SeciliSatiriOnizle();
        }

        private void GridKolonlariniAyarla()
        {
            if (_siparisView.Columns[nameof(DashboardSatiri.Tarih)] is { } tarihKolonu)
            {
                tarihKolonu.Caption = "Tarih";
                tarihKolonu.DisplayFormat.FormatType = FormatType.DateTime;
                tarihKolonu.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                tarihKolonu.MinWidth = 132;
            }
            if (_siparisView.Columns[nameof(DashboardSatiri.Tur)] is { } turKolonu)
            {
                turKolonu.Caption = "Tür";
                turKolonu.MinWidth = 72;
            }
            if (_siparisView.Columns[nameof(DashboardSatiri.Kisi)] is { } kisiKolonu)
            {
                kisiKolonu.Caption = "Müşteri";
                kisiKolonu.MinWidth = 140;
            }
            if (_siparisView.Columns[nameof(DashboardSatiri.Aciklama)] is { } aciklamaKolonu)
            {
                aciklamaKolonu.Caption = "Açıklama";
                aciklamaKolonu.MinWidth = 120;
            }
            if (_siparisView.Columns[nameof(DashboardSatiri.Durum)] is { } durumKolonu)
            {
                durumKolonu.Caption = "Durum";
                durumKolonu.MinWidth = 104;
            }
            if (_siparisView.Columns[nameof(DashboardSatiri.TutarMetni)] is { } tutarKolonu)
            {
                tutarKolonu.Caption = "Tutar";
                tutarKolonu.MinWidth = 112;
                tutarKolonu.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
                tutarKolonu.AppearanceHeader.Options.UseTextOptions = true;
                tutarKolonu.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                tutarKolonu.AppearanceCell.Options.UseTextOptions = true;
            }
            if (_siparisView.Columns[nameof(DashboardSatiri.ReceteId)] is { } receteKolonu) receteKolonu.Visible = false;
        }

        private void SeciliSatiriOnizle()
        {
            void Temizle(string bilgi)
            {
                _onizlemeAltBaslik.Text = bilgi;
                for (int r = 0; r < 2; r++)
                    for (int c = 0; c < 4; c++)
                        _receteHucreleri[r, c].Text = "—";
            }

            try
            {
                if (_siparisView.GetFocusedRow() is not DashboardSatiri satir)
                {
                    Temizle("Tablodan bir kayıt seçin");
                    return;
                }

                if (!satir.ReceteId.HasValue)
                {
                    Temizle($"{satir.Kisi} • Reçetesiz satış");
                    return;
                }

                var recete = _db.Receteler
                    .AsNoTracking()
                    .Include(x => x.Musteri)
                    .FirstOrDefault(x => x.Id == satir.ReceteId.Value);

                if (recete == null)
                {
                    Temizle($"{satir.Kisi} • Reçete bulunamadı");
                    return;
                }

                _onizlemeAltBaslik.Text = $"{recete.Musteri?.AdSoyad ?? satir.Kisi} • {recete.DoktorAdi} ({recete.MuayeneTarihi:dd.MM.yyyy})";

                string pdTek = (recete.PdMesafesi / 2.0).ToString("0.0", CultureInfo.InvariantCulture);
                _receteHucreleri[0, 0].Text = recete.SagSph.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
                _receteHucreleri[0, 1].Text = recete.SagCyl.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
                _receteHucreleri[0, 2].Text = $"{recete.SagAks}°";
                _receteHucreleri[0, 3].Text = pdTek;

                _receteHucreleri[1, 0].Text = recete.SolSph.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
                _receteHucreleri[1, 1].Text = recete.SolCyl.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
                _receteHucreleri[1, 2].Text = $"{recete.SolAks}°";
                _receteHucreleri[1, 3].Text = pdTek;
            }
            catch
            {
                Temizle("Önizleme yüklenemedi");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            GomuluGorunumuTemizle();
            _aiServis.Dispose();
            if (_dbDisposible)
                _db.Dispose();
            base.OnFormClosed(e);
        }

        private sealed record NavOgesi(StitchButon Buton);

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
    }
}
