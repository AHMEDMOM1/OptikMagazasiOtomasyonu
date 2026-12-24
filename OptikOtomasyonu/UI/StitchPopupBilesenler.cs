using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// ToolStripDropDown tabanlı yuvarlatılmış, gölgesiz modern Google Stitch açılır penceresi.
    /// </summary>
    internal sealed class StitchYuvarlakDropDown : ToolStripDropDown
    {
        public StitchYuvarlakDropDown(Control icerik, int koseYaricapi = 14)
        {
            AutoSize = false;
            DropShadowEnabled = false;
            Margin = Padding.Empty;
            Padding = Padding.Empty;
            BackColor = StitchTemaYonetici.KartBeyaz;
            Size = icerik.Size;

            var host = new ToolStripControlHost(icerik)
            {
                AutoSize = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                Size = icerik.Size
            };
            Items.Add(host);

            void BolgeAyarla()
            {
                if (Width <= 4 || Height <= 4) return;
                using var path = YuvarlakKartPanel.YuvarlakYol(new RectangleF(0, 0, Width, Height), koseYaricapi);
                var eski = Region;
                Region = new Region(path);
                eski?.Dispose();
            }

            SizeChanged += (_, _) => BolgeAyarla();
            Opening += (_, _) => BolgeAyarla();
            BolgeAyarla();
        }
    }

    /// <summary>
    /// DevExpress'in klasik İngilizce takvim penceresi yerine tamamen Türkçe, yuvarlatılmış,
    /// Google Stitch Optical Teal renk paletli modern tarih seçici.
    /// </summary>
    public sealed class StitchDateEdit : DateEdit
    {
        private StitchYuvarlakDropDown _dropDown;
        internal ToolStripDropDown AcikDropDown => _dropDown;

        public StitchDateEdit()
        {
            Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.False;
            Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            Properties.LookAndFeel.UseDefaultLookAndFeel = true;
            Properties.ButtonsStyle = BorderStyles.NoBorder;
            BorderStyle = BorderStyles.NoBorder;
            QueryPopUp += OnQueryPopUp;
        }

        private void OnQueryPopUp(object sender, CancelEventArgs e)
        {
            e.Cancel = true;
            TakvimiAc();
        }

        public void TakvimiAc()
        {
            _dropDown?.Close();
            DateTime baslangic = EditValue is DateTime dt && dt > DateTime.MinValue.AddDays(1)
                ? dt.Date
                : DateTime.Today;

            var panel = new StitchTakvimPaneli(baslangic, secilen =>
            {
                DateTime = secilen;
                EditValue = secilen;
                _dropDown?.Close();
            }, () =>
            {
                EditValue = null;
                _dropDown?.Close();
            });

            _dropDown = new StitchYuvarlakDropDown(panel, 14);
            Control anchor = Parent is StitchGirisCercevesi ? Parent : this;
            _dropDown.Show(anchor, new Point(0, anchor.Height + 6));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dropDown?.Dispose();
                _dropDown = null;
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Anti-aliased GDI+ ile çizilen %100 Türkçe, pazartesi başlangıçlı modern Stitch takvim paneli.
    /// </summary>
    public sealed class StitchTakvimPaneli : Panel
    {
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly string[] GunAdlari = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };

        private readonly DateTime _seciliTarih;
        private readonly Action<DateTime> _tarihSecildi;
        private readonly Action _temizlendi;

        private DateTime _gorunenAy;
        private DateTime? _hoverTarih;
        private int _hoverButon; // 0=yok, 1=prev, 2=next, 3=bugun, 4=temizle

        private RectangleF _prevRect;
        private RectangleF _nextRect;
        private RectangleF _bugunRect;
        private RectangleF _temizleRect;
        private readonly List<(RectangleF Rect, DateTime Tarih)> _gunKutulari = new();

        public StitchTakvimPaneli(DateTime seciliTarih, Action<DateTime> tarihSecildi, Action temizlendi)
        {
            _seciliTarih = seciliTarih.Date;
            _gorunenAy = new DateTime(_seciliTarih.Year, _seciliTarih.Month, 1);
            _tarihSecildi = tarihSecildi;
            _temizlendi = temizlendi;

            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);
            Size = new Size(312, 360);
            BackColor = StitchTemaYonetici.KartBeyaz;
            Cursor = Cursors.Hand;
            Hesapla();
        }

        private void Hesapla()
        {
            _prevRect = new RectangleF(16, 48, 30, 30);
            _nextRect = new RectangleF(Width - 46, 48, 30, 30);
            _bugunRect = new RectangleF(16, Height - 48, 134, 34);
            _temizleRect = new RectangleF(Width - 150, Height - 48, 134, 34);

            _gunKutulari.Clear();
            DateTime ilk = new(_gorunenAy.Year, _gorunenAy.Month, 1);
            int offset = ((int)ilk.DayOfWeek + 6) % 7; // Pazartesi = 0
            DateTime baslangic = ilk.AddDays(-offset);

            float gridLeft = 16;
            float cellW = (Width - 32f) / 7f;
            float startY = 114;
            float cellH = 32;

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    DateTime d = baslangic.AddDays(row * 7 + col);
                    var r = new RectangleF(gridLeft + col * cellW + 2, startY + row * cellH + 1, cellW - 4, cellH - 2);
                    _gunKutulari.Add((r, d));
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            DateTime? yeniGun = null;
            int yeniBtn = 0;

            if (_prevRect.Contains(e.Location)) yeniBtn = 1;
            else if (_nextRect.Contains(e.Location)) yeniBtn = 2;
            else if (_bugunRect.Contains(e.Location)) yeniBtn = 3;
            else if (_temizleRect.Contains(e.Location)) yeniBtn = 4;
            else
            {
                foreach (var (rect, tarih) in _gunKutulari)
                {
                    if (rect.Contains(e.Location))
                    {
                        yeniGun = tarih;
                        break;
                    }
                }
            }

            if (yeniGun != _hoverTarih || yeniBtn != _hoverButon)
            {
                _hoverTarih = yeniGun;
                _hoverButon = yeniBtn;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverTarih = null;
            _hoverButon = 0;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            if (_prevRect.Contains(e.Location))
            {
                _gorunenAy = _gorunenAy.AddMonths(-1);
                Hesapla();
                Invalidate();
                return;
            }
            if (_nextRect.Contains(e.Location))
            {
                _gorunenAy = _gorunenAy.AddMonths(1);
                Hesapla();
                Invalidate();
                return;
            }
            if (_bugunRect.Contains(e.Location))
            {
                _tarihSecildi?.Invoke(DateTime.Today);
                return;
            }
            if (_temizleRect.Contains(e.Location))
            {
                _temizlendi?.Invoke();
                return;
            }

            foreach (var (rect, tarih) in _gunKutulari)
            {
                if (rect.Contains(e.Location))
                {
                    _tarihSecildi?.Invoke(tarih);
                    return;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(StitchTemaYonetici.KartBeyaz);

            var disRect = new RectangleF(0.6f, 0.6f, Width - 1.2f, Height - 1.2f);
            using (var borderPath = YuvarlakKartPanel.YuvarlakYol(disRect, 14))
            using (var fill = new SolidBrush(StitchTemaYonetici.KartBeyaz))
            using (var pen = new Pen(StitchTemaYonetici.KenarlikGri, 1.1f))
            {
                g.FillPath(fill, borderPath);
                g.DrawPath(pen, borderPath);
            }

            // Üst seçili tam tarih (Türkçe)
            string tamTarih = _seciliTarih.ToString("d MMMM yyyy, dddd", Tr);
            using (var ustFont = new Font("Segoe UI", 9.2F, FontStyle.Bold))
                TextRenderer.DrawText(g, tamTarih, ustFont, new Rectangle(16, 13, Width - 32, 24),
                    StitchTemaYonetici.OptikTurkuaz, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // Ay değiştirme okları + Ay/Yıl başlığı
            CizOkButon(g, _prevRect, true, _hoverButon == 1);
            CizOkButon(g, _nextRect, false, _hoverButon == 2);

            string ayBaslik = _gorunenAy.ToString("MMMM yyyy", Tr);
            ayBaslik = char.ToUpper(ayBaslik[0], Tr) + ayBaslik.Substring(1);
            using (var ayFont = new Font("Segoe UI", 11F, FontStyle.Bold))
                TextRenderer.DrawText(g, ayBaslik, ayFont, new Rectangle(48, 46, Width - 96, 34),
                    StitchTemaYonetici.MetinKoyu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // Haftanın günleri (Pazartesi başlangıçlı, Türkçe)
            float cellW = (Width - 32f) / 7f;
            using (var gunBaslikFont = new Font("Segoe UI", 8.2F, FontStyle.Bold))
            {
                for (int col = 0; col < 7; col++)
                {
                    var r = new Rectangle((int)(16 + col * cellW), 86, (int)cellW, 24);
                    Color c = col >= 5 ? StitchTemaYonetici.OptikTurkuaz : StitchTemaYonetici.MetinSoluk;
                    TextRenderer.DrawText(g, GunAdlari[col], gunBaslikFont, r, c,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }

            // İnce ayırıcı çizgi
            using (var sep = new Pen(Color.FromArgb(241, 245, 249)))
                g.DrawLine(sep, 16, 111, Width - 16, 111);

            // Gün hücreleri
            using (var dayFont = new Font("Segoe UI", 9.2F, FontStyle.Regular))
            using (var dayBold = new Font("Segoe UI", 9.2F, FontStyle.Bold))
            {
                foreach (var (rect, tarih) in _gunKutulari)
                {
                    bool buAy = tarih.Month == _gorunenAy.Month && tarih.Year == _gorunenAy.Year;
                    bool secili = tarih == _seciliTarih;
                    bool bugun = tarih == DateTime.Today;
                    bool hover = _hoverTarih == tarih;
                    bool haftaSonu = tarih.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

                    if (secili)
                    {
                        using var p = YuvarlakKartPanel.YuvarlakYol(rect, 9);
                        using var b = new SolidBrush(StitchTemaYonetici.OptikTurkuaz);
                        g.FillPath(b, p);
                    }
                    else if (bugun)
                    {
                        using var p = YuvarlakKartPanel.YuvarlakYol(rect, 9);
                        using var b = new SolidBrush(StitchTemaYonetici.TurkuazYumusakBg);
                        using var pen = new Pen(StitchTemaYonetici.OptikTurkuaz, 1.1f);
                        g.FillPath(b, p);
                        g.DrawPath(pen, p);
                    }
                    else if (hover)
                    {
                        using var p = YuvarlakKartPanel.YuvarlakYol(rect, 9);
                        using var b = new SolidBrush(Color.FromArgb(241, 245, 249));
                        g.FillPath(b, p);
                    }

                    Color fg = secili
                        ? Color.White
                        : !buAy
                            ? Color.FromArgb(203, 213, 225)
                            : bugun
                                ? StitchTemaYonetici.TurkuazKoyu
                                : haftaSonu
                                    ? Color.FromArgb(15, 118, 110)
                                    : StitchTemaYonetici.MetinKoyu;

                    TextRenderer.DrawText(
                        g,
                        tarih.Day.ToString(Tr),
                        secili || bugun ? dayBold : dayFont,
                        Rectangle.Round(rect),
                        fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }

            // Alt aksiyon butonları (Bugün + Temizle — modern yuvarlatılmış kapsüller)
            using (var sep = new Pen(Color.FromArgb(241, 245, 249)))
                g.DrawLine(sep, 16, Height - 58, Width - 16, Height - 58);

            CizAltButon(g, _bugunRect, "Bugün",
                _hoverButon == 3 ? Color.FromArgb(204, 251, 241) : StitchTemaYonetici.TurkuazYumusakBg,
                Color.FromArgb(153, 246, 228),
                StitchTemaYonetici.TurkuazKoyu);

            CizAltButon(g, _temizleRect, "Temizle",
                _hoverButon == 4 ? Color.FromArgb(241, 245, 249) : StitchTemaYonetici.KartBeyaz,
                StitchTemaYonetici.KenarlikGri,
                StitchTemaYonetici.MetinSoluk);
        }

        private static void CizOkButon(Graphics g, RectangleF r, bool sola, bool hover)
        {
            using (var p = YuvarlakKartPanel.YuvarlakYol(r, 8))
            using (var b = new SolidBrush(hover ? Color.FromArgb(241, 245, 249) : Color.FromArgb(248, 250, 252)))
                g.FillPath(b, p);

            float cx = r.X + r.Width / 2f;
            float cy = r.Y + r.Height / 2f;
            using var pen = new Pen(hover ? StitchTemaYonetici.OptikTurkuaz : StitchTemaYonetici.MetinSoluk, 1.8f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            if (sola)
                g.DrawLines(pen, new[] { new PointF(cx + 2.5f, cy - 5), new PointF(cx - 2.5f, cy), new PointF(cx + 2.5f, cy + 5) });
            else
                g.DrawLines(pen, new[] { new PointF(cx - 2.5f, cy - 5), new PointF(cx + 2.5f, cy), new PointF(cx - 2.5f, cy + 5) });
        }

        private static void CizAltButon(Graphics g, RectangleF r, string metin, Color bg, Color border, Color fg)
        {
            using var p = YuvarlakKartPanel.YuvarlakYol(r, 9);
            using var b = new SolidBrush(bg);
            using var pen = new Pen(border, 1f);
            g.FillPath(b, p);
            g.DrawPath(pen, p);
            using var f = new Font("Segoe UI", 9F, FontStyle.Bold);
            TextRenderer.DrawText(g, metin, f, Rectangle.Round(r), fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>
    /// LookUpEdit ve ComboBoxEdit için ortak modern yuvarlatılmış seçim listesi elemanı.
    /// </summary>
    internal sealed record StitchSecimOgesi(object Deger, string Baslik, string AltBaslik = null);

    /// <summary>
    /// DevExpress'in klasik gri kenarlı açılır listesini tamamen modern yuvarlatılmış karta dönüştürür.
    /// </summary>
    internal sealed class StitchSecimListesiPaneli : Panel
    {
        private readonly List<StitchSecimOgesi> _tumOgeler;
        private readonly object _seciliDeger;
        private readonly Action<StitchSecimOgesi> _secildi;
        private readonly StitchAramaKutusu _arama;
        private readonly Panel _listeAlan;
        private readonly List<StitchSecimOgesi> _gorunen = new();

        public StitchSecimListesiPaneli(
            List<StitchSecimOgesi> ogeler,
            object seciliDeger,
            int genislik,
            Action<StitchSecimOgesi> secildi)
        {
            _tumOgeler = ogeler ?? new List<StitchSecimOgesi>();
            _seciliDeger = seciliDeger;
            _secildi = secildi;

            bool aramaGoster = _tumOgeler.Count > 4;
            int itemH = _tumOgeler.Any(x => !string.IsNullOrWhiteSpace(x.AltBaslik)) ? 48 : 38;
            int maxGorunen = 6;
            int listH = Math.Max(52, Math.Min(maxGorunen, Math.Max(1, _tumOgeler.Count)) * itemH + 12);
            int totalH = listH + (aramaGoster ? 52 : 0) + 4;

            Size = new Size(Math.Max(210, genislik), totalH);
            BackColor = StitchTemaYonetici.KartBeyaz;
            Padding = new Padding(8, aramaGoster ? 8 : 6, 8, 6);

            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = _tumOgeler.Count > maxGorunen,
                BackColor = StitchTemaYonetici.KartBeyaz,
                Padding = new Padding(0, 2, 0, 2),
                Margin = Padding.Empty
            };
            _listeAlan = scroll;
            Controls.Add(scroll);

            if (aramaGoster)
            {
                var aramaSarici = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 46,
                    BackColor = StitchTemaYonetici.KartBeyaz,
                    Padding = new Padding(0, 0, 0, 8)
                };
                _arama = new StitchAramaKutusu
                {
                    Dock = DockStyle.Fill,
                    KoseYaricapi = 10,
                    PlaceholderText = "Listede ara..."
                };
                _arama.AramaDegisti += (_, _) => YenidenDoldur(itemH);
                aramaSarici.Controls.Add(_arama);
                Controls.Add(aramaSarici);
            }

            YenidenDoldur(itemH);
            Resize += (_, _) => GenislikleriGuncelle();
        }

        private void GenislikleriGuncelle()
        {
            // DockStyle.Top satırları istemci genişliğine otomatik uyar; yatay kaydırma çubuğu oluşmaz.
        }

        private void YenidenDoldur(int itemH)
        {
            string q = _arama?.Text?.Trim() ?? string.Empty;
            _gorunen.Clear();
            _gorunen.AddRange(_tumOgeler.Where(x =>
                string.IsNullOrEmpty(q)
                || (x.Baslik ?? string.Empty).Contains(q, StringComparison.CurrentCultureIgnoreCase)
                || (x.AltBaslik ?? string.Empty).Contains(q, StringComparison.CurrentCultureIgnoreCase)));

            _listeAlan.SuspendLayout();
            try
            {
                _listeAlan.Controls.Clear();
                if (_gorunen.Count == 0)
                {
                    _listeAlan.Controls.Add(new Label
                    {
                        Text = "Kayıt bulunamadı",
                        Dock = DockStyle.Top,
                        Height = 40,
                        Font = new Font("Segoe UI", 9.2F, FontStyle.Italic),
                        ForeColor = StitchTemaYonetici.MetinSoluk,
                        TextAlign = ContentAlignment.MiddleCenter
                    });
                    return;
                }

                // DockStyle.Top ters Z-sırasıyla yerleşir; son elemandan ilk elemana ekleyerek sırayı koruyoruz.
                int sagPay = _gorunen.Count > 6 ? 4 : 0;
                for (int i = _gorunen.Count - 1; i >= 0; i--)
                {
                    var oge = _gorunen[i];
                    bool secili = Equals(oge.Deger, _seciliDeger);
                    var satir = new StitchSecimSatiri(oge, secili, itemH)
                    {
                        Dock = DockStyle.Top,
                        Margin = Padding.Empty,
                        SagBosluk = sagPay
                    };
                    satir.Click += (_, _) => _secildi?.Invoke(oge);
                    _listeAlan.Controls.Add(satir);
                }
                _listeAlan.AutoScroll = _gorunen.Count > 6;
            }
            finally
            {
                _listeAlan.ResumeLayout(true);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(StitchTemaYonetici.KartBeyaz);
            var rect = new RectangleF(0.6f, 0.6f, Width - 1.2f, Height - 1.2f);
            using var path = YuvarlakKartPanel.YuvarlakYol(rect, 14);
            using var pen = new Pen(StitchTemaYonetici.KenarlikGri, 1.1f);
            g.DrawPath(pen, path);
        }

        private sealed class StitchSecimSatiri : Control
        {
            private readonly StitchSecimOgesi _oge;
            private readonly bool _secili;
            private bool _hover;
            public int SagBosluk { get; set; }

            public StitchSecimSatiri(StitchSecimOgesi oge, bool secili, int height)
            {
                _oge = oge;
                _secili = secili;
                Height = height;
                Cursor = Cursors.Hand;
                SetStyle(
                    ControlStyles.UserPaint
                    | ControlStyles.AllPaintingInWmPaint
                    | ControlStyles.OptimizedDoubleBuffer
                    | ControlStyles.ResizeRedraw,
                    true);
            }

            protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(StitchTemaYonetici.KartBeyaz);

                if (_secili || _hover)
                {
                    var r = new RectangleF(1, 1, Math.Max(10, Width - 2 - SagBosluk), Height - 2);
                    using var p = YuvarlakKartPanel.YuvarlakYol(r, 9);
                    using var b = new SolidBrush(_secili ? Color.FromArgb(224, 242, 241) : Color.FromArgb(241, 245, 249));
                    g.FillPath(b, p);
                }

                int sagBosluk = (_secili ? 32 : 12) + SagBosluk;
                bool ikili = !string.IsNullOrWhiteSpace(_oge.AltBaslik);
                using var titleFont = new Font("Segoe UI", 9.3F, _secili ? FontStyle.Bold : FontStyle.Regular);
                Color titleColor = _secili ? StitchTemaYonetici.TurkuazKoyu : StitchTemaYonetici.MetinKoyu;

                if (ikili)
                {
                    TextRenderer.DrawText(g, _oge.Baslik ?? string.Empty, titleFont,
                        new Rectangle(12, 5, Math.Max(20, Width - 12 - sagBosluk), 20), titleColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                    using var subFont = new Font("Segoe UI", 8.1F);
                    TextRenderer.DrawText(g, _oge.AltBaslik, subFont,
                        new Rectangle(12, 25, Math.Max(20, Width - 12 - sagBosluk), 17), StitchTemaYonetici.MetinSoluk,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
                else
                {
                    TextRenderer.DrawText(g, _oge.Baslik ?? string.Empty, titleFont,
                        new Rectangle(12, 0, Math.Max(20, Width - 12 - sagBosluk), Height), titleColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }

                if (_secili)
                {
                    float cx = Width - 20f - SagBosluk;
                    float cy = Height / 2f;
                    using var pen = new Pen(StitchTemaYonetici.OptikTurkuaz, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                    g.DrawLines(pen, new[] { new PointF(cx - 5, cy), new PointF(cx - 1.5f, cy + 4), new PointF(cx + 5, cy - 4) });
                }
            }
        }
    }

    /// <summary>
    /// Modern yuvarlatılmış açılır listeye sahip Google Stitch LookUpEdit kontrolü.
    /// Tüm DevExpress LookUpEdit API'si ve unit test uyumluluğu korunur.
    /// </summary>
    public sealed class StitchLookUpEdit : LookUpEdit
    {
        private StitchYuvarlakDropDown _dropDown;
        internal ToolStripDropDown AcikDropDown => _dropDown;

        public StitchLookUpEdit()
        {
            BorderStyle = BorderStyles.NoBorder;
            Properties.ButtonsStyle = BorderStyles.NoBorder;
            Properties.LookAndFeel.UseDefaultLookAndFeel = true;
            QueryPopUp += OnQueryPopUp;
        }

        private void OnQueryPopUp(object sender, CancelEventArgs e)
        {
            e.Cancel = true;
            ListeyiAc();
        }

        public void ListeyiAc()
        {
            _dropDown?.Close();
            var ogeler = OgeleriCikar();
            Control anchor = Parent is StitchGirisCercevesi ? Parent : this;

            var panel = new StitchSecimListesiPaneli(ogeler, EditValue, Math.Max(anchor.Width, 260), secilen =>
            {
                EditValue = secilen.Deger;
                _dropDown?.Close();
            });

            _dropDown = new StitchYuvarlakDropDown(panel, 14);
            int offsetX = Math.Min(0, anchor.Width - panel.Width);
            _dropDown.Show(anchor, new Point(offsetX, anchor.Height + 6));
        }

        private List<StitchSecimOgesi> OgeleriCikar()
        {
            var sonuc = new List<StitchSecimOgesi>();
            if (Properties.DataSource is not IEnumerable kaynak) return sonuc;

            string displayProp = Properties.DisplayMember;
            string valueProp = Properties.ValueMember;
            string subProp = Properties.Columns.Count > 1
                ? Properties.Columns.Cast<LookUpColumnInfo>().Select(c => c.FieldName).FirstOrDefault(f => f != displayProp && f != valueProp)
                : null;

            foreach (var item in kaynak)
            {
                if (item == null) continue;
                object val = DegerOku(item, valueProp) ?? item;
                string title = DegerOku(item, displayProp)?.ToString() ?? item.ToString();
                string sub = !string.IsNullOrEmpty(subProp) ? DegerOku(item, subProp)?.ToString() : null;
                sonuc.Add(new StitchSecimOgesi(val, title, sub));
            }
            return sonuc;
        }

        private static object DegerOku(object obj, string yol)
        {
            if (obj == null || string.IsNullOrWhiteSpace(yol)) return null;
            object cur = obj;
            foreach (var parca in yol.Split('.'))
            {
                if (cur == null) return null;
                var prop = cur.GetType().GetProperty(parca, BindingFlags.Public | BindingFlags.Instance);
                if (prop == null) return null;
                cur = prop.GetValue(cur);
            }
            return cur;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dropDown?.Dispose();
                _dropDown = null;
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Modern yuvarlatılmış açılır listeye sahip Google Stitch ComboBoxEdit kontrolü.
    /// </summary>
    public sealed class StitchComboBoxEdit : ComboBoxEdit
    {
        private StitchYuvarlakDropDown _dropDown;
        internal ToolStripDropDown AcikDropDown => _dropDown;

        public StitchComboBoxEdit()
        {
            BorderStyle = BorderStyles.NoBorder;
            Properties.ButtonsStyle = BorderStyles.NoBorder;
            Properties.LookAndFeel.UseDefaultLookAndFeel = true;
            QueryPopUp += OnQueryPopUp;
        }

        private void OnQueryPopUp(object sender, CancelEventArgs e)
        {
            e.Cancel = true;
            ListeyiAc();
        }

        public void ListeyiAc()
        {
            _dropDown?.Close();
            var ogeler = Properties.Items.Cast<object>()
                .Select(item => new StitchSecimOgesi(item, item?.ToString() ?? string.Empty))
                .ToList();

            Control anchor = Parent is StitchGirisCercevesi ? Parent : this;
            var panel = new StitchSecimListesiPaneli(ogeler, EditValue, Math.Max(anchor.Width, 210), secilen =>
            {
                EditValue = secilen.Deger;
                _dropDown?.Close();
            });

            _dropDown = new StitchYuvarlakDropDown(panel, 14);
            int offsetX = Math.Min(0, anchor.Width - panel.Width);
            _dropDown.Show(anchor, new Point(offsetX, anchor.Height + 6));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dropDown?.Dispose();
                _dropDown = null;
            }
            base.Dispose(disposing);
        }
    }
}
