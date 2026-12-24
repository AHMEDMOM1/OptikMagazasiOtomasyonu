using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using OptikOtomasyonu.Forms;
using DevExpress.LookAndFeel;

namespace OptikOtomasyonu
{
    /// <summary>
    /// Optik mağazası otomasyonunun uygulama giriş noktasıdır.
    /// </summary>
    internal static class Program
    {
        private const string UygulamaAdi = "OPTIKA";

        /// <summary>
        /// Windows Forms ortamını hazırlar ve ana pencereyi açar.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            try
            {
                // Tüm tarih, ay, gün adı ve para biçimlerinin Türkçe görünmesini sağlar.
                var tr = CultureInfo.GetCultureInfo("tr-TR");
                CultureInfo.DefaultThreadCurrentCulture = tr;
                CultureInfo.DefaultThreadCurrentUICulture = tr;
                Thread.CurrentThread.CurrentCulture = tr;
                Thread.CurrentThread.CurrentUICulture = tr;

                ApplicationConfiguration.Initialize();
                UserLookAndFeel.Default.SetSkinStyle("WXI");

                // Veritabanı ve servislerin yaşam döngüsünü AnaForm yönetir.
                using var anaForm = new AnaForm();
                Application.Run(anaForm);
            }
            catch (Exception ex)
            {
                Environment.ExitCode = 1;

                // Ayrıntılı hata bilgisi yalnızca hata ayıklama çıktısına yazılır.
                Debug.WriteLine("Unexpected application error:");
                Debug.WriteLine(ex);

                string hataAciklamasi = string.IsNullOrWhiteSpace(ex.Message)
                    ? "No additional details are available."
                    : ex.Message;

                string mesaj =
                    "An unexpected error occurred while starting or running the application."
                    + Environment.NewLine + Environment.NewLine
                    + "Details: " + hataAciklamasi
                    + Environment.NewLine + Environment.NewLine
                    + "Please try restarting the application."
                    + Environment.NewLine
                    + "If the problem continues, share these details with the project maintainer."
                    + Environment.NewLine + Environment.NewLine
                    + "The application will now close.";

                // Ana pencere oluşturulamamış olabileceği için sahip belirtilmez.
                MessageBox.Show(
                    mesaj,
                    UygulamaAdi + " - Application error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
