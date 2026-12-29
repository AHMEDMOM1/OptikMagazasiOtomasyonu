using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using OptikOtomasyonu.Entities;

namespace OptikOtomasyonu.Services;

public class GeminiOptikAsistanServisi : IDisposable
{
	private readonly HttpClient _httpClient;

	private readonly bool _httpClientSahibi;

	public GeminiOptikAsistanServisi(HttpClient httpClient = null)
	{
		_httpClientSahibi = httpClient == null;
		_httpClient = httpClient ?? new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		};
	}

	public async Task<string> ReceteyeGoreOneriAlAsync(GozRecetesi recete, string yuzSekli)
	{
		if (recete == null)
		{
			return "Reçete bulunamadı.";
		}
		string prompt = $"Customer face shape: {yuzSekli ?? "Not specified"}. Prescription: right eye (SPH: {recete.SagSph}, CYL: {recete.SagCyl}, axis: {recete.SagAks}), left eye (SPH: {recete.SolSph}, CYL: {recete.SolCyl}, axis: {recete.SolAks}), PD: {recete.PdMesafesi} mm. " + "Uygun bir cam indeksi (1.56, 1.61, 1.67, 1.74) ve çerçeve stili önerisini profesyonel Türkçe ile yaz. Bunun genel bilgilendirme olduğunu ve cam/çerçeve seçiminin bir göz sağlığı uzmanı tarafından doğrulanması gerektiğini açıkla.";
		try
		{
			return await AiSorguGonderAsync(prompt);
		}
		catch
		{
			return YerelOptikHeuristikOnerisi(recete, yuzSekli);
		}
	}

	public async Task<string> MagazaSorusuSorAsync(string soru, string magazaOzeti)
	{
		if (string.IsNullOrWhiteSpace(soru))
		{
			return "Mağaza hakkında bir soru yazın.";
		}
		string prompt = $"Current store summary:\n{magazaOzeti}\n\nQuestion: {soru}\n\n" + "Yalnızca sağlanan mağaza verilerini analiz et ve bir optik mağaza yöneticisi gibi profesyonel Türkçe yanıt ver.";
		try
		{
			return await AiSorguGonderAsync(prompt);
		}
		catch
		{
			return "Çevrimiçi mağaza analizi kullanılamıyor. Bir AI sağlayıcısı yapılandırıp bağlantıyı kontrol ettikten sonra yeniden deneyin. Reçete önerisi çevrimdışı kullanılabilir.";
		}
	}

	private async Task<string> AiSorguGonderAsync(string prompt)
	{
		try
		{
			string text = AppAyarlar.AiApiAnahtariGetir();
			string text2 = AppAyarlar.AiBaseUrlGetir();
			string model = AppAyarlar.AiModelAdiGetir();
			if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
			{
				var value = new
				{
					model = model,
					messages = new[]
					{
						new
						{
							role = "user",
							content = prompt
						}
					},
					reasoning_effort = "none"
				};
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, text2.TrimEnd('/') + "/chat/completions");
				request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", text);
				request.Content = new StringContent(JsonSerializer.Serialize(value), Encoding.UTF8, "application/json");
				using HttpResponseMessage response = await _httpClient.SendAsync(request);
				if (response.IsSuccessStatusCode)
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
					string text3 = jsonDocument.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
					if (!string.IsNullOrWhiteSpace(text3))
					{
						return text3;
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			string text4 = AppAyarlar.GeminiApiAnahtariGetir();
			if (!string.IsNullOrWhiteSpace(text4))
			{
				string requestUri = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key=" + text4;
				var value2 = new
				{
					contents = new[]
					{
						new
						{
							parts = new[]
							{
								new
								{
									text = prompt
								}
							}
						}
					}
				};
				using StringContent content = new StringContent(JsonSerializer.Serialize(value2), Encoding.UTF8, "application/json");
				using HttpResponseMessage response = await _httpClient.PostAsync(requestUri, content);
				if (response.IsSuccessStatusCode)
				{
					using JsonDocument jsonDocument2 = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
					string text5 = jsonDocument2.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
					if (!string.IsNullOrWhiteSpace(text5))
					{
						return text5;
					}
				}
			}
		}
		catch
		{
		}
		throw new Exception("AI hizmetlerinden yanıt alınamadı.");
	}

	public void Dispose()
	{
		if (_httpClientSahibi)
		{
			_httpClient.Dispose();
		}
	}

	private string YerelOptikHeuristikOnerisi(GozRecetesi recete, string yuzSekli)
	{
		double val = Math.Abs(recete.SagSph) + Math.Abs(recete.SagCyl);
		double val2 = Math.Abs(recete.SolSph) + Math.Abs(recete.SolCyl);
		double num = Math.Max(val, val2);
		string text = ((num < 2.0) ? "1.56 standart indeksli cam (düşük numaralı reçete)" : ((num < 4.0) ? "1.61 ince cam (daha hafif görünüm)" : ((!(num < 6.0)) ? "1.74 ultra ince cam (en yüksek inceltme)" : "1.67 ekstra ince cam (yüksek numaralı reçete)")));
		string value = text;
		switch ((yuzSekli ?? string.Empty).Trim().ToLowerInvariant())
		{
		case "round":
		case "yuvarlak":
			text = "Köşeli, kare veya dikdörtgen çerçeveler yuvarlak yüz hatlarını dengeleyebilir.";
			break;
		case "kare":
		case "square":
			text = "Yuvarlak veya oval çerçeveler keskin yüz hatlarını yumuşatabilir.";
			break;
		case "oval":
			text = "Çoğu çerçeve oval yüz şekline uyum sağlar; geniş modeller özellikle uygun olabilir.";
			break;
		case "heart":
		case "kalp":
			text = "Geniş alın görünümünü dengelemek için alt kısmı daha belirgin veya çerçevesiz modeller düşünülebilir.";
			break;
		case "long":
		case "uzun":
		case "dikdörtgen":
			text = "Daha derin, yuvarlak ve geniş köprülü çerçeveler uzun yüz görünümünü dengeleyebilir.";
			break;
		default:
			text = "Yüzünüze rahat ve güvenli biçimde oturan bir optik çerçeve seçin.";
			break;
		}
		string value2 = text;
		return $"[Çevrimdışı asistan önerisi]\n\nCam önerisi: {value}\nÇerçeve önerisi: {value2}\n\n" + "Bu, yerel olarak oluşturulmuş genel bir öneridir; klinik reçete değildir. Cam seçimini ve uyumu bir göz sağlığı uzmanına doğrulatın.";
	}
}
