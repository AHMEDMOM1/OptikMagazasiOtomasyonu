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
    /// Tek pencereli (Single-Window) Google Stitch tasarımına sahip ana çalışma alanı kabuğu.
    /// Sol menüden seçilen tüm modülleri pop-up açmadan doğrudan ana içerik alanına gömer.
    /// </summary>
    public class AnaForm : XtraForm
    {
        private const int KritikStokEsigi = 5;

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
        private readonly TextEdit _aramaKutusu = new();
        private readonly Dictionary<string, SimpleButton> _filtreButonlari = new();

        private readonly LabelControl _onizlemeBaslikBilgi = new();
        private readonly LabelControl _onizlemeDegerler = new();
        private readonly LabelControl _stokOzetEtiketi = new();
        private readonly LabelControl _stokListeEtiketi = new();

        private LabelControl _ciroDegeri;
        private LabelControl _siparisDegeri;
        private LabelControl _musteriDegeri;
        private LabelControl _stokDegeri;

        private List<DashboardSatiri> _tumDashboardSatirlari = new();
        private string _aktifFiltre = "Tumu";
        private string _aktifSayfa = "Yönetim Paneli";
        private XtraForm _aktifGomuluForm;
        private Control _aktifOzelGorunum;

        public AnaForm() : this(new OptikDbContext(), dbDisposible: true)
        {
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
                XtraMessageBox.Show(
                    this,
                    "Veritabanı başlatılamadı. Uygulama sınırlı verilerle açıldı.\n" + ex.Message,
                    "Başlangıç hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Şu anda ana içerik alanında gömülü olarak gösterilen alt formu döndürür (Dashboard aktifse null).
        /// </summary>
        public XtraForm AktifGomuluForm => _aktifGomuluForm;

        /// <summary>
        /// Şu anda seçili olan menü sayfasının adını döndürür.
        /// </summary>
        public string AktifSayfaAdi => _aktifSayfa;

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Yönetim Paneli");
            MinimumSize = new Size(1160, 740);
            Size = new Size(1440, 900);
            StartPosition = FormStartPosition.CenterScreen;
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                // İkon okunamazsa varsayılan pencere ikonu korunur.
            }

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

        private PanelControl OlusturSolMenu()
        {
            var sidebar = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 248,
                BorderStyle = BorderStyles.NoBorder
            };
            sidebar.Appearance.BackColor = StitchTemaYonetici.LacivertMenu;
            sidebar.Appearance.Options.UseBackColor = true;
            sidebar.LookAndFeel.UseDefaultLookAndFeel = false;
            sidebar.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

            // Alt durum kartı (Lacivert ile uyumlu koyu rozet)
            var altDurumKapsayici = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 76,
                Padding = new Padding(14, 10, 14, 14),
                BackColor = StitchTemaYonetici.LacivertMenu
            };

            var altDurumKarti = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.LacivertAktif,
                Padding = new Padding(12, 8, 12, 8)
            };
            altDurumKarti.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(51, 65, 85));
                e.Graphics.DrawRectangle(pen, 0, 0, altDurumKarti.Width - 1, altDurumKarti.Height - 1);
            };

            var durumSatir1 = new LabelControl
            {
                Text = "●  Yerel Mağaza",
                Dock = DockStyle.Top,
                Height = 19,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            durumSatir1.Appearance.ForeColor = Color.FromArgb(52, 211, 153);
            durumSatir1.Appearance.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            durumSatir1.Appearance.Options.UseForeColor = true;
            durumSatir1.Appearance.Options.UseFont = true;

            var durumSatir2 = new LabelControl
            {
                Text = "    SQLite veri deposu aktif",
                Dock = DockStyle.Top,
                Height = 17,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            durumSatir2.Appearance.ForeColor = StitchTemaYonetici.MenuAltBaslik;
            durumSatir2.Appearance.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            durumSatir2.Appearance.Options.UseForeColor = true;
            durumSatir2.Appearance.Options.UseFont = true;

            altDurumKarti.Controls.Add(durumSatir2);
            altDurumKarti.Controls.Add(durumSatir1);
            altDurumKapsayici.Controls.Add(altDurumKarti);

            // Marka başlığı
            var markaPaneli = new Panel
            {
                Dock = DockStyle.Top,
                Height = 84,
                BackColor = StitchTemaYonetici.LacivertMenu,
                Padding = new Padding(18, 16, 14, 12)
            };
            markaPaneli.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(30, 41, 59));
                e.Graphics.DrawLine(pen, 16, markaPaneli.Height - 1, markaPaneli.Width - 16, markaPaneli.Height - 1);
            };

            var logo = new OptikMarkControl
            {
                Bounds = new Rectangle(18, 20, 40, 34),
                LensColor = StitchTemaYonetici.OptikTurkuaz,
                MarkColor = Color.FromArgb(245, 158, 11)
            };

            var markaAdi = new LabelControl
            {
                Text = "OPTIKA",
                Location = new Point(66, 16),
                Size = new Size(164, 26),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            markaAdi.Appearance.ForeColor = Color.White;
            markaAdi.Appearance.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            markaAdi.Appearance.Options.UseForeColor = true;
            markaAdi.Appearance.Options.UseFont = true;

            var markaAlt = new LabelControl
            {
                Text = "Mağaza Yönetimi",
                Location = new Point(67, 43),
                Size = new Size(164, 20),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            markaAlt.Appearance.ForeColor = StitchTemaYonetici.MenuAltBaslik;
            markaAlt.Appearance.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular);
            markaAlt.Appearance.Options.UseForeColor = true;
            markaAlt.Appearance.Options.UseFont = true;

            markaPaneli.Controls.Add(logo);
            markaPaneli.Controls.Add(markaAdi);
            markaPaneli.Controls.Add(markaAlt);

            var bolumEtiketi = new LabelControl
            {
                Text = "ÇALIŞMA ALANI",
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(22, 14, 12, 4),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            bolumEtiketi.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
            bolumEtiketi.Appearance.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold);
            bolumEtiketi.Appearance.Options.UseForeColor = true;
            bolumEtiketi.Appearance.Options.UseFont = true;

            var nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12, 4, 12, 8),
                BackColor = StitchTemaYonetici.LacivertMenu
            };

            NavEkle(nav, "Yönetim Paneli", "◫", DashboardGoster);
            NavEkle(nav, "Müşteriler", "◉", () => SayfaGom("Müşteriler", () => new MusteriForm(_db)));
            NavEkle(nav, "Reçeteler", "▤", () => SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis)));
            NavEkle(nav, "Ürün ve Stok", "◈", () => SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis)));
            NavEkle(nav, "Satış ve Kasa", "₺", () => SayfaGom("Satış ve Kasa", () => new SatisForm(_db, _satisServis)));
            NavEkle(nav, "Randevular", "◷", RandevularGorunumunuGoster);
            NavEkle(nav, "Raporlar", "◩", () => SayfaGom("Raporlar", () => new RaporGrafikForm(_db, _urunServis, _satisServis)));
            NavEkle(nav, "Yapay Zekâ Asistanı", "✦", () => SayfaGom("Yapay Zekâ Asistanı", () => new AiAsistanForm(_db, _aiServis, _satisServis)));
            NavEkle(nav, "Ayarlar", "⚙", () => SayfaGom("Ayarlar", () => new AyarlarForm(_db)));

            sidebar.Controls.Add(nav);
            sidebar.Controls.Add(bolumEtiketi);
            sidebar.Controls.Add(markaPaneli);
            sidebar.Controls.Add(altDurumKapsayici);
            return sidebar;
        }

        private void NavEkle(FlowLayoutPanel nav, string ad, string ikon, Action eylem)
        {
            var kapsayici = new Panel
            {
                Width = 222,
                Height = 44,
                Margin = new Padding(0, 2, 0, 2),
                BackColor = StitchTemaYonetici.LacivertMenu
            };

            var aktifCubuk = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = StitchTemaYonetici.LacivertMenu
            };

            var buton = new SimpleButton
            {
                Text = $"{ikon}   {ad}",
                Tag = ad,
                Dock = DockStyle.Fill,
                ButtonStyle = BorderStyles.NoBorder,
                ShowFocusRectangle = DefaultBoolean.False,
                Cursor = Cursors.Hand
            };
            buton.LookAndFeel.UseDefaultLookAndFeel = false;
            buton.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            buton.Appearance.BackColor = StitchTemaYonetici.LacivertMenu;
            buton.Appearance.ForeColor = StitchTemaYonetici.MenuMetin;
            buton.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            buton.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
            buton.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            buton.Appearance.Options.UseBackColor = true;
            buton.Appearance.Options.UseForeColor = true;
            buton.Appearance.Options.UseFont = true;
            buton.Appearance.Options.UseTextOptions = true;

            buton.AppearanceHovered.BackColor = StitchTemaYonetici.LacivertHover;
            buton.AppearanceHovered.ForeColor = Color.White;
            buton.AppearanceHovered.Options.UseBackColor = true;
            buton.AppearanceHovered.Options.UseForeColor = true;

            buton.Padding = new Padding(12, 0, 8, 0);
            buton.Click += (_, _) =>
            {
                try
                {
                    eylem?.Invoke();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(
                        this,
                        "Sayfa açılamadı.\n" + ex.Message,
                        "Gezinme hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

            kapsayici.Controls.Add(buton);
            kapsayici.Controls.Add(aktifCubuk);
            nav.Controls.Add(kapsayici);
            _navOgeleri[ad] = new NavOgesi(kapsayici, aktifCubuk, buton);
        }

        private void AktifMenuyuVurgula(string sayfaAdi)
        {
            _aktifSayfa = sayfaAdi;
            Text = $"{sayfaAdi} | OPTIKA";

            foreach (var kvp in _navOgeleri)
            {
                bool aktif = kvp.Key == sayfaAdi;
                var oge = kvp.Value;
                oge.Kapsayici.BackColor = aktif ? StitchTemaYonetici.LacivertAktif : StitchTemaYonetici.LacivertMenu;
                oge.AktifCubuk.BackColor = aktif ? StitchTemaYonetici.OptikTurkuaz : StitchTemaYonetici.LacivertMenu;
                oge.Buton.Appearance.BackColor = aktif ? StitchTemaYonetici.LacivertAktif : StitchTemaYonetici.LacivertMenu;
                oge.Buton.Appearance.ForeColor = aktif ? Color.White : StitchTemaYonetici.MenuMetin;
                oge.Buton.Appearance.Font = new Font("Segoe UI", 9.5F, aktif ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        /// <summary>
        /// Seçilen XtraForm'u pop-up pencere açmadan doğrudan sağdaki içerik alanına gömer.
        /// </summary>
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

        /// <summary>
        /// Randevular sekmesi için gömülü muayene ve kontrol takip görünümünü oluşturur.
        /// </summary>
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
                    Padding = new Padding(22, 18, 22, 20)
                };

                var ust = StitchTemaYonetici.UstBaslikOlustur(
                    "Randevu ve Kontrol Takibi",
                    "Müşteri muayene tarihleri ve yıllık reçete yenileme takvimi");
                ust.Dock = DockStyle.Top;

                var hizliReceteBtn = new SimpleButton
                {
                    Text = "+ Yeni Muayene / Reçete",
                    Width = 185,
                    Height = 38,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                StitchTemaYonetici.BirincilButonStille(hizliReceteBtn);
                hizliReceteBtn.Click += (_, _) => SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis));
                ust.Controls.Add(hizliReceteBtn);
                ust.Resize += (_, _) => hizliReceteBtn.Location = new Point(ust.ClientSize.Width - hizliReceteBtn.Width - 20, 26);

                var kart = new PanelControl
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(18),
                    Margin = new Padding(0, 14, 0, 0)
                };
                StitchTemaYonetici.KartPanelStille(kart);

                var grid = new GridControl { Dock = DockStyle.Fill };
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
                OptikTema.SetColumnCaptions(view,
                    ("Musteri", "Müşteri"),
                    ("Telefon", "Telefon"),
                    ("Doktor", "Doktor"),
                    ("SonMuayene", "Son Muayene"),
                    ("OnerilenKontrol", "Önerilen Kontrol"),
                    ("Durum", "Takip Durumu"));
                view.BestFitColumns();

                var altBosluk = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = StitchTemaYonetici.TuvalArkaPlan };
                kart.Controls.Add(grid);
                panel.Controls.Add(kart);
                panel.Controls.Add(altBosluk);
                panel.Controls.Add(ust);

                _aktifOzelGorunum = panel;
                _icerikHost.Controls.Add(panel);
                panel.BringToFront();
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
            _dashboardPanel.Padding = new Padding(22, 18, 22, 20);

            // 1. Üst Başlık ve Eylem Butonları (Kırpılma olmadan dikey ortalı)
            var header = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 92,
                Padding = new Padding(20, 14, 20, 14)
            };
            StitchTemaYonetici.KartPanelStille(header);

            var headerGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Margin = Padding.Empty
            };
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var baslikKapsayici = new Panel { Dock = DockStyle.Fill, BackColor = StitchTemaYonetici.KartBeyaz };
            var sayfaBaslik = new LabelControl
            {
                Text = "Genel Bakış",
                Dock = DockStyle.Top,
                Height = 36,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            sayfaBaslik.Appearance.Font = StitchTemaYonetici.SayfaBasligiYazisi;
            sayfaBaslik.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
            sayfaBaslik.Appearance.Options.UseFont = true;
            sayfaBaslik.Appearance.Options.UseForeColor = true;

            var tarihEtiketi = new LabelControl
            {
                Text = DateTime.Now.ToString("dddd, d MMMM yyyy", _trKultur),
                Dock = DockStyle.Top,
                Height = 22,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            tarihEtiketi.Appearance.Font = StitchTemaYonetici.GovdeYazisi;
            tarihEtiketi.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            tarihEtiketi.Appearance.Options.UseFont = true;
            tarihEtiketi.Appearance.Options.UseForeColor = true;

            baslikKapsayici.Controls.Add(tarihEtiketi);
            baslikKapsayici.Controls.Add(sayfaBaslik);

            var eylemler = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 11, 0, 0),
                Margin = Padding.Empty
            };

            var yeniReceteBtn = new SimpleButton { Text = "+ Yeni Reçete", Width = 132, Height = 38, Margin = new Padding(0, 0, 10, 0) };
            StitchTemaYonetici.BirincilButonStille(yeniReceteBtn);
            yeniReceteBtn.Click += (_, _) => SayfaGom("Reçeteler", () => new ReceteForm(_db, _aiServis));

            var yeniSatisBtn = new SimpleButton { Text = "+ Yeni Satış", Width = 118, Height = 38, Margin = new Padding(0, 0, 10, 0) };
            StitchTemaYonetici.IkincilButonStille(yeniSatisBtn);
            yeniSatisBtn.Click += (_, _) => SayfaGom("Satış ve Kasa", () => new SatisForm(_db, _satisServis));

            var yenileBtn = new SimpleButton { Text = "↻ Yenile", Width = 96, Height = 38, Margin = Padding.Empty };
            StitchTemaYonetici.IkincilButonStille(yenileBtn);
            yenileBtn.Click += (_, _) => VerileriYenile();

            eylemler.Controls.AddRange(new Control[] { yeniReceteBtn, yeniSatisBtn, yenileBtn });
            headerGrid.Controls.Add(baslikKapsayici, 0, 0);
            headerGrid.Controls.Add(eylemler, 1, 0);
            header.Controls.Add(headerGrid);

            // 2. KPI Kartları (Tam yükseklik, alt sınır ve rozetler eksiksiz görünür)
            var kpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 152,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 14, 0, 14),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            for (var i = 0; i < 4; i++)
                kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            AddKpi(kpis, 0, "Günlük Ciro", "₺0,00", "BUGÜN", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _ciroDegeri);
            AddKpi(kpis, 1, "Günlük Satışlar", "0", "BUGÜNÜN SATIŞI", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _siparisDegeri);
            AddKpi(kpis, 2, "Kayıtlı Müşteri", "0", "TOPLAM", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _musteriDegeri);
            AddKpi(kpis, 3, "Kritik Stok", "0", $"EŞİK ≤ {KritikStokEsigi}", StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, out _stokDegeri);

            // 3. Alt Çalışma Alanı (Sol %66 Tablo + Sağ %34 Önizleme & Stok Uyarıları)
            var workspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 2, 0, 0),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            BuildOrdersCard(workspace);
            BuildRightCards(workspace);

            // Dock Z-order: Fill en önce, Top'lar alttan üste doğru eklenir.
            _dashboardPanel.Controls.Add(workspace);
            _dashboardPanel.Controls.Add(kpis);
            _dashboardPanel.Controls.Add(header);
        }

        private void AddKpi(
            TableLayoutPanel parent,
            int column,
            string title,
            string value,
            string badge,
            Color badgeBg,
            Color badgeText,
            out LabelControl valueLabel)
        {
            var card = StitchTemaYonetici.KpiKartiOlustur(title, value, badge, badgeBg, badgeText, out valueLabel);
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(column == 0 ? 0 : 7, 0, column == 3 ? 0 : 7, 0);
            parent.Controls.Add(card, column, 0);
        }

        private void BuildOrdersCard(TableLayoutPanel workspace)
        {
            var card = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16),
                Margin = new Padding(0, 0, 14, 0)
            };
            StitchTemaYonetici.KartPanelStille(card);

            var ustBar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Margin = Padding.Empty
            };
            ustBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ustBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ustBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var baslik = new LabelControl
            {
                Text = "Son İşlemler",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslik.Appearance.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            baslik.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
            baslik.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            baslik.Appearance.Options.UseFont = true;
            baslik.Appearance.Options.UseForeColor = true;
            baslik.Appearance.Options.UseTextOptions = true;

            var filtrePaneli = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 4, 0, 0),
                Margin = Padding.Empty
            };
            FiltreButonuEkle(filtrePaneli, "Tumu", "Tümü");
            FiltreButonuEkle(filtrePaneli, "Satış", "Satışlar");
            FiltreButonuEkle(filtrePaneli, "Reçete", "Reçeteler");

            ustBar.Controls.Add(baslik, 0, 0);
            ustBar.Controls.Add(filtrePaneli, 1, 0);

            // Türkçe özel arama çubuğu (İngilizce Find paneli ve teknik =/ABC satırı yerine)
            var aramaPaneli = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(0, 6, 0, 10),
                BackColor = StitchTemaYonetici.KartBeyaz
            };

            _aramaKutusu.Dock = DockStyle.Fill;
            _aramaKutusu.Properties.NullValuePrompt = "Müşteri adı, doktor, ödeme türü veya tutar ile ara…";
            _aramaKutusu.Properties.NullValuePromptShowForEmptyValue = true;
            _aramaKutusu.Properties.Appearance.Font = new Font("Segoe UI", 9.5F);
            _aramaKutusu.Properties.BorderStyle = BorderStyles.Simple;
            _aramaKutusu.Properties.Appearance.BorderColor = StitchTemaYonetici.KenarlikGri;
            _aramaKutusu.EditValueChanged += (_, _) => DashboardTablosunuFiltrele();

            var temizleBtn = new SimpleButton
            {
                Text = "Temizle",
                Dock = DockStyle.Right,
                Width = 84,
                Margin = new Padding(8, 0, 0, 0)
            };
            StitchTemaYonetici.IkincilButonStille(temizleBtn);
            temizleBtn.Click += (_, _) =>
            {
                _aramaKutusu.Text = string.Empty;
                FiltreSec("Tumu");
            };

            var aramaAraBosluk = new Panel { Dock = DockStyle.Right, Width = 8, BackColor = StitchTemaYonetici.KartBeyaz };
            aramaPaneli.Controls.Add(_aramaKutusu);
            aramaPaneli.Controls.Add(aramaAraBosluk);
            aramaPaneli.Controls.Add(temizleBtn);

            _siparisGrid.Dock = DockStyle.Fill;
            _siparisGrid.MainView = _siparisView;
            _siparisGrid.ViewCollection.Add(_siparisView);
            StitchTemaYonetici.GridStille(_siparisView);

            _siparisView.FocusedRowChanged += (_, _) => SeciliSatiriOnizle();
            _siparisView.RowClick += (_, _) => SeciliSatiriOnizle();

            card.Controls.Add(_siparisGrid);
            card.Controls.Add(aramaPaneli);
            card.Controls.Add(ustBar);
            workspace.Controls.Add(card, 0, 0);
            FiltreButonlariniGuncelle();
        }

        private void FiltreButonuEkle(FlowLayoutPanel panel, string anahtar, string etiket)
        {
            var btn = new SimpleButton
            {
                Text = etiket,
                Width = 82,
                Height = 30,
                Margin = new Padding(4, 0, 0, 0)
            };
            btn.Click += (_, _) => FiltreSec(anahtar);
            panel.Controls.Add(btn);
            _filtreButonlari[anahtar] = btn;
        }

        private void FiltreSec(string anahtar)
        {
            _aktifFiltre = anahtar;
            FiltreButonlariniGuncelle();
            DashboardTablosunuFiltrele();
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
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            workspace.Controls.Add(stack, 1, 0);

            // Sağ Üst Kart: Hızlı Reçete Önizleme (Üstten hizalı + müşteri/doktor/tarih bilgisi)
            var onizlemeKart = OlusturSagKart("Hızlı Reçete Önizleme", new Padding(0, 0, 0, 12));

            _onizlemeBaslikBilgi.Dock = DockStyle.Top;
            _onizlemeBaslikBilgi.AutoSizeMode = LabelAutoSizeMode.Vertical;
            _onizlemeBaslikBilgi.Padding = new Padding(0, 4, 0, 10);
            _onizlemeBaslikBilgi.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            _onizlemeBaslikBilgi.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            _onizlemeBaslikBilgi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            _onizlemeBaslikBilgi.Appearance.Options.UseFont = true;
            _onizlemeBaslikBilgi.Appearance.Options.UseForeColor = true;
            _onizlemeBaslikBilgi.Appearance.Options.UseTextOptions = true;

            _onizlemeDegerler.Dock = DockStyle.Fill;
            _onizlemeDegerler.AutoSizeMode = LabelAutoSizeMode.None;
            _onizlemeDegerler.Padding = new Padding(12, 10, 12, 10);
            _onizlemeDegerler.Appearance.BackColor = StitchTemaYonetici.TuvalArkaPlan;
            _onizlemeDegerler.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
            _onizlemeDegerler.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            _onizlemeDegerler.Appearance.TextOptions.VAlignment = VertAlignment.Top;
            _onizlemeDegerler.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
            _onizlemeDegerler.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            _onizlemeDegerler.Appearance.Options.UseBackColor = true;
            _onizlemeDegerler.Appearance.Options.UseForeColor = true;
            _onizlemeDegerler.Appearance.Options.UseFont = true;
            _onizlemeDegerler.Appearance.Options.UseTextOptions = true;

            var onizlemeGovde = new Panel { Dock = DockStyle.Fill, BackColor = StitchTemaYonetici.KartBeyaz };
            onizlemeGovde.Controls.Add(_onizlemeDegerler);
            onizlemeGovde.Controls.Add(_onizlemeBaslikBilgi);
            onizlemeKart.Controls.Add(onizlemeGovde);
            onizlemeGovde.BringToFront();

            // Sağ Alt Kart: Kritik Stok Uyarıları (Üstten hizalı + eşik + aksiyon butonu)
            var stokKart = OlusturSagKart($"Kritik Stok Uyarıları (Eşik ≤ {KritikStokEsigi})", Padding.Empty);

            _stokOzetEtiketi.Dock = DockStyle.Top;
            _stokOzetEtiketi.AutoSizeMode = LabelAutoSizeMode.Vertical;
            _stokOzetEtiketi.Padding = new Padding(0, 4, 0, 8);
            _stokOzetEtiketi.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _stokOzetEtiketi.Appearance.ForeColor = StitchTemaYonetici.KirmiziKritikYazi;
            _stokOzetEtiketi.Appearance.Options.UseFont = true;
            _stokOzetEtiketi.Appearance.Options.UseForeColor = true;

            _stokListeEtiketi.Dock = DockStyle.Fill;
            _stokListeEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
            _stokListeEtiketi.Padding = new Padding(10, 8, 10, 8);
            _stokListeEtiketi.Appearance.BackColor = Color.FromArgb(255, 250, 250);
            _stokListeEtiketi.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
            _stokListeEtiketi.Appearance.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular);
            _stokListeEtiketi.Appearance.TextOptions.VAlignment = VertAlignment.Top;
            _stokListeEtiketi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            _stokListeEtiketi.Appearance.Options.UseBackColor = true;
            _stokListeEtiketi.Appearance.Options.UseForeColor = true;
            _stokListeEtiketi.Appearance.Options.UseFont = true;
            _stokListeEtiketi.Appearance.Options.UseTextOptions = true;

            var stogaGitBtn = new SimpleButton
            {
                Text = "Ürün ve Stok Ekranına Git  →",
                Dock = DockStyle.Bottom,
                Height = 36
            };
            StitchTemaYonetici.IkincilButonStille(stogaGitBtn);
            stogaGitBtn.Click += (_, _) => SayfaGom("Ürün ve Stok", () => new UrunStokForm(_db, _urunServis));

            var stokGovde = new Panel { Dock = DockStyle.Fill, BackColor = StitchTemaYonetici.KartBeyaz };
            var stokAltBosluk = new Panel { Dock = DockStyle.Bottom, Height = 10, BackColor = StitchTemaYonetici.KartBeyaz };
            stokGovde.Controls.Add(_stokListeEtiketi);
            stokGovde.Controls.Add(stokAltBosluk);
            stokGovde.Controls.Add(stogaGitBtn);
            stokGovde.Controls.Add(_stokOzetEtiketi);
            stokKart.Controls.Add(stokGovde);
            stokGovde.BringToFront();

            stack.Controls.Add(onizlemeKart, 0, 0);
            stack.Controls.Add(stokKart, 0, 1);
        }

        private static PanelControl OlusturSagKart(string baslik, Padding margin)
        {
            var panel = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16),
                Margin = margin
            };
            StitchTemaYonetici.KartPanelStille(panel);

            var baslikLabel = new LabelControl
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 30,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            baslikLabel.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
            baslikLabel.Appearance.Options.UseFont = true;
            baslikLabel.Appearance.Options.UseForeColor = true;
            panel.Controls.Add(baslikLabel);
            return panel;
        }

        public void VerileriYenile()
        {
            try
            {
                var bugun = DateTime.Today;
                var gunlukSatislar = _db.Satislar
                    .AsNoTracking()
                    .Where(x => x.SatisTarihi >= bugun)
                    .ToList();

                _ciroDegeri.Text = OptikTema.FormatMoney(gunlukSatislar.Sum(x => x.ToplamTutar));
                _siparisDegeri.Text = gunlukSatislar.Count.ToString(_trKultur);
                _musteriDegeri.Text = _db.Musteriler.Count().ToString(_trKultur);

                var kritik = _urunServis.KritikStokUrunleriGetir(KritikStokEsigi) ?? new List<OptikUrun>();
                _stokDegeri.Text = kritik.Count.ToString(_trKultur);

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

                if (kritik.Count == 0)
                {
                    _stokOzetEtiketi.Text = "Tüm ürünlerde stok seviyesi sağlıklı";
                    _stokOzetEtiketi.Appearance.ForeColor = StitchTemaYonetici.YesilTamamYazi;
                    _stokListeEtiketi.Text = $"Stok miktarı {KritikStokEsigi} adet ve altında olan ürün bulunmuyor.";
                    _stokListeEtiketi.Appearance.BackColor = StitchTemaYonetici.TurkuazYumusakBg;
                }
                else
                {
                    int toplamAdet = kritik.Sum(x => x.StokAdedi);
                    _stokOzetEtiketi.Text = $"{kritik.Count} ürün kritik seviyede • toplam {toplamAdet} adet";
                    _stokOzetEtiketi.Appearance.ForeColor = StitchTemaYonetici.KirmiziKritikYazi;
                    _stokListeEtiketi.Appearance.BackColor = Color.FromArgb(255, 245, 245);
                    _stokListeEtiketi.Text = string.Join(
                        Environment.NewLine + Environment.NewLine,
                        kritik.Take(5).Select(x =>
                            $"• [{OptikTema.DisplayCategory(x.KategoriAdi)} • {x.Barkod}]\n   {x.Marka} {x.ModelAdi} — {x.StokAdedi} adet kaldı"));
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    this,
                    "Gösterge paneli verileri yüklenemedi.\n" + ex.Message,
                    "Veri yükleme hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
            }

            if (_siparisView.Columns[nameof(DashboardSatiri.Tur)] is { } turKolonu)
                turKolonu.Caption = "Tür";

            if (_siparisView.Columns[nameof(DashboardSatiri.Kisi)] is { } kisiKolonu)
                kisiKolonu.Caption = "Müşteri";

            if (_siparisView.Columns[nameof(DashboardSatiri.Aciklama)] is { } aciklamaKolonu)
                aciklamaKolonu.Caption = "Açıklama";

            if (_siparisView.Columns[nameof(DashboardSatiri.Durum)] is { } durumKolonu)
                durumKolonu.Caption = "Durum";

            if (_siparisView.Columns[nameof(DashboardSatiri.TutarMetni)] is { } tutarKolonu)
            {
                tutarKolonu.Caption = "Tutar";
                tutarKolonu.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                tutarKolonu.AppearanceCell.Options.UseTextOptions = true;
            }

            if (_siparisView.Columns[nameof(DashboardSatiri.ReceteId)] is { } receteKolonu)
                receteKolonu.Visible = false;

            _siparisView.BestFitColumns();
        }

        private void SeciliSatiriOnizle()
        {
            try
            {
                if (_siparisView.GetFocusedRow() is not DashboardSatiri satir)
                {
                    _onizlemeBaslikBilgi.Text = "Seçili kayıt yok";
                    _onizlemeDegerler.Text = "Tablodan bir satış veya reçete satırı seçtiğinizde ilgili reçete ölçümleri burada görüntülenir.";
                    return;
                }

                if (!satir.ReceteId.HasValue)
                {
                    _onizlemeBaslikBilgi.Text = $"Seçili {satir.Tur}: {satir.Kisi} ({satir.Tarih:dd.MM.yyyy})";
                    _onizlemeDegerler.Text = "Bu satış kaydına bağlı bir göz reçetesi bulunmuyor (reçetesiz / güneş gözlüğü satışı).";
                    return;
                }

                var recete = _db.Receteler
                    .AsNoTracking()
                    .Include(x => x.Musteri)
                    .FirstOrDefault(x => x.Id == satir.ReceteId.Value);

                if (recete == null)
                {
                    _onizlemeBaslikBilgi.Text = $"Seçili {satir.Tur}: {satir.Kisi}";
                    _onizlemeDegerler.Text = "İlişkili reçete kaydı bulunamadı.";
                    return;
                }

                string baglam = satir.Tur == "Satış"
                    ? $"Bağlı Satış Reçetesi • {recete.ReceteNo}"
                    : $"Reçete Kaydı • {recete.ReceteNo}";

                _onizlemeBaslikBilgi.Text =
                    $"{baglam}\n" +
                    $"Müşteri: {recete.Musteri?.AdSoyad ?? satir.Kisi}  •  Doktor: {recete.DoktorAdi}\n" +
                    $"Muayene Tarihi: {recete.MuayeneTarihi:dd.MM.yyyy}";

                _onizlemeDegerler.Text =
                    $"Sağ Göz (OD)\n" +
                    $"  Sferik (SPH): {recete.SagSph:+0.00;-0.00;0.00}   |   Silindir (CYL): {recete.SagCyl:+0.00;-0.00;0.00}   |   Aks: {recete.SagAks}°\n\n" +
                    $"Sol Göz (OS)\n" +
                    $"  Sferik (SPH): {recete.SolSph:+0.00;-0.00;0.00}   |   Silindir (CYL): {recete.SolCyl:+0.00;-0.00;0.00}   |   Aks: {recete.SolAks}°\n\n" +
                    $"Göz Bebeği Mesafesi (PD): {recete.PdMesafesi:0.0} mm";
            }
            catch (Exception ex)
            {
                _onizlemeBaslikBilgi.Text = "Önizleme hatası";
                _onizlemeDegerler.Text = ex.Message;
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

        private sealed record NavOgesi(Panel Kapsayici, Panel AktifCubuk, SimpleButton Buton);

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
