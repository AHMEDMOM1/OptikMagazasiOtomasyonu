using System;
using System.IO;
using System.Text.Json;

namespace OptikOtomasyonu.Services;

public static class AppAyarlar
{
	private const string YerelAyarDosyasi = "appsettings.local.json";

	public static string GeminiApiAnahtariGetir()
	{
		try
		{
			string environmentVariable = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
			if (!string.IsNullOrWhiteSpace(environmentVariable))
			{
				return environmentVariable;
			}
			return JsonAyarOku("GeminiApiKey");
		}
		catch (Exception ex)
		{
			Console.WriteLine("Could not read the Gemini API key: " + ex.Message);
			return null;
		}
	}

	public static string AiApiAnahtariGetir()
	{
		try
		{
			string text = Environment.GetEnvironmentVariable("NVIDIA_API_KEY") ?? Environment.GetEnvironmentVariable("FREELLMAPI_API_KEY");
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return JsonAyarOku("AiApiKey");
		}
		catch (Exception ex)
		{
			Console.WriteLine("Could not read the AI API key: " + ex.Message);
			return null;
		}
	}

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

	private static string JsonAyarOku(string anahtar)
	{
		try
		{
			if (!File.Exists("appsettings.local.json"))
			{
				return null;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText("appsettings.local.json"));
			if (jsonDocument.RootElement.TryGetProperty(anahtar, out var value))
			{
				return value.GetString();
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Could not read setting " + anahtar + ": " + ex.Message);
		}
		return null;
	}
}
