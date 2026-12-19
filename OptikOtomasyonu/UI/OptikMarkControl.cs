using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OptikOtomasyonu.Ui;

public sealed class OptikMarkControl : Control
{
	public Color MarkColor { get; set; } = OptikTema.Accent;

	public Color LensColor { get; set; } = Color.White;

	public OptikMarkControl()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = Color.Transparent;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		float num = Math.Min((float)base.ClientSize.Width / 100f, (float)base.ClientSize.Height / 70f);
		float num2 = ((float)base.ClientSize.Width - 100f * num) / 2f;
		float num3 = ((float)base.ClientSize.Height - 70f * num) / 2f;
		using Pen pen = new Pen(LensColor, 4f * num)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round
		};
		using Pen pen2 = new Pen(MarkColor, 3.5f * num)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round
		};
		using Pen pen3 = new Pen(MarkColor, 2.5f * num)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round
		};
		graphics.DrawEllipse(pen, num2 + 6f * num, num3 + 18f * num, 41f * num, 35f * num);
		graphics.DrawEllipse(pen, num2 + 53f * num, num3 + 18f * num, 41f * num, 35f * num);
		graphics.DrawLine(pen2, num2 + 46f * num, num3 + 31f * num, num2 + 54f * num, num3 + 31f * num);
		graphics.DrawLine(pen3, num2 + 81f * num, num3 + 6f * num, num2 + 81f * num, num3 + 15f * num);
		graphics.DrawLine(pen3, num2 + 76.5f * num, num3 + 10.5f * num, num2 + 85.5f * num, num3 + 10.5f * num);
	}
}
