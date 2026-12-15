using System.Text;
using System.Net.Http;
using System.Text.Json;
using System.Net.Http.Headers;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Services;

/// <summary>
/// Optik mağazası için yapay zeka destekli asistan servisi.
/// NVIDIA Nemotron (Birincil) ve Google Gemini 3 Flash (Yedek) API'lerini kullanır.
/// </summary>
public class GeminiOptikAsistanServisi : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly bool _httpClientSahibi;

    public GeminiOptikAsistanServisi(HttpClient httpClient = null)
    {
        _httpClientSahibi = httpClient == null;
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    /// <summary>
    /// Göz reçetesi ve yüz şekline göre AI'dan çerçeve ve cam önerisi alır.
    /// </summary>
    public async Task<string> ReceteyeGoreOneriAlAsync(GozRecetesi recete, string yuzSekli)
    {
        if (recete == null) return "Hata: Reçete bilgisi bulunamadı.";

        string prompt = $"Müşteri Yüz Şekli: {yuzSekli ?? "Belirtilmemiş"}. " +
                        $"Reçete Detayları: Sağ Göz (Sph: {recete.SagSph}, Cyl: {recete.SagCyl}, Aks: {recete.SagAks}), " +
                        $"Sol Göz (Sph: {recete.SolSph}, Cyl: {recete.SolCyl}, Aks: {recete.SolAks}), PD Mesafesi: {recete.PdMesafesi}. " +
                        $"Bu verilere dayanarak en uygun cam indeksini (1.56, 1.61, 1.67, 1.74) ve yüz şekline en uygun çerçeve tipini profesyonel bir dille Türkçe olarak öner.";

        try
        {
            return await AiSorguGonderAsync(prompt);
        }
        catch
        {
            return YerelOptikHeuristikOnerisi(recete, yuzSekli);
        }
    }

    /// <summary>
    /// Mağaza genel durumu veya stoklar hakkında AI'ya soru sorar.
    /// </summary>
    public async Task<string> MagazaSorusuSorAsync(string soru, string magazaOzeti)
    {
        if (string.IsNullOrWhiteSpace(soru)) return "Lütfen bir soru giriniz.";

        string prompt = $"Mağaza Mevcut Durum Özeti:\n{magazaOzeti}\n\n" +
                        $"Soru: {soru}\n\n" +
                        $"Lütfen yukarıdaki mağaza verilerini analiz ederek profesyonel bir optik mağaza yöneticisi gibi Türkçe cevap ver.";
        
        try
        {
            return await AiSorguGonderAsync(prompt);
        }
        catch
        {
            return "Şu an yapay zeka servislerine ulaşılamıyor. Lütfen internet bağlantınızı kontrol edin veya daha sonra tekrar deneyin.";
        }
    }

    private async Task<string> AiSorguGonderAsync(string prompt)
    {
        // 1. ADIM: NVIDIA Nemotron 3 Ultra (Primary - OpenAI Compatible)
        try
        {
            string apiKey = AppAyarlar.AiApiAnahtariGetir();
            string baseUrl = AppAyarlar.AiBaseUrlGetir();
            string modelName = AppAyarlar.AiModelAdiGetir();

            if (!string.IsNullOrWhiteSpace(apiKey) && !string.IsNullOrWhiteSpace(baseUrl))
            {
                var requestBody = new
                {
                    model = modelName,
                    messages = new[] { new { role = "user", content = prompt } },
                    reasoning_effort = "none"
                };

                using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/chat/completions");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                using var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    string cevap = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                    if (!string.IsNullOrWhiteSpace(cevap)) return cevap;
                }
            }
        }
        catch 
        { 
            // Nemotron başarısız olursa veya yapılandırılmamışsa Gemini'ye geç
        }

        // 2. ADIM: Google Gemini 3 Flash (Fallback)
        try
        {
            string geminiKey = AppAyarlar.GeminiApiAnahtariGetir();
            if (!string.IsNullOrWhiteSpace(geminiKey))
            {
                string geminiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={geminiKey}";
                
                var geminiBody = new 
                { 
                    contents = new[] { new { parts = new[] { new { text = prompt } } } } 
                };

                using var content = new StringContent(JsonSerializer.Serialize(geminiBody), Encoding.UTF8, "application/json");
                using var response = await _httpClient.PostAsync(geminiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    string cevap = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
                    if (!string.IsNullOrWhiteSpace(cevap)) return cevap;
                }
            }
        }
        catch 
        { 
            // Gemini de başarısız olursa offline heuristiğe düşer
        }

        throw new Exception("Yapay zeka servisleri şu an yanıt vermiyor.");
    }

    public void Dispose()
    {
        if (_httpClientSahibi) _httpClient.Dispose();
    }

    /// <summary>
    /// İnternet veya API erişimi olmadığında çalışan temel optik kuralları (Heuristics).
    /// </summary>
    private string YerelOptikHeuristikOnerisi(GozRecetesi recete, string yuzSekli)
    {
        // Toplam diyoptri gücüne göre cam inceltme önerisi
        double sagGuc = Math.Abs(recete.SagSph) + Math.Abs(recete.SagCyl);
        double solGuc = Math.Abs(recete.SolSph) + Math.Abs(recete.SolCyl);
        double maxDiyoptri = Math.Max(sagGuc, solGuc);

        string camOnerisi = maxDiyoptri switch
        {
            < 2.00 => "1.56 Standart İndeks Cam (Hafif numara)",
            < 4.00 => "1.61 İnceltilmiş Cam (Estetik görünüm)",
            < 6.00 => "1.67 Süper İnce Cam (Yüksek konfor)",
            _ => "1.74 Ultra İnce Cam (Maksimum inceltme)"
        };

        string yuzTipi = (yuzSekli ?? "Bilinmiyor").ToLower();
        string cerceveOnerisi = yuzTipi switch
        {
            "yuvarlak" => "Köşeli, kare veya dikdörtgen çerçeveler yüz hatlarınızı dengeler.",
            "kare" => "Yuvarlak veya oval çerçeveler sert yüz hatlarını yumuşatır.",
            "oval" => "Hemen hemen her çerçeve tipi uygundur, özellikle geniş modeller şık durur.",
            "kalp" => "Alt kısmı daha geniş olan veya çerçevesiz modeller tercih edilmelidir.",
            "dikdörtgen" => "Geniş köprülü ve yuvarlak hatlı çerçeveler yüzü daha kısa gösterir.",
            _ => "Yüz tipinize uygun standart optik çerçeveler önerilir."
        };

        return $"[Çevrimdışı Asistan Önerisi]\n\n" +
               $"Cam Seçimi: {camOnerisi}\n" +
               $"Çerçeve Seçimi: {cerceveOnerisi}\n\n" +
               $"(Not: Bu öneri yerel algoritmalar ile oluşturulmuştur. Daha detaylı analiz için internet bağlantısı gereklidir.)";
    }
}
