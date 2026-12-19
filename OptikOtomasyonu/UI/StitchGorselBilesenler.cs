using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// Google Stitch tasarım sistemindeki 14px yuvarlatılmış, hafif gölgeli beyaz kart yüzeyi.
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
        Logo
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

            using var pen = new Pen(IkonRengi, 1.9f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            float cx = Width / 2f;
            float cy = Height / 2f;

            switch (IkonTuru)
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
                    using (var dot = new SolidBrush(IkonRengi))
                        g.FillEllipse(dot, cx - 1.2f, cy + 4f, 2.4f, 2.4f);
                    break;
                case StitchIkonTuru.Logo:
                    g.DrawArc(pen, cx - 10, cy - 7, 20, 14, 180, 180);
                    g.DrawArc(pen, cx - 10, cy - 7, 20, 14, 0, 180);
                    g.DrawEllipse(pen, cx - 3.5f, cy - 3.5f, 7, 7);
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
}
