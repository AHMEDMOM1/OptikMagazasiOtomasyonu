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
        if (recete == null) return "No prescription was found.";

        string prompt = $"Customer face shape: {yuzSekli ?? "Not specified"}. " +
                        $"Prescription: right eye (SPH: {recete.SagSph}, CYL: {recete.SagCyl}, axis: {recete.SagAks}), " +
                        $"left eye (SPH: {recete.SolSph}, CYL: {recete.SolCyl}, axis: {recete.SolAks}), PD: {recete.PdMesafesi} mm. " +
                        "Recommend a suitable lens index (1.56, 1.61, 1.67, 1.74) and frame style in professional English. " +
                        "Explain that this is general guidance and fitting must be confirmed by an eye-care professional.";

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
        if (string.IsNullOrWhiteSpace(soru)) return "Enter a question about the store.";

        string prompt = $"Current store summary:\n{magazaOzeti}\n\n" +
                        $"Question: {soru}\n\n" +
                        "Analyze only the supplied store data and respond in professional English as an optical store manager.";
        
        try
        {
            return await AiSorguGonderAsync(prompt);
        }
        catch
        {
            return "Online store analysis is unavailable. Configure an AI provider and check your connection, then try again. Prescription advice is still available offline.";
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

        throw new Exception("AI services are not responding.");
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
            < 2.00 => "1.56 standard-index lens (mild prescription)",
            < 4.00 => "1.61 thin lens (a lighter appearance)",
            < 6.00 => "1.67 extra-thin lens (higher prescription)",
            _ => "1.74 ultra-thin lens (maximum thinning)"
        };

        string yuzTipi = (yuzSekli ?? string.Empty).Trim().ToLowerInvariant();
        string cerceveOnerisi = yuzTipi switch
        {
            "yuvarlak" or "round" => "Angular, square or rectangular frames can balance rounded features.",
            "kare" or "square" => "Round or oval frames can soften angular features.",
            "oval" => "Most frame styles suit an oval face; wider designs can work especially well.",
            "kalp" or "heart" => "Consider bottom-heavy or rimless frames to balance a wider forehead.",
            "dikdörtgen" or "uzun" or "long" => "Deeper, rounded frames with a wide bridge can balance a longer face.",
            _ => "Choose an optical frame that fits your face comfortably and securely."
        };

        return $"[Offline assistant advice]\n\n" +
               $"Lens recommendation: {camOnerisi}\n" +
               $"Frame recommendation: {cerceveOnerisi}\n\n" +
               "General guidance generated locally, not a clinical prescription. Confirm lens selection and fitting with an eye-care professional.";
    }
}
