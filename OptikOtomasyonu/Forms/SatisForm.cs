using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms;

// XtraForm'dan kalıtım alır; kullanıcı etkileşimini yönetir, satış iş kurallarını servise devreder.
public partial class SatisForm : XtraForm
{
    private readonly OptikDbContext _db;
    private readonly SatisServisi _satisServis;
    private readonly BindingList<SepetSatiri> _sepet = new();
    private readonly CultureInfo _kultur = CultureInfo.GetCultureInfo("tr-TR");

    private readonly LookUpEdit _musteri = new StitchLookUpEdit();
    private readonly LookUpEdit _recete = new StitchLookUpEdit();
    private readonly LookUpEdit _urun = new StitchLookUpEdit();
    private readonly SpinEdit _adet = new();
    private readonly SpinEdit _indirim = new();
    private readonly ComboBoxEdit _odeme = new StitchComboBoxEdit();
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();
    private readonly LabelControl _araToplam = new();
    private readonly LabelControl _genelToplam = new();
    private readonly LabelControl _sepetBilgi = new();
    private readonly SimpleButton _tamamla = new StitchButon { KoseYaricapi = 12 };

    private List<OptikUrun> _urunler = new();
    private bool _islemSuruyor;

    public SatisForm()
    {
        InitializeComponent();
    }

    // Bağımlılıklar dışarıdan alınır; paylaşılan DbContext'in yaşam süresini bu form yönetmez.
    public SatisForm(OptikDbContext db, SatisServisi satisServis)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _satisServis = satisServis ?? throw new ArgumentNullException(nameof(satisServis));

        InitializeUi();
        Shown += (_, _) => GuvenliCalistir(VerileriYukle);
    }

    private void InitializeUi()
    {
        StitchTemaYonetici.FormuStille(this, "Satış & Kasa");
        MinimumSize = new Size(1080, 720);
        Size = new Size(1280, 800);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            BackColor = StitchTemaYonetici.TuvalArkaPlan,
            ColumnCount = 1,
            RowCount = 2
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = StitchTemaYonetici.UstBaslikOlustur(
            "Satış ve Kasa",
            "Yeni satış oluşturun, sepeti kontrol edin ve ödemeyi tamamlayın.");
        header.Dock = DockStyle.Fill;
        root.Controls.Add(header, 0, 0);

        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = 2,
            RowCount = 1
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(workspace, 0, 1);
        Controls.Add(root);

        var left = KartOlustur();
        left.Margin = new Padding(0, 16, 12, 0);
        var right = KartOlustur();
        right.Margin = new Padding(12, 16, 0, 0);
        workspace.Controls.Add(left, 0, 0);
        workspace.Controls.Add(right, 1, 0);

        var pos = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5
        };
        pos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var height in new[] { 80, 80, 54 })
        {
            pos.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        }
        pos.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        pos.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        left.Controls.Add(pos);

        var customerRow = SatirOlustur(50, 50);
        LookupHazirla(_musteri, "Müşteri seçin");
        LookupHazirla(_recete, "Reçetesiz satış");
        _recete.Enabled = false;
        _recete.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear));
        _recete.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
            {
                _recete.EditValue = null;
            }
        };
        _musteri.EditValueChanged += (_, _) => GuvenliCalistir(ReceteleriYukle);
        customerRow.Controls.Add(AlanOlustur("Müşteri *", _musteri), 0, 0);
        customerRow.Controls.Add(AlanOlustur("Reçete • isteğe bağlı", _recete), 1, 0);
        pos.Controls.Add(customerRow, 0, 0);

        var productRow = SatirOlustur(56, 20, 24);
        LookupHazirla(_urun, "Barkod, marka veya model seçin");

        _adet.Properties.MinValue = 1;
        _adet.Properties.MaxValue = 100000;
        _adet.Properties.IsFloatValue = false;
        _adet.Properties.EditMask = "n0";
        _adet.Properties.ButtonsStyle = BorderStyles.NoBorder;
        _adet.Properties.LookAndFeel.UseDefaultLookAndFeel = true;
        _adet.BorderStyle = BorderStyles.NoBorder;
        _adet.Value = 1;

        _indirim.Properties.MinValue = 0;
        _indirim.Properties.MaxValue = 100;
        _indirim.Properties.EditMask = "n2";
        _indirim.Properties.ButtonsStyle = BorderStyles.NoBorder;
        _indirim.Properties.LookAndFeel.UseDefaultLookAndFeel = true;
        _indirim.BorderStyle = BorderStyles.NoBorder;

        productRow.Controls.Add(AlanOlustur("Ürün", _urun), 0, 0);
        productRow.Controls.Add(AlanOlustur("Adet", _adet), 1, 0);
        productRow.Controls.Add(AlanOlustur("İndirim (%)", _indirim), 2, 0);
        pos.Controls.Add(productRow, 0, 1);

        var ekle = new StitchButon
        {
            Text = "Sepete Ekle",
            Dock = DockStyle.Right,
            Width = 160,
            KoseYaricapi = 10,
            Margin = new Padding(0, 6, 10, 8)
        };
        StitchTemaYonetici.BirincilButonStille(ekle);
        ekle.Click += (_, _) => GuvenliCalistir(SepeteEkle);
        pos.Controls.Add(ekle, 0, 2);

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);

        StitchTemaYonetici.GridStille(_view);
        _view.OptionsBehavior.Editable = false;
        _view.OptionsBehavior.AutoPopulateColumns = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ShowIndicator = false;
        _view.RowHeight = 40;

        foreach (var column in new[]
        {
            (nameof(SepetSatiri.UrunAdi), "Ürün"),
            (nameof(SepetSatiri.Adet), "Adet"),
            (nameof(SepetSatiri.IndirimYuzdesi), "İndirim %"),
            (nameof(SepetSatiri.Toplam), "KDV Dahil Tutar")
        })
        {
            var gridColumn = _view.Columns.AddVisible(column.Item1, column.Item2);
            if (column.Item1 == nameof(SepetSatiri.Toplam))
            {
                gridColumn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gridColumn.DisplayFormat.FormatString = "n2 '₺'";
            }
            else if (column.Item1 == nameof(SepetSatiri.IndirimYuzdesi))
            {
                gridColumn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gridColumn.DisplayFormat.FormatString = "n2";
            }
        }

        _grid.DataSource = _sepet;
        pos.Controls.Add(StitchTemaYonetici.YuvarlakTabloKapsayiciOlustur(_grid, 11), 0, 3);

        var sil = new StitchButon
        {
            Text = "Seçili Satırı Kaldır",
            Dock = DockStyle.Left,
            Width = 176,
            KoseYaricapi = 10
        };
        StitchTemaYonetici.TehlikeButonStille(sil);
        sil.Click += (_, _) => GuvenliCalistir(() =>
        {
            if (_view.GetFocusedRow() is SepetSatiri satir)
            {
                _sepet.Remove(satir);
                ToplamlariGuncelle();
            }
        });
        pos.Controls.Add(sil, 0, 4);

        var summary = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            ColumnCount = 1,
            RowCount = 9
        };
        summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var height in new[] { 64, 44, 36, 48, 36, 62, 88, 64 })
        {
            summary.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        }
        summary.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.Controls.Add(summary);

        summary.Controls.Add(Yazi("Sipariş Özeti ve Ödeme", 12, FontStyle.Bold), 0, 0);
        _sepetBilgi.Dock = DockStyle.Fill;
        _sepetBilgi.AutoSizeMode = LabelAutoSizeMode.None;
        _sepetBilgi.Appearance.Font = new Font("Segoe UI", 9.5f);
        _sepetBilgi.Appearance.ForeColor = StitchTemaYonetici.MetinSoluk;
        summary.Controls.Add(_sepetBilgi, 0, 1);
        summary.Controls.Add(Yazi("Ara Toplam • indirim sonrası, KDV hariç"), 0, 2);
        summary.Controls.Add(_araToplam, 0, 3);
        summary.Controls.Add(Yazi("KDV Dahil Genel Toplam"), 0, 4);
        summary.Controls.Add(_genelToplam, 0, 5);

        foreach (var label in new[] { _araToplam, _genelToplam })
        {
            label.AutoSizeMode = LabelAutoSizeMode.None;
            label.Dock = DockStyle.Fill;
            label.Appearance.Font = new Font("Consolas", 20, FontStyle.Bold);
            label.Appearance.ForeColor = StitchTemaYonetici.OptikTurkuaz;
        }

        _odeme.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _odeme.Properties.Items.AddRange(new[] { "Nakit", "Kredi Kartı", "Havale/EFT" });
        _odeme.SelectedIndex = 0;
        summary.Controls.Add(AlanOlustur("Ödeme Tipi", _odeme), 0, 6);

        _tamamla.Text = "Satışı Tamamla";
        _tamamla.Dock = DockStyle.Fill;
        StitchTemaYonetici.BirincilButonStille(_tamamla);
        _tamamla.Click += SatisiTamamla;
        summary.Controls.Add(_tamamla, 0, 7);

        ToplamlariGuncelle();
    }

    private void VerileriYukle()
    {
        // Salt okunur seçim listeleri değişiklik takibine alınmaz.
        _musteri.Properties.DataSource = _db.Musteriler
            .AsNoTracking()
            .OrderBy(m => m.AdSoyad)
            .Select(m => new { m.Id, Ad = m.AdSoyad })
            .ToList();

        _urunler = _db.Urunler
            .AsNoTracking()
            .OrderBy(u => u.Marka)
            .ThenBy(u => u.ModelAdi)
            .ToList();

        _urun.Properties.DataSource = _urunler.Select(u => new
        {
            u.Id,
            Ad = $"{u.Barkod} • {u.Marka} {u.ModelAdi} • Stok: {u.StokAdedi}"
        }).ToList();

        ReceteleriYukle();
    }

    private void ReceteleriYukle()
    {
        // Müşteri değiştiğinde eski reçete seçimi temizlenerek yanlış ilişki kurulması önlenir.
        _recete.EditValue = null;
        _recete.Properties.DataSource = null;
        _recete.Enabled = false;

        if (_musteri.EditValue is not int id || id <= 0)
        {
            return;
        }

        _recete.Properties.DataSource = _db.Receteler
            .AsNoTracking()
            .Where(r => r.MusteriId == id)
            .OrderByDescending(r => r.MuayeneTarihi)
            .AsEnumerable()
            .Select(r => new { r.Id, Ad = r.ReceteNo + " • " + r.DoktorAdi + (r.GecerliMi() ? "" : " (Süresi doldu)") })
            .ToList();

        _recete.Enabled = true;
    }

    private void SepeteEkle()
    {
        if (_urun.EditValue is not int id)
        {
            throw new GecersizVeriException("Lütfen listeden bir ürün seçin.");
        }

        // Ürün başka bir pencereden değiştirilmiş olabilir; satış fiyatı ve stok
        // doğrulaması ekrandaki eski seçim listesinden değil, güncel kayıttan yapılır.
        var urun = _db.Urunler.Find(id)
            ?? throw new GecersizVeriException("Ürün bulunamadı. Ekranı yenileyip yeniden deneyin.");
        int urunIndex = _urunler.FindIndex(u => u.Id == id);
        if (urunIndex >= 0) _urunler[urunIndex] = urun;

        if (_adet.EditValue == null ||
            _adet.Value < 1 ||
            _adet.Value > _adet.Properties.MaxValue ||
            decimal.Truncate(_adet.Value) != _adet.Value)
        {
            throw new GecersizVeriException("Adet, 1 ile 100.000 arasında bir tam sayı olmalıdır.");
        }

        if (_indirim.EditValue == null || _indirim.Value < 0 || _indirim.Value > 100)
        {
            throw new GecersizVeriException("İndirim yüzdesi 0 ile 100 arasında olmalıdır.");
        }

        var adet = decimal.ToInt32(_adet.Value);
        var sepettekiAdet = _sepet.Where(s => s.UrunId == id).Sum(s => (long)s.Adet);
        if (sepettekiAdet + adet > urun.StokAdedi)
        {
            throw new YetersizStokException(urun.ModelAdi, urun.StokAdedi);
        }

        // Yüksek indeksli camlarda (≥ 1.67) %15 indirim sınırı ara toplam ve genel toplamda tutarlı uygulanır.
        decimal efektifIndirim = urun is GozlukCamiUrunu cam && cam.CamIndeksi >= 1.67
            ? Math.Min(_indirim.Value, 15m)
            : _indirim.Value;
        bool indirimSinirlandi = efektifIndirim < _indirim.Value;

        // Çok biçimlilik: ürünün gerçek türüne ait fiyat/KDV davranışı entity üzerinden çalışır.
        var toplam = decimal.Round(urun.IndirimliFiyatHesapla(efektifIndirim) * adet, 2);
        var araToplam = decimal.Round(urun.BirimFiyat * (1 - efektifIndirim / 100m) * adet, 2);

        if (araToplam < 0 || toplam < 0)
        {
            throw new GecersizVeriException("Ürün fiyatı geçersiz. Ürün kaydını kontrol edin.");
        }

        // Aynı ürün ve aynı indirim oranındaki satırları birleştirerek mükerrer fiş satırı oluşmasını önle.
        var mevcutSatir = _sepet.FirstOrDefault(s => s.UrunId == id && s.IndirimYuzdesi == efektifIndirim);
        if (mevcutSatir != null)
        {
            mevcutSatir.Adet += adet;
            mevcutSatir.AraToplam = decimal.Round(mevcutSatir.AraToplam + araToplam, 2);
            mevcutSatir.Toplam = decimal.Round(mevcutSatir.Toplam + toplam, 2);
            _sepet.ResetBindings();
        }
        else
        {
            _sepet.Add(new SepetSatiri
            {
                UrunId = id,
                UrunAdi = $"{urun.Marka} {urun.ModelAdi}",
                Adet = adet,
                IndirimYuzdesi = efektifIndirim,
                AraToplam = araToplam,
                Toplam = toplam
            });
        }

        ToplamlariGuncelle();
        if (indirimSinirlandi)
            _sepetBilgi.Text += "  •  Yüksek indeksli camda indirim %15 ile sınırlandırıldı";
    }

    private void SatisiTamamla(object sender, EventArgs e)
    {
        if (_islemSuruyor)
        {
            return;
        }

        _islemSuruyor = true;
        _tamamla.Enabled = false;

        try
        {
            if (_musteri.EditValue is not int id || id <= 0 || _sepet.Count == 0)
            {
                throw new GecersizVeriException("Müşteri seçin ve sepete en az bir ürün ekleyin.");
            }

            if (_odeme.SelectedIndex < 0 || string.IsNullOrWhiteSpace(_odeme.Text))
            {
                throw new GecersizVeriException("Ödeme tipini seçin.");
            }

            int? receteId = null;
            if (_recete.EditValue != null && _recete.EditValue != DBNull.Value)
            {
                if (_recete.EditValue is not int seciliReceteId ||
                    !_db.Receteler.AsNoTracking().Any(r => r.Id == seciliReceteId && r.MusteriId == id))
                {
                    throw new GecersizVeriException("Seçili reçete müşteriye ait değil veya artık mevcut değil.");
                }

                receteId = seciliReceteId;
            }

            // Form yalnızca seçimleri aktarır; kalıcı satış ve stok işlemleri servisin sorumluluğudur.
            _satisServis.SatisOlustur(
                id,
                receteId,
                _odeme.Text,
                _sepet.Select(s => (
                    urunId: s.UrunId,
                    adet: s.Adet,
                    indirimYuzdesi: s.IndirimYuzdesi)).ToList());

            _sepet.Clear();
            _urun.EditValue = null;
            _recete.EditValue = null;
            _adet.Value = 1;
            _indirim.Value = 0;
            ToplamlariGuncelle();

            StitchMesajKutusu.Show(
                this,
                "Satış başarıyla tamamlandı.",
                "Satış & Kasa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Yenileme hatası, tamamlanan satışın başarısız olduğu izlenimini vermemelidir.
            try
            {
                VerileriYukle();
            }
            catch (Exception)
            {
                HataGoster("Satış kaydedildi; seçim listeleri yenilenemedi. Yeni satıştan önce ekranı yeniden açın.");
            }
        }
        catch (YetersizStokException ex)
        {
            HataGoster(ex.Message);
        }
        catch (GecersizVeriException ex)
        {
            HataGoster(ex.Message);
        }
        catch (Exception)
        {
            HataGoster("Satış tamamlanamadı. Yeniden denemeden önce satış kayıtlarını ve veritabanı bağlantısını kontrol edin.");
        }
        finally
        {
            _islemSuruyor = false;
            ToplamlariGuncelle();
        }
    }

    private void ToplamlariGuncelle()
    {
        _araToplam.Text = _sepet.Sum(s => s.AraToplam).ToString("C2", _kultur);
        _genelToplam.Text = _sepet.Sum(s => s.Toplam).ToString("C2", _kultur);
        _sepetBilgi.Text = $"{_sepet.Count} satır • {_sepet.Sum(s => (long)s.Adet)} ürün";
        _tamamla.Enabled = !_islemSuruyor && _sepet.Count > 0;
    }

    // Ortak hata yönetimi tek metotta kapsüllenerek olay işleyicilerindeki tekrar azaltılır.
    private void GuvenliCalistir(Action action)
    {
        try
        {
            action();
        }
        catch (YetersizStokException ex)
        {
            HataGoster(ex.Message);
        }
        catch (GecersizVeriException ex)
        {
            HataGoster(ex.Message);
        }
        catch (Exception)
        {
            HataGoster("İşlem gerçekleştirilemedi. Verileri ve veritabanı bağlantısını kontrol edin.");
        }
    }

    private void HataGoster(string mesaj)
    {
        StitchMesajKutusu.Show(this, mesaj, "Satış & Kasa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static YuvarlakKartPanel KartOlustur() => new()
    {
        Dock = DockStyle.Fill,
        Padding = new Padding(20),
        KoseYaricapi = 14
    };

    private static Label Yazi(string text, float size = 9.5f, FontStyle style = FontStyle.Regular) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", size, style),
        ForeColor = StitchTemaYonetici.MetinKoyu,
        TextAlign = ContentAlignment.MiddleLeft,
        UseMnemonic = false
    };

    private static TableLayoutPanel SatirOlustur(params float[] widths)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = widths.Length,
            RowCount = 1,
            BackColor = StitchTemaYonetici.KartBeyaz
        };
        foreach (var width in widths)
        {
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
        }
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return panel;
    }

    private static Control AlanOlustur(string title, Control editor)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 10, 6),
            BackColor = StitchTemaYonetici.KartBeyaz
        };
        var cerceve = new StitchGirisCercevesi(editor) { Dock = DockStyle.Top, Height = 36, KoseYaricapi = 9 };

        var label = Yazi(title, 8.8f, FontStyle.Bold);
        label.ForeColor = StitchTemaYonetici.MetinSoluk;
        label.Dock = DockStyle.Top;
        label.Height = 22;

        panel.Controls.Add(cerceve);
        panel.Controls.Add(label);
        return panel;
    }

    private static void LookupHazirla(LookUpEdit edit, string prompt)
    {
        edit.Properties.DisplayMember = "Ad";
        edit.Properties.ValueMember = "Id";
        edit.Properties.NullText = prompt;
        edit.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Seçim"));
        edit.Properties.SearchMode = SearchMode.AutoFilter;
        edit.Properties.TextEditStyle = TextEditStyles.Standard;
    }

    // Veritabanı entity'si değildir; yalnızca sepetin ekranda gösterilecek verilerini taşır.
    public sealed class SepetSatiri
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = string.Empty;
        public int Adet { get; set; }
        public decimal IndirimYuzdesi { get; set; }
        public decimal AraToplam { get; set; }
        public decimal Toplam { get; set; }
    }
}
