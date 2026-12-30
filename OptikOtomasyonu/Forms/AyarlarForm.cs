using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Google Stitch yuvarlak kart ve rozet tasarımına sahip Ayarlar ekranı.
    /// </summary>
    public partial class AyarlarForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private YuvarlakRozet _veritabaniDurumRozeti;
        private readonly Label[] _tabloSayilari = new Label[5];
        private SimpleButton _yenileButton;

        public AyarlarForm()
        {
            InitializeComponent();
        }

        public AyarlarForm(OptikDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            InitializeUi();
        }

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Ayarlar");
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(920, 620);
            Size = new Size(1080, 720);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 18, 22, 20),
                ColumnCount = 1,
                RowCount = 3,
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 212));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _yenileButton = new StitchButon
            {
                Text = "Veritabanını Yenile",
                Width = 178,
                Height = 38,
                KoseYaricapi = 10
            };
            StitchTemaYonetici.IkincilButonStille(_yenileButton);
            _yenileButton.Click += YenileButton_Click;

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Ayarlar",
                "Mağaza, yönetici, veritabanı ve yapay zekâ yapılandırması",
                _yenileButton);
            header.Dock = DockStyle.Fill;
            root.Controls.Add(header, 0, 0);

            // Üst 3 Bilgi Kartı
            var topCards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 14, 0, 14)
            };
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            var magaza = KartOlustur("Mağaza Bilgileri", "Satış ve operasyon merkezi", new Padding(0, 0, 8, 0));
            MetinEkle(magaza, "OPTIKA • Yerel Mağaza", 20, 78, 11, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
            MetinEkle(magaza, "Premium optik danışmanlığı ve klinik ölçüm hizmeti", 20, 108, 9.2f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);
            magaza.Controls.Add(new YuvarlakRozet { Text = "●  Çalışma Durumu: Açık", ArkaPlanRengi = StitchTemaYonetici.YesilTamamBg, YaziRengi = StitchTemaYonetici.YesilTamamYazi, Location = new Point(20, 138) });

            var optisyen = KartOlustur("Optisyen Profili", "Mağaza yetkilisi", new Padding(6, 0, 6, 0));
            MetinEkle(optisyen, "Ahmed AL HAMED • Yönetici", 20, 78, 11, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
            MetinEkle(optisyen, "Uzmanlık: Reçeteli gözlük ve kontakt lens", 20, 108, 9.2f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);
            optisyen.Controls.Add(new YuvarlakRozet { Text = "Yetki: Yönetici", ArkaPlanRengi = StitchTemaYonetici.AltinVipBg, YaziRengi = StitchTemaYonetici.AltinVipYazi, Location = new Point(20, 138) });

            string model = AyarMetniniGuvenliGetir(AppAyarlar.AiModelAdiGetir());
            string baseUrl = UcNoktayiGuvenliGetir(AppAyarlar.AiBaseUrlGetir());
            bool aiHazir = (!string.IsNullOrWhiteSpace(AppAyarlar.AiApiAnahtariGetir()) || !string.IsNullOrWhiteSpace(AppAyarlar.GeminiApiAnahtariGetir()))
                           && model != "Yapılandırılmadı" && baseUrl != "Yapılandırılmadı";

            var aiKarti = KartOlustur("Yapay Zekâ Motoru", "Optik ve reçete danışmanlığı", new Padding(8, 0, 0, 0));
            aiKarti.Controls.Add(new YuvarlakRozet
            {
                Text = aiHazir ? "●  Aktif motor" : "●  Çevrimdışı yedek",
                ArkaPlanRengi = aiHazir ? StitchTemaYonetici.YesilTamamBg : StitchTemaYonetici.AltinVipBg,
                YaziRengi = aiHazir ? StitchTemaYonetici.YesilTamamYazi : StitchTemaYonetici.AltinVipYazi,
                Location = new Point(20, 74)
            });
            MetinEkle(aiKarti, "Model: " + model, 20, 110, 9.3f, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
            MetinEkle(aiKarti, "Uç nokta: " + baseUrl, 20, 136, 8.6f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);

            topCards.Controls.Add(magaza, 0, 0);
            topCards.Controls.Add(optisyen, 1, 0);
            topCards.Controls.Add(aiKarti, 2, 0);
            root.Controls.Add(topCards, 0, 1);

            // Alt Veritabanı Kartı (5 yuvarlak istatistik kutusu)
            var dbKart = new YuvarlakKartPanel { Dock = DockStyle.Fill, Padding = new Padding(22, 18, 22, 20) };

            var dbUst = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = StitchTemaYonetici.KartBeyaz };
            dbUst.Controls.Add(new Label
            {
                Text = "SQLite yerel veri deposu ve tablo kayıt özeti",
                Dock = DockStyle.Bottom,
                Height = 20,
                Font = new Font("Segoe UI", 9.2F),
                ForeColor = StitchTemaYonetici.MetinSoluk,
                UseMnemonic = false
            });
            dbUst.Controls.Add(new Label
            {
                Text = "Veritabanı Durumu",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinKoyu,
                UseMnemonic = false
            });

            _veritabaniDurumRozeti = new YuvarlakRozet
            {
                Text = "●  SQLite bağlantısı bekleniyor",
                ArkaPlanRengi = Color.FromArgb(241, 245, 249),
                YaziRengi = StitchTemaYonetici.MetinSoluk,
                Dock = DockStyle.Right
            };
            var rozetSarici = new Panel { Dock = DockStyle.Right, Width = 220, Padding = new Padding(0, 10, 0, 18), BackColor = StitchTemaYonetici.KartBeyaz };
            rozetSarici.Controls.Add(_veritabaniDurumRozeti);
            dbUst.Controls.Add(rozetSarici);

            var istatistikGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 132,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 14, 0, 6)
            };
            istatistikGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            string[] adlar = { "Müşteriler", "Reçeteler", "Ürünler", "Satışlar", "Satış Kalemleri" };
            for (int i = 0; i < 5; i++)
            {
                istatistikGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
                var mini = new YuvarlakKartPanel
                {
                    Dock = DockStyle.Fill,
                    KoseYaricapi = 12,
                    YuzeyRengi = StitchTemaYonetici.TuvalArkaPlan,
                    KenarlikRengi = StitchTemaYonetici.KenarlikGri,
                    GolgeGoster = false,
                    Padding = new Padding(16, 14, 16, 14),
                    Margin = new Padding(i == 0 ? 0 : 6, 2, i == 4 ? 0 : 6, 2)
                };
                var sayi = new Label
                {
                    Text = "0",
                    Dock = DockStyle.Bottom,
                    Height = 40,
                    Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                    ForeColor = StitchTemaYonetici.MetinKoyu,
                    TextAlign = ContentAlignment.BottomLeft
                };
                _tabloSayilari[i] = sayi;
                mini.Controls.Add(sayi);
                mini.Controls.Add(new Label
                {
                    Text = adlar[i],
                    Dock = DockStyle.Top,
                    Height = 22,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = StitchTemaYonetici.MetinSoluk
                });
                istatistikGrid.Controls.Add(mini, i, 0);
            }

            dbKart.Controls.Add(istatistikGrid);
            dbKart.Controls.Add(dbUst);
            root.Controls.Add(dbKart, 0, 2);
            Controls.Add(root);

            try { VeritabaniBilgileriniYukle(); }
            catch (Exception ex) { VeritabaniHatasiGoster(ex); }
        }

        private static YuvarlakKartPanel KartOlustur(string baslik, string altBaslik, Padding margin)
        {
            var panel = new YuvarlakKartPanel { Dock = DockStyle.Fill, Margin = margin, KoseYaricapi = 14 };
            MetinEkle(panel, baslik, 20, 18, 11.2f, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
            MetinEkle(panel, altBaslik, 20, 44, 8.8f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);
            return panel;
        }

        private static void MetinEkle(Control parent, string metin, int x, int y, float boyut, FontStyle stil, Color renk)
        {
            parent.Controls.Add(new Label
            {
                Text = metin ?? string.Empty,
                Location = new Point(x, y),
                Size = new Size(Math.Max(120, parent.ClientSize.Width - x - 16), 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", boyut, stil),
                ForeColor = renk,
                BackColor = Color.Transparent,
                AutoEllipsis = true,
                UseMnemonic = false
            });
        }

        private void VeritabaniBilgileriniYukle()
        {
            _tabloSayilari[0].Text = _db.Musteriler.Count().ToString("N0");
            _tabloSayilari[1].Text = _db.Receteler.Count().ToString("N0");
            _tabloSayilari[2].Text = _db.Urunler.Count().ToString("N0");
            _tabloSayilari[3].Text = _db.Satislar.Count().ToString("N0");
            _tabloSayilari[4].Text = _db.SatisKalemleri.Count().ToString("N0");

            _veritabaniDurumRozeti.Text = "●  SQLite bağlantısı aktif";
            _veritabaniDurumRozeti.ArkaPlanRengi = StitchTemaYonetici.YesilTamamBg;
            _veritabaniDurumRozeti.YaziRengi = StitchTemaYonetici.YesilTamamYazi;
            _veritabaniDurumRozeti.Invalidate();
        }

        private void YenileButton_Click(object sender, EventArgs e)
        {
            try
            {
                VeritabaniBilgileriniYukle();
                StitchMesajKutusu.Show(this, "Veritabanı kayıtları güncellendi.", "Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { VeritabaniHatasiGoster(ex); }
        }

        private void VeritabaniHatasiGoster(Exception ex)
        {
            _veritabaniDurumRozeti.Text = "●  Bağlantı hatası";
            _veritabaniDurumRozeti.ArkaPlanRengi = StitchTemaYonetici.KirmiziKritikBg;
            _veritabaniDurumRozeti.YaziRengi = StitchTemaYonetici.KirmiziKritikYazi;
            _veritabaniDurumRozeti.Invalidate();
            StitchMesajKutusu.Show(this, "Veritabanı bilgileri alınırken hata oluştu:\n" + ex?.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static string AyarMetniniGuvenliGetir(string deger) =>
            string.IsNullOrWhiteSpace(deger) ? "Yapılandırılmadı" : deger.Trim();

        private static string UcNoktayiGuvenliGetir(string baseUrl)
        {
            string temizUrl = AyarMetniniGuvenliGetir(baseUrl);
            if (temizUrl == "Yapılandırılmadı") return temizUrl;
            int q = temizUrl.IndexOf('?');
            if (q >= 0) temizUrl = temizUrl.Substring(0, q);
            int h = temizUrl.IndexOf('#');
            if (h >= 0) temizUrl = temizUrl.Substring(0, h);
            return string.IsNullOrWhiteSpace(temizUrl) ? "Yapılandırılmadı" : temizUrl.TrimEnd('/');
        }
    }
}
