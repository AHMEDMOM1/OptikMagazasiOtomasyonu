using System;
using System.IO;
using System.Text.Json;

namespace OptikOtomasyonu.Services
{
    /// <summary>
    /// Uygulama genelindeki yapılandırma ayarlarını ve API anahtarlarını yöneten statik sınıf.
    /// 2. Sınıf Nesne Tabanlı Programlama prensiplerine uygun olarak verileri güvenli bir şekilde sağlar.
    /// </summary>
    public static class AppAyarlar
    {
        private const string YerelAyarDosyasi = "appsettings.local.json";

        /// <summary>
        /// Google Gemini API anahtarını getirir. Yedek asistan servisi için kullanılır.
        /// Önce GEMINI_API_KEY çevre değişkenine bakar, bulamazsa yerel JSON dosyasını kontrol eder.
        /// </summary>
        public static string GeminiApiAnahtariGetir()
        {
            try
            {
                string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
                if (!string.IsNullOrEmpty(envKey)) return envKey;

                return JsonAyarOku("GeminiApiKey") ?? "GEMINI_ANAHTARI_YOK";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gemini API anahtarı okunurken hata: " + ex.Message);
                return "HATA_OLUSTU";
            }
        }

        /// <summary>
        /// NVIDIA Nemotron veya benzeri OpenAI uyumlu AI API anahtarını getirir.
        /// Önce NVIDIA_API_KEY veya FREELLMAPI_API_KEY çevre değişkenlerine bakar.
        /// </summary>
        public static string AiApiAnahtariGetir()
        {
            try
            {
                string envKey = Environment.GetEnvironmentVariable("NVIDIA_API_KEY") 
                                ?? Environment.GetEnvironmentVariable("FREELLMAPI_API_KEY");

                if (!string.IsNullOrEmpty(envKey)) return envKey;

                return JsonAyarOku("AiApiKey") ?? "AI_ANAHTARI_YOK";
            }
            catch (Exception ex)
            {
                Console.WriteLine("AI API anahtarı okunurken hata: " + ex.Message);
                return "HATA_OLUSTU";
            }
        }

        /// <summary>
        /// AI servisinin temel URL adresini getirir. Varsayılan: Yerel proxy (LM Studio vb.) adresi.
        /// </summary>
        public static string AiBaseUrlGetir()
        {
            try
            {
                return JsonAyarOku("AiBaseUrl") ?? "http://127.0.0.1:31415/v1";
            }
            catch
            {
                return "http://127.0.0.1:31415/v1";
            }
        }

        /// <summary>
        /// Kullanılacak yapay zeka modelinin adını getirir. Varsayılan: nemotron-3-ultra-550b.
        /// </summary>
        public static string AiModelAdiGetir()
        {
            try
            {
                return JsonAyarOku("AiModelName") ?? "nemotron-3-ultra-550b";
            }
            catch
            {
                return "nemotron-3-ultra-550b";
            }
        }

        /// <summary>
        /// appsettings.local.json dosyasından belirtilen anahtara ait değeri okur.
        /// Bu dosya .gitignore içerisinde tutulmalı ve asla GitHub'a yüklenmemelidir.
        /// </summary>
        private static string JsonAyarOku(string anahtar)
        {
            try
            {
                if (!File.Exists(YerelAyarDosyasi)) return null;

                string jsonIcerik = File.ReadAllText(YerelAyarDosyasi);
                using (JsonDocument doc = JsonDocument.Parse(jsonIcerik))
                {
                    if (doc.RootElement.TryGetProperty(anahtar, out JsonElement deger))
                    {
                        return deger.GetString();
                    }
                }
            }
            catch (Exception ex)
            {
                // Geliştirme aşamasında hataları izlemek için
                Console.WriteLine($"Ayar okuma hatası ({anahtar}): {ex.Message}");
            }
            return null;
        }
    }
}
