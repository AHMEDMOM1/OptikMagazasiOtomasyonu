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
    // Bu sınıf, XtraForm'dan türeyerek ayarlar ekranının görünüm ve davranışını kapsüller.
    public class AyarlarForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private LabelControl _veritabaniDurumLabel;
        private LabelControl _veritabaniOzetLabel;
        private SimpleButton _yenileButton;

        // Constructor bağımlı DbContext'i alır; böylece form veri erişimini dışarıdan alır ve OOP'deki bağımlılık aktarımını uygular.
        public AyarlarForm(OptikDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            InitializeUi();
        }

        // Formdaki kontrolleri tek bir metotta oluşturarak arayüz kurulumunu sınıf içinde düzenli biçimde kapsüller.
        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Ayarlar");
            Text = "Ayarlar";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(920, 620);
            Size = new Size(1080, 720);
            BackColor = StitchTemaYonetici.TuvalArkaPlan;

            PanelControl header = StitchTemaYonetici.UstBaslikOlustur(
                "Ayarlar",
                "Mağaza, Optisyen, Veritabanı ve Yapay Zeka Yapılandırması");
            header.Dock = DockStyle.Top;
            header.Height = 92;

            PanelControl canvas = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = new Padding(24, 18, 24, 24)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                ColumnCount = 1,
                RowCount = 2
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            TableLayoutPanel topCards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, 14)
            };
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            PanelControl magazaKarti = BilgiKartiOlustur(
                "Mağaza Bilgileri",
                "Satış ve operasyon merkezi");
            EtiketEkle(magazaKarti, "OPTIKA • Yerel Mağaza", 20, 78,
                11, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
            EtiketEkle(magazaKarti, "Premium optik danışmanlığı ve klinik ölçüm hizmeti",
                20, 112, 9.5f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);
            EtiketEkle(magazaKarti, "Çalışma durumu: Açık", 20, 158,
                9.5f, FontStyle.Bold, StitchTemaYonetici.YesilTamamYazi);

            PanelControl optisyenKarti = BilgiKartiOlustur(
                "Optisyen Profili",
                "Mağaza yetkilisi");
            EtiketEkle(optisyenKarti, "Ahmed AL HAMED • Mağaza Yöneticisi", 20, 78,
                11, FontStyle.Bold, StitchTemaYonetici.MetinKoyu);
            EtiketEkle(optisyenKarti, "Uzmanlık: Reçeteli gözlük ve kontakt lens",
                20, 112, 9.5f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk);
            EtiketEkle(optisyenKarti, "Yetki seviyesi: Yönetici", 20, 158,
                9.5f, FontStyle.Bold, StitchTemaYonetici.AltinVipYazi);

            PanelControl aiKarti = BilgiKartiOlustur(
                "Yapay Zeka Motoru",
                "Optik ve reçete danışmanlığı");

            string model = "Yapılandırılmadı";
            string baseUrl = "Yapılandırılmadı";

            try
            {
                model = AyarMetniniGuvenliGetir(AppAyarlar.AiModelAdiGetir());
                baseUrl = UcNoktayiGuvenliGetir(AppAyarlar.AiBaseUrlGetir());
            }
            catch
            {
                model = "Yapılandırılmadı";
                baseUrl = "Yapılandırılmadı";
            }

            bool aiAnahtariVar = !string.IsNullOrWhiteSpace(AppAyarlar.AiApiAnahtariGetir()) ||
                                 !string.IsNullOrWhiteSpace(AppAyarlar.GeminiApiAnahtariGetir());
            bool aiHazir = aiAnahtariVar &&
                           model != "Yapılandırılmadı" &&
                           baseUrl != "Yapılandırılmadı";

            LabelControl aktifEtiketi = EtiketEkle(
                aiKarti,
                aiHazir ? "● Aktif motor" : "● Yapılandırma bekleniyor",
                20,
                76,
                9.5f,
                FontStyle.Bold,
                aiHazir
                    ? StitchTemaYonetici.YesilTamamYazi
                    : StitchTemaYonetici.AltinVipYazi,
                170);

            aktifEtiketi.BackColor = aiHazir
                ? StitchTemaYonetici.YesilTamamBg
                : StitchTemaYonetici.AltinVipBg;
            aktifEtiketi.Padding = new Padding(7, 3, 7, 3);

            EtiketEkle(aiKarti, "Model: " + model, 20, 116,
                9.5f, FontStyle.Bold, StitchTemaYonetici.MetinKoyu, 290);
            EtiketEkle(aiKarti, "Uç nokta: " + baseUrl, 20, 151,
                8.5f, FontStyle.Regular, StitchTemaYonetici.MetinSoluk, 290);

            topCards.Controls.Add(magazaKarti, 0, 0);
            topCards.Controls.Add(optisyenKarti, 1, 0);
            topCards.Controls.Add(aiKarti, 2, 0);

            PanelControl databaseKarti = BilgiKartiOlustur(
                "Veritabanı Durumu",
                "SQLite yerel veri deposu ve kayıt özeti");

            _yenileButton = new StitchButon
            {
                Text = "Veritabanını Yenile",
                Width = 178,
                Height = 36,
                KoseYaricapi = 10,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            StitchTemaYonetici.IkincilButonStille(_yenileButton);
            _yenileButton.Click += YenileButton_Click;
            databaseKarti.Controls.Add(_yenileButton);

            databaseKarti.Resize += (sender, args) =>
            {
                _yenileButton.Location = new Point(
                    databaseKarti.ClientSize.Width - _yenileButton.Width - 20,
                    18);
            };

            _veritabaniDurumLabel = EtiketEkle(
                databaseKarti,
                "● SQLite bağlantısı bekleniyor",
                20,
                76,
                9.5f,
                FontStyle.Bold,
                StitchTemaYonetici.MetinSoluk,
                300);

            _veritabaniOzetLabel = EtiketEkle(
                databaseKarti,
                "Kayıt sayıları yükleniyor...",
                20,
                108,
                10,
                FontStyle.Regular,
                StitchTemaYonetici.MetinKoyu,
                700);

            EtiketEkle(
                databaseKarti,
                "Müşteriler, reçeteler, ürünler, satışlar ve satış kalemleri",
                20,
                145,
                9.5f,
                FontStyle.Regular,
                StitchTemaYonetici.MetinSoluk,
                700);

            layout.Controls.Add(topCards, 0, 0);
            layout.Controls.Add(databaseKarti, 0, 1);
            canvas.Controls.Add(layout);

            Controls.Add(canvas);
            Controls.Add(header);

            try
            {
                VeritabaniBilgileriniYukle();
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Ortak kart üretimi, tekrar eden arayüz kodunu azaltır ve tek sorumluluk ilkesini destekler.
        private PanelControl BilgiKartiOlustur(string baslik, string altBaslik)
        {
            PanelControl panel = new PanelControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                BackColor = StitchTemaYonetici.KartBeyaz
            };
            StitchTemaYonetici.KartPanelStille(panel);

            EtiketEkle(
                panel,
                baslik,
                20,
                18,
                11,
                FontStyle.Bold,
                StitchTemaYonetici.MetinKoyu);

            EtiketEkle(
                panel,
                altBaslik,
                20,
                45,
                9,
                FontStyle.Regular,
                StitchTemaYonetici.MetinSoluk,
                300);

            return panel;
        }

        // Etiket oluşturma işlemini yardımcı metoda ayırmak, form kontrollerinin tutarlı görünmesini sağlar.
        private LabelControl EtiketEkle(
            Control parent,
            string metin,
            int x,
            int y,
            float boyut,
            FontStyle stil,
            Color renk,
            int genislik = 330)
        {
            if (parent == null)
                throw new ArgumentNullException(nameof(parent));

            LabelControl label = new LabelControl
            {
                Text = metin ?? string.Empty,
                Location = new Point(x, y),
                Width = genislik,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 24,
                Font = new Font("Segoe UI", boyut, stil),
                ForeColor = renk,
                BackColor = Color.Transparent
            };

            parent.Controls.Add(label);
            return label;
        }

        // DbContext üzerinden alınan kayıt sayıları, ayarlar ekranındaki durum özetini günceller.
        private void VeritabaniBilgileriniYukle()
        {
            int musteriSayisi = _db.Musteriler.Count();
            int receteSayisi = _db.Receteler.Count();
            int urunSayisi = _db.Urunler.Count();
            int satisSayisi = _db.Satislar.Count();
            int kalemSayisi = _db.SatisKalemleri.Count();

            _veritabaniDurumLabel.Text = "● SQLite bağlantısı aktif";
            _veritabaniDurumLabel.ForeColor = StitchTemaYonetici.YesilTamamYazi;
            _veritabaniDurumLabel.BackColor = StitchTemaYonetici.YesilTamamBg;

            _veritabaniOzetLabel.Text =
                $"Müşteriler: {musteriSayisi:N0}   •   Reçeteler: {receteSayisi:N0}   •   " +
                $"Ürünler: {urunSayisi:N0}   •   Satışlar: {satisSayisi:N0}   •   " +
                $"Satış Kalemleri: {kalemSayisi:N0}";
        }

        // Olay metodu, kullanıcı yenileme düğmesine bastığında verileri yeniden yükler.
        private void YenileButton_Click(object sender, EventArgs e)
        {
            try
            {
                VeritabaniBilgileriniYukle();

                XtraMessageBox.Show(
                    this,
                    "Veritabanı kayıtları güncellendi.",
                    "Veritabanı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                VeritabaniHatasiGoster(ex);
            }
        }

        // Hata yönetimini tek yerde toplamak, kullanıcıya anlaşılır geri bildirim verilmesini sağlar.
        private void VeritabaniHatasiGoster(Exception ex)
        {
            _veritabaniDurumLabel.Text = "● Veritabanı bağlantısı kontrol edilemedi";
            _veritabaniDurumLabel.ForeColor = StitchTemaYonetici.KirmiziKritikYazi;
            _veritabaniDurumLabel.BackColor = StitchTemaYonetici.KirmiziKritikBg;
            _veritabaniOzetLabel.Text = "Kayıt bilgileri alınamadı.";

            string hataMesaji = ex == null || string.IsNullOrWhiteSpace(ex.Message)
                ? "Veritabanı bilgileri alınırken bilinmeyen bir hata oluştu."
                : "Veritabanı bilgileri alınırken hata oluştu:\n" + ex.Message;

            XtraMessageBox.Show(
                this,
                hataMesaji,
                "Veritabanı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // Boş yapılandırma değerlerinin arayüzde anlaşılır görünmesini sağlar.
        private string AyarMetniniGuvenliGetir(string deger)
        {
            return string.IsNullOrWhiteSpace(deger)
                ? "Yapılandırılmadı"
                : deger.Trim();
        }

        // Uç nokta gösterilirken sorgu parametreleri gizlenir; böylece olası anahtarlar arayüzde açığa çıkmaz.
        private string UcNoktayiGuvenliGetir(string baseUrl)
        {
            string temizUrl = AyarMetniniGuvenliGetir(baseUrl);

            if (temizUrl == "Yapılandırılmadı")
                return temizUrl;

            int sorguBaslangici = temizUrl.IndexOf('?');
            if (sorguBaslangici >= 0)
                temizUrl = temizUrl.Substring(0, sorguBaslangici);

            int parcaBaslangici = temizUrl.IndexOf('#');
            if (parcaBaslangici >= 0)
                temizUrl = temizUrl.Substring(0, parcaBaslangici);

            return string.IsNullOrWhiteSpace(temizUrl)
                ? "Yapılandırılmadı"
                : temizUrl.TrimEnd('/');
        }
    }
}
