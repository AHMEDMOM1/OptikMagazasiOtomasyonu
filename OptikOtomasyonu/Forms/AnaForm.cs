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
        private readonly FlowLayoutPanel _kritikStokListePanel = new();

        private LabelControl _ciroDegeri;
        private LabelControl _siparisDegeri;
        private LabelControl _musteriDegeri;
        private LabelControl _stokDegeri;

        private XtraForm _aktifGomuluForm;
        private Control _aktifOzelGorunum;

        public AnaForm()
        {
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            _db = new OptikDbContext();
            _dbDisposible = true;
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
                XtraMessageBox.Show("Veritabanı başlatılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            VerileriYenile();
        }

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Yönetim Paneli");
            MinimumSize = new Size(1280, 800);
            Size = new Size(1440, 900);
            StartPosition = FormStartPosition.CenterScreen;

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
                Width = 240,
                BackColor = StitchTemaYonetici.LacivertMenu
            };

            var markaPaneli = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = StitchTemaYonetici.LacivertMenu };
            var logoKutu = new YuvarlakIkonKutu
            {
                IkonTuru = StitchIkonTuru.Logo,
                KutuRengi = StitchTemaYonetici.OptikTurkuaz,
                IkonRengi = Color.White,
                Location = new Point(20, 20),
                Size = new Size(40, 40)
            };
            var markaAdi = new Label
            {
                Text = "OPTIKA PRO",
                Location = new Point(70, 22),
                Size = new Size(150, 24),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };
            var markaAlt = new Label
            {
                Text = "Mağaza Otomasyonu",
                Location = new Point(70, 44),
                Size = new Size(150, 18),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8F)
            };
            markaPaneli.Controls.AddRange(new Control[] { logoKutu, markaAdi, markaAlt });

            var nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 10, 12, 10),
                BackColor = StitchTemaYonetici.LacivertMenu
            };

            // QA FIX: All child forms now use parameterless constructors as per repo findings.
            NavEkle(nav, "Yönetim Paneli", "⌂", DashboardGoster);
            NavEkle(nav, "Müşteriler", "◉", () => SayfaGom("Müşteriler", () => new MusteriForm()));
            NavEkle(nav, "Reçeteler", "▤", () => SayfaGom("Reçeteler", () => new ReceteForm()));
            NavEkle(nav, "Ürün ve Stok", "◈", () => SayfaGom("Ürün ve Stok", () => new UrunStokForm()));
            NavEkle(nav, "Satış ve Kasa", "₺", () => SayfaGom("Satış ve Kasa", () => new SatisForm()));
            NavEkle(nav, "Randevular", "◷", RandevularGorunumunuGoster);
            NavEkle(nav, "Raporlar", "◩", () => SayfaGom("Raporlar", () => new RaporGrafikForm()));
            NavEkle(nav, "Yapay Zekâ Asistanı", "✦", () => SayfaGom("Yapay Zekâ Asistanı", () => new AiAsistanForm()));
            NavEkle(nav, "Ayarlar", "⚙", () => SayfaGom("Ayarlar", () => new AyarlarForm()));

            sidebar.Controls.Add(nav);
            sidebar.Controls.Add(markaPaneli);
            return sidebar;
        }

        private void NavEkle(FlowLayoutPanel nav, string ad, string ikon, Action eylem)
        {
            var btn = new StitchButon
            {
                Text = $"{ikon}   {ad}",
                Tag = ad,
                Width = 216,
                Height = 44,
                Margin = new Padding(0, 2, 0, 2),
                KoseYaricapi = 8,
                MetinHizalama = ContentAlignment.MiddleLeft,
                YatayBosluk = 16,
                NormalArkaPlan = StitchTemaYonetici.LacivertMenu,
                YaziRengi = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 10F)
            };
            btn.Click += (_, _) => eylem?.Invoke();
            nav.Controls.Add(btn);
            _navOgeleri[ad] = new NavOgesi(btn);
        }

        private void AktifMenuyuVurgula(string sayfaAdi)
        {
            foreach (var kvp in _navOgeleri)
            {
                bool aktif = kvp.Key == sayfaAdi;
                kvp.Value.Buton.NormalArkaPlan = aktif ? Color.FromArgb(30, 41, 59) : StitchTemaYonetici.LacivertMenu;
                kvp.Value.Buton.YaziRengi = aktif ? Color.White : Color.FromArgb(148, 163, 184);
                kvp.Value.Buton.Font = new Font("Segoe UI", 10F, aktif ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void SayfaGom(string sayfaAdi, Func<XtraForm> formOlusturucu)
        {
            _icerikHost.SuspendLayout();
            GomuluGorunumuTemizle();
            _dashboardPanel.Visible = false;

            var form = formOlusturucu();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            _aktifGomuluForm = form;
            _icerikHost.Controls.Add(form);
            form.Show();
            AktifMenuyuVurgula(sayfaAdi);
            _icerikHost.ResumeLayout(true);
        }

        private void DashboardGoster()
        {
            _icerikHost.SuspendLayout();
            GomuluGorunumuTemizle();
            _dashboardPanel.Visible = true;
            _dashboardPanel.BringToFront();
            AktifMenuyuVurgula("Yönetim Paneli");
            VerileriYenile();
            _icerikHost.ResumeLayout(true);
        }

        private void GomuluGorunumuTemizle()
        {
            if (_aktifGomuluForm != null)
            {
                _aktifGomuluForm.Close();
                _aktifGomuluForm.Dispose();
                _aktifGomuluForm = null;
            }
            if (_aktifOzelGorunum != null)
            {
                _icerikHost.Controls.Remove(_aktifOzelGorunum);
                _aktifOzelGorunum.Dispose();
                _aktifOzelGorunum = null;
            }
        }

        private void OlusturDashboardGorunumu()
        {
            _dashboardPanel.Dock = DockStyle.Fill;
            _dashboardPanel.BackColor = StitchTemaYonetici.TuvalArkaPlan;

            var topBar = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White, Padding = new Padding(24, 0, 24, 0) };
            var lblBaslik = new Label { Text = "Yönetim Paneli", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = StitchTemaYonetici.MetinKoyu, AutoSize = true, Location = new Point(24, 18) };
            topBar.Controls.Add(lblBaslik);

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            var kpis = new TableLayoutPanel { Dock = DockStyle.Top, Height = 120, ColumnCount = 4, RowCount = 1 };
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            kpis.Controls.Add(StitchTemaYonetici.KpiKartiOlustur("Günlük Ciro", "₺0,00", "BUGÜN", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _ciroDegeri), 0, 0);
            kpis.Controls.Add(StitchTemaYonetici.KpiKartiOlustur("Satış Adedi", "0", "ADET", Color.FromArgb(224, 231, 255), Color.FromArgb(79, 70, 229), out _siparisDegeri), 1, 0);
            kpis.Controls.Add(StitchTemaYonetici.KpiKartiOlustur("Müşteriler", "0", "TOPLAM", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _musteriDegeri), 2, 0);
            kpis.Controls.Add(StitchTemaYonetici.KpiKartiOlustur("Kritik Stok", "0", "UYARI", StitchTemaYonetici.KirmiziKritikBg, StitchTemaYonetici.KirmiziKritikYazi, out _stokDegeri), 3, 0);

            var workspace = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 20, 0, 0) };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

            var gridKart = new YuvarlakKartPanel { Dock = DockStyle.Fill, Padding = new Padding(16), Margin = new Padding(0, 0, 10, 0) };
            _siparisGrid.Dock = DockStyle.Fill;
            _siparisGrid.MainView = _siparisView;
            StitchTemaYonetici.GridStille(_siparisView);
            gridKart.Controls.Add(_siparisGrid);
            workspace.Controls.Add(gridKart, 0, 0);

            var sagPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            var stokKart = new YuvarlakKartPanel { Width = 400, Height = 400, Padding = new Padding(16) };
            _kritikStokListePanel.Dock = DockStyle.Fill;
            _kritikStokListePanel.FlowDirection = FlowDirection.TopDown;
            stokKart.Controls.Add(_kritikStokListePanel);
            sagPanel.Controls.Add(stokKart);
            workspace.Controls.Add(sagPanel, 1, 0);

            body.Controls.Add(workspace);
            body.Controls.Add(kpis);
            _dashboardPanel.Controls.Add(body);
            _dashboardPanel.Controls.Add(topBar);
        }

        private void VerileriYenile()
        {
            try
            {
                var bugun = DateTime.Today;
                var satislar = _db.Satislar.AsNoTracking().Where(s => s.SatisTarihi >= bugun).ToList();
                _ciroDegeri.Text = satislar.Sum(s => s.ToplamTutar).ToString("C2", _trKultur);
                _siparisDegeri.Text = satislar.Count.ToString();
                _musteriDegeri.Text = _db.Musteriler.Count().ToString();

                var kritik = _urunServis.KritikStokUrunleriGetir(KritikStokEsigi);
                _stokDegeri.Text = kritik.Count.ToString();

                var data = _db.Satislar.AsNoTracking()
                    .Include(s => s.Musteri)
                    .OrderByDescending(s => s.SatisTarihi)
                    .Take(20)
                    .Select(s => new DashboardSatiri
                    {
                        Tarih = s.SatisTarihi,
                        Tur = "Satış",
                        Kisi = s.Musteri != null ? s.Musteri.AdSoyad : "Bilinmeyen",
                        Aciklama = s.OdemeTipi,
                        Durum = "Tamamlandı",
                        TutarMetni = s.ToplamTutar.ToString("C2", _trKultur)
                    }).ToList();

                _siparisGrid.DataSource = data;
                _siparisView.BestFitColumns();

                _kritikStokListePanel.Controls.Clear();
                foreach (var u in kritik.Take(5))
                {
                    _kritikStokListePanel.Controls.Add(new Label 
                    { 
                        Text = $"{u.Marka} {u.ModelAdi} - Stok: {u.StokAdedi}", 
                        AutoSize = true, 
                        Margin = new Padding(0, 5, 0, 5), 
                        ForeColor = StitchTemaYonetici.KirmiziKritikYazi,
                        Font = new Font("Segoe UI", 9.5f)
                    });
                }
            }
            catch (Exception)
            {
                // Sessiz hata yönetimi - Dashboard verisi yüklenemezse UI çökmemeli
            }
        }

        private void RandevularGorunumunuGoster()
        {
            _icerikHost.SuspendLayout();
            GomuluGorunumuTemizle();
            _dashboardPanel.Visible = false;

            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            var ust = StitchTemaYonetici.UstBaslikOlustur("Randevu Takibi", "Müşteri kontrol ve muayene tarihleri");
            ust.Dock = DockStyle.Top;

            var grid = new GridControl { Dock = DockStyle.Fill };
            var view = new GridView(grid);
            grid.MainView = view;
            StitchTemaYonetici.GridStille(view);

            grid.DataSource = _db.Receteler.AsNoTracking()
                .Include(r => r.Musteri)
                .Select(r => new 
                { 
                    Musteri = r.Musteri != null ? r.Musteri.AdSoyad : "Bilinmeyen", 
                    Telefon = r.Musteri != null ? r.Musteri.Telefon : "-", 
                    r.MuayeneTarihi, 
                    KontrolTarihi = r.MuayeneTarihi.AddYears(1) 
                }).ToList();

            panel.Controls.Add(grid);
            panel.Controls.Add(ust);
            _aktifOzelGorunum = panel;
            _icerikHost.Controls.Add(panel);
            AktifMenuyuVurgula("Randevular");
            _icerikHost.ResumeLayout(true);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _aiServis?.Dispose();
            if (_dbDisposible) _db?.Dispose();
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
        }
    }
}
