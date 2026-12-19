using System;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using OptikOtomasyonu.Forms;

namespace OptikOtomasyonu;

internal static class Program
{
	private const string UygulamaAdi = "OPTIKA";

	[STAThread]
	private static void Main()
	{
		try
		{
			SQLitePCL.Batteries_V2.Init();
			ApplicationConfiguration.Initialize();
			UserLookAndFeel.Default.SetSkinStyle("WXI");
			using AnaForm mainForm = new AnaForm();
			Application.Run(mainForm);
		}
		catch (Exception ex)
		{
			Environment.ExitCode = 1;
			string text = (string.IsNullOrWhiteSpace(ex.Message) ? "No additional details are available." : ex.Message);
			MessageBox.Show("An unexpected error occurred while starting or running the application." + Environment.NewLine + Environment.NewLine + "Details: " + text + Environment.NewLine + Environment.NewLine + "Please try restarting the application." + Environment.NewLine + "If the problem continues, share these details with the project maintainer." + Environment.NewLine + Environment.NewLine + "The application will now close.", "OPTIKA - Application error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}
}
