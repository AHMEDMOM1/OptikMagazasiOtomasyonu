using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.UI
{
    /// <summary>
    /// Formların görünümünü tek noktadan düzenleyerek arayüz tutarlılığını sağlayan tema sınıfıdır.
    /// </summary>
    public static class StitchTemaYonetici
    {
        public static readonly Color LacivertMenu = Color.FromArgb(15, 23, 42);
        public static readonly Color OptikTurkuaz = Color.FromArgb(13, 148, 136);
        public static readonly Color TurkuazKoyu = Color.FromArgb(15, 118, 110);
        public static readonly Color TuvalArkaPlan = Color.FromArgb(247, 249, 251);
        public static readonly Color KartBeyaz = Color.FromArgb(255, 255, 255);
        public static readonly Color KenarlikGri = Color.FromArgb(226, 232, 240);
        public static readonly Color MetinKoyu = Color.FromArgb(25, 28, 30);
        public static readonly Color MetinSoluk = Color.FromArgb(92, 100, 122);
        public static readonly Color AltinVipYazi = Color.FromArgb(217, 119, 6);
        public static readonly Color AltinVipBg = Color.FromArgb(254, 243, 199);
        public static readonly Color YesilTamamYazi = Color.FromArgb(6, 95, 70);
        public static readonly Color YesilTamamBg = Color.FromArgb(209, 250, 229);
        public static readonly Color KirmiziKritikYazi = Color.FromArgb(147, 0, 10);
        public static readonly Color KirmiziKritikBg = Color.FromArgb(254, 226, 226);

        private static readonly Font GovdeYazisi = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private static readonly Font KartBasligiYazisi = new Font("Segoe UI", 9.5F, FontStyle.SemiBold);
        private static readonly Font DegerYazisi = new Font("Segoe UI", 20F, FontStyle.Bold);
        private static readonly Font SayfaBasligiYazisi = new Font("Segoe UI", 20F, FontStyle.Bold);

        /// <summary>
        /// Formun temel görünümünü ayarlar; böylece form tema sorumluluğunu bu sınıfa bırakır.
        /// </summary>
        public static void FormuStille(XtraForm form, string baslik)
        {
            ArgumentNullException.ThrowIfNull(form);

            form.Text = baslik ?? string.Empty;
            form.BackColor = TuvalArkaPlan;
            form.ForeColor = MetinKoyu;
            form.Font = GovdeYazisi;
        }

        /// <summary>
        /// Grid görünüm ayarlarını ortaklaştırarak listelerin tutarlı sunulmasını sağlar.
        /// </summary>
        public static void GridStille(GridView view)
        {
            ArgumentNullException.ThrowIfNull(view);

            view.BorderStyle = BorderStyles.NoBorder;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            view.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.False;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsView.EnableAppearanceOddRow = true;
            view.OptionsView.RowAutoHeight = true;
            view.RowHeight = 38;
            view.ColumnPanelRowHeight = 42;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.OptionsSelection.EnableAppearanceHideSelection = false;

            view.Appearance.Row.BackColor = KartBeyaz;
            view.Appearance.Row.ForeColor = MetinKoyu;
            view.Appearance.Row.Font = GovdeYazisi;
            view.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);
            view.Appearance.EvenRow.Options.UseBackColor = true;
            view.Appearance.OddRow.BackColor = KartBeyaz;
            view.Appearance.OddRow.Options.UseBackColor = true;

            view.Appearance.HeaderPanel.BackColor = TuvalArkaPlan;
            view.Appearance.HeaderPanel.ForeColor = MetinSoluk;
            view.Appearance.HeaderPanel.Font = KartBasligiYazisi;
            view.Appearance.HeaderPanel.Options.UseBackColor = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;
            view.Appearance.HeaderPanel.Options.UseFont = true;

            view.Appearance.FocusedRow.BackColor = Color.FromArgb(230, 245, 243);
            view.Appearance.FocusedRow.ForeColor = MetinKoyu;
            view.Appearance.FocusedRow.Options.UseBackColor = true;
            view.Appearance.FocusedRow.Options.UseForeColor = true;
            view.Appearance.SelectedRow.BackColor = Color.FromArgb(230, 245, 243);
            view.Appearance.SelectedRow.ForeColor = MetinKoyu;
            view.Appearance.SelectedRow.Options.UseBackColor = true;
            view.Appearance.SelectedRow.Options.UseForeColor = true;
            view.Appearance.HotTrackedRow.BackColor = Color.FromArgb(241, 247, 249);
            view.Appearance.HotTrackedRow.Options.UseBackColor = true;
        }

        /// <summary>
        /// Birincil eylem düğmesinin görünümünü ayarlayarak görsel sorumluluğu tema sınıfında toplar.
        /// </summary>
        public static void BirincilButonStille(SimpleButton btn)
        {
            ArgumentNullException.ThrowIfNull(btn);

            btn.Appearance.BackColor = OptikTurkuaz;
            btn.Appearance.ForeColor = KartBeyaz;
            btn.Appearance.Font = KartBasligiYazisi;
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
            btn.ButtonStyle = BorderStyles.Flat;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// İkincil eylem düğmesine birincil düğmeden farklı, daha sakin bir görünüm verir.
        /// </summary>
        public static void IkincilButonStille(SimpleButton btn)
        {
            ArgumentNullException.ThrowIfNull(btn);

            btn.Appearance.BackColor = KartBeyaz;
            btn.Appearance.ForeColor = MetinKoyu;
            btn.Appearance.Font = KartBasligiYazisi;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.AppearanceHovered.BackColor = TuvalArkaPlan;
            btn.AppearanceHovered.Options.UseBackColor = true;
            btn.ButtonStyle = BorderStyles.Flat;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Silme gibi riskli eylemleri renk ile ayırt ederek kullanıcıya görsel geri bildirim verir.
        /// </summary>
        public static void TehlikeButonStille(SimpleButton btn)
        {
            ArgumentNullException.ThrowIfNull(btn);

            btn.Appearance.BackColor = KirmiziKritikBg;
            btn.Appearance.ForeColor = KirmiziKritikYazi;
            btn.Appearance.Font = KartBasligiYazisi;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.AppearanceHovered.BackColor = Color.FromArgb(254, 202, 202);
            btn.AppearanceHovered.Options.UseBackColor = true;
            btn.ButtonStyle = BorderStyles.Flat;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Panelin kart görünümünü belirleyerek farklı ekranlarda yeniden kullanılmasını sağlar.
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
        }

        /// <summary>
        /// KPI kartını üretir; değer etiketi dışarı verilerek çağıran formun veriyi güncellemesi sağlanır.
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
                Size = new Size(240, 132),
                Padding = new Padding(16)
            };
            KartPanelStille(kart);

            var baslikLabel = new LabelControl
            {
                Text = baslik ?? string.Empty,
                Location = new Point(18, 12),
                Size = new Size(200, 22),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = KartBasligiYazisi;
            baslikLabel.Appearance.ForeColor = MetinSoluk;
            baslikLabel.Appearance.Options.UseFont = true;
            baslikLabel.Appearance.Options.UseForeColor = true;

            degerLabel = new LabelControl
            {
                Text = deger ?? string.Empty,
                Location = new Point(17, 38),
                Size = new Size(205, 42),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            degerLabel.Appearance.Font = DegerYazisi;
            degerLabel.Appearance.ForeColor = MetinKoyu;
            degerLabel.Appearance.Options.UseFont = true;
            degerLabel.Appearance.Options.UseForeColor = true;

            var rozet = new LabelControl
            {
                Text = rozetMetni ?? string.Empty,
                Location = new Point(18, 91),
                Size = new Size(190, 24),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            rozet.Appearance.BackColor = rozetBg;
            rozet.Appearance.ForeColor = rozetYazi;
            rozet.Appearance.Font = new Font("Segoe UI", 8.5F, FontStyle.SemiBold);
            rozet.Appearance.Options.UseBackColor = true;
            rozet.Appearance.Options.UseForeColor = true;
            rozet.Appearance.Options.UseFont = true;
            rozet.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            rozet.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

            kart.Controls.Add(baslikLabel);
            kart.Controls.Add(degerLabel);
            kart.Controls.Add(rozet);
            return kart;
        }

        /// <summary>
        /// Sayfa başlığı panelini oluşturup üst bilgi düzenini ortak bir bileşen olarak sunar.
        /// </summary>
        public static PanelControl UstBaslikOlustur(string baslik, string altBaslik)
        {
            var panel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 104,
                Padding = new Padding(20, 14, 20, 12)
            };
            KartPanelStille(panel);

            var baslikLabel = new LabelControl
            {
                Text = baslik ?? string.Empty,
                Location = new Point(20, 13),
                Size = new Size(760, 36),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = SayfaBasligiYazisi;
            baslikLabel.Appearance.ForeColor = MetinKoyu;
            baslikLabel.Appearance.Options.UseFont = true;
            baslikLabel.Appearance.Options.UseForeColor = true;

            var altBaslikLabel = new LabelControl
            {
                Text = altBaslik ?? string.Empty,
                Location = new Point(22, 54),
                Size = new Size(820, 24),
                AutoSizeMode = LabelAutoSizeMode.None
            };
            altBaslikLabel.Appearance.Font = GovdeYazisi;
            altBaslikLabel.Appearance.ForeColor = MetinSoluk;
            altBaslikLabel.Appearance.Options.UseFont = true;
            altBaslikLabel.Appearance.Options.UseForeColor = true;

            panel.Controls.Add(baslikLabel);
            panel.Controls.Add(altBaslikLabel);
            return panel;
        }
    }
}
