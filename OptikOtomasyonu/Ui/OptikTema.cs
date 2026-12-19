using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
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

	public static string FormatMoney(decimal amount)
	{
		return amount.ToString("C2", CultureInfo.GetCultureInfo("tr-TR"));
	}

	public static string DisplayCategory(string category)
	{
		switch (category)
		{
		case "Cerceve":
			return "Çerçeveler";
		case "Gozluk Cami":
		case "GozlukCami":
			return "Numaralı camlar";
		case "Gunes Gozlugu":
		case "GunesGozlugu":
			return "Güneş gözlükleri";
		default:
			return category;
		}
	}

	public static string DisplayPayment(string payment)
	{
		switch (payment)
		{
		case "Nakit":
			return "Nakit";
		case "Kredi Kartı":
		case "Kredi Karti":
			return "Kredi kartı";
		case "Havale":
			return "Havale";
		case "EFT":
		case "Havale/EFT":
			return "Havale / EFT";
		default:
			return payment;
		}
	}

	public static string DisplayFaceShape(string faceShape)
	{
		switch (faceShape)
		{
		case "Round":
		case "Yuvarlak":
			return "Yuvarlak";
		case "Kare":
		case "Square":
			return "Kare";
		case "Heart":
		case "Kalp":
			return "Kalp";
		case "Long":
		case "Uzun":
		case "Dikdörtgen":
			return "Uzun";
		case "Oval":
			return "Oval";
		default:
			return faceShape;
		}
	}

	public static string StoredFaceShape(string faceShape)
	{
		switch (faceShape)
		{
		case "Round":
		case "Yuvarlak":
			return "Yuvarlak";
		case "Kare":
		case "Square":
			return "Kare";
		case "Heart":
		case "Kalp":
			return "Kalp";
		case "Uzun":
		case "Long":
		case "Dikdörtgen":
			return "Uzun";
		default:
			return faceShape;
		}
	}

	public static string ProductDetails(OptikUrun product)
	{
		if (!(product is CerceveUrunu cerceveUrunu))
		{
			if (!(product is GozlukCamiUrunu gozlukCamiUrunu))
			{
				if (product is GunesGozluguUrunu gunesGozluguUrunu)
				{
					return "Polarize " + YesNo(gunesGozluguUrunu.PolarizeMi) + " • " + gunesGozluguUrunu.UvKorumaSeviyesi;
				}
				return product.TeknikDetayGetir();
			}
			return $"İndeks {gozlukCamiUrunu.CamIndeksi:N2} • Mavi ışık {YesNo(gozlukCamiUrunu.MaviIsikFiltreli)} • Antirefle {YesNo(gozlukCamiUrunu.AntirefleKaplama)}";
		}
		return $"{DisplayMaterial(cerceveUrunu.MalzemeTipi)} • {DisplayFaceShape(cerceveUrunu.YuzTipiUyumu)} yüz • {cerceveUrunu.EkartmanOlcusu} mm";
	}

	private static string YesNo(bool value)
	{
		if (!value)
		{
			return "Hayır";
		}
		return "Evet";
	}

	private static string DisplayMaterial(string material)
	{
		return material switch
		{
			"Asetat" => "Asetat", 
			"Titanyum" => "Titanyum", 
			"Kemik" => "Plastik", 
			_ => material, 
		};
	}

	public static void FrameWorkspace(XtraForm form, string title, string description)
	{
		form.SuspendLayout();
		Control[] array = form.Controls.Cast<Control>().ToArray();
		Panel panel = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Canvas,
			Padding = new Padding(20, 12, 20, 20),
			AutoScroll = true
		};
		Control[] array2 = array;
		foreach (Control value in array2)
		{
			panel.Controls.Add(value);
		}
		Panel header = new Panel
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
		Label wordmark = new Label
		{
			Text = "OPTIKA",
			AutoSize = true,
			ForeColor = Primary,
			Font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold)
		};
		header.Resize += delegate
		{
			wordmark.Location = new Point(header.ClientSize.Width - wordmark.Width - 26, 30);
		};
		header.Controls.Add(wordmark);
		header.Paint += delegate(object _, PaintEventArgs e)
		{
			using Pen pen = new Pen(Border);
			e.Graphics.DrawLine(pen, 0, header.ClientSize.Height - 1, header.ClientSize.Width, header.ClientSize.Height - 1);
		};
		form.Controls.Add(panel);
		form.Controls.Add(header);
		form.Text = title + " | OPTIKA";
		form.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		ApplyForm(form);
		form.ResumeLayout(performLayout: true);
	}

	public static void ApplyForm(XtraForm form)
	{
		form.BackColor = Canvas;
		form.ForeColor = Ink;
		form.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
		foreach (Control item in AllControls(form))
		{
			if (item is GroupControl groupControl)
			{
				groupControl.Appearance.BackColor = Surface;
				groupControl.Appearance.Options.UseBackColor = true;
				groupControl.AppearanceCaption.Font = new Font("Segoe UI Semibold", 10f);
				groupControl.AppearanceCaption.ForeColor = Ink;
				groupControl.AppearanceCaption.Options.UseFont = true;
				groupControl.AppearanceCaption.Options.UseForeColor = true;
			}
			else if (item is PanelControl panelControl)
			{
				panelControl.Appearance.BackColor = Surface;
				panelControl.Appearance.Options.UseBackColor = true;
			}
			if (item is TextEdit textEdit)
			{
				textEdit.Properties.Appearance.Font = form.Font;
				textEdit.Properties.Appearance.BackColor = Surface;
				textEdit.Properties.Appearance.ForeColor = Ink;
				textEdit.Properties.Appearance.Options.UseFont = true;
				textEdit.Properties.Appearance.Options.UseBackColor = true;
				textEdit.Properties.Appearance.Options.UseForeColor = true;
			}
			if (item is SimpleButton simpleButton)
			{
				bool flag = simpleButton.Text.Contains("Save", StringComparison.OrdinalIgnoreCase) || simpleButton.Text.Contains("Complete", StringComparison.OrdinalIgnoreCase) || simpleButton.Text.Contains("Add", StringComparison.OrdinalIgnoreCase) || simpleButton.Text.Contains("advice", StringComparison.OrdinalIgnoreCase) || simpleButton.Text.Contains("New", StringComparison.OrdinalIgnoreCase);
				bool flag2 = simpleButton.Text.Contains("Delete", StringComparison.OrdinalIgnoreCase);
				simpleButton.Appearance.Font = new Font("Segoe UI Semibold", 9f);
				simpleButton.Appearance.ForeColor = (flag2 ? Color.FromArgb(163, 62, 58) : (flag ? Color.White : Primary));
				simpleButton.Appearance.BackColor = (flag2 ? Color.FromArgb(251, 237, 235) : (flag ? Primary : Color.FromArgb(235, 242, 239)));
				simpleButton.ButtonStyle = BorderStyles.HotFlat;
				simpleButton.Appearance.Options.UseFont = true;
				simpleButton.Appearance.Options.UseForeColor = true;
				simpleButton.Appearance.Options.UseBackColor = true;
			}
			if (item is GridControl { MainView: GridView mainView })
			{
				StyleGrid(mainView);
			}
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
		view.BorderStyle = BorderStyles.NoBorder;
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
		for (int i = 0; i < captions.Length; i++)
		{
			(string, string) tuple = captions[i];
			GridColumn gridColumn = view.Columns[tuple.Item1];
			if (gridColumn != null)
			{
				gridColumn.Caption = tuple.Item2;
			}
		}
	}

	public static void ApplyChart(ChartControl chart)
	{
		chart.BackColor = Surface;
		foreach (ChartTitle title in chart.Titles)
		{
			title.TextColor = Ink;
			title.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
		}
		chart.PaletteName = "Nature Colors";
	}

	private static IEnumerable<Control> AllControls(Control parent)
	{
		foreach (Control child in parent.Controls)
		{
			yield return child;
			foreach (Control item in AllControls(child))
			{
				yield return item;
			}
		}
	}
}
