using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// Google Stitch tasarım sistemindeki yuvarlatılmış, hafif gölgeli beyaz kart yüzeyi.
    /// </summary>
    public sealed class YuvarlakKartPanel : Panel
    {
        public int KoseYaricapi { get; set; } = 14;
        public Color YuzeyRengi { get; set; } = StitchTemaYonetici.KartBeyaz;
        public Color KenarlikRengi { get; set; } = StitchTemaYonetici.KenarlikGri;
        public bool GolgeGoster { get; set; } = true;

        public YuvarlakKartPanel()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int shadow = GolgeGoster ? 2 : 0;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f - shadow, Height - 1.5f - shadow);
            if (rect.Width <= 4 || rect.Height <= 4) return;

            if (GolgeGoster)
            {
                var shadowRect = new RectangleF(rect.X, rect.Y + 2f, rect.Width, rect.Height);
                using var shadowPath = YuvarlakYol(shadowRect, KoseYaricapi);
                using var shadowBrush = new SolidBrush(Color.FromArgb(14, 15, 23, 42));
                g.FillPath(shadowBrush, shadowPath);
            }

            using var path = YuvarlakYol(rect, KoseYaricapi);
            using var fillBrush = new SolidBrush(YuzeyRengi);
            using var borderPen = new Pen(KenarlikRengi, 1f);
            g.FillPath(fillBrush, path);
            g.DrawPath(borderPen, path);
        }

        public static GraphicsPath YuvarlakYol(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            var path = new GraphicsPath();
            if (d <= 0.5f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Üst ebeveyn kontrolün gerçek arka plan rengini bulur; yuvarlak köşeler kusursuz kaynaşır.
        /// </summary>
        public static Color EbeveynYuzeyRengiBul(Control control)
        {
            Control cur = control?.Parent;
            while (cur != null)
            {
                if (cur is YuvarlakKartPanel kart && kart.YuzeyRengi.A == 255)
                    return kart.YuzeyRengi;
                if (cur.BackColor != Color.Transparent && cur.BackColor.A == 255)
                    return cur.BackColor;
                cur = cur.Parent;
            }
            return StitchTemaYonetici.TuvalArkaPlan;
        }
    }

    /// <summary>
    /// SimpleButton tabanlı, anti-aliased yuvarlatılmış köşeli modern Google Stitch butonu.
    /// DevExpress SimpleButton test ve olay uyumluluğunu %100 korur; keskin kenar ve odak kutusu üretmez.
    /// </summary>
    public class StitchButon : SimpleButton
    {
        private bool _uzerinde;
        private bool _basili;

        public int KoseYaricapi { get; set; } = 10;
        public bool TamYuvarlak { get; set; }
        public bool KenarlikGoster { get; set; } = true;
        public Color NormalArkaPlan { get; set; } = StitchTemaYonetici.KartBeyaz;
        public Color HoverArkaPlan { get; set; } = Color.FromArgb(241, 245, 249);
        public Color BasiliArkaPlan { get; set; } = Color.FromArgb(226, 232, 240);
        public Color KenarlikRengi { get; set; } = StitchTemaYonetici.KenarlikGri;
        public Color HoverKenarlikRengi { get; set; } = Color.FromArgb(203, 213, 225);
        public Color YaziRengi { get; set; } = StitchTemaYonetici.MetinKoyu;
        public Color HoverYaziRengi { get; set; } = StitchTemaYonetici.MetinKoyu;
        public ContentAlignment MetinHizalama { get; set; } = ContentAlignment.MiddleCenter;
        public int YatayBosluk { get; set; } = 14;
        public StitchIkonTuru? VektorIkon { get; set; }

        public StitchButon()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);
            Cursor = Cursors.Hand;
            ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            LookAndFeel.UseDefaultLookAndFeel = false;
            LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        protected override bool ShowFocusCues => false;

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Titremeyi önlemek ve köşeleri pürüzsüz çizmek için tüm çizim OnPaint içinde yapılır.
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _uzerinde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _uzerinde = false;
            _basili = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _basili = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _basili = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(YuvarlakKartPanel.EbeveynYuzeyRengiBul(this));

            var rect = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 4 || rect.Height <= 4) return;

            float radius = TamYuvarlak ? rect.Height / 2f : Math.Min(KoseYaricapi, rect.Height / 2f);

            Color fill = !Enabled
                ? Color.FromArgb(241, 245, 249)
                : _basili ? BasiliArkaPlan : (_uzerinde ? HoverArkaPlan : NormalArkaPlan);

            Color border = !Enabled
                ? Color.FromArgb(226, 232, 240)
                : (_uzerinde ? HoverKenarlikRengi : KenarlikRengi);

            Color fg = !Enabled
                ? Color.FromArgb(148, 163, 184)
                : (_uzerinde ? HoverYaziRengi : YaziRengi);

            using var path = YuvarlakKartPanel.YuvarlakYol(rect, radius);
            using var fillBrush = new SolidBrush(fill);
            g.FillPath(fillBrush, path);

            if (KenarlikGoster)
            {
                using var borderPen = new Pen(border, 1.05f);
                g.DrawPath(borderPen, path);
            }

            if (VektorIkon.HasValue)
            {
                YuvarlakIkonKutu.CizIkon(g, VektorIkon.Value, Width / 2f, Height / 2f, fg);
                return;
            }

            var textRect = new Rectangle(
                YatayBosluk,
                0,
                Math.Max(0, Width - YatayBosluk * 2),
                Height);

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            if (MetinHizalama == ContentAlignment.MiddleLeft || MetinHizalama == ContentAlignment.TopLeft || MetinHizalama == ContentAlignment.BottomLeft)
                flags |= TextFormatFlags.Left;
            else if (MetinHizalama == ContentAlignment.MiddleRight)
                flags |= TextFormatFlags.Right;
            else
                flags |= TextFormatFlags.HorizontalCenter;

            TextRenderer.DrawText(g, Text ?? string.Empty, Font, textRect, fg, flags);
        }
    }

    /// <summary>
    /// İç içe beyaz dikdörtgen olmadan, büyüteç ikonlu kusursuz yuvarlatılmış arama çubuğu.
    /// </summary>
    public sealed class StitchAramaKutusu : Panel
    {
        private readonly TextBox _input;
        private bool _odakta;
        private Color _kutuRengi = Color.FromArgb(245, 247, 250);
        private Color _normalKenarlik = Color.FromArgb(226, 232, 240);
        private Color _odakKenarlik = StitchTemaYonetici.OptikTurkuaz;

        public int KoseYaricapi { get; set; } = 12;

        public override string Text
        {
            get => _input.Text;
            set => _input.Text = value ?? string.Empty;
        }

        public string PlaceholderText
        {
            get => _input.PlaceholderText;
            set => _input.PlaceholderText = value ?? string.Empty;
        }

        public event EventHandler AramaDegisti;

        public StitchAramaKutusu()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);
            Height = 40;
            BackColor = Color.Transparent;

            _input = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = _kutuRengi,
                ForeColor = StitchTemaYonetici.MetinKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            _input.TextChanged += (_, e) => AramaDegisti?.Invoke(this, e);
            _input.GotFocus += (_, _) => { _odakta = true; Invalidate(); };
            _input.LostFocus += (_, _) => { _odakta = false; Invalidate(); };
            Controls.Add(_input);

            Cursor = Cursors.IBeam;
            Click += (_, _) => _input.Focus();
            Resize += (_, _) => Konumlandir();
            Konumlandir();
        }

        public void Temizle() => _input.Text = string.Empty;

        public void Odaklan() => _input.Focus();

        private void Konumlandir()
        {
            int left = 38;
            int right = 14;
            int inputHeight = Math.Max(18, _input.PreferredHeight);
            _input.Location = new Point(left, Math.Max(0, (Height - inputHeight) / 2));
            _input.Width = Math.Max(40, Width - left - right);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Titremesiz çizim OnPaint içinde yapılır.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(YuvarlakKartPanel.EbeveynYuzeyRengiBul(this));

            var rect = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 4 || rect.Height <= 4) return;

            float radius = Math.Min(KoseYaricapi, rect.Height / 2f);
            using var path = YuvarlakKartPanel.YuvarlakYol(rect, radius);
            using var fill = new SolidBrush(_kutuRengi);
            using var pen = new Pen(_odakta ? _odakKenarlik : _normalKenarlik, _odakta ? 1.4f : 1f);
            g.FillPath(fill, path);
            g.DrawPath(pen, path);

            // Temiz vektör büyüteç ikonu (emoji yok, keskin kutu yok)
            YuvarlakIkonKutu.CizIkon(g, StitchIkonTuru.Arama, 21f, Height / 2f,
                _odakta ? StitchTemaYonetici.OptikTurkuaz : Color.FromArgb(148, 163, 184));
        }
    }

    /// <summary>
    /// Stitch tarzı tam yuvarlatılmış kompakt rozet (pill badge).
    /// </summary>
    public sealed class YuvarlakRozet : Control
    {
        public Color ArkaPlanRengi { get; set; } = StitchTemaYonetici.YesilTamamBg;
        public Color YaziRengi { get; set; } = StitchTemaYonetici.YesilTamamYazi;
        public int KoseYaricapi { get; set; } = 11;

        public YuvarlakRozet()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            Height = 24;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            using var g = CreateGraphics();
            var sz = TextRenderer.MeasureText(g, Text ?? string.Empty, Font);
            Width = Math.Max(54, sz.Width + 18);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 2 || rect.Height <= 2) return;

            using var path = YuvarlakKartPanel.YuvarlakYol(rect, Math.Min(KoseYaricapi, rect.Height / 2f));
            using var brush = new SolidBrush(ArkaPlanRengi);
            g.FillPath(brush, path);

            TextRenderer.DrawText(
                g,
                Text ?? string.Empty,
                Font,
                ClientRectangle,
                YaziRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    public enum StitchIkonTuru
    {
        Kasa,
        Gozluk,
        Musteriler,
        Uyari,
        Logo,
        Arama,
        Yenile
    }

    /// <summary>
    /// Stitch KPI ve marka alanları için yuvarlatılmış pastel ikon kutusu.
    /// </summary>
    public sealed class YuvarlakIkonKutu : Control
    {
        public StitchIkonTuru IkonTuru { get; set; } = StitchIkonTuru.Gozluk;
        public Color KutuRengi { get; set; } = Color.FromArgb(204, 251, 241);
        public Color IkonRengi { get; set; } = StitchTemaYonetici.OptikTurkuaz;
        public int KoseYaricapi { get; set; } = 10;

        public YuvarlakIkonKutu()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            Size = new Size(38, 38);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using var path = YuvarlakKartPanel.YuvarlakYol(rect, KoseYaricapi);
            using var bg = new SolidBrush(KutuRengi);
            g.FillPath(bg, path);

            CizIkon(g, IkonTuru, Width / 2f, Height / 2f, IkonRengi);
        }

        public static void CizIkon(Graphics g, StitchIkonTuru tur, float cx, float cy, Color renk)
        {
            using var pen = new Pen(renk, 1.85f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            switch (tur)
            {
                case StitchIkonTuru.Kasa:
                    g.DrawRectangle(pen, cx - 9, cy - 6, 18, 12);
                    g.DrawEllipse(pen, cx - 3, cy - 3, 6, 6);
                    break;
                case StitchIkonTuru.Gozluk:
                    g.DrawEllipse(pen, cx - 10, cy - 4, 8, 8);
                    g.DrawEllipse(pen, cx + 2, cy - 4, 8, 8);
                    g.DrawLine(pen, cx - 2, cy, cx + 2, cy);
                    break;
                case StitchIkonTuru.Musteriler:
                    g.DrawEllipse(pen, cx - 6, cy - 8, 7, 7);
                    g.DrawArc(pen, cx - 10, cy + 1, 15, 10, 180, 180);
                    g.DrawEllipse(pen, cx + 2, cy - 6, 5, 5);
                    break;
                case StitchIkonTuru.Uyari:
                    var tri = new[]
                    {
                        new PointF(cx, cy - 8),
                        new PointF(cx + 9, cy + 7),
                        new PointF(cx - 9, cy + 7)
                    };
                    g.DrawPolygon(pen, tri);
                    g.DrawLine(pen, cx, cy - 3, cx, cy + 2);
                    using (var dot = new SolidBrush(renk))
                        g.FillEllipse(dot, cx - 1.2f, cy + 4f, 2.4f, 2.4f);
                    break;
                case StitchIkonTuru.Logo:
                    g.DrawArc(pen, cx - 10, cy - 7, 20, 14, 180, 180);
                    g.DrawArc(pen, cx - 10, cy - 7, 20, 14, 0, 180);
                    g.DrawEllipse(pen, cx - 3.5f, cy - 3.5f, 7, 7);
                    break;
                case StitchIkonTuru.Arama:
                    g.DrawEllipse(pen, cx - 6.5f, cy - 6.5f, 10.5f, 10.5f);
                    g.DrawLine(pen, cx + 2.5f, cy + 2.5f, cx + 7f, cy + 7f);
                    break;
                case StitchIkonTuru.Yenile:
                    g.DrawArc(pen, cx - 7f, cy - 7f, 14f, 14f, -45f, 275f);
                    var arrow = new[]
                    {
                        new PointF(cx + 3f, cy - 8.2f),
                        new PointF(cx + 7.2f, cy - 3.8f),
                        new PointF(cx + 1.8f, cy - 2.6f)
                    };
                    using (var arrowBrush = new SolidBrush(renk))
                        g.FillPolygon(arrowBrush, arrow);
                    break;
            }
        }
    }

    /// <summary>
    /// Kullanıcı profili için yuvarlak baş harf avatarı.
    /// </summary>
    public sealed class YuvarlakAvatar : Control
    {
        public Color ArkaPlanRengi { get; set; } = StitchTemaYonetici.OptikTurkuaz;
        public Color YaziRengi { get; set; } = Color.White;

        public YuvarlakAvatar()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            Size = new Size(36, 36);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(ArkaPlanRengi);
            g.FillEllipse(brush, 1, 1, Width - 3, Height - 3);
            TextRenderer.DrawText(
                g,
                Text ?? string.Empty,
                Font,
                ClientRectangle,
                YaziRengi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    /// <summary>
    /// DevExpress giriş alanlarını (TextEdit, ComboBoxEdit, LookUpEdit, SpinEdit, DateEdit, MemoEdit)
    /// keskin dikdörtgen kenar olmadan pürüzsüz yuvarlatılmış bir çerçeve içinde barındırır.
    /// </summary>
    public sealed class StitchGirisCercevesi : Panel
    {
        private readonly Control _editor;
        private readonly bool _cokSatirli;
        private bool _odakta;

        public Color YuzeyRengi { get; set; } = Color.FromArgb(248, 250, 252);
        public Color NormalKenarlik { get; set; } = Color.FromArgb(226, 232, 240);
        public Color OdakKenarlik { get; set; } = StitchTemaYonetici.OptikTurkuaz;
        public int KoseYaricapi { get; set; } = 10;

        public StitchGirisCercevesi(Control editor, bool cokSatirli = false, Color? yuzeyRengi = null)
        {
            _editor = editor ?? throw new ArgumentNullException(nameof(editor));
            _cokSatirli = cokSatirli;
            if (yuzeyRengi.HasValue) YuzeyRengi = yuzeyRengi.Value;

            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw,
                true);
            BackColor = Color.Transparent;
            Height = cokSatirli ? 92 : 36;
            Padding = cokSatirli ? new Padding(10, 8, 8, 8) : new Padding(10, 6, 8, 6);

            if (_editor is BaseEdit be)
            {
                be.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                be.Properties.Appearance.BackColor = YuzeyRengi;
                be.Properties.Appearance.ForeColor = StitchTemaYonetici.MetinKoyu;
                be.Properties.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                be.Properties.Appearance.Options.UseBackColor = true;
                be.Properties.Appearance.Options.UseForeColor = true;
                be.Properties.Appearance.Options.UseFont = true;
                be.Properties.AppearanceFocused.BackColor = YuzeyRengi;
                be.Properties.AppearanceFocused.Options.UseBackColor = true;
                be.Properties.AppearanceDisabled.BackColor = Color.FromArgb(241, 245, 249);
                be.Properties.AppearanceDisabled.ForeColor = Color.FromArgb(148, 163, 184);
                be.Properties.AppearanceDisabled.Options.UseBackColor = true;
                be.Properties.AppearanceDisabled.Options.UseForeColor = true;
                if (be is not MemoEdit)
                    be.Properties.AutoHeight = false;
                if (be is ButtonEdit btnEdit)
                {
                    btnEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
                    btnEdit.Properties.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
                    btnEdit.Properties.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                }
                if (be is MemoEdit memo)
                {
                    memo.Properties.ScrollBars = ScrollBars.None;
                    void ScrollBarGuncelle()
                    {
                        if (!memo.IsHandleCreated || memo.IsDisposed) return;
                        int lineCount = memo.Lines?.Length ?? 1;
                        int estHeight = lineCount * Math.Max(16, memo.Font.Height + 3);
                        var hedef = estHeight > Math.Max(20, memo.ClientSize.Height - 4)
                            ? ScrollBars.Vertical
                            : ScrollBars.None;
                        if (memo.Properties.ScrollBars != hedef)
                            memo.Properties.ScrollBars = hedef;
                    }
                    memo.EditValueChanged += (_, _) => ScrollBarGuncelle();
                    memo.SizeChanged += (_, _) => ScrollBarGuncelle();
                    memo.HandleCreated += (_, _) => ScrollBarGuncelle();
                }
            }
            else if (_editor is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None;
                tb.BackColor = YuzeyRengi;
                tb.ForeColor = StitchTemaYonetici.MetinKoyu;
            }

            _editor.Enter += (_, _) => { _odakta = true; Invalidate(); };
            _editor.Leave += (_, _) => { _odakta = false; Invalidate(); };
            _editor.EnabledChanged += (_, _) =>
            {
                Color bg = _editor.Enabled ? YuzeyRengi : Color.FromArgb(241, 245, 249);
                if (_editor is BaseEdit b)
                {
                    b.Properties.Appearance.BackColor = bg;
                    b.Properties.Appearance.Options.UseBackColor = true;
                }
                Invalidate();
            };

            if (_cokSatirli)
            {
                _editor.Dock = DockStyle.Fill;
                Controls.Add(_editor);
            }
            else
            {
                Controls.Add(_editor);
                Resize += (_, _) => Yerlestir();
                Layout += (_, _) => Yerlestir();
                Yerlestir();
            }

            Click += (_, _) => { if (_editor.Enabled) _editor.Focus(); };
        }

        private void Yerlestir()
        {
            if (_cokSatirli) return;
            int padX = 10;
            int h = Math.Min(Math.Max(22, Height - 10), 26);
            _editor.Location = new Point(padX, Math.Max(2, (Height - h) / 2));
            _editor.Size = new Size(Math.Max(20, Width - padX - 8), h);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Pürüzsüz yuvarlak köşeler için tüm çizim OnPaint içinde yapılır.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(YuvarlakKartPanel.EbeveynYuzeyRengiBul(this));

            var rect = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 4 || rect.Height <= 4) return;

            Color bg = _editor.Enabled ? YuzeyRengi : Color.FromArgb(241, 245, 249);
            Color border = !_editor.Enabled
                ? Color.FromArgb(226, 232, 240)
                : (_odakta ? OdakKenarlik : NormalKenarlik);

            using var path = YuvarlakKartPanel.YuvarlakYol(rect, Math.Min(KoseYaricapi, rect.Height / 2f));
            using var fillBrush = new SolidBrush(bg);
            using var borderPen = new Pen(border, _odakta ? 1.35f : 1f);
            g.FillPath(fillBrush, path);
            g.DrawPath(borderPen, path);
        }
    }
}
