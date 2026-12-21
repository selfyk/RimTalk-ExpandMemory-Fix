using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using RimTalk.Memory.AI.Client.Dto;
using RimTalk.Memory.Utils;
using RimTalk.MemoryPatch;
using UnityEngine;
using UnityEngine.Networking;
using Verse;

namespace RimTalk.Memory.AI.Client;

public sealed class Player2Client : IAIClient
{
	private const string GameClientId = "01a05876-8d6b-7376-92ef-0e51b45d130c";

	private string _apiKey;

	private string _baseUrl;

	public async Task<Payload> GetChatCompletionAsync(string prompt)
	{
		string json = JsonUtil.SerializeToJson(new Player2Request
		{
			Messages = new List<Player2Message>(1)
			{
				new Player2Message
				{
					Role = "user",
					Content = (prompt ?? string.Empty)
				}
			},
			MaxTokens = RimTalkMemoryPatchMod.Settings.SummaryMaxTokens
		});
		Payload payload = new Payload
		{
			Model = "Player2",
			Request = json
		};
		try
		{
			await EnsureLocalConnectionAsync();
			if (string.IsNullOrWhiteSpace(_apiKey))
			{
				throw new InvalidOperationException("Player2 local app is unavailable.");
			}
			string text = await SendRequestAsync(json);
			payload.URL = _baseUrl + "/chat/completions";
			if (JsonUtil.TryDeserializeFromJson<OpenAIResponse>(text, out var result, out var _))
			{
				List<Choice> list = result?.Choices;
				if (list != null && list.Count > 0)
				{
					string text2 = result.Choices[0]?.Message?.Content;
					if (text2 != null)
					{
						payload.IsValid = true;
						payload.Response = text2;
						payload.TokenCount = result.Usage?.TotalTokens;
						return payload;
					}
				}
			}
			payload.ErrorMessage = "Player2 response could not be parsed.";
			payload.Response = text;
			return payload;
		}
		catch (Exception ex)
		{
			payload.URL = _baseUrl + "/chat/completions";
			payload.ErrorMessage = ex.Message;
			Log.Warning("[RimTalk.Memory.AI] Player2 failed: " + ex.Message);
			return payload;
		}
	}

	public async Task<bool> ValidateAsync()
	{
		try
		{
			return (await GetChatCompletionAsync("ping")).IsValid;
		}
		catch
		{
			return false;
		}
	}

	private Task<string> SendRequestAsync(string json)
	{
		return SendRequestToUrlAsync(_baseUrl + "/chat/completions", json, _apiKey);
	}

	private async Task EnsureLocalConnectionAsync()
	{
		if (string.IsNullOrEmpty(_apiKey))
		{
			(string, string)? tuple = await TryGetLocalConnectionAsync();
			if (tuple.HasValue)
			{
				_apiKey = tuple.Value.Item1;
				_baseUrl = tuple.Value.Item2;
			}
			else
			{
				Log.Warning("[RimTalk.Memory.AI] EnsureLocalConnectionAsync got null from TryGetLocalConnectionAsync.");
			}
		}
	}

	private static async Task<string> SendRequestToUrlAsync(string url, string json, string apiKey)
	{
		UnityWebRequest request = new UnityWebRequest(url, "POST");
		try
		{
			request.uploadHandler = (UploadHandler)new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
			request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
			request.SetRequestHeader("Content-Type", "application/json");
			request.SetRequestHeader("Authorization", "Bearer " + apiKey);
			request.SetRequestHeader("player2-game-key", "01a05876-8d6b-7376-92ef-0e51b45d130c");
			request.timeout = 120;
			await SendWebRequestAsync(request);
			if (request.result != UnityWebRequest.Result.Success)
			{
				string text = request.downloadHandler.text;
				throw new InvalidOperationException(string.IsNullOrWhiteSpace(text) ? request.error : text);
			}
			return request.downloadHandler.text;
		}
		finally
		{
			((IDisposable)request)?.Dispose();
		}
	}

	private static async Task<(string Key, string BaseUrl)?> TryGetLocalConnectionAsync()
	{
		foreach (string baseUrl in GetCandidateBaseUrls())
		{
			try
			{
				UnityWebRequest health = UnityWebRequest.Get(baseUrl + "/health");
				try
				{
					health.timeout = 2;
					await SendWebRequestAsync(health);
					if (health.result != UnityWebRequest.Result.Success)
					{
						Log.Warning($"[RimTalk.Memory.AI] Health failed at {baseUrl}: result={health.result}, code={health.responseCode}, err={health.error}");
						continue;
					}

					UnityWebRequest login = new UnityWebRequest(baseUrl + "/login/web/" + GameClientId, "POST");
					try
					{
						login.uploadHandler = (UploadHandler)new UploadHandlerRaw(Encoding.UTF8.GetBytes("{}"));
						login.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
						login.SetRequestHeader("Content-Type", "application/json");
						login.timeout = 3;
						await SendWebRequestAsync(login);
						string loginBody = login.downloadHandler.text;
						if (login.result != UnityWebRequest.Result.Success)
						{
							Log.Warning($"[RimTalk.Memory.AI] Login failed at {baseUrl}: result={login.result}, code={login.responseCode}, err={login.error}, body={loginBody}");
							continue;
						}

						if (JsonUtil.TryDeserializeFromJson<Player2LoginResponse>(loginBody, out var result2, out var err) && !string.IsNullOrWhiteSpace(result2?.P2Key))
						{
							Log.Message("[RimTalk.Memory.AI] Player2 local app detected at " + baseUrl + ".");
							return (result2.P2Key, baseUrl);
						}

						Log.Warning($"[RimTalk.Memory.AI] Login parse failed at {baseUrl}: body={loginBody}, err={err}");
					}
					finally
					{
						((IDisposable)login)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)health)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				Log.Warning($"[RimTalk.Memory.AI] Player2 probe failed at {baseUrl}: {ex.Message}");
			}
		}
		return null;
	}

	private static IEnumerable<string> GetCandidateBaseUrls()
	{
		List<string> list = new List<string>();
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "game.player2.client", "api.port");
			if (File.Exists(path) && int.TryParse(File.ReadAllText(path).Trim(), out var result) && result > 0)
			{
				list.Add($"http://127.0.0.1:{result}/v1");
				list.Add($"http://localhost:{result}/v1");
			}
		}
		catch
		{
		}
		list.Add("http://127.0.0.1:4315/v1");
		list.Add("http://127.0.0.1:4316/v1");
		list.Add("http://localhost:4315/v1");
		list.Add("http://localhost:4316/v1");
		return list;
	}

	private static Task SendWebRequestAsync(UnityWebRequest request)
	{
		TaskCompletionSource<bool> completion = new TaskCompletionSource<bool>();
		((AsyncOperation)request.SendWebRequest()).completed += (AsyncOperation _) =>
		{
			completion.TrySetResult(result: true);
		};
		return completion.Task;
	}
}
