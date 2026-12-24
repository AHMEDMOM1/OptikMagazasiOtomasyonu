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
    /// Tüm başlıklar, KPI kartları, giriş alanları, butonlar ve tablolar modern yuvarlatılmış stile sahiptir.
    /// </summary>
    public static class StitchTemaYonetici
    {
        public static readonly Color LacivertMenu = Color.FromArgb(15, 23, 42);        // #0F172A
        public static readonly Color LacivertAktif = Color.FromArgb(30, 41, 59);       // #1E293B
        public static readonly Color LacivertHover = Color.FromArgb(23, 33, 52);       // #172134
        public static readonly Color MenuMetin = Color.FromArgb(203, 213, 225);        // #CBD5E1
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
        public static readonly Font SayfaBasligiYazisi = new("Segoe UI", 17.5F, FontStyle.Bold);

        public static void FormuStille(XtraForm form, string baslik)
        {
            ArgumentNullException.ThrowIfNull(form);

            form.Text = string.IsNullOrWhiteSpace(baslik) ? "OPTIKA" : $"{baslik} | OPTIKA";
            form.BackColor = TuvalArkaPlan;
            form.ForeColor = MetinKoyu;
            form.Font = GovdeYazisi;
        }

        /// <summary>
        /// GridView bileşenine modern, dikey çizgisiz, pürüzsüz başlıklı Stitch görünümü uygular.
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
            view.OptionsView.ColumnAutoWidth = true;
            view.OptionsFind.AlwaysVisible = false;
            view.OptionsBehavior.Editable = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.OptionsSelection.EnableAppearanceHideSelection = false;
            view.FocusRectStyle = DrawFocusRectStyle.None;
            view.RowHeight = 44;
            view.ColumnPanelRowHeight = 40;

            view.Appearance.HorzLine.BackColor = Color.FromArgb(241, 245, 249);
            view.Appearance.HorzLine.Options.UseBackColor = true;

            view.Appearance.Row.BackColor = KartBeyaz;
            view.Appearance.Row.ForeColor = MetinKoyu;
            view.Appearance.Row.Font = GovdeYazisi;
            view.Appearance.Row.Options.UseBackColor = true;
            view.Appearance.Row.Options.UseForeColor = true;
            view.Appearance.Row.Options.UseFont = true;

            view.Appearance.EvenRow.BackColor = Color.FromArgb(250, 252, 254);
            view.Appearance.EvenRow.Options.UseBackColor = true;
            view.Appearance.OddRow.BackColor = KartBeyaz;
            view.Appearance.OddRow.Options.UseBackColor = true;

            view.Appearance.HeaderPanel.BackColor = Color.FromArgb(248, 250, 252);
            view.Appearance.HeaderPanel.ForeColor = MetinSoluk;
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            view.Appearance.HeaderPanel.Options.UseBackColor = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;
            view.Appearance.HeaderPanel.Options.UseFont = true;

            // Seçili satır yeşil ("sağlıklı stok") sanılmaması için nötr arduvaz-mavi ton kullanılır.
            view.Appearance.FocusedRow.BackColor = Color.FromArgb(235, 241, 247);
            view.Appearance.FocusedRow.ForeColor = MetinKoyu;
            view.Appearance.FocusedRow.Options.UseBackColor = true;
            view.Appearance.FocusedRow.Options.UseForeColor = true;
            view.Appearance.SelectedRow.BackColor = Color.FromArgb(235, 241, 247);
            view.Appearance.SelectedRow.ForeColor = MetinKoyu;
            view.Appearance.SelectedRow.Options.UseBackColor = true;
            view.Appearance.SelectedRow.Options.UseForeColor = true;
            view.Appearance.HotTrackedRow.BackColor = Color.FromArgb(241, 245, 249);
            view.Appearance.HotTrackedRow.Options.UseBackColor = true;

            view.Appearance.Empty.BackColor = KartBeyaz;
            view.Appearance.Empty.Options.UseBackColor = true;

            // Klasik dikey başlık ayırıcılarını kaldırarak tüm tablolara tek tip modern başlık verir.
            view.CustomDrawColumnHeader -= ModernBaslikCiz;
            view.CustomDrawColumnHeader += ModernBaslikCiz;
        }

        private static void ModernBaslikCiz(object sender, ColumnHeaderCustomDrawEventArgs e)
        {
            if (e.Column == null) return;
            e.Handled = true;
            using (var bg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                e.Graphics.FillRectangle(bg, e.Bounds);

            using (var linePen = new Pen(Color.FromArgb(236, 241, 246)))
                e.Graphics.DrawLine(linePen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            bool saga = e.Column.AppearanceHeader.TextOptions.HAlignment == HorzAlignment.Far
                        || e.Column.AppearanceCell.TextOptions.HAlignment == HorzAlignment.Far;
            var rect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 24), e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                e.Column.Caption,
                new Font("Segoe UI", 8.8F, FontStyle.Bold),
                rect,
                MetinSoluk,
                (saga ? TextFormatFlags.Right : TextFormatFlags.Left)
                | TextFormatFlags.VerticalCenter
                | TextFormatFlags.EndEllipsis
                | TextFormatFlags.NoPrefix);
        }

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
            btn.ButtonStyle = BorderStyles.NoBorder;
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btn.ShowFocusRectangle = DefaultBoolean.False;
            btn.Cursor = Cursors.Hand;
        }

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
            btn.ButtonStyle = BorderStyles.Simple;
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btn.ShowFocusRectangle = DefaultBoolean.False;
            btn.Cursor = Cursors.Hand;
        }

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
            btn.ButtonStyle = BorderStyles.Simple;
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btn.ShowFocusRectangle = DefaultBoolean.False;
            btn.Cursor = Cursors.Hand;
        }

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
        /// GridControl'ü yumuşak yuvarlatılmış bir Stitch çerçevesi içine alır.
        /// </summary>
        public static YuvarlakKartPanel YuvarlakTabloKapsayiciOlustur(Control grid, int koseYaricapi = 11)
        {
            var cerceve = new YuvarlakKartPanel
            {
                Dock = DockStyle.Fill,
                KoseYaricapi = koseYaricapi + 1,
                YuzeyRengi = KartBeyaz,
                KenarlikRengi = Color.FromArgb(236, 241, 246),
                GolgeGoster = false,
                Padding = new Padding(1)
            };
            grid.Dock = DockStyle.Fill;
            YuvarlakBolgeBagla(grid, koseYaricapi);
            cerceve.Controls.Add(grid);
            return cerceve;
        }

        /// <summary>
        /// Taşma yapmayan, pürüzsüz yuvarlak kenarlı ve kapsül rozetli Stitch KPI kartı üretir.
        /// </summary>
        public static YuvarlakKartPanel KpiKartiOlustur(
            string baslik,
            string deger,
            string rozetMetni,
            Color rozetBg,
            Color rozetYazi,
            out LabelControl degerLabel,
            StitchIkonTuru? ikonTuru = null,
            Color? ikonKutuBg = null,
            Color? ikonRengi = null)
        {
            var kart = new YuvarlakKartPanel
            {
                Size = new Size(240, 118),
                MinimumSize = new Size(170, 108),
                KoseYaricapi = 14,
                Padding = new Padding(18, 14, 18, 14)
            };

            var duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = KartBeyaz,
                Margin = Padding.Empty
            };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 54));

            var baslikLabel = new Label
            {
                Text = baslik ?? string.Empty,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.3F, FontStyle.Regular),
                ForeColor = MetinSoluk,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            degerLabel = new LabelControl
            {
                Text = deger ?? string.Empty,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            degerLabel.Appearance.ForeColor = MetinKoyu;
            degerLabel.Appearance.TextOptions.VAlignment = VertAlignment.Bottom;
            degerLabel.Appearance.Options.UseFont = true;
            degerLabel.Appearance.Options.UseForeColor = true;
            degerLabel.Appearance.Options.UseTextOptions = true;

            var lblRef = degerLabel;
            void DegerBoyutunuAyarla()
            {
                int len = (lblRef.Text ?? string.Empty).Length;
                float pt = len >= 11 ? 14.5F : (len >= 8 ? 17.5F : 20.5F);
                lblRef.Appearance.Font = new Font("Segoe UI", pt, FontStyle.Bold);
            }
            lblRef.TextChanged += (_, _) => DegerBoyutunuAyarla();
            DegerBoyutunuAyarla();

            var rozet = new YuvarlakRozet
            {
                Text = rozetMetni ?? string.Empty,
                ArkaPlanRengi = rozetBg,
                YaziRengi = rozetYazi,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Margin = new Padding(6, 12, 0, 2)
            };

            duzen.Controls.Add(baslikLabel, 0, 0);
            if (ikonTuru.HasValue)
            {
                duzen.Controls.Add(new YuvarlakIkonKutu
                {
                    IkonTuru = ikonTuru.Value,
                    KutuRengi = ikonKutuBg ?? TurkuazYumusakBg,
                    IkonRengi = ikonRengi ?? OptikTurkuaz,
                    Size = new Size(34, 34),
                    Margin = new Padding(4, 0, 0, 0)
                }, 1, 0);
            }
            duzen.Controls.Add(degerLabel, 0, 1);
            duzen.Controls.Add(rozet, 1, 1);
            kart.Controls.Add(duzen);
            return kart;
        }

        /// <summary>
        /// Çakışma ve kırpılma yapmayan, sağ eylemleri güvenli 2 sütunlu yuvarlak Stitch sayfa başlığı üretir.
        /// </summary>
        public static YuvarlakKartPanel UstBaslikOlustur(string baslik, string altBaslik, params Control[] sagKontroller)
        {
            var panel = new YuvarlakKartPanel
            {
                Dock = DockStyle.Top,
                Height = 88,
                KoseYaricapi = 14,
                Padding = new Padding(22, 10, 22, 10)
            };

            var duzen = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = KartBeyaz,
                Margin = Padding.Empty
            };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var solBilgi = new Panel { Dock = DockStyle.Fill, BackColor = KartBeyaz };
            var baslikLabel = new Label
            {
                Text = baslik ?? string.Empty,
                Dock = DockStyle.Top,
                Height = 34,
                Font = SayfaBasligiYazisi,
                ForeColor = MetinKoyu,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
            var altBaslikLabel = new Label
            {
                Text = altBaslik ?? string.Empty,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9.3F, FontStyle.Regular),
                ForeColor = MetinSoluk,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 0, 0, 2),
                UseMnemonic = false
            };
            solBilgi.Controls.Add(altBaslikLabel);
            solBilgi.Controls.Add(baslikLabel);
            duzen.Controls.Add(solBilgi, 0, 0);

            if (sagKontroller != null && sagKontroller.Length > 0)
            {
                var sagAkis = new FlowLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    BackColor = KartBeyaz,
                    Anchor = AnchorStyles.Right,
                    Margin = Padding.Empty,
                    Padding = new Padding(10, 8, 2, 0)
                };
                foreach (var c in sagKontroller)
                    sagAkis.Controls.Add(c);
                duzen.Controls.Add(sagAkis, 1, 0);
            }

            panel.Controls.Add(duzen);
            return panel;
        }
    }
}
