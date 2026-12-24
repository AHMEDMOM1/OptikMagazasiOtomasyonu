using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// Google Stitch Luxury-Clinical tasarım sistemini tüm formlara tek merkezden uygular.
    /// </summary>
    public static class StitchTemaYonetici
    {
        public static readonly Color LacivertMenu = Color.FromArgb(15, 23, 42);        // #0F172A
        public static readonly Color LacivertAktif = Color.FromArgb(30, 41, 59);       // #1E293B
        public static readonly Color LacivertHover = Color.FromArgb(23, 33, 52);       // #172134
        public static readonly Color MenuMetin = Color.FromArgb(203, 213, 225);        // #CBD5E1 (high contrast on #0F172A)
        public static readonly Color MenuAltBaslik = Color.FromArgb(148, 163, 184);    // #94A3B8
        public static readonly Color OptikTurkuaz = Color.FromArgb(13, 148, 136);      // #0D9488
        public static readonly Color TurkuazKoyu = Color.FromArgb(15, 118, 110);       // #0F766E
        public static readonly Color TurkuazYumusakBg = Color.FromArgb(240, 253, 250); // #F0FDFA
        public static readonly Color TuvalArkaPlan = Color.FromArgb(247, 249, 251);    // #F7F9FB
        public static readonly Color KartBeyaz = Color.FromArgb(255, 255, 255);        // #FFFFFF
        public static readonly Color KenarlikGri = Color.FromArgb(226, 232, 240);      // #E2E8F0
        public static readonly Color MetinKoyu = Color.FromArgb(15, 23, 42);           // #0F172A
        public static readonly Color MetinSoluk = Color.FromArgb(100, 116, 139);       // #64748B
        public static readonly Color AltinVipYazi = Color.FromArgb(180, 83, 9);        // #B45309
        public static readonly Color AltinVipBg = Color.FromArgb(254, 243, 199);       // #FEF3C7
        public static readonly Color YesilTamamYazi = Color.FromArgb(6, 95, 70);       // #065F46
        public static readonly Color YesilTamamBg = Color.FromArgb(209, 250, 229);     // #D1FAE5
        public static readonly Color KirmiziKritikYazi = Color.FromArgb(185, 28, 28);  // #B91C1C
        public static readonly Color KirmiziKritikBg = Color.FromArgb(254, 226, 226);  // #FEE2E2

        public static readonly Font GovdeYazisi = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font KartBasligiYazisi = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font DegerYazisi = new("Segoe UI", 21F, FontStyle.Bold);
        public static readonly Font SayfaBasligiYazisi = new("Segoe UI", 18.5F, FontStyle.Bold);

        /// <summary>
        /// Formun temel arka plan, yazı tipi ve başlık ayarlarını uygular.
        /// </summary>
        public static void FormuStille(XtraForm form, string baslik)
        {
            ArgumentNullException.ThrowIfNull(form);

            form.Text = string.IsNullOrWhiteSpace(baslik) ? "OPTIKA" : $"{baslik} | OPTIKA";
            form.BackColor = TuvalArkaPlan;
            form.ForeColor = MetinKoyu;
            form.Font = GovdeYazisi;
        }

        /// <summary>
        /// DevExpress GridView bileşenini temiz, çizgisiz ve yüksek okunabilirlikli Stitch tarzına getirir.
        /// </summary>
        public static void GridStille(GridView view)
        {
            ArgumentNullException.ThrowIfNull(view);

            view.BorderStyle = BorderStyles.NoBorder;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowAutoFilterRow = false;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsView.EnableAppearanceOddRow = true;
            view.OptionsView.RowAutoHeight = false;
            view.OptionsFind.AlwaysVisible = false;
            view.OptionsBehavior.Editable = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.OptionsSelection.EnableAppearanceHideSelection = false;
            view.FocusRectStyle = DrawFocusRectStyle.None;
            view.RowHeight = 42;
            view.ColumnPanelRowHeight = 42;

            view.Appearance.HorzLine.BackColor = Color.FromArgb(241, 245, 249);
            view.Appearance.HorzLine.Options.UseBackColor = true;

            view.Appearance.Row.BackColor = KartBeyaz;
            view.Appearance.Row.ForeColor = MetinKoyu;
            view.Appearance.Row.Font = GovdeYazisi;
            view.Appearance.Row.Options.UseBackColor = true;
            view.Appearance.Row.Options.UseForeColor = true;
            view.Appearance.Row.Options.UseFont = true;

            view.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);
            view.Appearance.EvenRow.Options.UseBackColor = true;
            view.Appearance.OddRow.BackColor = KartBeyaz;
            view.Appearance.OddRow.Options.UseBackColor = true;

            view.Appearance.HeaderPanel.BackColor = Color.FromArgb(248, 250, 252);
            view.Appearance.HeaderPanel.ForeColor = MetinSoluk;
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            view.Appearance.HeaderPanel.Options.UseBackColor = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;
            view.Appearance.HeaderPanel.Options.UseFont = true;

            view.Appearance.FocusedRow.BackColor = Color.FromArgb(224, 242, 241);
            view.Appearance.FocusedRow.ForeColor = MetinKoyu;
            view.Appearance.FocusedRow.Options.UseBackColor = true;
            view.Appearance.FocusedRow.Options.UseForeColor = true;
            view.Appearance.SelectedRow.BackColor = Color.FromArgb(224, 242, 241);
            view.Appearance.SelectedRow.ForeColor = MetinKoyu;
            view.Appearance.SelectedRow.Options.UseBackColor = true;
            view.Appearance.SelectedRow.Options.UseForeColor = true;
            view.Appearance.HotTrackedRow.BackColor = Color.FromArgb(241, 247, 249);
            view.Appearance.HotTrackedRow.Options.UseBackColor = true;
        }

        /// <summary>
        /// Birincil Optical Teal eylem düğmesi stilini uygular.
        /// </summary>
        public static void BirincilButonStille(SimpleButton btn)
        {
            ArgumentNullException.ThrowIfNull(btn);

            if (btn is StitchButon sb)
            {
                sb.NormalArkaPlan = OptikTurkuaz;
                sb.HoverArkaPlan = TurkuazKoyu;
                sb.BasiliArkaPlan = Color.FromArgb(17, 94, 89);
                sb.KenarlikGoster = false;
                sb.YaziRengi = KartBeyaz;
                sb.HoverYaziRengi = KartBeyaz;
                sb.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                sb.Invalidate();
                return;
            }

            btn.Appearance.BackColor = OptikTurkuaz;
            btn.Appearance.ForeColor = KartBeyaz;
            btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.AppearanceHovered.BackColor = TurkuazKoyu;
            btn.AppearanceHovered.ForeColor = KartBeyaz;
            btn.AppearanceHovered.Options.UseBackColor = true;
            btn.AppearanceHovered.Options.UseForeColor = true;
            btn.AppearancePressed.BackColor = TurkuazKoyu;
            btn.AppearancePressed.ForeColor = KartBeyaz;
            btn.AppearancePressed.Options.UseBackColor = true;
            btn.AppearancePressed.Options.UseForeColor = true;
            btn.ButtonStyle = BorderStyles.NoBorder;
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btn.ShowFocusRectangle = DefaultBoolean.False;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// İkincil yumuşak gri kenarlıklı eylem düğmesi stilini uygular.
        /// </summary>
        public static void IkincilButonStille(SimpleButton btn)
        {
            ArgumentNullException.ThrowIfNull(btn);

            if (btn is StitchButon sb)
            {
                sb.NormalArkaPlan = KartBeyaz;
                sb.HoverArkaPlan = Color.FromArgb(241, 245, 249);
                sb.BasiliArkaPlan = Color.FromArgb(226, 232, 240);
                sb.KenarlikGoster = true;
                sb.KenarlikRengi = KenarlikGri;
                sb.HoverKenarlikRengi = Color.FromArgb(203, 213, 225);
                sb.YaziRengi = MetinKoyu;
                sb.HoverYaziRengi = MetinKoyu;
                sb.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
                sb.Invalidate();
                return;
            }

            btn.Appearance.BackColor = KartBeyaz;
            btn.Appearance.ForeColor = MetinKoyu;
            btn.Appearance.BorderColor = KenarlikGri;
            btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseBorderColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.AppearanceHovered.BackColor = Color.FromArgb(241, 245, 249);
            btn.AppearanceHovered.ForeColor = MetinKoyu;
            btn.AppearanceHovered.BorderColor = Color.FromArgb(203, 213, 225);
            btn.AppearanceHovered.Options.UseBackColor = true;
            btn.AppearanceHovered.Options.UseForeColor = true;
            btn.AppearanceHovered.Options.UseBorderColor = true;
            btn.ButtonStyle = BorderStyles.Simple;
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btn.ShowFocusRectangle = DefaultBoolean.False;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Silme / kritik eylemler için yumuşak kırmızı düğme stilini uygular.
        /// </summary>
        public static void TehlikeButonStille(SimpleButton btn)
        {
            ArgumentNullException.ThrowIfNull(btn);

            if (btn is StitchButon sb)
            {
                sb.NormalArkaPlan = KirmiziKritikBg;
                sb.HoverArkaPlan = Color.FromArgb(254, 202, 202);
                sb.BasiliArkaPlan = Color.FromArgb(252, 165, 165);
                sb.KenarlikGoster = true;
                sb.KenarlikRengi = Color.FromArgb(254, 202, 202);
                sb.HoverKenarlikRengi = Color.FromArgb(248, 113, 113);
                sb.YaziRengi = KirmiziKritikYazi;
                sb.HoverYaziRengi = KirmiziKritikYazi;
                sb.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
                sb.Invalidate();
                return;
            }

            btn.Appearance.BackColor = KirmiziKritikBg;
            btn.Appearance.ForeColor = KirmiziKritikYazi;
            btn.Appearance.BorderColor = Color.FromArgb(252, 165, 165);
            btn.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseBorderColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.AppearanceHovered.BackColor = Color.FromArgb(254, 202, 202);
            btn.AppearanceHovered.ForeColor = KirmiziKritikYazi;
            btn.AppearanceHovered.Options.UseBackColor = true;
            btn.AppearanceHovered.Options.UseForeColor = true;
            btn.ButtonStyle = BorderStyles.Simple;
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btn.ShowFocusRectangle = DefaultBoolean.False;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// GridControl kenarlarına yuvarlatılmış kırpma bölgesi uygular; satır ve başlık şeritleri keskin kesilmez.
        /// </summary>
        public static void YuvarlakBolgeBagla(Control control, int koseYaricapi)
        {
            ArgumentNullException.ThrowIfNull(control);

            void Guncelle()
            {
                if (control.Width <= 4 || control.Height <= 4) return;
                var rect = new RectangleF(0, 0, control.Width, control.Height);
                using var path = YuvarlakKartPanel.YuvarlakYol(rect, koseYaricapi);
                var eski = control.Region;
                control.Region = new Region(path);
                eski?.Dispose();
            }

            control.SizeChanged += (_, _) => Guncelle();
            control.HandleCreated += (_, _) => Guncelle();
            Guncelle();
        }

        /// <summary>
        /// Beyaz yüzeyli ve ince gri çerçeveli kart stilini uygular.
        /// </summary>
        public static void KartPanelStille(PanelControl panel)
        {
            ArgumentNullException.ThrowIfNull(panel);

            panel.BackColor = KartBeyaz;
            panel.BorderStyle = BorderStyles.Simple;
            panel.Appearance.BackColor = KartBeyaz;
            panel.Appearance.BorderColor = KenarlikGri;
            panel.Appearance.Options.UseBackColor = true;
            panel.Appearance.Options.UseBorderColor = true;
            panel.LookAndFeel.UseDefaultLookAndFeel = false;
            panel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        }

        /// <summary>
        /// Taşma yapmayan, kompakt rozetli modern Stitch KPI kartı üretir.
        /// </summary>
        public static PanelControl KpiKartiOlustur(
            string baslik,
            string deger,
            string rozetMetni,
            Color rozetBg,
            Color rozetYazi,
            out LabelControl degerLabel)
        {
            var kart = new PanelControl
            {
                Size = new Size(240, 128),
                MinimumSize = new Size(180, 120),
                Padding = new Padding(16, 14, 16, 14)
            };
            KartPanelStille(kart);

            var duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = KartBeyaz,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

            var baslikLabel = new LabelControl
            {
                Text = baslik ?? string.Empty,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            baslikLabel.Appearance.ForeColor = MetinSoluk;
            baslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            baslikLabel.Appearance.Options.UseFont = true;
            baslikLabel.Appearance.Options.UseForeColor = true;
            baslikLabel.Appearance.Options.UseTextOptions = true;

            degerLabel = new LabelControl
            {
                Text = deger ?? string.Empty,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            degerLabel.Appearance.Font = DegerYazisi;
            degerLabel.Appearance.ForeColor = MetinKoyu;
            degerLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            degerLabel.Appearance.Options.UseFont = true;
            degerLabel.Appearance.Options.UseForeColor = true;
            degerLabel.Appearance.Options.UseTextOptions = true;

            var rozetKapsayici = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = KartBeyaz,
                Margin = Padding.Empty,
                Padding = new Padding(0, 2, 0, 0)
            };

            var rozet = new LabelControl
            {
                Text = "  " + (rozetMetni ?? string.Empty) + "  ",
                AutoSizeMode = LabelAutoSizeMode.Horizontal,
                Height = 22,
                Padding = new Padding(6, 2, 6, 2)
            };
            rozet.Appearance.BackColor = rozetBg;
            rozet.Appearance.ForeColor = rozetYazi;
            rozet.Appearance.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            rozet.Appearance.Options.UseBackColor = true;
            rozet.Appearance.Options.UseForeColor = true;
            rozet.Appearance.Options.UseFont = true;
            rozet.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            rozet.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            rozet.Appearance.Options.UseTextOptions = true;

            rozetKapsayici.Controls.Add(rozet);
            duzen.Controls.Add(baslikLabel, 0, 0);
            duzen.Controls.Add(degerLabel, 0, 1);
            duzen.Controls.Add(rozetKapsayici, 0, 2);
            kart.Controls.Add(duzen);
            return kart;
        }

        /// <summary>
        /// Üst sayfa başlığını taşma ve kırpılma olmadan oluşturur.
        /// </summary>
        public static PanelControl UstBaslikOlustur(string baslik, string altBaslik)
        {
            var panel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 92,
                Padding = new Padding(20, 14, 20, 14)
            };
            KartPanelStille(panel);

            var solBilgi = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = KartBeyaz
            };

            var baslikLabel = new LabelControl
            {
                Text = baslik ?? string.Empty,
                Dock = DockStyle.Top,
                Height = 36,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = SayfaBasligiYazisi;
            baslikLabel.Appearance.ForeColor = MetinKoyu;
            baslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            baslikLabel.Appearance.Options.UseFont = true;
            baslikLabel.Appearance.Options.UseForeColor = true;
            baslikLabel.Appearance.Options.UseTextOptions = true;

            var altBaslikLabel = new LabelControl
            {
                Text = altBaslik ?? string.Empty,
                Dock = DockStyle.Top,
                Height = 24,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            altBaslikLabel.Appearance.Font = GovdeYazisi;
            altBaslikLabel.Appearance.ForeColor = MetinSoluk;
            altBaslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            altBaslikLabel.Appearance.Options.UseFont = true;
            altBaslikLabel.Appearance.Options.UseForeColor = true;
            altBaslikLabel.Appearance.Options.UseTextOptions = true;

            // WinForms DockStyle.Top sırası: alt başlık önce, üst başlık sonra eklenir.
            solBilgi.Controls.Add(altBaslikLabel);
            solBilgi.Controls.Add(baslikLabel);
            panel.Controls.Add(solBilgi);
            return panel;
        }
    }
}
