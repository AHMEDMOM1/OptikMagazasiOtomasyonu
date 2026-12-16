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
            this.Text = "Optika assistant";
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
            lueReceteler.Properties.NullText = "Select a prescription to analyze…";
            lueReceteler.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ReceteNo", "Prescription no.", 40));
            lueReceteler.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Musteri.AdSoyad", "Customer", 60));

            btnOneriGetir = new SimpleButton
            {
                Text = "Get frame and lens advice",
                Dock = DockStyle.Bottom,
                Height = 36,
                Appearance = { Font = new Font(Appearance.Font, FontStyle.Bold) }
            };
            btnOneriGetir.Click += BtnOneriGetir_Click;

            // Serbest Soru Alanı
            meSoru = new MemoEdit
            {
                Properties = { NullValuePrompt = "Ask about sales performance, popular brands or low stock…" },
                Dock = DockStyle.Fill
            };

            btnSoruSor = new SimpleButton
            {
                Text = "Analyze store data",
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
                Text = "Ready. Offline advice is available when AI is not configured.",
                Dock = DockStyle.Bottom,
                Appearance = { ForeColor = Color.Gray, Font = new Font(Appearance.Font, FontStyle.Italic) }
            };

            var groupRecete = new GroupControl { Text = "Prescription and style advice", Dock = DockStyle.Fill, Padding = new Padding(14) };
            groupRecete.Controls.Add(lueReceteler);
            groupRecete.Controls.Add(btnOneriGetir);
            var groupSoru = new GroupControl { Text = "Business insights", Dock = DockStyle.Fill, Padding = new Padding(14) };
            groupSoru.Controls.Add(meSoru);
            groupSoru.Controls.Add(btnSoruSor);
            var groupCevap = new GroupControl { Text = "Assistant response", Dock = DockStyle.Fill, Padding = new Padding(14) };
            groupCevap.Controls.Add(meAiCevap);
            groupCevap.Controls.Add(lblDurum);
            layout.Controls.Add(groupRecete, 0, 0);
            layout.Controls.Add(groupSoru, 0, 1);
            layout.Controls.Add(groupCevap, 0, 2);

            OptikTema.FrameWorkspace(this, "Optika assistant", "Prescription recommendations and store insights");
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
                XtraMessageBox.Show("Assistant data could not be loaded: " + ex.Message, "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnOneriGetir_Click(object sender, EventArgs e)
        {
            if (lueReceteler.EditValue == null)
            {
                XtraMessageBox.Show("Select a prescription before requesting advice.", "Selection required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetUiState(false, "Analyzing the prescription and face shape…");

                int receteId = (int)lueReceteler.EditValue;
                var recete = _db.Receteler
                    .Include(r => r.Musteri)
                    .FirstOrDefault(r => r.Id == receteId);

                if (recete != null)
                {
                    string yuzSekli = OptikTema.DisplayFaceShape(recete.Musteri?.YuzSekli) ?? "Not specified";
                    string cevap = await _aiServis.ReceteyeGoreOneriAlAsync(recete, yuzSekli);
                    meAiCevap.Text = cevap;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"The assistant could not analyze the prescription: {ex.Message}", "Assistant error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiState(true, "Analysis complete.");
            }
        }

        private async void BtnSoruSor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(meSoru.Text))
            {
                XtraMessageBox.Show("Enter a question about the store.", "Question required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string stokMetni = string.Join(", ", stokOzeti.Select(s => $"{OptikTema.DisplayCategory(s.Kategori)}: {s.ToplamStok} units"));

                string magazaOzeti = $"Total store revenue: {OptikTema.FormatMoney(toplamCiro)} (TRY). " +
                                     $"Inventory by category: {stokMetni}. " +
                                     $"Total customers: {_db.Musteriler.Count()}.";

                string cevap = await _aiServis.MagazaSorusuSorAsync(meSoru.Text, magazaOzeti);
                meAiCevap.Text = cevap;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"The store analysis failed: {ex.Message}", "Assistant error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUiState(true, "Response ready.");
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
                meAiCevap.Text = "Please wait while the assistant prepares a response…";
            }
        }
    }
}
