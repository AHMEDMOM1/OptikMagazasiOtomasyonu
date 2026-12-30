using System;
using System.Collections.Generic;
using System.Drawing;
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
using OptikOtomasyonu.Ui;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Müşteri kayıtlarını, optik geçmişini ve iletişim bilgilerini Google Stitch tasarımıyla yönetir.
    /// </summary>
    public partial class MusteriForm : XtraForm
    {
        private readonly OptikDbContext _db;
        private readonly GridControl _grid = new();
        private readonly GridView _view = new();
        private readonly StitchAramaKutusu _arama = new();
        private readonly TextEdit _tc = new();
        private readonly TextEdit _adSoyad = new();
        private readonly TextEdit _telefon = new();
        private readonly TextEdit _eposta = new();
        private readonly ComboBoxEdit _yuzSekli = new StitchComboBoxEdit();
        private LabelControl _toplamDeger;
        private LabelControl _receteliDeger;
        private LabelControl _buAyDeger;
        private LabelControl _siparisDeger;
        private List<Musteri> _musteriler = new();

        public MusteriForm()
        {
            InitializeComponent();
        }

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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 138));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 152));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // 1. Çakışmasız yuvarlak başlık + büyüteç ikonlu yuvarlak arama çubuğu
            _arama.Width = 340;
            _arama.Height = 38;
            _arama.KoseYaricapi = 12;
            _arama.PlaceholderText = "Ad soyad, telefon veya T.C. kimlik no ara...";
            _arama.AramaDegisti += (_, _) => GridFiltrele();

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Müşteriler",
                "Müşteri kayıtlarını, yüz tiplerini ve optik geçmişini yönetin",
                _arama);
            header.Dock = DockStyle.Fill;
            root.Controls.Add(header, 0, 0);

            // 2. KPI Kartları (ikonlu, gölgeli, kapsül rozetli)
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 14, 0, 14),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            for (int i = 0; i < 4; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            KpiEkle(kpiGrid, 0, "Toplam Müşteri", "0", "KAYITLI", Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk,
                StitchIkonTuru.Musteriler, Color.FromArgb(241, 245, 249), StitchTemaYonetici.MetinSoluk, out _toplamDeger);
            KpiEkle(kpiGrid, 1, "Reçeteli Müşteri", "0", "OPTİK GEÇMİŞ", StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.YesilTamamYazi,
                StitchIkonTuru.Gozluk, Color.FromArgb(204, 251, 241), StitchTemaYonetici.OptikTurkuaz, out _receteliDeger);
            KpiEkle(kpiGrid, 2, "Bu Ay Yeni", "0", "YENİ KAYIT", StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi,
                StitchIkonTuru.Musteriler, StitchTemaYonetici.AltinVipBg, StitchTemaYonetici.AltinVipYazi, out _buAyDeger);
            KpiEkle(kpiGrid, 3, "Toplam Sipariş", "0", "SATIŞ ADEDİ", Color.FromArgb(224, 231, 255), Color.FromArgb(67, 56, 202),
                StitchIkonTuru.Kasa, Color.FromArgb(224, 231, 255), Color.FromArgb(79, 70, 229), out _siparisDeger);
            root.Controls.Add(kpiGrid, 0, 1);

            // 3. Müşteri Form Kartı (Yuvarlak giriş alanları + yuvarlak aksiyon butonları)
            var editor = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 14, 18, 14),
                Margin = new Padding(0, 0, 0, 14)
            };

            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 66,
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
            fields.Controls.Add(AlanOlustur("Yüz Şekli", _yuzSekli, sonSutun: true), 4, 0);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 4, 0, 0)
            };

            var sil = new StitchButon { Text = "Sil", Width = 92, Height = 36, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            var guncelle = new StitchButon { Text = "Güncelle", Width = 108, Height = 36, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            var ekle = new StitchButon { Text = "+ Yeni Ekle", Width = 122, Height = 36, KoseYaricapi = 10, Margin = new Padding(8, 0, 0, 0) };
            var temizle = new StitchButon { Text = "Temizle", Width = 96, Height = 36, KoseYaricapi = 10, Margin = Padding.Empty };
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

            // 4. Yuvarlak Müşteri Tablosu Kartı
            var tabloKart = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16)
            };

            _grid.MainView = _view;
            _grid.ViewCollection.Add(_view);
            StitchTemaYonetici.GridStille(_view);
            _view.FocusedRowChanged += (_, _) => SeciliKaydiFormaYukle();
            _view.CustomDrawCell += (_, e) =>
            {
                if (e.Column.FieldName != "ReceteSayisi" && e.Column.FieldName != "SiparisSayisi") return;
                e.Handled = true;
                using (var bg = new SolidBrush(e.Appearance.BackColor))
                    e.Graphics.FillRectangle(bg, e.Bounds);
                var rect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 22), e.Bounds.Height);
                TextRenderer.DrawText(
                    e.Graphics, e.DisplayText ?? string.Empty, e.Appearance.Font, rect, e.Appearance.ForeColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            };

            var tabloCerceve = StitchTemaYonetici.YuvarlakTabloKapsayiciOlustur(_grid, 11);
            tabloKart.Controls.Add(tabloCerceve);
            root.Controls.Add(tabloKart, 0, 3);

            Controls.Add(root);
        }

        private static void KpiEkle(
            TableLayoutPanel panel, int col, string baslik, string deger, string rozet,
            Color rozetBg, Color rozetYazi, StitchIkonTuru ikon, Color ikonBg, Color ikonFg, out LabelControl degerLabel)
        {
            var kart = StitchTemaYonetici.KpiKartiOlustur(baslik, deger, rozet, rozetBg, rozetYazi, out degerLabel, ikon, ikonBg, ikonFg);
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(col == 0 ? 0 : 7, 0, col == 3 ? 0 : 7, 0);
            panel.Controls.Add(kart, col, 0);
        }

        private static Control AlanOlustur(string baslik, Control editor, bool sonSutun = false)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, sonSutun ? 0 : 12, 0), BackColor = StitchTemaYonetici.KartBeyaz };
            var cerceve = new StitchGirisCercevesi(editor) { Dock = DockStyle.Top, Height = 36, KoseYaricapi = 9 };
            var label = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 8.6F, FontStyle.Bold),
                ForeColor = StitchTemaYonetici.MetinSoluk,
                UseMnemonic = false
            };
            panel.Controls.Add(cerceve);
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
                StitchMesajKutusu.Show(this, $"Müşteriler yüklenemedi: {ex.Message}", "Veri Hatası");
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
            _grid.ForceInitialize();
            OptikTema.SetColumnCaptions(_view,
                ("TcKimlikNo", "T.C. Kimlik No"),
                ("AdSoyad", "Ad Soyad"),
                ("Telefon", "Telefon"),
                ("Eposta", "E-posta"),
                ("YuzSekli", "Yüz Şekli"),
                ("ReceteSayisi", "Reçete Sayısı"),
                ("SiparisSayisi", "Sipariş Sayısı"));
            if (_view.Columns["Id"] != null) _view.Columns["Id"].Visible = false;
            foreach (var colName in new[] { "ReceteSayisi", "SiparisSayisi" })
            {
                if (_view.Columns[colName] is { } col)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
                    col.AppearanceHeader.Options.UseTextOptions = true;
                    col.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
                    col.AppearanceCell.Options.UseTextOptions = true;
                }
            }
        }

        private void Ekle()
        {
            try
            {
                if (!FormGecerli()) return;
                string tc = _tc.Text.Trim();
                if (_db.Musteriler.Any(m => m.TcKimlikNo == tc))
                {
                    StitchMesajKutusu.Show(this, "Bu T.C. Kimlik Numarası zaten kayıtlı.", "Mükerrer Kayıt");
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
                StitchMesajKutusu.Show(this, $"Müşteri eklenemedi: {ex.Message}", "Kayıt Hatası");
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
                    StitchMesajKutusu.Show(this, "Bu T.C. Kimlik Numarası başka bir müşteriye ait.", "Mükerrer Kayıt");
                    return;
                }

                var musteri = _db.Musteriler.Find(id);
                if (musteri == null)
                {
                    StitchMesajKutusu.Show(this, "Güncellenecek müşteri bulunamadı.", "Kayıt Bulunamadı");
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
                StitchMesajKutusu.Show(this, $"Müşteri güncellenemedi: {ex.Message}", "Kayıt Hatası");
            }
        }

        private void Sil()
        {
            try
            {
                if (!SeciliId(out var id)) return;
                if (_db.Satislar.Any(s => s.MusteriId == id))
                {
                    StitchMesajKutusu.Show(this, "Satış geçmişi bulunan bir müşteri silinemez.", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (StitchMesajKutusu.Show(this, "Seçili müşteri ve bağlı reçeteleri silinsin mi?", "Silme Onayı",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var musteri = _db.Musteriler.Find(id);
                if (musteri == null)
                {
                    StitchMesajKutusu.Show(this, "Silinecek müşteri bulunamadı.", "Kayıt Bulunamadı");
                    return;
                }

                _db.Musteriler.Remove(musteri);
                _db.SaveChanges();
                FormuTemizle();
                Yukle();
            }
            catch (Exception ex)
            {
                StitchMesajKutusu.Show(this, $"Müşteri silinemedi. İlişkili kayıtları kontrol edin: {ex.Message}", "Silme Hatası");
            }
        }

        private bool FormGecerli()
        {
            var tc = _tc.Text?.Trim() ?? string.Empty;
            if (tc.Length != 11 || !tc.All(char.IsDigit))
            {
                StitchMesajKutusu.Show(this, "T.C. Kimlik No 11 rakamdan oluşmalıdır.", "Eksik veya Hatalı Bilgi");
                _tc.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(_adSoyad.Text))
            {
                StitchMesajKutusu.Show(this, "Ad Soyad alanı zorunludur.", "Eksik Bilgi");
                _adSoyad.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(_telefon.Text))
            {
                StitchMesajKutusu.Show(this, "Telefon alanı zorunludur.", "Eksik Bilgi");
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
                StitchMesajKutusu.Show(this, "Önce listeden bir müşteri seçin.", "Seçim Gerekli");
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
