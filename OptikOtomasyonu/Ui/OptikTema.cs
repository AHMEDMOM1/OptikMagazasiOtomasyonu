using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Ui;

public static class OptikTema
{
    public static readonly Color Ink = Color.FromArgb(25, 28, 30);
    public static readonly Color Muted = Color.FromArgb(92, 100, 122);
    public static readonly Color Canvas = Color.FromArgb(247, 249, 251);
    public static readonly Color Surface = Color.White;
    public static readonly Color Primary = Color.FromArgb(13, 148, 136);
    public static readonly Color Accent = Color.FromArgb(217, 119, 6);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);

    // Store amounts are Turkish lira, regardless of the Windows regional currency.
    public static string FormatMoney(decimal amount) => amount.ToString("C2", CultureInfo.GetCultureInfo("tr-TR"));

    public static string DisplayCategory(string category) => category switch
    {
        "Cerceve" => "Çerçeveler",
        "Gozluk Cami" or "GozlukCami" => "Numaralı camlar",
        "Gunes Gozlugu" or "GunesGozlugu" => "Güneş gözlükleri",
        _ => category
    };

    public static string DisplayPayment(string payment) => payment switch
    {
        "Nakit" => "Nakit",
        "Kredi Kartı" or "Kredi Karti" => "Kredi kartı",
        "Havale" => "Havale",
        "EFT" or "Havale/EFT" => "Havale / EFT",
        _ => payment
    };

    public static string DisplayFaceShape(string faceShape) => faceShape switch
    {
        "Yuvarlak" or "Round" => "Yuvarlak",
        "Kare" or "Square" => "Kare",
        "Kalp" or "Heart" => "Kalp",
        "Dikdörtgen" or "Uzun" or "Long" => "Uzun",
        "Oval" => "Oval",
        _ => faceShape
    };

    public static string StoredFaceShape(string faceShape) => faceShape switch
    {
        "Round" or "Yuvarlak" => "Yuvarlak",
        "Square" or "Kare" => "Kare",
        "Heart" or "Kalp" => "Kalp",
        "Long" or "Uzun" or "Dikdörtgen" => "Uzun",
        _ => faceShape
    };

    public static string ProductDetails(OptikUrun product) => product switch
    {
        CerceveUrunu frame => $"Malzeme: {DisplayMaterial(frame.MalzemeTipi)} | Yüz uyumu: {DisplayFaceShape(frame.YuzTipiUyumu)} | Ekartman: {frame.EkartmanOlcusu} mm",
        GozlukCamiUrunu lens => $"Cam indeksi: {lens.CamIndeksi:N2} | Mavi ışık filtresi: {YesNo(lens.MaviIsikFiltreli)} | Antirefle: {YesNo(lens.AntirefleKaplama)}",
        GunesGozluguUrunu sunglasses => $"Polarize: {YesNo(sunglasses.PolarizeMi)} | UV koruması: {sunglasses.UvKorumaSeviyesi}",
        _ => product.TeknikDetayGetir()
    };

    private static string YesNo(bool value) => value ? "Evet" : "Hayır";

    private static string DisplayMaterial(string material) => material switch
    {
        "Asetat" => "Asetat",
        "Titanyum" => "Titanyum",
        "Kemik" => "Plastik",
        _ => material
    };

    public static void FrameWorkspace(XtraForm form, string title, string description)
    {
        form.SuspendLayout();
        var originalControls = form.Controls.Cast<Control>().ToArray();
        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Canvas,
            Padding = new Padding(20, 12, 20, 20),
            AutoScroll = true
        };
        foreach (Control control in originalControls)
            content.Controls.Add(control);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 94,
            BackColor = Surface
        };
        header.Controls.Add(new OptikMarkControl
        {
            Bounds = new Rectangle(20, 17, 60, 52),
            LensColor = Primary,
            MarkColor = Accent
        });
        header.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Location = new Point(94, 17),
            ForeColor = Ink,
            Font = new Font("Segoe UI Semibold", 20f, FontStyle.Bold)
        });
        header.Controls.Add(new Label
        {
            Text = description,
            AutoSize = true,
            Location = new Point(97, 55),
            ForeColor = Muted,
            Font = new Font("Segoe UI", 9f)
        });
        var wordmark = new Label
        {
            Text = "OPTIKA",
            AutoSize = true,
            ForeColor = Primary,
            Font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold)
        };
        header.Resize += (_, _) => wordmark.Location = new Point(header.ClientSize.Width - wordmark.Width - 26, 30);
        header.Controls.Add(wordmark);
        header.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawLine(pen, 0, header.ClientSize.Height - 1, header.ClientSize.Width, header.ClientSize.Height - 1);
        };
        form.Controls.Add(content);
        form.Controls.Add(header);
        form.Text = $"{title} | OPTIKA";
        form.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ApplyForm(form);
        form.ResumeLayout(true);
    }

    public static void ApplyForm(XtraForm form)
    {
        form.BackColor = Canvas;
        form.ForeColor = Ink;
        form.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        foreach (Control control in AllControls(form))
        {
            if (control is GroupControl group)
            {
                group.Appearance.BackColor = Surface;
                group.Appearance.Options.UseBackColor = true;
                group.AppearanceCaption.Font = new Font("Segoe UI Semibold", 10f);
                group.AppearanceCaption.ForeColor = Ink;
                group.AppearanceCaption.Options.UseFont = true;
                group.AppearanceCaption.Options.UseForeColor = true;
            }
            else if (control is PanelControl panel)
            {
                panel.Appearance.BackColor = Surface;
                panel.Appearance.Options.UseBackColor = true;
            }

            if (control is TextEdit editor)
            {
                editor.Properties.Appearance.Font = form.Font;
                editor.Properties.Appearance.BackColor = Surface;
                editor.Properties.Appearance.ForeColor = Ink;
                editor.Properties.Appearance.Options.UseFont = true;
                editor.Properties.Appearance.Options.UseBackColor = true;
                editor.Properties.Appearance.Options.UseForeColor = true;
            }

            if (control is SimpleButton button)
            {
                bool primary = button.Text.Contains("Save", StringComparison.OrdinalIgnoreCase)
                    || button.Text.Contains("Complete", StringComparison.OrdinalIgnoreCase)
                    || button.Text.Contains("Add", StringComparison.OrdinalIgnoreCase)
                    || button.Text.Contains("advice", StringComparison.OrdinalIgnoreCase)
                    || button.Text.Contains("New", StringComparison.OrdinalIgnoreCase);
                bool destructive = button.Text.Contains("Delete", StringComparison.OrdinalIgnoreCase);
                button.Appearance.Font = new Font("Segoe UI Semibold", 9f);
                button.Appearance.ForeColor = destructive ? Color.FromArgb(163, 62, 58) : primary ? Color.White : Primary;
                button.Appearance.BackColor = destructive ? Color.FromArgb(251, 237, 235) : primary ? Primary : Color.FromArgb(235, 242, 239);
                button.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
                button.Appearance.Options.UseFont = true;
                button.Appearance.Options.UseForeColor = true;
                button.Appearance.Options.UseBackColor = true;
            }

            if (control is GridControl grid && grid.MainView is GridView view)
                StyleGrid(view);
        }
    }

    public static void StyleGrid(GridView view)
    {
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsView.ShowHorizontalLines = DefaultBoolean.False;
        view.OptionsBehavior.Editable = false;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        view.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        view.RowHeight = 38;
        view.ColumnPanelRowHeight = 38;

        view.Appearance.HeaderPanel.BackColor = Color.FromArgb(238, 243, 240);
        view.Appearance.HeaderPanel.ForeColor = Muted;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9f);
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.HeaderPanel.Options.UseFont = true;

        view.Appearance.Row.BackColor = Surface;
        view.Appearance.Row.ForeColor = Ink;
        view.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
        view.Appearance.Row.Options.UseBackColor = true;
        view.Appearance.Row.Options.UseForeColor = true;
        view.Appearance.Row.Options.UseFont = true;

        view.Appearance.EvenRow.BackColor = Color.FromArgb(250, 252, 251);
        view.Appearance.EvenRow.Options.UseBackColor = true;
        view.Appearance.FocusedRow.BackColor = Color.FromArgb(229, 240, 236);
        view.Appearance.FocusedRow.ForeColor = Ink;
        view.Appearance.FocusedRow.Options.UseBackColor = true;
        view.Appearance.FocusedRow.Options.UseForeColor = true;
        view.Appearance.HideSelectionRow.BackColor = Color.FromArgb(240, 247, 243);
        view.Appearance.HideSelectionRow.ForeColor = Ink;
        view.Appearance.HideSelectionRow.Options.UseBackColor = true;
        view.Appearance.HideSelectionRow.Options.UseForeColor = true;
        view.Appearance.FocusedCell.BackColor = Color.FromArgb(229, 240, 236);
        view.Appearance.FocusedCell.Options.UseBackColor = true;
    }

    public static void SetColumnCaptions(GridView view, params (string Field, string Caption)[] captions)
    {
        foreach (var entry in captions)
            if (view.Columns[entry.Field] is { } column)
                column.Caption = entry.Caption;
    }

    public static void ApplyChart(DevExpress.XtraCharts.ChartControl chart)
    {
        chart.BackColor = Surface;
        chart.BorderOptions.Visibility = DefaultBoolean.False;
        foreach (DevExpress.XtraCharts.ChartTitle title in chart.Titles)
        {
            title.TextColor = Color.FromArgb(15, 23, 42);
            title.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        }

        // Google Stitch Luxury-Clinical kurumsal renk paleti (çamurlu kahverengi yerine)
        const string paletteName = "OptikaStitch";
        if (!chart.PaletteRepository.Contains(paletteName))
        {
            var palette = new DevExpress.XtraCharts.Palette(paletteName);
            palette.Add(Color.FromArgb(13, 148, 136));  // Optical Teal
            palette.Add(Color.FromArgb(79, 70, 229));   // Soft Indigo
            palette.Add(Color.FromArgb(217, 119, 6));   // Champagne Amber
            palette.Add(Color.FromArgb(16, 185, 129));  // Emerald
            palette.Add(Color.FromArgb(239, 68, 68));   // Soft Coral
            chart.PaletteRepository.Add(paletteName, palette);
        }
        chart.PaletteName = paletteName;
        chart.Legend.Border.Visibility = DefaultBoolean.False;
        chart.Legend.Font = new Font("Segoe UI", 9f);
        chart.Legend.TextColor = Color.FromArgb(71, 85, 105);
    }

    private static IEnumerable<Control> AllControls(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (Control descendant in AllControls(child))
                yield return descendant;
        }
    }
}

public sealed class OptikMarkControl : Control
{
    public Color MarkColor { get; set; } = OptikTema.Accent;
    public Color LensColor { get; set; } = Color.White;

    public OptikMarkControl()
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
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        float scale = Math.Min(ClientSize.Width / 100f, ClientSize.Height / 70f);
        float x = (ClientSize.Width - 100 * scale) / 2f;
        float y = (ClientSize.Height - 70 * scale) / 2f;
        using var framePen = new Pen(LensColor, 4 * scale) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
        using var bridgePen = new Pen(MarkColor, 3.5f * scale) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
        using var glintPen = new Pen(MarkColor, 2.5f * scale) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };

        // Two balanced optical lenses, a narrow bridge and a restrained gold glint.
        g.DrawEllipse(framePen, x + 6 * scale, y + 18 * scale, 41 * scale, 35 * scale);
        g.DrawEllipse(framePen, x + 53 * scale, y + 18 * scale, 41 * scale, 35 * scale);
        g.DrawLine(bridgePen, x + 46 * scale, y + 31 * scale, x + 54 * scale, y + 31 * scale);
        g.DrawLine(glintPen, x + 81 * scale, y + 6 * scale, x + 81 * scale, y + 15 * scale);
        g.DrawLine(glintPen, x + 76.5f * scale, y + 10.5f * scale, x + 85.5f * scale, y + 10.5f * scale);
    }
}
