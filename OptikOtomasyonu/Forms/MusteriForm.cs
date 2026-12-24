using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Ui;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Müşteri kayıtlarını, optik geçmişini ve iletişim bilgilerini Stitch tasarım sistemiyle yönetir.
    /// </summary>
    public class MusteriForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly GridControl _grid = new();
        private readonly GridView _view = new();
        private readonly TextEdit _arama = new();
        private readonly TextEdit _tc = new();
        private readonly TextEdit _adSoyad = new();
        private readonly TextEdit _telefon = new();
        private readonly TextEdit _eposta = new();
        private readonly ComboBoxEdit _yuzSekli = new();
        private LabelControl _toplamDeger;
        private LabelControl _receteliDeger;
        private LabelControl _buAyDeger;
        private LabelControl _siparisDeger;
        private List<Musteri> _musteriler = new();

        public MusteriForm(OptikDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));

            InitializeUi();
            Yukle();
        }

        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Müşteriler");
            MinimumSize = new Size(1000, 680);
            Size = new Size(1280, 820);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 18, 22, 20),
                ColumnCount = 1,
                RowCount = 4,
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // 1. Üst Başlık + Arama Kutusu
            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Müşteriler", "Müşteri kayıtlarını, yüz tiplerini ve optik geçmişini yönetin");
            header.Dock = DockStyle.Fill;

            _arama.Properties.NullValuePrompt = "Müşteri adı, telefon veya T.C. kimlik no ile ara…";
            _arama.Properties.NullValuePromptShowForEmptyValue = true;
            _arama.Properties.BorderStyle = BorderStyles.Simple;
            _arama.Properties.Appearance.BorderColor = StitchTemaYonetici.KenarlikGri;
            _arama.Size = new Size(320, 34);
            _arama.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _arama.EditValueChanged += (_, _) => GridFiltrele();
            header.Controls.Add(_arama);
            header.Resize += (_, _) => _arama.Location = new Point(Math.Max(260, header.ClientSize.Width - _arama.Width - 20), 28);
            root.Controls.Add(header, 0, 0);

            // 2. KPI Kartları
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 12, 0, 12),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            for (int i = 0; i < 4; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            KpiEkle(kpiGrid, 0, "Toplam Müşteri", "0", "KAYITLI", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _toplamDeger);
            KpiEkle(kpiGrid, 1, "Reçeteli Müşteri", "0", "OPTİK GEÇMİŞ", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi, out _receteliDeger);
            KpiEkle(kpiGrid, 2, "Bu Ay Yeni", "0", "YENİ KAYIT", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out _buAyDeger);
            KpiEkle(kpiGrid, 3, "Toplam Sipariş", "0", "SATIŞ ADEDİ", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _siparisDeger);
            root.Controls.Add(kpiGrid, 0, 1);

            // 3. Müşteri Form Kartı
            var editor = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(0, 0, 0, 12)
            };
            StitchTemaYonetici.KartPanelStille(editor);

            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 64,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = StitchTemaYonetici.KartBeyaz
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _tc.Properties.MaxLength = 11;
            _yuzSekli.Properties.Items.AddRange(new[] { "Oval", "Yuvarlak", "Kare", "Kalp", "Uzun" });
            _yuzSekli.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _yuzSekli.SelectedIndex = 0;

            fields.Controls.Add(AlanOlustur("T.C. Kimlik No *", _tc), 0, 0);
            fields.Controls.Add(AlanOlustur("Ad Soyad *", _adSoyad), 1, 0);
            fields.Controls.Add(AlanOlustur("Telefon *", _telefon), 2, 0);
            fields.Controls.Add(AlanOlustur("E-posta", _eposta), 3, 0);
            fields.Controls.Add(AlanOlustur("Yüz Şekli", _yuzSekli), 4, 0);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 4, 0, 0)
            };

            var sil = new StitchButon { Text = "Sil", Width = 94, Height = 36, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            var guncelle = new StitchButon { Text = "Güncelle", Width = 108, Height = 36, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            var ekle = new StitchButon { Text = "+ Yeni Ekle", Width = 116, Height = 36, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            var temizle = new StitchButon { Text = "Temizle", Width = 94, Height = 36, KoseYaricapi = 10, Margin = Padding.Empty };
            StitchTemaYonetici.TehlikeButonStille(sil);
            StitchTemaYonetici.IkincilButonStille(guncelle);
            StitchTemaYonetici.BirincilButonStille(ekle);
            StitchTemaYonetici.IkincilButonStille(temizle);
            sil.Click += (_, _) => Sil();
            guncelle.Click += (_, _) => Guncelle();
            ekle.Click += (_, _) => Ekle();
            temizle.Click += (_, _) => FormuTemizle();
            buttons.Controls.AddRange(new Control[] { sil, guncelle, ekle, temizle });

            editor.Controls.Add(fields);
            editor.Controls.Add(buttons);
            root.Controls.Add(editor, 0, 2);

            // 4. Müşteri Tablosu Kartı
            var tabloKart = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14)
            };
            StitchTemaYonetici.KartPanelStille(tabloKart);

            _grid.Dock = DockStyle.Fill;
            _grid.MainView = _view;
            _grid.ViewCollection.Add(_view);
            StitchTemaYonetici.GridStille(_view);
            StitchTemaYonetici.YuvarlakBolgeBagla(_grid, 10);
            _view.FocusedRowChanged += (_, _) => SeciliKaydiFormaYukle();
            tabloKart.Controls.Add(_grid);
            root.Controls.Add(tabloKart, 0, 3);

            Controls.Add(root);
        }

        private static void KpiEkle(
            TableLayoutPanel panel,
            int col,
            string baslik,
            string deger,
            string rozet,
            Color rozetBg,
            Color rozetYazi,
            out LabelControl degerLabel)
        {
            var kart = StitchTemaYonetici.KpiKartiOlustur(baslik, deger, rozet, rozetBg, rozetYazi, out degerLabel);
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(col == 0 ? 0 : 7, 0, col == 3 ? 0 : 7, 0);
            panel.Controls.Add(kart, col, 0);
        }

        private static Control AlanOlustur(string baslik, Control editor)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0), BackColor = StitchTemaYonetici.KartBeyaz };
            editor.Dock = DockStyle.Top;
            var label = new LabelControl
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 22,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            label.Appearance.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            label.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
            label.Appearance.Options.UseFont = true;
            label.Appearance.Options.UseForeColor = true;
            panel.Controls.Add(editor);
            panel.Controls.Add(label);
            return panel;
        }

        private void Yukle()
        {
            try
            {
                _musteriler = _db.Musteriler
                    .AsNoTracking()
                    .Include(m => m.Receteler)
                    .Include(m => m.Satislar)
                    .OrderBy(m => m.AdSoyad)
                    .ToList();

                _toplamDeger.Text = _musteriler.Count.ToString();
                _receteliDeger.Text = _musteriler.Count(m => m.Receteler?.Any() == true).ToString();
                _buAyDeger.Text = _musteriler.Count(m =>
                    m.OlusturmaTarihi.Year == DateTime.Today.Year &&
                    m.OlusturmaTarihi.Month == DateTime.Today.Month).ToString();
                _siparisDeger.Text = _musteriler.Sum(m => m.Satislar?.Count ?? 0).ToString();
                GridFiltrele();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Müşteriler yüklenemedi: {ex.Message}", "Veri Hatası");
            }
        }

        private void GridFiltrele()
        {
            var arama = _arama.Text?.Trim() ?? string.Empty;
            var satirlar = _musteriler
                .Where(m => string.IsNullOrEmpty(arama) ||
                            (m.AdSoyad ?? string.Empty).Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            (m.Telefon ?? string.Empty).Contains(arama, StringComparison.CurrentCultureIgnoreCase) ||
                            (m.TcKimlikNo ?? string.Empty).Contains(arama, StringComparison.CurrentCultureIgnoreCase))
                .Select(m => new
                {
                    m.Id,
                    m.TcKimlikNo,
                    m.AdSoyad,
                    m.Telefon,
                    m.Eposta,
                    YuzSekli = OptikTema.DisplayFaceShape(m.YuzSekli),
                    ReceteSayisi = m.Receteler?.Count ?? 0,
                    SiparisSayisi = m.Satislar?.Count ?? 0
                })
                .ToList();

            _grid.DataSource = satirlar;
            OptikTema.SetColumnCaptions(_view,
                ("TcKimlikNo", "T.C. Kimlik No"),
                ("AdSoyad", "Ad Soyad"),
                ("Telefon", "Telefon"),
                ("Eposta", "E-posta"),
                ("YuzSekli", "Yüz Şekli"),
                ("ReceteSayisi", "Reçete Sayısı"),
                ("SiparisSayisi", "Sipariş Sayısı"));
            if (_view.Columns["Id"] != null) _view.Columns["Id"].Visible = false;
            _view.BestFitColumns();
        }

        private void Ekle()
        {
            try
            {
                if (!FormGecerli()) return;
                string tc = _tc.Text.Trim();
                if (_db.Musteriler.Any(m => m.TcKimlikNo == tc))
                {
                    XtraMessageBox.Show(this, "Bu T.C. Kimlik Numarası zaten kayıtlı.", "Mükerrer Kayıt");
                    return;
                }

                _db.Musteriler.Add(new Musteri
                {
                    TcKimlikNo = tc,
                    AdSoyad = _adSoyad.Text.Trim(),
                    Telefon = _telefon.Text.Trim(),
                    Eposta = _eposta.Text.Trim(),
                    YuzSekli = OptikTema.StoredFaceShape(_yuzSekli.Text)
                });
                _db.SaveChanges();
                FormuTemizle();
                Yukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Müşteri eklenemedi: {ex.Message}", "Kayıt Hatası");
            }
        }

        private void Guncelle()
        {
            try
            {
                if (!FormGecerli() || !SeciliId(out var id)) return;
                string tc = _tc.Text.Trim();
                if (_db.Musteriler.Any(m => m.TcKimlikNo == tc && m.Id != id))
                {
                    XtraMessageBox.Show(this, "Bu T.C. Kimlik Numarası başka bir müşteriye ait.", "Mükerrer Kayıt");
                    return;
                }

                var musteri = _db.Musteriler.Find(id);
                if (musteri == null)
                {
                    XtraMessageBox.Show(this, "Güncellenecek müşteri bulunamadı.", "Kayıt Bulunamadı");
                    return;
                }

                musteri.TcKimlikNo = tc;
                musteri.AdSoyad = _adSoyad.Text.Trim();
                musteri.Telefon = _telefon.Text.Trim();
                musteri.Eposta = _eposta.Text.Trim();
                musteri.YuzSekli = OptikTema.StoredFaceShape(_yuzSekli.Text);
                _db.SaveChanges();
                Yukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Müşteri güncellenemedi: {ex.Message}", "Kayıt Hatası");
            }
        }

        private void Sil()
        {
            try
            {
                if (!SeciliId(out var id)) return;

                // Satışı bulunan müşteri silinemez (DeleteBehavior.Restrict + tracker koruması)
                if (_db.Satislar.Any(s => s.MusteriId == id))
                {
                    XtraMessageBox.Show(
                        this,
                        "Satış geçmişi bulunan bir müşteri silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (XtraMessageBox.Show(this, "Seçili müşteri ve bağlı reçeteleri silinsin mi?", "Silme Onayı",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var musteri = _db.Musteriler.Find(id);
                if (musteri == null)
                {
                    XtraMessageBox.Show(this, "Silinecek müşteri bulunamadı.", "Kayıt Bulunamadı");
                    return;
                }

                _db.Musteriler.Remove(musteri);
                _db.SaveChanges();
                FormuTemizle();
                Yukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Müşteri silinemedi. İlişkili kayıtları kontrol edin: {ex.Message}", "Silme Hatası");
            }
        }

        private bool FormGecerli()
        {
            var tc = _tc.Text?.Trim() ?? string.Empty;
            if (tc.Length != 11 || !tc.All(char.IsDigit))
            {
                XtraMessageBox.Show(this, "T.C. Kimlik No 11 rakamdan oluşmalıdır.", "Eksik veya Hatalı Bilgi");
                _tc.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(_adSoyad.Text))
            {
                XtraMessageBox.Show(this, "Ad Soyad alanı zorunludur.", "Eksik Bilgi");
                _adSoyad.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(_telefon.Text))
            {
                XtraMessageBox.Show(this, "Telefon alanı zorunludur.", "Eksik Bilgi");
                _telefon.Focus();
                return false;
            }

            return true;
        }

        private bool SeciliId(out int id)
        {
            id = 0;
            var value = _view.GetFocusedRowCellValue("Id");
            if (value == null || value == DBNull.Value || !int.TryParse(value.ToString(), out id))
            {
                XtraMessageBox.Show(this, "Önce listeden bir müşteri seçin.", "Seçim Gerekli");
                return false;
            }
            return true;
        }

        private void SeciliKaydiFormaYukle()
        {
            var value = _view.GetFocusedRowCellValue("Id");
            if (value == null || value == DBNull.Value || !int.TryParse(value.ToString(), out var id))
                return;

            var musteri = _musteriler.FirstOrDefault(m => m.Id == id);
            if (musteri == null) return;

            _tc.Text = musteri.TcKimlikNo;
            _adSoyad.Text = musteri.AdSoyad;
            _telefon.Text = musteri.Telefon;
            _eposta.Text = musteri.Eposta;
            _yuzSekli.Text = OptikTema.DisplayFaceShape(musteri.YuzSekli);
        }

        private void FormuTemizle()
        {
            _tc.Text = string.Empty;
            _adSoyad.Text = string.Empty;
            _telefon.Text = string.Empty;
            _eposta.Text = string.Empty;
            _yuzSekli.SelectedIndex = 0;
        }
    }
}
