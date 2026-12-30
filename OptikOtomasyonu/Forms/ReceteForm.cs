using System;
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
using OptikOtomasyonu.Services;
using OptikOtomasyonu.UI;

namespace OptikOtomasyonu.Forms;

// XtraForm'dan kalıtım alır; reçete ekranının kontrollerini ve olaylarını kapsüller.
public partial class ReceteForm : XtraForm
{
    private const string OneriAciklamasi =
        "Yapay zekâ önerileri bilgilendirme amaçlıdır; hekim değerlendirmesinin yerine geçmez.";

    private readonly OptikDbContext _db;
    private readonly GeminiOptikAsistanServisi _aiServis;

    private readonly LookUpEdit _musteri = new StitchLookUpEdit();
    private readonly TextEdit _receteNo = new();
    private readonly TextEdit _doktor = new();
    private readonly DateEdit _tarih = new StitchDateEdit();
    private readonly SpinEdit _sagSph = new();
    private readonly SpinEdit _sagCyl = new();
    private readonly SpinEdit _sagAks = new();
    private readonly SpinEdit _solSph = new();
    private readonly SpinEdit _solCyl = new();
    private readonly SpinEdit _solAks = new();
    private readonly SpinEdit _pd = new();
    private readonly MemoEdit _notlar = new();
    private readonly MemoEdit _oneri = new();
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private readonly LabelControl[] _kpi = new LabelControl[4];

    private readonly SimpleButton _ai = new StitchButon
    {
        Text = "Yapay Zekâ ile optik öneri al",
        Dock = DockStyle.Fill,
        KoseYaricapi = 10
    };

    private readonly SimpleButton _kaydet = new StitchButon { Text = "Kaydet", KoseYaricapi = 10 };
    private readonly SimpleButton _sil = new StitchButon { Text = "Sil", KoseYaricapi = 10 };

    private int _seciliId;
    private bool _yukleniyor;
    private bool _aiCalisiyor;
    private long _formSurumu;

    public ReceteForm()
    {
        InitializeComponent();
    }

    // Bağımlılıklar dışarıdan verilir; paylaşılan DbContext'in yaşam süresini bu form yönetmez.
    public ReceteForm(OptikDbContext db, GeminiOptikAsistanServisi aiServis)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _aiServis = aiServis ?? throw new ArgumentNullException(nameof(aiServis));
        _view = new GridView(_grid);

        InitializeUi();
        Load += FormYuklendi;
    }

    private void FormYuklendi(object sender, EventArgs e)
    {
        try
        {
            VerileriYukle();
            YeniKayit();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void InitializeUi()
    {
        StitchTemaYonetici.FormuStille(this, "Reçeteler");
        MinimumSize = new Size(1120, 820);
        ClientSize = new Size(1360, 900);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 3,
            BackColor = StitchTemaYonetici.TuvalArkaPlan
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 138));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = StitchTemaYonetici.UstBaslikOlustur(
            "Reçeteler",
            "Klinik ölçümler, müşteri kayıtları ve kişiselleştirilmiş optik öneriler");
        header.Dock = DockStyle.Fill;
        root.Controls.Add(header, 0, 0);

        var kpis = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = Padding.Empty
        };
        kpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        string[] titles = { "Toplam Reçete", "Miyop (-)", "Hipermetrop (+)", "Astigmat" };
        Color[] rozetBg = { Color.FromArgb(241, 245, 249), StitchTemaYonetici.YesilTamamBg, StitchTemaYonetici.AltinVipBg, Color.FromArgb(224, 231, 255) };
        Color[] rozetFg = { StitchTemaYonetici.MetinSoluk, StitchTemaYonetici.YesilTamamYazi, StitchTemaYonetici.AltinVipYazi, Color.FromArgb(67, 56, 202) };
        for (int i = 0; i < titles.Length; i++)
        {
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var card = StitchTemaYonetici.KpiKartiOlustur(
                titles[i],
                "0",
                i == 0 ? "Tüm kayıtlar" : "En az bir göz",
                rozetBg[i],
                rozetFg[i],
                out _kpi[i],
                StitchIkonTuru.Gozluk,
                rozetBg[i],
                rozetFg[i]);

            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(i == 0 ? 0 : 7, 14, i == 3 ? 0 : 7, 14);
            kpis.Controls.Add(card, i, 0);
        }
        root.Controls.Add(kpis, 0, 1);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(content, 0, 2);

        var editor = new YuvarlakKartPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18, 16, 18, 16),
            Margin = new Padding(0, 0, 14, 0)
        };
        content.Controls.Add(editor, 0, 0);

        var editorScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = StitchTemaYonetici.KartBeyaz
        };
        editor.Controls.Add(editorScroll);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 10,
            MinimumSize = new Size(0, 560),
            Margin = Padding.Empty
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        float[] heights = { 32, 38, 38, 38, 38, 116, 38, 70, 44 };
        foreach (float height in heights)
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editorScroll.Controls.Add(fields);

        var title = new LabelControl
        {
            Text = "Klinik reçete • OD / OS",
            Dock = DockStyle.Fill
        };
        title.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        title.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
        fields.Controls.Add(title, 0, 0);
        fields.SetColumnSpan(title, 2);

        AddField(fields, "Müşteri", _musteri, 1);
        AddField(fields, "Reçete no", _receteNo, 2);
        AddField(fields, "Doktor", _doktor, 3);
        AddField(fields, "Muayene tarihi", _tarih, 4);

        _musteri.Properties.DisplayMember = nameof(Musteri.AdSoyad);
        _musteri.Properties.ValueMember = nameof(Musteri.Id);
        _musteri.Properties.NullText = "Müşteri seçiniz";
        _musteri.Properties.Columns.Add(
            new LookUpColumnInfo(nameof(Musteri.AdSoyad), "Müşteri"));
        _musteri.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

        _tarih.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        _tarih.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        _tarih.Properties.EditFormat.FormatString = "dd.MM.yyyy";
        _tarih.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        _tarih.Properties.Mask.EditMask = "dd.MM.yyyy";
        _tarih.Properties.Mask.UseMaskAsDisplayFormat = true;

        var optical = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3
        };
        for (int i = 0; i < 4; i++)
            optical.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        optical.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        optical.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        optical.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        string[] headings = { "Göz", "SPH (D)", "CYL (D)", "AX (°)" };
        for (int i = 0; i < headings.Length; i++)
        {
            optical.Controls.Add(
                new LabelControl { Text = headings[i], Dock = DockStyle.Fill }, i, 0);
        }
        optical.Controls.Add(
            new LabelControl { Text = "OD • Sağ", Dock = DockStyle.Fill }, 0, 1);
        optical.Controls.Add(
            new LabelControl { Text = "OS • Sol", Dock = DockStyle.Fill }, 0, 2);

        SpinEdit[] spins = { _sagSph, _sagCyl, _sagAks, _solSph, _solCyl, _solAks };
        for (int i = 0; i < spins.Length; i++)
        {
            bool axis = i % 3 == 2;
            ConfigureSpin(spins[i], axis ? 0 : -30, axis ? 180 : 30, axis);
            var spinKutu = new StitchGirisCercevesi(spins[i])
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = 8,
                Margin = new Padding(3, 4, 3, 4)
            };
            optical.Controls.Add(spinKutu, i % 3 + 1, i / 3 + 1);
        }
        fields.Controls.Add(optical, 0, 5);
        fields.SetColumnSpan(optical, 2);

        ConfigureSpin(_pd, 40, 80, false);
        AddField(fields, "PD (mm)", _pd, 6);
        AddField(fields, "Klinik notlar", _notlar, 7);

        StitchTemaYonetici.BirincilButonStille(_ai);
        fields.Controls.Add(_ai, 0, 8);
        fields.SetColumnSpan(_ai, 2);

        _oneri.Properties.ReadOnly = true;
        _oneri.Properties.WordWrap = true;
        _oneri.Text = OneriAciklamasi;
        var oneriCerceve = new StitchGirisCercevesi(_oneri, cokSatirli: true, yuzeyRengi: StitchTemaYonetici.TuvalArkaPlan)
        {
            Dock = DockStyle.Fill,
            KoseYaricapi = 10,
            Margin = new Padding(0, 6, 0, 0)
        };
        fields.Controls.Add(oneriCerceve, 0, 9);
        fields.SetColumnSpan(oneriCerceve, 2);

        var listCard = new YuvarlakKartPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 14, 16, 16),
            Margin = Padding.Empty
        };
        content.Controls.Add(listCard, 1, 0);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            WrapContents = false,
            AutoScroll = true
        };
        var yeni = new StitchButon { Text = "Yeni reçete", CausesValidation = false, KoseYaricapi = 10 };
        _sil.CausesValidation = false;
        _sil.Enabled = false;

        foreach (var button in new[] { yeni, _kaydet, _sil })
        {
            button.Size = new Size(118, 36);
            button.Margin = new Padding(0, 0, 8, 0);
            actions.Controls.Add(button);
        }
        StitchTemaYonetici.IkincilButonStille(yeni);
        StitchTemaYonetici.BirincilButonStille(_kaydet);
        StitchTemaYonetici.TehlikeButonStille(_sil);

        _grid.MainView = _view;
        listCard.Controls.Add(StitchTemaYonetici.YuvarlakTabloKapsayiciOlustur(_grid, 11));
        listCard.Controls.Add(actions);

        StitchTemaYonetici.GridStille(_view);
        _view.OptionsBehavior.Editable = false;
        _view.OptionsBehavior.AutoPopulateColumns = false;
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsFind.AlwaysVisible = false;
        _view.RowHeight = 40;

        string[] names =
        {
            nameof(GozRecetesi.ReceteNo),
            $"{nameof(GozRecetesi.Musteri)}.{nameof(Musteri.AdSoyad)}",
            nameof(GozRecetesi.MuayeneTarihi),
            nameof(GozRecetesi.SagSph),
            nameof(GozRecetesi.SolSph),
            nameof(GozRecetesi.DoktorAdi)
        };
        string[] captions = { "Reçete no", "Müşteri", "Muayene", "OD SPH", "OS SPH", "Doktor" };
        for (int i = 0; i < names.Length; i++)
            _view.Columns.AddVisible(names[i], captions[i]);

        var dateColumn = _view.Columns[nameof(GozRecetesi.MuayeneTarihi)];
        dateColumn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dateColumn.DisplayFormat.FormatString = "dd.MM.yyyy";

        foreach (string field in new[] { nameof(GozRecetesi.SagSph), nameof(GozRecetesi.SolSph) })
        {
            var col = _view.Columns[field];
            col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            col.DisplayFormat.FormatString = "0.00";
            col.Width = 78;
            col.MinWidth = 72;
            col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            col.AppearanceHeader.Options.UseTextOptions = true;
        }
        _view.Columns[nameof(GozRecetesi.ReceteNo)].Width = 92;
        _view.Columns[nameof(GozRecetesi.ReceteNo)].MinWidth = 86;
        _view.Columns[$"{nameof(GozRecetesi.Musteri)}.{nameof(Musteri.AdSoyad)}"].Width = 122;
        dateColumn.Width = 92;
        _view.Columns[nameof(GozRecetesi.DoktorAdi)].Width = 114;

        yeni.Click += (_, _) => YeniKayit();
        _kaydet.Click += Kaydet;
        _sil.Click += Sil;
        _ai.Click += AiOneriAl;
        _view.FocusedRowChanged += (_, _) => SecimiYukle();

        // Yeni kayıt modundan aynı satıra dönüldüğünde de seçim yüklenir.
        _view.RowClick += (_, e) =>
        {
            if (_view.IsDataRow(e.RowHandle) &&
                _view.GetRow(e.RowHandle) is GozRecetesi recete &&
                recete.Id != _seciliId)
            {
                SecimiYukle();
            }
        };

        BaseEdit[] inputs =
        {
            _musteri, _receteNo, _doktor, _tarih,
            _sagSph, _sagCyl, _sagAks, _solSph, _solCyl, _solAks, _pd, _notlar
        };
        foreach (var input in inputs)
            input.EditValueChanged += (_, _) => OneriyiGecersizKil();
    }

    // Ortak yuvarlak giriş alanı üretici; tüm kontrollerde keskin dikdörtgen kenar yerine modern çerçeve kullanılır.
    private static void AddField(TableLayoutPanel panel, string caption, Control control, int row)
    {
        panel.Controls.Add(new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
            ForeColor = StitchTemaYonetici.MetinSoluk,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        }, 0, row);

        bool cokSatirli = control is MemoEdit;
        var cerceve = new StitchGirisCercevesi(control, cokSatirli: cokSatirli)
        {
            Dock = DockStyle.Fill,
            KoseYaricapi = 9,
            Margin = new Padding(2, 3, 2, 3)
        };
        panel.Controls.Add(cerceve, 1, row);
    }

    private static void ConfigureSpin(SpinEdit spin, decimal min, decimal max, bool integer)
    {
        spin.Dock = DockStyle.Fill;
        spin.BorderStyle = BorderStyles.NoBorder;
        spin.Properties.MinValue = min;
        spin.Properties.MaxValue = max;
        spin.Properties.IsFloatValue = !integer;
        spin.Properties.Increment = integer ? 1m : 0.25m;
        spin.Properties.Mask.EditMask = integer ? "n0" : "n2";
        spin.Properties.Mask.UseMaskAsDisplayFormat = true;
        spin.Properties.Appearance.Font = new Font("Consolas", 9.8f);
        spin.Properties.Appearance.BackColor = Color.FromArgb(248, 250, 252);
        spin.Properties.Appearance.Options.UseBackColor = true;
        spin.Properties.LookAndFeel.UseDefaultLookAndFeel = true;
        spin.Properties.ButtonsStyle = BorderStyles.NoBorder;
    }

    private void VerileriYukle()
    {
        // Listeleme nesneleri izlenmez; düzenleme yalnızca Kaydet metodunda yapılır.
        var customers = _db.Musteriler.AsNoTracking()
            .OrderBy(x => x.AdSoyad)
            .ToList();

        var records = _db.Receteler.AsNoTracking()
            .Include(x => x.Musteri)
            .OrderByDescending(x => x.MuayeneTarihi)
            .ThenByDescending(x => x.Id)
            .ToList();

        _yukleniyor = true;
        try
        {
            _musteri.Properties.DataSource = customers;
            _grid.DataSource = records;
        }
        finally
        {
            _yukleniyor = false;
        }

        int[] counts =
        {
            records.Count,
            records.Count(x => x.SagSph < 0 || x.SolSph < 0),
            records.Count(x => x.SagSph > 0 || x.SolSph > 0),
            records.Count(x => x.SagCyl != 0 || x.SolCyl != 0)
        };

        for (int i = 0; i < counts.Length; i++)
            _kpi[i].Text = counts[i].ToString("N0");
    }

    private void OneriyiGecersizKil()
    {
        _formSurumu++;
        _oneri.Text = OneriAciklamasi;
    }

    private void YeniKayit()
    {
        _seciliId = 0;
        _musteri.EditValue = null;
        _receteNo.Text = string.Empty;
        _doktor.Text = string.Empty;
        _tarih.DateTime = DateTime.Today;

        foreach (var spin in new[] { _sagSph, _sagCyl, _sagAks, _solSph, _solCyl, _solAks })
            spin.Value = 0;

        _pd.Value = 62;
        _notlar.Text = string.Empty;
        _sil.Enabled = false;
        _kaydet.Text = "Kaydet";
        OneriyiGecersizKil();
    }

    private void SecimiYukle()
    {
        if (_yukleniyor || _view.GetFocusedRow() is not GozRecetesi r)
            return;

        try
        {
            _musteri.EditValue = r.MusteriId;
            _receteNo.Text = r.ReceteNo ?? string.Empty;
            _doktor.Text = r.DoktorAdi ?? string.Empty;
            _tarih.DateTime = r.MuayeneTarihi;
            _sagSph.Value = (decimal)r.SagSph;
            _sagCyl.Value = (decimal)r.SagCyl;
            _sagAks.Value = r.SagAks;
            _solSph.Value = (decimal)r.SolSph;
            _solCyl.Value = (decimal)r.SolCyl;
            _solAks.Value = r.SolAks;
            _pd.Value = (decimal)r.PdMesafesi;
            _notlar.Text = r.Notlar ?? string.Empty;
            _seciliId = r.Id;
            _sil.Enabled = true;
            _kaydet.Text = "Güncelle";
            OneriyiGecersizKil();
        }
        catch (Exception ex)
        {
            YeniKayit();
            Hata(ex);
        }
    }

    private static decimal OlcumOku(SpinEdit spin, string alanAdi, bool tamSayi = false)
    {
        if (spin.EditValue == null || spin.EditValue == DBNull.Value ||
            string.IsNullOrWhiteSpace(spin.Text))
        {
            throw new GecersizVeriException($"{alanAdi} boş bırakılamaz.");
        }

        decimal value = spin.Value;
        if (value < spin.Properties.MinValue || value > spin.Properties.MaxValue)
        {
            throw new GecersizVeriException(
                $"{alanAdi}, {spin.Properties.MinValue} ile {spin.Properties.MaxValue} arasında olmalıdır.");
        }

        if (tamSayi && value != decimal.Truncate(value))
            throw new GecersizVeriException($"{alanAdi} tam sayı olmalıdır.");

        return value;
    }

    // Ekran verileri doğrulanarak bir varlık nesnesine dönüştürülür.
    private GozRecetesi FormdanOku()
    {
        if (!ValidateChildren())
            throw new GecersizVeriException("Lütfen geçersiz alanları düzeltiniz.");

        if (_musteri.EditValue == null || _musteri.EditValue == DBNull.Value ||
            !int.TryParse(_musteri.EditValue.ToString(), out int musteriId) || musteriId <= 0 ||
            string.IsNullOrWhiteSpace(_receteNo.Text) ||
            string.IsNullOrWhiteSpace(_doktor.Text))
        {
            throw new GecersizVeriException(
                "Müşteri, reçete numarası ve doktor zorunludur.");
        }

        if (_tarih.EditValue is not DateTime muayeneTarihi ||
            muayeneTarihi.Date == DateTime.MinValue.Date ||
            muayeneTarihi.Date > DateTime.Today)
        {
            throw new GecersizVeriException(
                "Geçerli, ileri tarihli olmayan bir muayene tarihi seçiniz.");
        }

        return new GozRecetesi
        {
            Id = _seciliId,
            MusteriId = musteriId,
            ReceteNo = _receteNo.Text.Trim(),
            DoktorAdi = _doktor.Text.Trim(),
            MuayeneTarihi = muayeneTarihi.Date,
            SagSph = (double)OlcumOku(_sagSph, "Sağ SPH"),
            SagCyl = (double)OlcumOku(_sagCyl, "Sağ CYL"),
            SagAks = (int)OlcumOku(_sagAks, "Sağ AX", true),
            SolSph = (double)OlcumOku(_solSph, "Sol SPH"),
            SolCyl = (double)OlcumOku(_solCyl, "Sol CYL"),
            SolAks = (int)OlcumOku(_solAks, "Sol AX", true),
            PdMesafesi = (double)OlcumOku(_pd, "PD"),
            Notlar = _notlar.Text.Trim()
        };
    }

    private void Kaydet(object sender, EventArgs e)
    {
        try
        {
            var draft = FormdanOku();

            if (!_db.Musteriler.Any(x => x.Id == draft.MusteriId))
                throw new GecersizVeriException("Seçilen müşteri bulunamadı.");

            if (_db.Receteler.Any(x => x.ReceteNo == draft.ReceteNo && x.Id != draft.Id))
                throw new GecersizVeriException("Bu reçete numarası zaten kayıtlı.");

            bool isNew = draft.Id == 0;
            var entity = isNew
                ? draft
                : _db.Receteler.Find(draft.Id)
                    ?? throw new GecersizVeriException("Kayıt bulunamadı.");

            if (!isNew && entity.MusteriId != draft.MusteriId &&
                _db.Satislar.Any(x => x.GozRecetesiId == draft.Id))
            {
                throw new GecersizVeriException(
                    "Satışta kullanılan reçetenin müşterisi değiştirilemez.");
            }

            var entry = _db.Entry(entity);
            if (!isNew && entry.State != EntityState.Unchanged)
            {
                throw new GecersizVeriException(
                    "Bu reçetede bekleyen başka bir işlem var. Önce o işlemi tamamlayınız.");
            }

            var backup = entry.CurrentValues.Clone();
            try
            {
                if (isNew)
                {
                    entity.OlusturmaTarihi = DateTime.Now;
                    _db.Receteler.Add(entity);
                }
                else
                {
                    draft.OlusturmaTarihi = entity.OlusturmaTarihi;
                    entry.CurrentValues.SetValues(draft);
                }

                _db.SaveChanges();
            }
            catch
            {
                // Başarısız işlem, paylaşılan context içinde bekleyen değişiklik bırakmaz.
                if (isNew)
                {
                    entry.State = EntityState.Detached;
                }
                else
                {
                    entry.CurrentValues.SetValues(backup);
                    entry.State = EntityState.Unchanged;
                }
                throw;
            }

            YeniKayit();
            VerileriYukle();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    private void Sil(object sender, EventArgs e)
    {
        try
        {
            if (_seciliId == 0)
                return;

            if (StitchMesajKutusu.Show(
                    this,
                    "Seçili reçete silinsin mi? Bu işlem geri alınamaz.",
                    "Silme onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            if (_db.Satislar.Any(x => x.GozRecetesiId == _seciliId))
                throw new GecersizVeriException("Satışta kullanılan reçete silinemez.");

            var entity = _db.Receteler.Find(_seciliId)
                ?? throw new GecersizVeriException("Kayıt bulunamadı.");

            var entry = _db.Entry(entity);
            if (entry.State != EntityState.Unchanged)
            {
                throw new GecersizVeriException(
                    "Bu reçetede bekleyen başka bir işlem var. Önce o işlemi tamamlayınız.");
            }

            try
            {
                _db.Receteler.Remove(entity);
                _db.SaveChanges();
            }
            catch
            {
                entry.State = EntityState.Unchanged;
                throw;
            }

            YeniKayit();
            VerileriYukle();
        }
        catch (Exception ex)
        {
            Hata(ex);
        }
    }

    // Form yalnızca servisi çağırır; AI sağlayıcısı ve yedek öneri mantığı serviste kapsüllenir.
    private async void AiOneriAl(object sender, EventArgs e)
    {
        if (_aiCalisiyor)
            return;

        try
        {
            var prescription = FormdanOku();
            var customer = _db.Musteriler.AsNoTracking()
                .FirstOrDefault(x => x.Id == prescription.MusteriId)
                ?? throw new GecersizVeriException("Müşteri bulunamadı.");

            long requestVersion = _formSurumu;
            _aiCalisiyor = true;
            _ai.Enabled = false;
            _ai.Text = "Öneri hazırlanıyor…";
            _oneri.Text = "Optik öneri hazırlanıyor. " + OneriAciklamasi;

            var result = await _aiServis.ReceteyeGoreOneriAlAsync(
                prescription, customer.YuzSekli ?? string.Empty);

            // Bekleme sırasında düzenlenen veya değiştirilen reçeteye eski sonuç yazılmaz.
            if (IsDisposed || Disposing || requestVersion != _formSurumu)
                return;

            _oneri.Text = string.IsNullOrWhiteSpace(result)
                ? "Öneri alınamadı. Lütfen tekrar deneyiniz.\r\n\r\n" + OneriAciklamasi
                : $"Reçete: {prescription.ReceteNo}\r\n{result}\r\n\r\n{OneriAciklamasi}";
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                _oneri.Text = OneriAciklamasi;
                Hata(ex);
            }
        }
        finally
        {
            _aiCalisiyor = false;
            if (!IsDisposed && !Disposing)
            {
                _ai.Enabled = true;
                _ai.Text = "Yapay Zekâ ile optik öneri al";
            }
        }
    }

    private void Hata(Exception ex)
    {
        string mesaj = ex is GecersizVeriException
            ? ex.Message
            : "İşlem tamamlanamadı. Verileri ve bağlantıyı kontrol ederek tekrar deneyiniz.";

        StitchMesajKutusu.Show(
            this,
            mesaj,
            "Reçeteler",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
