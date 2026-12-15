using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// NVIDIA Nemotron 3 Ultra ve Google Gemini destekli Yapay Zeka Optik Asistan Formu.
    /// Reçete analizi, stil önerileri ve mağaza performans sorgulamaları için kullanılır.
    /// </summary>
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
        private LayoutControl layoutControl;

        public AiAsistanForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis, SatisServisi satisServis)
        {
            _db = db;
            _aiServis = aiServis;
            _satisServis = satisServis;
            
            InitializeUi();
            VerileriYukle();
        }

        private void InitializeUi()
        {
            this.Text = "AI Optik & Satış Asistanı (NVIDIA Nemotron 3 Ultra)";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.IconOptions.Image = SystemIcons.Information.ToBitmap();

            layoutControl = new LayoutControl { Dock = DockStyle.Fill };
            this.Controls.Add(layoutControl);

            // Reçete Seçimi
            lueReceteler = new LookUpEdit();
            lueReceteler.Properties.DisplayMember = "ReceteNo";
            lueReceteler.Properties.ValueMember = "Id";
            lueReceteler.Properties.NullText = "Analiz edilecek reçeteyi seçiniz...";
            lueReceteler.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ReceteNo", "Reçete No", 40));
            lueReceteler.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Musteri.AdSoyad", "Müşteri Adı", 60));

            btnOneriGetir = new SimpleButton 
            { 
                Text = "Reçeteye Göre Ürün & Cam Önerisi Al", 
                Height = 45,
                Appearance = { Font = new Font(Appearance.Font, FontStyle.Bold) }
            };
            btnOneriGetir.Click += BtnOneriGetir_Click;

            // Serbest Soru Alanı
            meSoru = new MemoEdit 
            { 
                Properties = { NullValuePrompt = "Örn: En çok hangi marka satılıyor? Stokta kritik seviyede ürün var mı?" },
                Height = 80
            };
            
            btnSoruSor = new SimpleButton 
            { 
                Text = "Mağaza Verilerini AI İle Analiz Et", 
                Height = 45,
                Appearance = { Font = new Font(Appearance.Font, FontStyle.Bold) }
            };
            btnSoruSor.Click += BtnSoruSor_Click;

            // Yanıt Alanı
            meAiCevap = new MemoEdit 
            { 
                ReadOnly = true,
                Properties = { Appearance = { Font = new Font("Consolas", 10.5f), ForeColor = Color.DarkBlue } }
            };

            lblDurum = new LabelControl 
            { 
                Text = "Sistem Hazır. AI bağlantısı aktif.", 
                Appearance = { ForeColor = Color.Gray, Font = new Font(Appearance.Font, FontStyle.Italic) } 
            };

            // Layout Yapılandırması
            var groupRecete = layoutControl.Root.AddGroupElement("Reçete Analizi ve Stil Danışmanlığı");
            groupRecete.AddItem("Reçete Seçimi:", lueReceteler);
            groupRecete.AddItem("", btnOneriGetir);

            var groupSoru = layoutControl.Root.AddGroupElement("Mağaza Performans & Stok Sorgulama");
            groupSoru.AddItem("Sorunuz:", meSoru);
            groupSoru.AddItem("", btnSoruSor);

            var groupCevap = layoutControl.Root.AddGroupElement("Yapay Zeka Asistan Yanıtı");
            groupCevap.AddItem("", meAiCevap).ControlAlignment = DevExpress.Utils.HorzAlignment.Fill;
            groupCevap.AddItem("", lblDurum);
        }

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
                XtraMessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnOneriGetir_Click(object sender, EventArgs e)
        {
            if (lueReceteler.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen önce bir reçete seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetUiState(false, "NVIDIA Nemotron reçeteyi ve yüz tipini analiz ediyor...");
                
                int receteId = (int)lueReceteler.EditValue;
                var recete = _db.Receteler
                    .Include(r => r.Musteri)
                    .FirstOrDefault(r => r.Id == receteId);
                
                if (recete != null)
                {
                    string yuzSekli = recete.Musteri?.YuzSekli ?? "Belirtilmemiş";
                    string cevap = await _aiServis.ReceteyeGoreOneriAlAsync(recete, yuzSekli);
                    meAiCevap.Text = cevap;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"AI Servis Hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiState(true, "Analiz Tamamlandı.");
            }
        }

        private async void BtnSoruSor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(meSoru.Text))
            {
                XtraMessageBox.Show("Lütfen mağaza hakkında bir soru giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetUiState(false, "Mağaza verileri toplanıyor ve AI'ya iletiliyor...");

                // Mağaza özet verilerini hazırla
                var ciroOzeti = _satisServis.KategoriBazliCiroGetir();
                var stokOzeti = _db.Urunler
                    .GroupBy(u => u.KategoriAdi)
                    .Select(g => new { Kategori = g.Key, ToplamStok = g.Sum(x => x.StokAdedi) })
                    .ToList();

                decimal toplamCiro = ciroOzeti.Values.Sum();
                string stokMetni = string.Join(", ", stokOzeti.Select(s => $"{s.Kategori}: {s.ToplamStok} adet"));
                
                string magazaOzeti = $"Toplam Mağaza Cirosu: {toplamCiro:C2}. " +
                                     $"Kategorilere Göre Stok Dağılımı: {stokMetni}. " +
                                     $"Sistemdeki Toplam Müşteri Sayısı: {_db.Musteriler.Count()}.";

                string cevap = await _aiServis.MagazaSorusuSorAsync(meSoru.Text, magazaOzeti);
                meAiCevap.Text = cevap;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Analiz Hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiState(true, "Yanıt Hazır.");
            }
        }

        private void SetUiState(bool isEnabled, string statusText)
        {
            btnOneriGetir.Enabled = isEnabled;
            btnSoruSor.Enabled = isEnabled;
            lueReceteler.Enabled = isEnabled;
            meSoru.Enabled = isEnabled;
            lblDurum.Text = statusText;
            this.Cursor = isEnabled ? Cursors.Default : Cursors.WaitCursor;
            
            if (!isEnabled)
            {
                meAiCevap.Text = "Lütfen bekleyiniz, yapay zeka yanıt üretiyor...";
            }
        }
    }
}
