using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms
{
    /// <summary>
    /// Müşteri ekranının sunum sorumluluğunu üstlenir; verileri EF Core üzerinden yönetir.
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

        /// <summary>
        /// Formun kontrollerini ve Stitch tasarım sistemine uygun düzenini oluşturur.
        /// </summary>
        private void InitializeUi()
        {
            StitchTemaYonetici.FormuStille(this, "Müşteriler");
            MinimumSize = new Size(1050, 700);
            Size = new Size(1280, 820);

            var header = StitchTemaYonetici.UstBaslikOlustur(
                "Müşteriler", "Müşteri kayıtlarını ve optik geçmişini yönetin");
            header.Dock = System.Windows.Forms.DockStyle.Top;
            header.Height = 82;
            Controls.Add(header);

            var content = new PanelControl
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Padding = new System.Windows.Forms.Padding(20),
                BackColor = StitchTemaYonetici.TuvalArkaPlan
            };
            Controls.Add(content);

            var toolbar = new PanelControl
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 48,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Padding = new System.Windows.Forms.Padding(0, 5, 0, 8)
            };
            content.Controls.Add(toolbar);

            _arama.Properties.NullValuePrompt = "Müşteri adı, telefon veya T.C. kimlik no ile ara";
            _arama.Size = new Size(360, 32);
            _arama.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            _arama.Location = new Point(Math.Max(0, toolbar.ClientSize.Width - 380), 5);
            _arama.EditValueChanged += (_, _) => GridFiltrele();
            toolbar.Controls.Add(_arama);
            toolbar.Resize += (_, _) =>
                _arama.Location = new Point(Math.Max(0, toolbar.ClientSize.Width - 380), 5);

            var kpiPanel = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 102,
                WrapContents = false,
                BackColor = StitchTemaYonetici.TuvalArkaPlan,
                Padding = new System.Windows.Forms.Padding(0, 0, 0, 10)
            };
            content.Controls.Add(kpiPanel);

            kpiPanel.Controls.Add(StitchTemaYonetici.KpiKartiOlustur(
                "Toplam Müşteri", "0", "Kayıtlı", StitchTemaYonetici.TuvalArkaPlan,
                StitchTemaYonetici.MetinSoluk, out _toplamDeger));
            kpiPanel.Controls.Add(StitchTemaYonetici.KpiKartiOlustur(
                "Reçeteli Müşteri", "0", "Optik geçmiş", StitchTemaYonetici.YesilTamamBg,
                StitchTemaYonetici.YesilTamamYazi, out _receteliDeger));
            kpiPanel.Controls.Add(StitchTemaYonetici.KpiKartiOlustur(
                "Bu Ay Yeni", "0", "Yeni kayıt", StitchTemaYonetici.AltinVipBg,
                StitchTemaYonetici.AltinVipYazi, out _buAyDeger));
            kpiPanel.Controls.Add(StitchTemaYonetici.KpiKartiOlustur(
                "Toplam Sipariş", "0", "Satış adedi", StitchTemaYonetici.TuvalArkaPlan,
                StitchTemaYonetici.MetinSoluk, out _siparisDeger));

            var editor = new PanelControl
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 146,
                Padding = new System.Windows.Forms.Padding(12),
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 12)
            };
            StitchTemaYonetici.KartPanelStille(editor);
            content.Controls.Add(editor);

            var fields = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 66,
                WrapContents = false,
                BackColor = Color.White
            };
            editor.Controls.Add(fields);

            AlanEkle(fields, "T.C. Kimlik No", _tc, 150);
            _tc.Properties.MaxLength = 11;
            AlanEkle(fields, "Ad Soyad", _adSoyad, 220);
            AlanEkle(fields, "Telefon", _telefon, 160);
            AlanEkle(fields, "E-posta", _eposta, 220);

            var facePanel = new System.Windows.Forms.Panel { Width = 150, Height = 58 };
            facePanel.Controls.Add(new LabelControl { Text = "Yüz Şekli", Location = new Point(0, 0) });
            _yuzSekli.Properties.Items.AddRange(new[] { "Oval", "Yuvarlak", "Kare", "Kalp", "Uzun" });
            _yuzSekli.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            _yuzSekli.Location = new Point(0, 22);
            _yuzSekli.Size = new Size(140, 30);
            facePanel.Controls.Add(_yuzSekli);
            fields.Controls.Add(facePanel);

            var buttons = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Bottom,
                Height = 42,
                FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft,
                BackColor = Color.White
            };
            editor.Controls.Add(buttons);

            var sil = new SimpleButton { Text = "Sil", Width = 90, Height = 34 };
            var guncelle = new SimpleButton { Text = "Güncelle", Width = 105, Height = 34 };
            var ekle = new SimpleButton { Text = "Ekle", Width = 90, Height = 34 };
            StitchTemaYonetici.TehlikeButonStille(sil);
            StitchTemaYonetici.IkincilButonStille(guncelle);
            StitchTemaYonetici.BirincilButonStille(ekle);
            sil.Click += (_, _) => Sil();
            guncelle.Click += (_, _) => Guncelle();
            ekle.Click += (_, _) => Ekle();
            buttons.Controls.AddRange(new System.Windows.Forms.Control[] { sil, guncelle, ekle });

            _grid.Dock = System.Windows.Forms.DockStyle.Fill;
            _grid.MainView = _view;
            _grid.ViewCollection.Add(_view);
            _view.OptionsBehavior.Editable = false;
            _view.OptionsSelection.EnableAppearanceFocusedCell = false;
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.ShowIndicator = false;
            _view.RowHeight = 40;
            _view.FocusedRowChanged += (_, _) => SeciliKaydiFormaYukle();
            StitchTemaYonetici.GridStille(_view);
            content.Controls.Add(_grid);
        }

        /// <summary>
        /// Etiket ve giriş alanını birlikte oluşturarak tekrar eden arayüz kodunu azaltır.
        /// </summary>
        private static void AlanEkle(System.Windows.Forms.Control parent, string baslik, TextEdit editor, int width)
        {
            var panel = new System.Windows.Forms.Panel { Width = width, Height = 58 };
            panel.Controls.Add(new LabelControl { Text = baslik, Location = new Point(0, 0) });
            editor.Location = new Point(0, 22);
            editor.Size = new Size(width - 10, 30);
            panel.Controls.Add(editor);
            parent.Controls.Add(panel);
        }

        /// <summary>
        /// Müşterileri ilişkili kayıtlarıyla getirir ve özet göstergeleri günceller.
        /// </summary>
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

        /// <summary>
        /// Arama metnine göre bellekteki müşteri listesini filtreleyip tabloya bağlar.
        /// </summary>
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
                    m.YuzSekli,
                    ReceteSayisi = m.Receteler?.Count ?? 0,
                    SiparisSayisi = m.Satislar?.Count ?? 0
                })
                .ToList();

            _grid.DataSource = satirlar;
            _view.BestFitColumns();
        }

        /// <summary>
        /// Form doğrulamasından geçen müşteri nesnesini oluşturup veritabanına ekler.
        /// </summary>
        private void Ekle()
        {
            try
            {
                if (!FormGecerli()) return;

                _db.Musteriler.Add(new Musteri
                {
                    TcKimlikNo = _tc.Text.Trim(),
                    AdSoyad = _adSoyad.Text.Trim(),
                    Telefon = _telefon.Text.Trim(),
                    Eposta = _eposta.Text.Trim(),
                    YuzSekli = _yuzSekli.Text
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

        /// <summary>
        /// Seçili müşteri nesnesinin alanlarını formdan gelen yeni değerlerle günceller.
        /// </summary>
        private void Guncelle()
        {
            try
            {
                if (!FormGecerli() || !SeciliId(out var id)) return;

                var musteri = _db.Musteriler.Find(id);
                if (musteri == null)
                {
                    XtraMessageBox.Show(this, "Güncellenecek müşteri bulunamadı.", "Kayıt Bulunamadı");
                    return;
                }

                musteri.TcKimlikNo = _tc.Text.Trim();
                musteri.AdSoyad = _adSoyad.Text.Trim();
                musteri.Telefon = _telefon.Text.Trim();
                musteri.Eposta = _eposta.Text.Trim();
                musteri.YuzSekli = _yuzSekli.Text;
                _db.SaveChanges();
                Yukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Müşteri güncellenemedi: {ex.Message}", "Kayıt Hatası");
            }
        }

        /// <summary>
        /// Kullanıcı onayından sonra seçili müşteri kaydını siler.
        /// </summary>
        private void Sil()
        {
            try
            {
                if (!SeciliId(out var id)) return;
                if (XtraMessageBox.Show(this, "Seçili müşteri silinsin mi?", "Silme Onayı",
                        System.Windows.Forms.MessageBoxButtons.YesNo) != System.Windows.Forms.DialogResult.Yes)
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

        /// <summary>
        /// Zorunlu müşteri alanlarını doğrular; geçersiz girişte kullanıcıya bilgi verir.
        /// </summary>
        private bool FormGecerli()
        {
            var tc = _tc.Text?.Trim() ?? string.Empty;
            if (tc.Length != 11 || !tc.All(c => c >= '0' && c <= '9'))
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

            return true;
        }

        /// <summary>
        /// Grid satırındaki anahtar değeri güvenli biçimde alır.
        /// </summary>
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

        /// <summary>
        /// Griddeki geçerli seçimi forma aktarır; seçim yokken kullanıcıya uyarı göstermez.
        /// </summary>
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
            _yuzSekli.Text = musteri.YuzSekli;
        }

        /// <summary>
        /// Yeni müşteri girişi için form alanlarını sıfırlar.
        /// </summary>
        private void FormuTemizle()
        {
            _tc.Text = string.Empty;
            _adSoyad.Text = string.Empty;
            _telefon.Text = string.Empty;
            _eposta.Text = string.Empty;
            _yuzSekli.EditValue = null;
        }
    }
}
