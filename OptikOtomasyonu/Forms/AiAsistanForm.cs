using System;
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

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Google Stitch 2 sütunlu yuvarlak kart tasarımına sahip Yapay Zekâ Optik Asistanı ekranı.
    /// Reçete analizi ve mağaza verileri üzerine AI tabanlı danışmanlık sağlar.
    /// </summary>
    public partial class AiAsistanForm : XtraForm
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

        public AiAsistanForm()
        {
            InitializeComponent();
        }

        public AiAsistanForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis, SatisServisi satisServis)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _aiServis = aiServis ?? throw new ArgumentNullException(nameof(aiServis));
            _satisServis = satisServis ?? throw new ArgumentNullException(nameof(satisServis));

            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Yapay Zekâ Optik Asistanı");
            Size = new Size(1180, 820);
            MinimumSize = new Size(980, 700);
            StartPosition = FormStartPosition.CenterParent;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 18, 22, 20),
                ColumnCount = 1,
                RowCount = 2,
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Durum Rozeti (AI Bağlantı Durumu)
            var durumRozeti = new LabelControl
            {
                Text = "AI • Çevrimdışı Yedek Aktif",
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(180, 28),
                Padding = new Padding(10, 0, 10, 0)
            };
            durumRozeti.Appearance.BackColor = StitchTemaYonetici.YesilTamamBg;
            durumRozeti.Appearance.ForeColor = StitchTemaYonetici.YesilTamamYazi;
            durumRozeti.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            durumRozeti.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            durumRozeti.Appearance.Options.UseBackColor = true;
            durumRozeti.Appearance.Options.UseForeColor = true;
            durumRozeti.Appearance.Options.UseFont = true;
            durumRozeti.Appearance.Options.UseTextOptions = true;

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Yapay Zekâ Optik Asistanı",
                "Reçeteye göre cam indeksi, çerçeve stili önerileri ve mağaza veri analizi");
            header.Dock = DockStyle.Fill;
            root.Controls.Add(header, 0, 0);

            var columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = new Padding(0, 14, 0, 0)
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Sol Yuvarlak Kart: Reçete Analizi + Mağaza Sorusu
            var solKart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0) };
            StitchTemaYonetici.KartPanelStille(solKart);
            
            var solDuzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7, BackColor = StitchTemaYonetici.KartBeyaz, Padding = new Padding(20) };
            solDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); // Başlık 1
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // LookUpEdit
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); // Buton 1
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); // Spacer
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); // Başlık 2
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // MemoEdit Soru
            solDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); // Buton 2

            lueReceteler = new LookUpEdit();
            lueReceteler.Properties.DisplayMember = "ReceteNo";
            lueReceteler.Properties.ValueMember = "Id";
            lueReceteler.Properties.NullText = "Analiz için kayıtlı bir reçete seçin...";
            lueReceteler.Properties.Columns.Add(new LookUpColumnInfo("ReceteNo", "Reçete No", 40));
            lueReceteler.Properties.Columns.Add(new LookUpColumnInfo("Musteri.AdSoyad", "Müşteri", 60));
            lueReceteler.Properties.Appearance.Font = new Font("Segoe UI", 10F);
            lueReceteler.Properties.AutoHeight = false;
            lueReceteler.Height = 38;

            btnOneriGetir = new SimpleButton
            {
                Text = "✦  Çerçeve ve Cam Önerisi Al",
                Dock = DockStyle.Fill,
                Height = 42,
                Margin = new Padding(0, 5, 0, 5)
            };
            StitchTemaYonetici.BirincilButonStille(btnOneriGetir);
            btnOneriGetir.Click += BtnOneriGetir_Click;

            meSoru = new MemoEdit
            {
                Properties =
                {
                    NullValuePrompt = "Örn: Kritik stoktaki ürünler için hangi sipariş önceliğini önerirsin?",
                    NullValuePromptShowForEmptyValue = true
                },
                Dock = DockStyle.Fill
            };
            meSoru.Properties.Appearance.Font = new Font("Segoe UI", 10F);

            btnSoruSor = new SimpleButton
            {
                Text = "Mağaza Verilerini Analiz Et",
                Dock = DockStyle.Fill,
                Height = 42,
                Margin = new Padding(0, 10, 0, 0)
            };
            StitchTemaYonetici.IkincilButonStille(btnSoruSor);
            btnSoruSor.Click += BtnSoruSor_Click;

            solDuzen.Controls.Add(BaslikOlustur("1. Reçete ve Yüz Tipi Analizi"), 0, 0);
            solDuzen.Controls.Add(lueReceteler, 0, 1);
            solDuzen.Controls.Add(btnOneriGetir, 0, 2);
            solDuzen.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 3);
            solDuzen.Controls.Add(BaslikOlustur("2. Mağaza Verileri Hakkında Soru Sor"), 0, 4);
            solDuzen.Controls.Add(meSoru, 0, 5);
            solDuzen.Controls.Add(btnSoruSor, 0, 6);
            solKart.Controls.Add(solDuzen);

            // Sağ Yuvarlak Kart: AI Yanıt Alanı
            var sagKart = new PanelControl { Dock = DockStyle.Fill, Margin = Padding.Empty };
            StitchTemaYonetici.KartPanelStille(sagKart);
            
            var sagDuzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = StitchTemaYonetici.KartBeyaz, Padding = new Padding(20) };
            sagDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sagDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); // Başlık
            sagDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Cevap Alanı
            sagDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); // Durum Alt Bilgi

            meAiCevap = new MemoEdit
            {
                ReadOnly = true,
                Dock = DockStyle.Fill
            };
            meAiCevap.Text = "Soldan bir reçete seçerek anında cam inceltme ve çerçeve önerisi alabilir veya mağaza verileriniz hakkında soru sorabilirsiniz.";
            meAiCevap.Properties.Appearance.Font = new Font("Segoe UI", 10.5F);
            meAiCevap.Properties.Appearance.Options.UseFont = true;
            meAiCevap.Properties.BorderStyle = BorderStyles.NoBorder;
            meAiCevap.BackColor = StitchTemaYonetici.TuvalArkaPlan;

            lblDurum = new LabelControl
            {
                Text = "Hazır. Çevrimiçi AI anahtarı tanımlı değilse çevrimdışı optik öneri motoru otomatik devreye girer.",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            lblDurum.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            lblDurum.Appearance.Font = new Font("Segoe UI", 8.8F, FontStyle.Italic);
            lblDurum.Appearance.Options.UseForeColor = true;
            lblDurum.Appearance.Options.UseFont = true;

            sagDuzen.Controls.Add(BaslikOlustur("Yapay Zekâ Klinik Öneri ve Analiz Yanıtı"), 0, 0);
            sagDuzen.Controls.Add(meAiCevap, 0, 1);
            sagDuzen.Controls.Add(lblDurum, 0, 2);
            sagKart.Controls.Add(sagDuzen);

            columns.Controls.Add(solKart, 0, 0);
            columns.Controls.Add(sagKart, 1, 0);
            root.Controls.Add(columns, 0, 1);
            Controls.Add(root);
        }

        private static LabelControl BaslikOlustur(string metin) => new()
        {
            Text = metin,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold),
            ForeColor = StitchTemaYonetici.MetinKoyu,
            AutoSizeMode = LabelAutoSizeMode.None
        };

        private void VerileriYukle()
        {
            try
            {
                var receteler = _db.Receteler
                    .Include(r => r.Musteri)
                    .OrderByDescending(r => r.MuayeneTarihi)
                    .ToList();
                lueReceteler.Properties.DataSource = receteler;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Asistan verileri yüklenemedi: " + ex.Message, "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnOneriGetir_Click(object sender, EventArgs e)
        {
            if (lueReceteler.EditValue == null)
            {
                XtraMessageBox.Show("Öneri istemeden önce bir reçete seçin.", "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                SetUiState(false, "Reçete ve yüz şekli analiz ediliyor...");
                int receteId = (int)lueReceteler.EditValue;
                var recete = _db.Receteler.Include(r => r.Musteri).FirstOrDefault(r => r.Id == receteId);
                if (recete != null)
                {
                    string yuzSekli = recete.Musteri?.YuzSekli ?? "Belirtilmedi";
                    meAiCevap.Text = await _aiServis.ReceteyeGoreOneriAlAsync(recete, yuzSekli);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Reçete analiz edilemedi: {ex.Message}", "Asistan Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiState(true, "Analiz tamamlandı.");
            }
        }

        private async void BtnSoruSor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(meSoru.Text))
            {
                XtraMessageBox.Show("Mağaza hakkında bir soru yazın.", "Soru Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                SetUiState(false, "Mağaza verileri toplanıyor ve yanıt hazırlanıyor...");
                var ciroOzeti = _satisServis.KategoriBazliCiroGetir();
                var stokOzeti = _db.Urunler
                    .GroupBy(u => u.KategoriAdi)
                    .Select(g => new { Kategori = g.Key, ToplamStok = g.Sum(x => x.StokAdedi) })
                    .ToList();
                
                decimal toplamCiro = ciroOzeti.Values.Sum();
                string stokMetni = string.Join(", ", stokOzeti.Select(s => $"{s.Kategori}: {s.ToplamStok} adet"));
                string magazaOzeti = $"Toplam mağaza cirosu: {toplamCiro:C2}. Kategoriye göre stok: {stokMetni}. Toplam müşteri: {_db.Musteriler.Count()}.";
                
                meAiCevap.Text = await _aiServis.MagazaSorusuSorAsync(meSoru.Text, magazaOzeti);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Mağaza analizi başarısız oldu: {ex.Message}", "Asistan Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiState(true, "Yanıt hazır.");
            }
        }

        private void SetUiState(bool isEnabled, string statusText)
        {
            btnOneriGetir.Enabled = isEnabled;
            btnSoruSor.Enabled = isEnabled;
            lueReceteler.Enabled = isEnabled;
            meSoru.Enabled = isEnabled;
            lblDurum.Text = statusText;
            Cursor = isEnabled ? Cursors.Default : Cursors.WaitCursor;
            if (!isEnabled)
                meAiCevap.Text = "Asistan yanıt hazırlıyor, lütfen bekleyiniz...";
        }
    }
}
