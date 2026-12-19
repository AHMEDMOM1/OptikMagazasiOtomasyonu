using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace OptikOtomasyonu.UI;

public static class StitchTemaYonetici
{
	public static readonly Color LacivertMenu = Color.FromArgb(15, 23, 42);

	public static readonly Color LacivertAktif = Color.FromArgb(30, 41, 59);

	public static readonly Color LacivertHover = Color.FromArgb(23, 33, 52);

	public static readonly Color MenuMetin = Color.FromArgb(203, 213, 225);

	public static readonly Color MenuAltBaslik = Color.FromArgb(148, 163, 184);

	public static readonly Color OptikTurkuaz = Color.FromArgb(13, 148, 136);

	public static readonly Color TurkuazKoyu = Color.FromArgb(15, 118, 110);

	public static readonly Color TurkuazYumusakBg = Color.FromArgb(240, 253, 250);

	public static readonly Color TuvalArkaPlan = Color.FromArgb(247, 249, 251);

	public static readonly Color KartBeyaz = Color.FromArgb(255, 255, 255);

	public static readonly Color KenarlikGri = Color.FromArgb(226, 232, 240);

	public static readonly Color MetinKoyu = Color.FromArgb(15, 23, 42);

	public static readonly Color MetinSoluk = Color.FromArgb(100, 116, 139);

	public static readonly Color AltinVipYazi = Color.FromArgb(180, 83, 9);

	public static readonly Color AltinVipBg = Color.FromArgb(254, 243, 199);

	public static readonly Color YesilTamamYazi = Color.FromArgb(6, 95, 70);

	public static readonly Color YesilTamamBg = Color.FromArgb(209, 250, 229);

	public static readonly Color KirmiziKritikYazi = Color.FromArgb(185, 28, 28);

	public static readonly Color KirmiziKritikBg = Color.FromArgb(254, 226, 226);

	public static readonly Font GovdeYazisi = new Font("Segoe UI", 9.5f, FontStyle.Regular);

	public static readonly Font KartBasligiYazisi = new Font("Segoe UI", 9.5f, FontStyle.Bold);

	public static readonly Font DegerYazisi = new Font("Segoe UI", 21f, FontStyle.Bold);

	public static readonly Font SayfaBasligiYazisi = new Font("Segoe UI", 18.5f, FontStyle.Bold);

	public const string KullaniciAdi = "Ahmed Al Hamed";

	public const string KullaniciRol = "Mağaza yöneticisi";

	public static void FormuStille(XtraForm form, string baslik)
	{
		ArgumentNullException.ThrowIfNull(form, "form");
		form.Text = (string.IsNullOrWhiteSpace(baslik) ? "OPTIKA" : (baslik + " | OPTIKA"));
		form.BackColor = TuvalArkaPlan;
		form.ForeColor = MetinKoyu;
		form.Font = GovdeYazisi;
		form.AutoScaleMode = AutoScaleMode.Dpi;
	}

	public static void KontrolleriStille(Control parent)
	{
		ArgumentNullException.ThrowIfNull(parent, "parent");
		foreach (Control control in parent.Controls)
		{
			if (control is BaseEdit editor)
			{
				EditorStille(editor);
			}
			if (control is GridControl gridControl && gridControl.MainView is GridView gridView)
			{
				GridStille(gridView);
			}
			KontrolleriStille(control);
		}
	}

	public static void EditorStille(BaseEdit editor)
	{
		ArgumentNullException.ThrowIfNull(editor, "editor");
		editor.Properties.Appearance.Font = GovdeYazisi;
		editor.Properties.Appearance.ForeColor = MetinKoyu;
		editor.Properties.Appearance.BackColor = KartBeyaz;
		editor.Properties.Appearance.Options.UseFont = true;
		editor.Properties.Appearance.Options.UseForeColor = true;
		editor.Properties.Appearance.Options.UseBackColor = true;
		editor.Properties.AppearanceFocused.BackColor = KartBeyaz;
		editor.Properties.AppearanceFocused.ForeColor = MetinKoyu;
		editor.Properties.AppearanceFocused.Options.UseBackColor = true;
		editor.Properties.AppearanceFocused.Options.UseForeColor = true;
		editor.Properties.BorderStyle = BorderStyles.Simple;
	}

	public static void GridStille(GridView view)
	{
		ArgumentNullException.ThrowIfNull(view, "view");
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
		view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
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

	public static void BirincilButonStille(SimpleButton btn)
	{
		ArgumentNullException.ThrowIfNull(btn, "btn");
		btn.Appearance.BackColor = OptikTurkuaz;
		btn.Appearance.ForeColor = KartBeyaz;
		btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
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
		btn.LookAndFeel.Style = LookAndFeelStyle.Flat;
		btn.ShowFocusRectangle = DefaultBoolean.False;
		btn.Cursor = Cursors.Hand;
	}

	public static void IkincilButonStille(SimpleButton btn)
	{
		ArgumentNullException.ThrowIfNull(btn, "btn");
		btn.Appearance.BackColor = KartBeyaz;
		btn.Appearance.ForeColor = MetinKoyu;
		btn.Appearance.BorderColor = KenarlikGri;
		btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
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
		btn.LookAndFeel.Style = LookAndFeelStyle.Flat;
		btn.ShowFocusRectangle = DefaultBoolean.False;
		btn.Cursor = Cursors.Hand;
	}

	public static void TehlikeButonStille(SimpleButton btn)
	{
		ArgumentNullException.ThrowIfNull(btn, "btn");
		btn.Appearance.BackColor = KirmiziKritikBg;
		btn.Appearance.ForeColor = KirmiziKritikYazi;
		btn.Appearance.BorderColor = Color.FromArgb(252, 165, 165);
		btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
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
		btn.LookAndFeel.Style = LookAndFeelStyle.Flat;
		btn.ShowFocusRectangle = DefaultBoolean.False;
		btn.Cursor = Cursors.Hand;
	}

	public static void KartPanelStille(PanelControl panel)
	{
		ArgumentNullException.ThrowIfNull(panel, "panel");
		panel.BackColor = KartBeyaz;
		panel.BorderStyle = BorderStyles.Simple;
		panel.Appearance.BackColor = KartBeyaz;
		panel.Appearance.BorderColor = KenarlikGri;
		panel.Appearance.Options.UseBackColor = true;
		panel.Appearance.Options.UseBorderColor = true;
		panel.LookAndFeel.UseDefaultLookAndFeel = false;
		panel.LookAndFeel.Style = LookAndFeelStyle.Flat;
	}

	public static PanelControl KpiKartiOlustur(string baslik, string deger, string rozetMetni, Color rozetBg, Color rozetYazi, out LabelControl degerLabel)
	{
		PanelControl obj = new PanelControl
		{
			Size = new Size(240, 128),
			MinimumSize = new Size(180, 120),
			Padding = new Padding(16, 14, 16, 14)
		};
		KartPanelStille(obj);
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 1,
			RowCount = 3,
			BackColor = KartBeyaz,
			Margin = Padding.Empty,
			Padding = Padding.Empty
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));
		LabelControl labelControl = new LabelControl
		{
			Text = (baslik ?? string.Empty),
			Dock = DockStyle.Fill,
			AutoSizeMode = LabelAutoSizeMode.None
		};
		labelControl.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
		labelControl.Appearance.ForeColor = MetinSoluk;
		labelControl.Appearance.TextOptions.VAlignment = VertAlignment.Center;
		labelControl.Appearance.Options.UseFont = true;
		labelControl.Appearance.Options.UseForeColor = true;
		labelControl.Appearance.Options.UseTextOptions = true;
		degerLabel = new LabelControl
		{
			Text = (deger ?? string.Empty),
			Dock = DockStyle.Fill,
			AutoSizeMode = LabelAutoSizeMode.None
		};
		degerLabel.Appearance.Font = DegerYazisi;
		degerLabel.Appearance.ForeColor = MetinKoyu;
		degerLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
		degerLabel.Appearance.Options.UseFont = true;
		degerLabel.Appearance.Options.UseForeColor = true;
		degerLabel.Appearance.Options.UseTextOptions = true;
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			FlowDirection = FlowDirection.LeftToRight,
			WrapContents = false,
			BackColor = KartBeyaz,
			Margin = Padding.Empty,
			Padding = new Padding(0, 2, 0, 0)
		};
		LabelControl labelControl2 = new LabelControl
		{
			Text = "  " + (rozetMetni ?? string.Empty) + "  ",
			AutoSizeMode = LabelAutoSizeMode.Horizontal,
			Height = 22,
			Padding = new Padding(6, 2, 6, 2)
		};
		labelControl2.Appearance.BackColor = rozetBg;
		labelControl2.Appearance.ForeColor = rozetYazi;
		labelControl2.Appearance.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
		labelControl2.Appearance.Options.UseBackColor = true;
		labelControl2.Appearance.Options.UseForeColor = true;
		labelControl2.Appearance.Options.UseFont = true;
		labelControl2.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
		labelControl2.Appearance.TextOptions.VAlignment = VertAlignment.Center;
		labelControl2.Appearance.Options.UseTextOptions = true;
		flowLayoutPanel.Controls.Add(labelControl2);
		tableLayoutPanel.Controls.Add(labelControl, 0, 0);
		tableLayoutPanel.Controls.Add(degerLabel, 0, 1);
		tableLayoutPanel.Controls.Add(flowLayoutPanel, 0, 2);
		obj.Controls.Add(tableLayoutPanel);
		return obj;
	}

	public static PanelControl UstBaslikOlustur(string baslik, string altBaslik)
	{
		PanelControl obj = new PanelControl
		{
			Dock = DockStyle.Top,
			Height = 92,
			Padding = new Padding(20, 14, 250, 14)
		};
		KartPanelStille(obj);
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = KartBeyaz
		};
		LabelControl labelControl = new LabelControl
		{
			Text = (baslik ?? string.Empty),
			Dock = DockStyle.Top,
			Height = 34,
			AutoSizeMode = LabelAutoSizeMode.None,
			AutoEllipsis = true
		};
		labelControl.Appearance.Font = SayfaBasligiYazisi;
		labelControl.Appearance.ForeColor = MetinKoyu;
		labelControl.Appearance.TextOptions.VAlignment = VertAlignment.Center;
		labelControl.Appearance.Options.UseFont = true;
		labelControl.Appearance.Options.UseForeColor = true;
		labelControl.Appearance.Options.UseTextOptions = true;
		LabelControl labelControl2 = new LabelControl
		{
			Text = (altBaslik ?? string.Empty),
			Dock = DockStyle.Fill,
			AutoSizeMode = LabelAutoSizeMode.None
		};
		labelControl2.Appearance.Font = GovdeYazisi;
		labelControl2.Appearance.ForeColor = MetinSoluk;
		labelControl2.Appearance.TextOptions.VAlignment = VertAlignment.Center;
		labelControl2.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
		labelControl2.Appearance.Options.UseFont = true;
		labelControl2.Appearance.Options.UseForeColor = true;
		labelControl2.Appearance.Options.UseTextOptions = true;
		panel.Controls.Add(labelControl2);
		panel.Controls.Add(labelControl);
		obj.Controls.Add(panel);
		return obj;
	}

	public static LabelControl BosDurumOlustur(string metin)
	{
		LabelControl labelControl = new LabelControl
		{
			Text = metin,
			Dock = DockStyle.Fill,
			AutoSizeMode = LabelAutoSizeMode.None,
			Padding = new Padding(14, 12, 14, 12)
		};
		labelControl.Appearance.Font = GovdeYazisi;
		labelControl.Appearance.ForeColor = MetinSoluk;
		labelControl.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
		labelControl.Appearance.TextOptions.VAlignment = VertAlignment.Center;
		labelControl.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
		labelControl.Appearance.Options.UseFont = true;
		labelControl.Appearance.Options.UseForeColor = true;
		labelControl.Appearance.Options.UseTextOptions = true;
		return labelControl;
	}
}
