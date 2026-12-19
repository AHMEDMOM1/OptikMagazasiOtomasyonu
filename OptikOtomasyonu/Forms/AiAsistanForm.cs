using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;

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
            this.Text = "Optik Asistanı";
            this.Size = new Size(1100, 820);
            this.MinimumSize = new Size(980, 740);
            this.StartPosition = FormStartPosition.CenterParent;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 176));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(layout);

            // Reçete Seçimi
            lueReceteler = new LookUpEdit { Dock = DockStyle.Top };
            lueReceteler.Properties.DisplayMember = "ReceteNo";
            lueReceteler.Properties.ValueMember = "Id";
            lueReceteler.Properties.NullText = "Analiz için reçete seçin…";
            lueReceteler.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ReceteNo", "Reçete no.", 40));
            lueReceteler.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Musteri.AdSoyad", "Müşteri", 60));

            btnOneriGetir = new SimpleButton
            {
                Text = "Çerçeve ve cam önerisi al",
                Dock = DockStyle.Bottom,
                Height = 36,
                Appearance = { Font = new Font(Appearance.Font, FontStyle.Bold) }
            };
            btnOneriGetir.Click += BtnOneriGetir_Click;

            // Serbest Soru Alanı
            meSoru = new MemoEdit
            {
                Properties = { NullValuePrompt = "Satışlar, popüler markalar veya kritik stok hakkında sorun…" },
                Dock = DockStyle.Fill
            };

            btnSoruSor = new SimpleButton
            {
                Text = "Mağaza verilerini analiz et",
                Dock = DockStyle.Bottom,
                Height = 36,
                Appearance = { Font = new Font(Appearance.Font, FontStyle.Bold) }
            };
            btnSoruSor.Click += BtnSoruSor_Click;

            // Yanıt Alanı
            meAiCevap = new MemoEdit
            {
                ReadOnly = true,
                Dock = DockStyle.Fill,
                Properties = { Appearance = { Font = new Font("Segoe UI", 11f), ForeColor = OptikTema.Ink } }
            };

            lblDurum = new LabelControl
            {
                Text = "Hazır. AI yapılandırılmadığında çevrimdışı öneri kullanılabilir.",
                Dock = DockStyle.Bottom,
                Appearance = { ForeColor = Color.Gray, Font = new Font(Appearance.Font, FontStyle.Italic) }
            };

            var groupRecete = new GroupControl { Text = "Reçete ve stil önerisi", Dock = DockStyle.Fill, Padding = new Padding(14) };
            groupRecete.Controls.Add(lueReceteler);
            groupRecete.Controls.Add(btnOneriGetir);
            var groupSoru = new GroupControl { Text = "Mağaza analizi", Dock = DockStyle.Fill, Padding = new Padding(14) };
            groupSoru.Controls.Add(meSoru);
            groupSoru.Controls.Add(btnSoruSor);
            var groupCevap = new GroupControl { Text = "Asistan yanıtı", Dock = DockStyle.Fill, Padding = new Padding(14) };
            groupCevap.Controls.Add(meAiCevap);
            groupCevap.Controls.Add(lblDurum);
            layout.Controls.Add(groupRecete, 0, 0);
            layout.Controls.Add(groupSoru, 0, 1);
            layout.Controls.Add(groupCevap, 0, 2);

            OptikTema.FrameWorkspace(this, "Optik Asistanı", "Reçete önerileri ve mağaza analizleri");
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
                XtraMessageBox.Show("Asistan verileri yüklenemedi: " + ex.Message, "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnOneriGetir_Click(object sender, EventArgs e)
        {
            if (lueReceteler.EditValue == null)
            {
                XtraMessageBox.Show("Öneri istemeden önce bir reçete seçin.", "Seçim gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetUiState(false, "Reçete ve yüz şekli analiz ediliyor…");

                int receteId = (int)lueReceteler.EditValue;
                var recete = _db.Receteler
                    .Include(r => r.Musteri)
                    .FirstOrDefault(r => r.Id == receteId);

                if (recete != null)
                {
                    string yuzSekli = OptikTema.DisplayFaceShape(recete.Musteri?.YuzSekli) ?? "Belirtilmedi";
                    string cevap = await _aiServis.ReceteyeGoreOneriAlAsync(recete, yuzSekli);
                    meAiCevap.Text = cevap;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Reçete analiz edilemedi: {ex.Message}", "Asistan hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                XtraMessageBox.Show("Mağaza hakkında bir soru yazın.", "Soru gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetUiState(false, "Collecting store data and preparing an answer…");

                // Mağaza özet verilerini hazırla
                var ciroOzeti = _satisServis.KategoriBazliCiroGetir();
                var stokOzeti = _db.Urunler
                    .GroupBy(u => u.KategoriAdi)
                    .Select(g => new { Kategori = g.Key, ToplamStok = g.Sum(x => x.StokAdedi) })
                    .ToList();

                decimal toplamCiro = ciroOzeti.Values.Sum();
                string stokMetni = string.Join(", ", stokOzeti.Select(s => $"{OptikTema.DisplayCategory(s.Kategori)}: {s.ToplamStok} adet"));

                string magazaOzeti = $"Toplam mağaza cirosu: {OptikTema.FormatMoney(toplamCiro)}. " +
                                     $"Kategoriye göre stok: {stokMetni}. " +
                                     $"Toplam müşteri: {_db.Musteriler.Count()}.";

                string cevap = await _aiServis.MagazaSorusuSorAsync(meSoru.Text, magazaOzeti);
                meAiCevap.Text = cevap;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Mağaza analizi başarısız oldu: {ex.Message}", "Asistan hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            this.Cursor = isEnabled ? Cursors.Default : Cursors.WaitCursor;

            if (!isEnabled)
            {
                meAiCevap.Text = "Asistan yanıt hazırlıyor…";
            }
        }
    }
}
