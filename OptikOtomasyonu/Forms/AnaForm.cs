using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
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
    /// Yönetim paneli, OOP'taki sınıf sorumluluğu ve bileşim yaklaşımıyla
    /// servislerden aldığı verileri kullanıcı arayüzündeki kart ve tablolara taşır.
    /// </summary>
    public class AnaForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly UrunYonetimServisi _urunServis;
        private readonly SatisServisi _satisServis;
        private readonly GeminiOptikAsistanServisi _aiServis;

        private readonly GridControl _siparisGrid = new();
        private readonly GridView _siparisView = new();
        private readonly PanelControl _onizlemePanel = new();
        private readonly PanelControl _stokPanel = new();
        private readonly LabelControl _onizlemeMetni = new();
        private readonly LabelControl _stokMetni = new();

        private LabelControl _ciroDegeri;
        private LabelControl _siparisDegeri;
        private LabelControl _musteriDegeri;
        private LabelControl _stokDegeri;

        /// <summary>
        /// Veritabanı bağlamını ve iş servislerini oluşturur; form bileşenlerini hazırlar.
        /// </summary>
        private readonly bool _dbDisposible;

        /// <summary>
        /// Veritaban? ba?lam?n? ve i? servislerini olu?turur; form bile?enlerini haz?rlar.
        /// </summary>
        public AnaForm() : this(new OptikDbContext(), dbDisposible: true)
        {
        }

        /// <summary>
        /// Test ve d?? kullan?m i?in ba?lam? d??ar?dan al?r.
        /// </summary>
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
        /// Stitch tasarım sistemine uygun olarak formun tüm görsel bileşenlerini kodla kurar.
        /// </summary>
        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Yönetim Paneli");
            MinimumSize = new Size(1100, 720);
            Size = new Size(1440, 900);
            StartPosition = FormStartPosition.CenterScreen;

            var sidebar = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 220,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            sidebar.Appearance.BackColor = StitchTemaYonetici.LacivertMenu;
            sidebar.Appearance.Options.UseBackColor = true;

            var brand = new LabelControl
            {
                Text = "Optik Atelier\nMağaza Yönetimi",
                Dock = DockStyle.Top,
                Height = 86,
                Padding = new Padding(20, 18, 10, 8),
                Appearance =
                {
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 13, FontStyle.Bold)
                }
            };
            sidebar.Controls.Add(brand);

            var nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 455,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 8, 8, 0),
                BackColor = StitchTemaYonetici.LacivertMenu
            };
            sidebar.Controls.Add(nav);

            AddNavigation(nav, "Yönetim Paneli", null);
            AddNavigation(nav, "Müşteriler", () => AcVeYenile(() => new MusteriForm(_db)));
            AddNavigation(nav, "Reçeteler", () => AcVeYenile(() => new ReceteForm(_db, _aiServis)));
            AddNavigation(nav, "Ürün & Stok", () => AcVeYenile(() => new UrunStokForm(_db, _urunServis)));
            AddNavigation(nav, "Satış & Kasa", () => AcVeYenile(() => new SatisForm(_db, _satisServis)));
            AddNavigation(nav, "Raporlar", () => AcVeYenile(() => new RaporGrafikForm(_db, _urunServis, _satisServis)));
            AddNavigation(nav, "AI Optik Asistanı", () => AcVeYenile(() => new AiAsistanForm(_db, _aiServis, _satisServis)));
            AddNavigation(nav, "Ayarlar", () => AcVeYenile(() => new AyarlarForm(_db)));

            var branch = new LabelControl
            {
                Text = "●  Nişantaşı Şubesi\n    Kasa Açık",
                Dock = DockStyle.Bottom,
                Height = 58,
                Padding = new Padding(18, 10, 8, 8),
                Appearance =
                {
                    BackColor = StitchTemaYonetici.YesilTamamBg,
                    ForeColor = StitchTemaYonetici.YesilTamamYazi,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Options =
                    {
                        UseBackColor = true,
                        UseForeColor = true,
                        UseFont = true
                    }
                }
            };
            sidebar.Controls.Add(branch);
            Controls.Add(sidebar);

            var canvas = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = new Padding(22, 18, 22, 20)
            };
            Controls.Add(canvas);
            canvas.BringToFront();

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Yönetim Paneli",
                DateTime.Now.ToString("dddd, d MMMM yyyy", new CultureInfo("tr-TR")));
            header.Dock = DockStyle.Top;
            header.Height = 88;
            canvas.Controls.Add(header);

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 480,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(4, 20, 0, 0),
                BackColor = Color.White
            };

            var newPrescription = new SimpleButton
            {
                Text = "+ Yeni Reçete",
                Width = 135,
                Height = 38,
                Margin = new Padding(4, 0, 8, 0)
            };
            StitchTemaYonetici.BirincilButonStille(newPrescription);
            newPrescription.Click += (_, _) => AcVeYenile(() => new ReceteForm(_db, _aiServis));

            var newSale = new SimpleButton
            {
                Text = "+ Yeni Satış",
                Width = 120,
                Height = 38,
                Margin = new Padding(4, 0, 12, 0)
            };
            StitchTemaYonetici.IkincilButonStille(newSale);
            newSale.Click += (_, _) => AcVeYenile(() => new SatisForm(_db, _satisServis));

            var user = new LabelControl
            {
                Text = "Ahmet Yılmaz • Baş Optisyen",
                AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None,
                Width = 170,
                Height = 38,
                Padding = new Padding(4, 10, 0, 0),
                Appearance =
                {
                    ForeColor = StitchTemaYonetici.MetinKoyu,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                }
            };

            actions.Controls.AddRange(new Control[] { newPrescription, newSale, user });
            header.Controls.Add(actions);

            var kpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 122,
                ColumnCount = 4,
                Padding = new Padding(0, 12, 0, 12),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };

            for (var i = 0; i < 4; i++)
            {
                kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }

            AddKpi(
                kpis,
                0,
                "Günlük Ciro",
                "₺0,00",
                "BUGÜN",
                StitchTemaYonetici.YesilTamamBg,
                StitchTemaYonetici.YesilTamamYazi,
                out _ciroDegeri);

            AddKpi(
                kpis,
                1,
                "Aktif Siparişler",
                "0",
                "GÜNÜN",
                StitchTemaYonetici.YesilTamamBg,
                StitchTemaYonetici.YesilTamamYazi,
                out _siparisDegeri);

            AddKpi(
                kpis,
                2,
                "Kayıtlı Müşteri",
                "0",
                "TOPLAM",
                StitchTemaYonetici.TuvalArkaPlan,
                StitchTemaYonetici.MetinSoluk,
                out _musteriDegeri);

            AddKpi(
                kpis,
                3,
                "Kritik Stok",
                "0",
                "DİKKAT",
                StitchTemaYonetici.KirmiziKritikBg,
                StitchTemaYonetici.KirmiziKritikYazi,
                out _stokDegeri);

            canvas.Controls.Add(kpis);

            var workspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 8, 0, 0),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            canvas.Controls.Add(workspace);
            workspace.BringToFront();

            BuildOrdersCard(workspace);
            BuildRightCards(workspace);
        }

        /// <summary>
        /// Menü öğesini oluşturur. Aktif öğede görsel vurgu, diğer öğelerde gevşek bağlı
        /// bir Action kullanılarak olay yönlendirmesi sağlanır.
        /// </summary>
        private void AddNavigation(FlowLayoutPanel nav, string text, Action action)
        {
            var item = new PanelControl
            {
                Width = 192,
                Height = 43,
                Margin = new Padding(0, 2, 0, 4),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            item.Appearance.BackColor = StitchTemaYonetici.LacivertMenu;
            item.Appearance.Options.UseBackColor = true;

            var activeBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = action == null ? 3 : 0,
                BackColor = StitchTemaYonetici.OptikTurkuaz
            };

            var button = new SimpleButton
            {
                Text = text,
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 0, 0),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            button.Appearance.BackColor = StitchTemaYonetici.LacivertMenu;
            button.Appearance.ForeColor = action == null
                ? Color.White
                : Color.FromArgb(148, 163, 184);
            button.Appearance.Font = new Font(
                "Segoe UI",
                9,
                action == null ? FontStyle.Bold : FontStyle.Regular);
            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;
            button.Click += (_, _) =>
            {
                try
                {
                    action?.Invoke();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(
                        this,
                        "Menü işlemi başlatılamadı.\n" + ex.Message,
                        "İşlem hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

            item.Controls.Add(button);
            item.Controls.Add(activeBar);
            nav.Controls.Add(item);
        }

        /// <summary>
        /// Verilen KPI bilgilerini tekrar kullanılabilir tema kartına bağlar.
        /// </summary>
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
            var card = StitchTemaYonetici.KpiKartiOlustur(
                title,
                value,
                badge,
                badgeBg,
                badgeText,
                out valueLabel);

            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(column == 0 ? 0 : 8, 0, 8, 0);
            parent.Controls.Add(card, column, 0);
        }

        /// <summary>
        /// Son satış ve reçete kayıtlarını gösteren grid kartını oluşturur.
        /// </summary>
        private void BuildOrdersCard(TableLayoutPanel workspace)
        {
            var card = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                Margin = new Padding(0, 0, 12, 0)
            };
            StitchTemaYonetici.KartPanelStille(card);

            var title = new LabelControl
            {
                Text = "Son Siparişler ve Reçeteler",
                Dock = DockStyle.Top,
                Height = 34,
                Appearance =
                {
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = StitchTemaYonetici.MetinKoyu
                }
            };
            card.Controls.Add(title);

            _siparisGrid.Dock = DockStyle.Fill;
            _siparisGrid.MainView = _siparisView;
            _siparisGrid.ViewCollection.Add(_siparisView);

            _siparisView.OptionsView.ShowGroupPanel = false;
            _siparisView.OptionsView.ShowIndicator = false;
            _siparisView.OptionsView.ShowColumnHeaders = true;
            _siparisView.OptionsBehavior.Editable = false;
            _siparisView.RowHeight = 40;
            StitchTemaYonetici.GridStille(_siparisView);

            _siparisView.RowClick += (_, e) =>
            {
                try
                {
                    if (e.RowHandle < 0)
                    {
                        return;
                    }

                    if (_siparisView.GetRow(e.RowHandle) is DashboardSatiri satir)
                    {
                        ReceteOnizle(satir.ReceteId);
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(
                        this,
                        "Seçilen kayıt görüntülenemedi.\n" + ex.Message,
                        "Kayıt görüntüleme hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

            card.Controls.Add(_siparisGrid);
            _siparisGrid.BringToFront();
            title.BringToFront();
            workspace.Controls.Add(card, 0, 0);
        }

        /// <summary>
        /// Reçete önizleme ve kritik stok kartlarını sağ sütunda üst üste yerleştirir.
        /// </summary>
        private void BuildRightCards(TableLayoutPanel workspace)
        {
            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = new Padding(0)
            };
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
            workspace.Controls.Add(stack, 1, 0);

            SetupInfoCard(_onizlemePanel, "Hızlı Reçete Önizleme");
            _onizlemeMetni.Text = "Bir sipariş veya reçete seçerek\noptik değerleri görüntüleyin.";
            _onizlemeMetni.Dock = DockStyle.Fill;
            _onizlemeMetni.Padding = new Padding(4, 8, 4, 4);
            _onizlemeMetni.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            _onizlemeMetni.Appearance.Font = new Font("Consolas", 10);
            _onizlemePanel.Controls.Add(_onizlemeMetni);

            SetupInfoCard(_stokPanel, "Kritik Stok Uyarıları");
            _stokMetni.Text = "Kritik stok kaydı bulunmuyor.";
            _stokMetni.Dock = DockStyle.Fill;
            _stokMetni.Padding = new Padding(4, 8, 4, 4);
            _stokMetni.Appearance.ForeColor = StitchTemaYonetici.YesilTamamYazi;
            _stokMetni.Appearance.Font = new Font("Segoe UI", 9);
            _stokPanel.Controls.Add(_stokMetni);

            stack.Controls.Add(_onizlemePanel, 0, 0);
            stack.Controls.Add(_stokPanel, 0, 1);
        }

        /// <summary>
        /// Ortak kart başlığı ve yüzey biçimlendirmesini uygular.
        /// </summary>
        private static void SetupInfoCard(PanelControl panel, string title)
        {
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(14);
            panel.Margin = new Padding(0, 0, 0, 10);
            StitchTemaYonetici.KartPanelStille(panel);

            var label = new LabelControl
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 32,
                Appearance =
                {
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = StitchTemaYonetici.MetinKoyu
                }
            };
            panel.Controls.Add(label);
        }

        /// <summary>
        /// Servis ve DbContext üzerinden KPI, grid ve uyarı verilerini güvenli biçimde yeniler.
        /// </summary>
        private void VerileriYenile()
        {
            try
            {
                var bugun = DateTime.Today;
                var gunlukSatislar = _db.Satislar
                    .Where(x => x.SatisTarihi >= bugun)
                    .ToList();

                _ciroDegeri.Text = gunlukSatislar
                    .Sum(x => x.ToplamTutar)
                    .ToString("C2", new CultureInfo("tr-TR"));

                _siparisDegeri.Text = gunlukSatislar.Count.ToString();
                _musteriDegeri.Text = _db.Musteriler.Count().ToString();

                var kritik = _urunServis
                    .KritikStokUrunleriGetir()
                    ?.ToList() ?? new List<OptikUrun>();

                _stokDegeri.Text = kritik.Count.ToString();

                var satisSatirlari = _db.Satislar
                    .Include(x => x.Musteri)
                    .OrderByDescending(x => x.SatisTarihi)
                    .Take(12)
                    .ToList()
                    .Select(x => new DashboardSatiri
                    {
                        Tarih = x.SatisTarihi,
                        Tur = "Satış",
                        Kisi = x.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş",
                        Aciklama = string.IsNullOrWhiteSpace(x.OdemeTipi)
                            ? "Ödeme bilgisi yok"
                            : x.OdemeTipi,
                        Tutar = x.ToplamTutar,
                        ReceteId = x.GozRecetesiId
                    });

                var receteSatirlari = _db.Receteler
                    .Include(x => x.Musteri)
                    .OrderByDescending(x => x.MuayeneTarihi)
                    .Take(12)
                    .ToList()
                    .Select(x => new DashboardSatiri
                    {
                        Tarih = x.MuayeneTarihi,
                        Tur = "Reçete",
                        Kisi = x.Musteri?.AdSoyad ?? "Müşteri belirtilmemiş",
                        Aciklama = string.IsNullOrWhiteSpace(x.DoktorAdi)
                            ? "Doktor bilgisi yok"
                            : x.DoktorAdi,
                        Tutar = null,
                        ReceteId = x.Id
                    });

                var rows = satisSatirlari
                    .Concat(receteSatirlari)
                    .OrderByDescending(x => x.Tarih)
                    .Take(12)
                    .ToList();

                _siparisGrid.DataSource = rows;
                GridKolonlariniAyarla();

                if (kritik.Count == 0)
                {
                    _stokMetni.Text = "Kritik stok kaydı bulunmuyor.";
                    _stokMetni.Appearance.ForeColor = StitchTemaYonetici.YesilTamamYazi;
                }
                else
                {
                    _stokMetni.Text = string.Join(
                        Environment.NewLine,
                        kritik.Take(5).Select(x =>
                            $"• {x.Marka} {x.ModelAdi} — {x.StokAdedi} adet"));
                    _stokMetni.Appearance.ForeColor = StitchTemaYonetici.KirmiziKritikYazi;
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

        /// <summary>
        /// Grid kolonlarını Türkçe başlık ve okunabilir para formatıyla düzenler.
        /// </summary>
        private void GridKolonlariniAyarla()
        {
            var tarihKolonu = _siparisView.Columns[nameof(DashboardSatiri.Tarih)];
            var turKolonu = _siparisView.Columns[nameof(DashboardSatiri.Tur)];
            var kisiKolonu = _siparisView.Columns[nameof(DashboardSatiri.Kisi)];
            var aciklamaKolonu = _siparisView.Columns[nameof(DashboardSatiri.Aciklama)];
            var tutarKolonu = _siparisView.Columns[nameof(DashboardSatiri.Tutar)];
            var receteKolonu = _siparisView.Columns[nameof(DashboardSatiri.ReceteId)];

            if (tarihKolonu != null)
            {
                tarihKolonu.Caption = "Tarih";
                tarihKolonu.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            }

            if (turKolonu != null)
            {
                turKolonu.Caption = "Tür";
            }

            if (kisiKolonu != null)
            {
                kisiKolonu.Caption = "Müşteri";
            }

            if (aciklamaKolonu != null)
            {
                aciklamaKolonu.Caption = "Açıklama";
            }

            if (tutarKolonu != null)
            {
                tutarKolonu.Caption = "Tutar";
                tutarKolonu.DisplayFormat.FormatString = "C2";
            }

            if (receteKolonu != null)
            {
                receteKolonu.Visible = false;
            }
        }

        /// <summary>
        /// Seçilen reçetenin optik değerlerini sağdaki önizleme kartına yazar.
        /// </summary>
        private void ReceteOnizle(int? receteId)
        {
            if (!receteId.HasValue)
            {
                _onizlemeMetni.Text = "Bu kayıtla ilişkilendirilmiş reçete bulunmuyor.";
                return;
            }

            try
            {
                var recete = _db.Receteler
                    .FirstOrDefault(x => x.Id == receteId.Value);

                if (recete == null)
                {
                    _onizlemeMetni.Text = "Reçete kaydı bulunamadı.";
                    return;
                }

                _onizlemeMetni.Text =
                    $"OD  SPH {recete.SagSph:+0.00;-0.00;0.00}   " +
                    $"CYL {recete.SagCyl:+0.00;-0.00;0.00}   " +
                    $"AX {recete.SagAks}\n" +
                    $"OS  SPH {recete.SolSph:+0.00;-0.00;0.00}   " +
                    $"CYL {recete.SolCyl:+0.00;-0.00;0.00}   " +
                    $"AX {recete.SolAks}\n" +
                    $"PD  {recete.PdMesafesi:0.0} mm";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    this,
                    "Reçete önizlemesi yüklenemedi.\n" + ex.Message,
                    "Önizleme hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// İlgili formu modal açar ve kapanıştan sonra dashboard verilerini yeniler.
        /// Form üreticisinin Func olarak alınması, oluşturma hatalarının da yakalanmasını sağlar.
        /// </summary>
        private void AcVeYenile(Func<Form> formOlusturucu)
        {
            try
            {
                if (formOlusturucu == null)
                {
                    return;
                }

                using (var form = formOlusturucu())
                {
                    if (form != null)
                    {
                        form.ShowDialog(this);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    this,
                    "İlgili ekran açılamadı.\n" + ex.Message,
                    "Ekran açma hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                VerileriYenile();
            }
        }

        /// <summary>
        /// Form kapanırken sahip olunan DbContext'i serbest bırakır.
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_dbDisposible)
                _db.Dispose();
            base.OnFormClosed(e);
        }

        /// <summary>
        /// Grid satırının satış veya reçete bilgilerini taşıyan sade ekran modelidir.
        /// </summary>
        private sealed class DashboardSatiri
        {
            public DateTime Tarih { get; set; }
            public string Tur { get; set; }
            public string Kisi { get; set; }
            public string Aciklama { get; set; }
            public decimal? Tutar { get; set; }
            public int? ReceteId { get; set; }
        }
    }
}

