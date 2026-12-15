using System;
using System.Diagnostics;
using System.Windows.Forms;
using OptikOtomasyonu.Forms;

namespace OptikOtomasyonu
{
    /// <summary>
    /// Optik mağazası otomasyonunun uygulama giriş noktasıdır.
    /// </summary>
    internal static class Program
    {
        private const string UygulamaAdi = "Optik Mağazası Otomasyonu";

        /// <summary>
        /// Windows Forms ortamını hazırlar ve ana pencereyi açar.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();

                // Veritabanı ve servislerin yaşam döngüsünü AnaForm yönetir.
                using var anaForm = new AnaForm();
                Application.Run(anaForm);
            }
            catch (Exception ex)
            {
                Environment.ExitCode = 1;

                // Ayrıntılı hata bilgisi yalnızca hata ayıklama çıktısına yazılır.
                Debug.WriteLine("Uygulama çalıştırılırken beklenmeyen hata:");
                Debug.WriteLine(ex);

                string hataAciklamasi = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Hata ayrıntısı bulunamadı."
                    : ex.Message;

                string mesaj =
                    "Uygulama başlatılırken veya çalışırken beklenmeyen bir hata oluştu."
                    + Environment.NewLine + Environment.NewLine
                    + "Hata açıklaması: " + hataAciklamasi
                    + Environment.NewLine + Environment.NewLine
                    + "Lütfen uygulamayı yeniden başlatmayı deneyin."
                    + Environment.NewLine
                    + "Sorun devam ederse hata açıklamasını proje sorumlusuyla paylaşın."
                    + Environment.NewLine + Environment.NewLine
                    + "Uygulama kapatılacaktır.";

                // Ana pencere oluşturulamamış olabileceği için sahip belirtilmez.
                MessageBox.Show(
                    mesaj,
                    UygulamaAdi + " - Uygulama Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
