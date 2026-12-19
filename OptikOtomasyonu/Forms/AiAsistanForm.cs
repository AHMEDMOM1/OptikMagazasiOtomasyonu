using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;
using Microsoft.EntityFrameworkCore;

namespace OptikOtomasyonu.Forms
{
    public class AiAsistanForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly GeminiOptikAsistanServisi _aiServis;
        private readonly SatisServisi _satisServis;

        private PanelControl _solPanel;
        private PanelControl _sagPanel;
        private LookUpEdit _lueReceteSecimi;
        private ComboBoxEdit _cbeYuzSekli;
        private MemoEdit _meKlinikOzet;
        private MemoEdit _meAiCevap;
        private TextEdit _teSoruInput;
        private SimpleButton _btnOneriAl;
        private SimpleButton _btnGonder;
        private SimpleButton _btnMagazaAnaliz;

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
            StitchTemaYonetici.FormuStille(this, "AI Optik Asistanı");
            this.Size = new Size(1100, 750);

            var anaLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

            // --- SOL PANEL: ANALİZ VE SEÇİM ---
            _solPanel = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0) };
            StitchTemaYonetici.KartPanelStille(_solPanel);
            
            var solLayout = new StackPanel 
            { 
                Dock = DockStyle.Fill, 
                Orientation = Orientation.Vertical, 
                Padding = new Padding(15),
                AutoScroll = true
            };

            var lblSolBaslik = new LabelControl { Text = "Reçete ve Yüz Tipi Analizi", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = StitchTemaYonetici.MetinKoyu, Margin = new Padding(0, 0, 0, 15) };
            
            var lblRecete = new LabelControl { Text = "Reçete Seçiniz:", Margin = new Padding(0, 10, 0, 5) };
            _lueReceteSecimi = new LookUpEdit { Properties = { NullText = "Analiz edilecek reçeteyi seçin..." }, Height = 35 };
            _lueReceteSecimi.EditValueChanged += (s, e) => ReceteDetayGuncelle();

            var lblYuz = new LabelControl { Text = "Müşteri Yüz Tipi:", Margin = new Padding(0, 15, 0, 5) };
            _cbeYuzSekli = new ComboBoxEdit { Height = 35 };
            _cbeYuzSekli.Properties.Items.AddRange(new[] { "Oval", "Yuvarlak", "Kare", "Kalp", "Elmas", "Dikdörtgen" });

            var lblOzet = new LabelControl { Text = "Klinik Veri Özeti (OD/OS):", Margin = new Padding(0, 15, 0, 5) };
            _meKlinikOzet = new MemoEdit { ReadOnly = true, Height = 120, Properties = { Appearance = { Font = new Font("Consolas", 9) } } };

            _btnOneriAl = new SimpleButton { Text = "Reçeteye Göre AI Önerisi Al", Height = 45, Margin = new Padding(0, 20, 0, 10) };
            StitchTemaYonetici.BirincilButonStille(_btnOneriAl);
            _btnOneriAl.Click += BtnOneriAl_Click;

            _btnMagazaAnaliz = new SimpleButton { Text = "Mağaza Stok & Satış Analizi Yap", Height = 40 };
            StitchTemaYonetici.IkincilButonStille(_btnMagazaAnaliz);
            _btnMagazaAnaliz.Click += BtnMagazaAnaliz_Click;

            solLayout.Controls.AddRange(new Control[] { lblSolBaslik, lblRecete, _lueReceteSecimi, lblYuz, _cbeYuzSekli, lblOzet, _btnOneriAl, _btnMagazaAnaliz });
            _solPanel.Controls.Add(solLayout);

            // --- SAĞ PANEL: AI SOHBET ---
            _sagPanel = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(10, 0, 0, 0) };
            StitchTemaYonetici.KartPanelStille(_sagPanel);

            var sagLayout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), RowCount = 3 };
            sagLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sagLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sagLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

            var lblSagBaslik = new LabelControl { Text = "AI Klinik Öneri ve Mağaza Sohbeti", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = StitchTemaYonetici.MetinKoyu };
            
            _meAiCevap = new MemoEdit { Dock = DockStyle.Fill, ReadOnly = true, Properties = { Appearance = { Font = new Font("Segoe UI", 10) }, ScrollBars = ScrollBars.Vertical } };
            
            var chatInputLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            chatInputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            chatInputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));

            _teSoruInput = new TextEdit { Dock = DockStyle.Fill, Properties = { NullText = "Mağaza veya ürünler hakkında soru sorun...", AutoHeight = false }, Height = 45 };
            _btnGonder = new SimpleButton { Text = "Gönder", Dock = DockStyle.Fill, Height = 45 };
            StitchTemaYonetici.BirincilButonStille(_btnGonder);
            _btnGonder.Click += BtnGonder_Click;

            chatInputLayout.Controls.Add(_teSoruInput, 0, 0);
            chatInputLayout.Controls.Add(_btnGonder, 1, 0);

            sagLayout.Controls.Add(lblSagBaslik, 0, 0);
            sagLayout.Controls.Add(_meAiCevap, 0, 1);
            sagLayout.Controls.Add(chatInputLayout, 0, 2);

            _sagPanel.Controls.Add(sagLayout);

            anaLayout.Controls.Add(_solPanel, 0, 0);
            anaLayout.Controls.Add(_sagPanel, 1, 0);
            this.Controls.Add(anaLayout);
        }

        private void VerileriYukle()
        {
            try
            {
                var receteler = _db.Receteler
                    .Include(r => r.Musteri)
                    .OrderByDescending(r => r.MuayeneTarihi)
                    .Select(r => new { r.Id, Bilgi = $"{r.ReceteNo} - {r.Musteri.AdSoyad} ({r.MuayeneTarihi:dd.MM.yyyy})" })
                    .ToList();

                _lueReceteSecimi.Properties.DataSource = receteler;
                _lueReceteSecimi.Properties.DisplayMember = "Bilgi";
                _lueReceteSecimi.Properties.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReceteDetayGuncelle()
        {
            if (_lueReceteSecimi.EditValue is int receteId)
            {
                var recete = _db.Receteler.Include(r => r.Musteri).FirstOrDefault(r => r.Id == receteId);
                if (recete != null)
                {
                    _meKlinikOzet.Text = $"SAĞ (OD): SPH {recete.SagSph:F2} | CYL {recete.SagCyl:F2} | AX {recete.SagAks}°\r\n" +
                                        $"SOL (OS): SPH {recete.SolSph:F2} | CYL {recete.SolCyl:F2} | AX {recete.SolAks}°\r\n" +
                                        $"PD: {recete.PdMesafesi} mm\r\n" +
                                        $"DOKTOR: {recete.DoktorAdi}";
                    
                    if (!string.IsNullOrEmpty(recete.Musteri.YuzSekli))
                        _cbeYuzSekli.EditValue = recete.Musteri.YuzSekli;
                }
            }
        }

        private async void BtnOneriAl_Click(object sender, EventArgs e)
        {
            if (_lueReceteSecimi.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen önce bir reçete seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetLoading(true);
            try
            {
                int receteId = (int)_lueReceteSecimi.EditValue;
                var recete = _db.Receteler.Include(r => r.Musteri).FirstOrDefault(r => r.Id == receteId);
                string yuzSekli = _cbeYuzSekli.Text;

                _meAiCevap.Text = "AI Optik Asistanı reçeteyi analiz ediyor, lütfen bekleyiniz...";
                
                string cevap = await _aiServis.ReceteyeGoreOneriAlAsync(recete, yuzSekli);
                _meAiCevap.Text = cevap;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("AI servisi ile iletişim kurulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _meAiCevap.Text = "Hata oluştu.";
            }
            finally
            {
                SetLoading(false);
            }
        }

        private async void BtnGonder_Click(object sender, EventArgs e)
        {
            string soru = _teSoruInput.Text.Trim();
            if (string.IsNullOrEmpty(soru)) return;

            SetLoading(true);
            try
            {
                _meAiCevap.Text = "Yanıt hazırlanıyor...";
                string magazaOzeti = "Mağaza stoklarında çerçeveler, güneş gözlükleri ve camlar bulunmaktadır.";
                
                string cevap = await _aiServis.MagazaSorusuSorAsync(soru, magazaOzeti);
                _meAiCevap.Text = cevap;
                _teSoruInput.Text = "";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoading(false);
            }
        }

        private async void BtnMagazaAnaliz_Click(object sender, EventArgs e)
        {
            SetLoading(true);
            try
            {
                _meAiCevap.Text = "Mağaza verileri analiz ediliyor...";
                var ciro = _satisServis.KategoriBazliCiroGetir();
                string ciroBilgisi = string.Join(", ", ciro.Select(x => $"{x.Key}: {x.Value:C2}"));
                
                string soru = $"Mağaza performansımı analiz et. Mevcut cirolar: {ciroBilgisi}. Stok durumu ve satış stratejisi öner.";
                string cevap = await _aiServis.MagazaSorusuSorAsync(soru, "Genel Mağaza Verileri");
                _meAiCevap.Text = cevap;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Analiz hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void SetLoading(bool isLoading)
        {
            _btnOneriAl.Enabled = !isLoading;
            _btnGonder.Enabled = !isLoading;
            _btnMagazaAnaliz.Enabled = !isLoading;
            _teSoruInput.Enabled = !isLoading;
            this.Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
