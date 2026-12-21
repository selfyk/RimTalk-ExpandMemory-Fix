using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.AI;

public static class EmbeddingService
{
	private static Dictionary<string, float[]> embeddingCache = new Dictionary<string, float[]>();

	private const int MAX_CACHE_SIZE = 500;

	private static bool isInitialized = false;

	private static string apiKey = "";

	private static string apiUrl = "";

	private static string provider = "";

	private static int embeddingDimension = 1024;

	public static void Initialize()
	{
		if (isInitialized)
		{
			return;
		}
		try
		{
			Log.Message("[Embedding] v3.3.2.27: semantic embedding was removed; SuperKeywordEngine is used instead");
		}
		catch (Exception ex)
		{
			Log.Error("[Embedding] Init failed: " + ex.Message);
			isInitialized = false;
		}
	}

	public static bool IsAvailable()
	{
		return false;
	}

	public static async Task<float[]> GetEmbeddingAsync(string text)
	{
		if (!IsAvailable())
		{
			return null;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string cacheKey = GenerateCacheKey(text);
		lock (embeddingCache)
		{
			if (embeddingCache.TryGetValue(cacheKey, out var value))
			{
				if (Prefs.DevMode && UnityEngine.Random.value < 0.01f)
				{
					Log.Message($"[Embedding] Cache hit ({embeddingCache.Count}/{500})");
				}
				return value;
			}
		}
		if (Prefs.DevMode && UnityEngine.Random.value < 0.2f)
		{
			Log.Message("[Embedding] API call: " + text.Substring(0, Math.Min(30, text.Length)) + "...");
		}
		float[] array = await CallEmbeddingAPIAsync(text);
		if (array != null)
		{
			lock (embeddingCache)
			{
				if (embeddingCache.Count >= 500)
				{
					List<string> list = embeddingCache.Keys.Take(50).ToList();
					foreach (string item in list)
					{
						embeddingCache.Remove(item);
					}
					if (Prefs.DevMode && UnityEngine.Random.value < 0.1f)
					{
						Log.Message($"[Embedding] Cache cleanup: {list.Count} removed, {embeddingCache.Count} remain");
					}
				}
				embeddingCache[cacheKey] = array;
			}
		}
		return array;
	}

	public static async Task<Dictionary<string, float[]>> GetEmbeddingsBatchAsync(List<string> texts)
	{
		Dictionary<string, float[]> results = new Dictionary<string, float[]>();
		if (!IsAvailable() || texts == null || texts.Count == 0)
		{
			return results;
		}
		for (int i = 0; i < texts.Count; i += 20)
		{
			List<string> list = texts.Skip(i).Take(20).ToList();
			foreach (string text in list)
			{
				try
				{
					float[] array = await GetEmbeddingAsync(text);
					if (array != null)
					{
						results[text] = array;
					}
				}
				catch (Exception ex)
				{
					Log.Warning("[Embedding] Failed to get embedding for text: " + ex.Message);
				}
			}
			if (i + 20 < texts.Count)
			{
				await Task.Delay(100);
			}
		}
		return results;
	}

	public static float CosineSimilarity(float[] vectorA, float[] vectorB)
	{
		if (vectorA == null || vectorB == null)
		{
			return 0f;
		}
		if (vectorA.Length != vectorB.Length)
		{
			Log.Error($"[Embedding] Vector dimension mismatch: {vectorA.Length} vs {vectorB.Length}");
			return 0f;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		for (int i = 0; i < vectorA.Length; i++)
		{
			num += vectorA[i] * vectorB[i];
			num2 += vectorA[i] * vectorA[i];
			num3 += vectorB[i] * vectorB[i];
		}
		if (num2 == 0f || num3 == 0f)
		{
			return 0f;
		}
		return num / (float)(Math.Sqrt(num2) * Math.Sqrt(num3));
	}

	private static async Task<float[]> CallEmbeddingAPIAsync(string text)
	{
		_ = 1;
		try
		{
			if (provider == "Google")
			{
				return await CallGeminiEmbeddingAsync(text);
			}
			return await CallOpenAIStyleEmbeddingAsync(text);
		}
		catch (Exception ex)
		{
			Log.Error("[Embedding] API call failed: " + ex.Message);
			return null;
		}
	}

	private static async Task<float[]> CallOpenAIStyleEmbeddingAsync(string text)
	{
		if (string.IsNullOrEmpty(apiKey))
		{
			Log.Error("[Embedding] API Key is empty! Please configure it in Mod Settings.");
			return null;
		}
		if (Prefs.DevMode)
		{
			Log.Message("[Embedding] Calling " + provider + " API...");
			Log.Message("[Embedding] API URL: " + apiUrl);
			Log.Message($"[Embedding] API Key: {apiKey.Substring(0, Math.Min(10, apiKey.Length))}... (length: {apiKey.Length})");
		}
		HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
		request.Method = "POST";
		request.ContentType = "application/json";
		request.Headers["Authorization"] = "Bearer " + apiKey;
		request.Timeout = 10000;
		string model = ((provider == "DeepSeek") ? "deepseek-embedding" : "text-embedding-ada-002");
		string text2 = BuildOpenAIEmbeddingRequest(text, model);
		if (Prefs.DevMode)
		{
			Log.Message("[Embedding] Request body: " + text2.Substring(0, Math.Min(200, text2.Length)) + "...");
		}
		byte[] bodyRaw = Encoding.UTF8.GetBytes(text2);
		request.ContentLength = bodyRaw.Length;
		using (Stream stream = await request.GetRequestStreamAsync())
		{
			await stream.WriteAsync(bodyRaw, 0, bodyRaw.Length);
		}
		try
		{
			using HttpWebResponse response = (HttpWebResponse)(await request.GetResponseAsync());
			using StreamReader streamReader = new StreamReader(response.GetResponseStream());
			string text3 = await streamReader.ReadToEndAsync();
			if (Prefs.DevMode)
			{
				Log.Message($"[Embedding] Response status: {response.StatusCode}");
				Log.Message("[Embedding] Response: " + text3.Substring(0, Math.Min(200, text3.Length)) + "...");
			}
			return ParseOpenAIEmbeddingResponse(text3);
		}
		catch (WebException ex)
		{
			if (ex.Response != null)
			{
				using HttpWebResponse httpWebResponse = (HttpWebResponse)ex.Response;
				using StreamReader streamReader2 = new StreamReader(httpWebResponse.GetResponseStream());
				string arg = streamReader2.ReadToEnd();
				Log.Error($"[Embedding] API Error {httpWebResponse.StatusCode}: {arg}");
			}
			throw;
		}
	}

	private static async Task<float[]> CallGeminiEmbeddingAsync(string text)
	{
		HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
		request.Method = "POST";
		request.ContentType = "application/json";
		request.Timeout = 10000;
		string s = BuildGeminiEmbeddingRequest(text);
		byte[] bodyRaw = Encoding.UTF8.GetBytes(s);
		request.ContentLength = bodyRaw.Length;
		using (Stream stream = await request.GetRequestStreamAsync())
		{
			await stream.WriteAsync(bodyRaw, 0, bodyRaw.Length);
		}
		using HttpWebResponse response = (HttpWebResponse)(await request.GetResponseAsync());
		using StreamReader streamReader = new StreamReader(response.GetResponseStream());
		return ParseGeminiEmbeddingResponse(await streamReader.ReadToEndAsync());
	}

	private static string BuildOpenAIEmbeddingRequest(string text, string model)
	{
		string text2 = text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append("\"model\":\"" + model + "\",");
		stringBuilder.Append("\"input\":\"" + text2 + "\"");
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private static string BuildGeminiEmbeddingRequest(string text)
	{
		string text2 = text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append("\"content\":{");
		stringBuilder.Append("\"parts\":[{");
		stringBuilder.Append("\"text\":\"" + text2 + "\"");
		stringBuilder.Append("}]");
		stringBuilder.Append("}");
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private static float[] ParseOpenAIEmbeddingResponse(string responseText)
	{
		try
		{
			int num = responseText.IndexOf("\"embedding\":");
			if (num == -1)
			{
				return null;
			}
			int num2 = responseText.IndexOf('[', num);
			int num3 = responseText.IndexOf(']', num2);
			if (num2 == -1 || num3 == -1)
			{
				return null;
			}
			string[] array = responseText.Substring(num2 + 1, num3 - num2 - 1).Split(new char[] { ',' }, StringSplitOptions.None);
			float[] array2 = new float[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (!float.TryParse(array[i].Trim(), out array2[i]))
				{
					Log.Error($"[Embedding] Failed to parse float at index {i}");
					return null;
				}
			}
			return array2;
		}
		catch (Exception ex)
		{
			Log.Error("[Embedding] Parse error: " + ex.Message);
			return null;
		}
	}

	private static float[] ParseGeminiEmbeddingResponse(string responseText)
	{
		try
		{
			int num = responseText.IndexOf("\"values\":");
			if (num == -1)
			{
				return null;
			}
			int num2 = responseText.IndexOf('[', num);
			int num3 = responseText.IndexOf(']', num2);
			if (num2 == -1 || num3 == -1)
			{
				return null;
			}
			string[] array = responseText.Substring(num2 + 1, num3 - num2 - 1).Split(new char[] { ',' }, StringSplitOptions.None);
			float[] array2 = new float[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (!float.TryParse(array[i].Trim(), out array2[i]))
				{
					Log.Error($"[Embedding] Failed to parse float at index {i}");
					return null;
				}
			}
			return array2;
		}
		catch (Exception ex)
		{
			Log.Error("[Embedding] Parse error: " + ex.Message);
			return null;
		}
	}

	private static string GenerateCacheKey(string text)
	{
		int hashCode = text.GetHashCode();
		return $"{provider}_{hashCode}";
	}

	public static void ClearCache()
	{
		lock (embeddingCache)
		{
			int count = embeddingCache.Count;
			embeddingCache.Clear();
			Log.Message($"[Embedding] Cleared {count} cached embeddings");
		}
	}

	public static EmbeddingCacheStats GetCacheStats()
	{
		lock (embeddingCache)
		{
			return new EmbeddingCacheStats
			{
				CachedCount = embeddingCache.Count,
				MaxCacheSize = 500,
				Provider = provider,
				Dimension = embeddingDimension,
				IsInitialized = isInitialized
			};
		}
	}

	public static EmbeddingServiceWrapper GetInstance()
	{
		return new EmbeddingServiceWrapper();
	}

	public static float[] GetEmbedding(string text)
	{
		try
		{
			Task<float[]> embeddingAsync = GetEmbeddingAsync(text);
			embeddingAsync.Wait(5000);
			return embeddingAsync.Result;
		}
		catch (Exception ex)
		{
			Log.Warning("[Embedding] Sync GetEmbedding failed: " + ex.Message);
			return null;
		}
	}
}
