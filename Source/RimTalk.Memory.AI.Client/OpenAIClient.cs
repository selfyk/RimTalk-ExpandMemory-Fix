using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using RimTalk.Memory.AI.Client.Dto;
using RimTalk.Memory.Utils;
using RimTalk.MemoryPatch;
using UnityEngine;
using UnityEngine.Networking;
using Verse;

namespace RimTalk.Memory.AI.Client;

public class OpenAIClient : IAIClient
{
	private class GameExitException : Exception
	{
	}

	private class ConnectTimeoutException : Exception
	{
	}

	private class ReadTimeoutException : Exception
	{
	}

	private class ResponseException : Exception
	{
		public long StatusCode { get; }

		public string RawResponse { get; }

		public ResponseException(long statusCode, string rawResponse)
		{
			StatusCode = statusCode;
			RawResponse = rawResponse;
		}
	}

	private readonly Uri _url;

	private readonly string _apiKey;

	private readonly string _model;

	private const string DefaultPath = "/v1/chat/completions";

	private const float ConnectTimeoutSec = 120f;

	private const float ReadTimeoutSec = 60f;

	private const float PollIntervalSec = 0.1f;

	private static readonly int[] RetryDelayMs = new int[2] { 4000, 8000 };

	private static int MaxRetrys => RetryDelayMs.Length;

	public OpenAIClient(ApiConfig config)
	{
		_url = new Uri(config.URL, UriKind.Absolute);
		if (_url.AbsolutePath == "/")
		{
			_url = new Uri(_url, "/v1/chat/completions");
		}
		_apiKey = config.ApiKey;
		_model = config.CustomModelName;
	}

	public async Task<Payload> GetChatCompletionAsync(string prompt)
	{
		bool isAILogEnabled = RimTalkMemoryPatchMod.Settings.EnableAILog;
		string jsonContent = BuildRequestJson(prompt);
		Payload payload = (isAILogEnabled ? new Payload
		{
			URL = _url.OriginalString,
			Model = _model,
			Request = jsonContent
		} : new Payload());
		Exception ex = null;
		for (int retry = 0; retry <= MaxRetrys; retry++)
		{
			if (retry > 0)
			{
				int num = RetryDelayMs[retry - 1];
				Log.Message($"[RimTalk.Memory.AI.Client] Attempt {retry}/{MaxRetrys + 1} failed (model={_model}). Retrying in {num} ms.");
				await Task.Delay(num);
			}
			try
			{
				return ParseSuccessResponse(await SendRequestAsync(jsonContent), payload);
			}
			catch (GameExitException)
			{
				Log.Error("[RimTalk.Memory.AI.Client] The game was left; request aborted");
				if (isAILogEnabled)
				{
					payload.ErrorMessage = "Game exited during request";
				}
				return payload;
			}
			catch (ConnectTimeoutException ex3)
			{
				Log.Warning($"[RimTalk.Memory.AI.Client] Connection timeout after {120f} seconds");
				ex = ex3;
			}
			catch (ReadTimeoutException ex4)
			{
				Log.Warning($"[RimTalk.Memory.AI.Client] Read timeout after {60f} seconds");
				ex = ex4;
			}
			catch (ResponseException ex5)
			{
				long statusCode = ex5.StatusCode;
				string rawResponse = ex5.RawResponse;
				switch (statusCode)
				{
					case 429L:
						Log.Warning("[RimTalk.Memory.AI.Client] Quota exceeded for model " + _model);
						ex = ex5;
						break;
					case 500L:
					case 501L:
					case 502L:
					case 503L:
					case 504L:
					case 505L:
					case 506L:
					case 507L:
					case 508L:
					case 509L:
					case 510L:
					case 511L:
					case 512L:
					case 513L:
					case 514L:
					case 515L:
					case 516L:
					case 517L:
					case 518L:
					case 519L:
					case 520L:
					case 521L:
					case 522L:
					case 523L:
					case 524L:
					case 525L:
					case 526L:
					case 527L:
					case 528L:
					case 529L:
					case 530L:
					case 531L:
					case 532L:
					case 533L:
					case 534L:
					case 535L:
					case 536L:
					case 537L:
					case 538L:
					case 539L:
					case 540L:
					case 541L:
					case 542L:
					case 543L:
					case 544L:
					case 545L:
					case 546L:
					case 547L:
					case 548L:
					case 549L:
					case 550L:
					case 551L:
					case 552L:
					case 553L:
					case 554L:
					case 555L:
					case 556L:
					case 557L:
					case 558L:
					case 559L:
					case 560L:
					case 561L:
					case 562L:
					case 563L:
					case 564L:
					case 565L:
					case 566L:
					case 567L:
					case 568L:
					case 569L:
					case 570L:
					case 571L:
					case 572L:
					case 573L:
					case 574L:
					case 575L:
					case 576L:
					case 577L:
					case 578L:
					case 579L:
					case 580L:
					case 581L:
					case 582L:
					case 583L:
					case 584L:
					case 585L:
					case 586L:
					case 587L:
					case 588L:
					case 589L:
					case 590L:
					case 591L:
					case 592L:
					case 593L:
					case 594L:
					case 595L:
					case 596L:
					case 597L:
					case 598L:
					case 599L:
						Log.Warning($"[RimTalk.Memory.AI.Client] HTTP {statusCode} error for model {_model}");
						ex = ex5;
						break;
					case 401L:
					case 403L:
						Log.Warning("[RimTalk.Memory.AI.Client] Authentication failed for model " + _model);
						if (isAILogEnabled)
						{
							payload.ErrorMessage = ExtractErrorMessage(rawResponse) ?? "Authentication failed";
							payload.Response = rawResponse;
						}
						return payload;
					default:
						Log.Warning($"[RimTalk.Memory.AI.Client] HTTP {statusCode} error for model {_model}");
						if (isAILogEnabled)
						{
							payload.ErrorMessage = ExtractErrorMessage(rawResponse) ?? $"HTTP {statusCode} error";
							payload.Response = rawResponse;
						}
						return payload;
				}
			}
		}
		Log.Warning($"[RimTalk.Memory.AI.Client] All {MaxRetrys} attempts exhausted (model={_model}).");
		if (isAILogEnabled)
		{
			if (ex is ResponseException { RawResponse: var rawResponse2 } ex6)
			{
				payload.Response = rawResponse2;
				payload.ErrorMessage = ExtractErrorMessage(rawResponse2) ?? ((ex6.StatusCode == 429) ? "Quota exceeded" : $"HTTP {ex6.StatusCode} error");
			}
			else
			{
				string errorMessage;
				if (ex is ConnectTimeoutException)
				{
					errorMessage = "Connection timeout";
				}
				else
				{
					errorMessage = ((!(ex is ReadTimeoutException)) ? null : "Read timeout");
				}
				payload.ErrorMessage = errorMessage;
			}
		}
		return payload;
	}

	public async Task<bool> ValidateAsync()
	{
		string jsonContent = BuildRequestJson("ping", 1);
		try
		{
			await SendRequestAsync(jsonContent);
			return true;
		}
		catch (ConnectTimeoutException)
		{
			MessageUtil.MessageAndError($"[RimTalk.Memory.AI.Client] ValidateAsync connection timeout after {120f} seconds for model {_model}");
		}
		catch (ReadTimeoutException)
		{
			MessageUtil.MessageAndError($"[RimTalk.Memory.AI.Client] ValidateAsync read timeout after {60f} seconds for model {_model}");
		}
		catch (ResponseException ex3)
		{
			MessageUtil.MessageAndError($"[RimTalk.Memory.AI.Client] ValidateAsync HTTP {ex3.StatusCode} error for model {_model}");
		}
		catch (Exception ex4)
		{
			MessageUtil.MessageAndError("[RimTalk.Memory.AI.Client] ValidateAsync unexpected error for model " + _model + ": " + ex4.Message);
		}
		return false;
	}

	private string BuildRequestJson(string prompt, int? maxTokens = null)
	{
		return JsonUtil.SerializeToJson(new OpenAIRequest
		{
			Model = _model,
			Messages = new List<global::RimTalk.Memory.AI.Client.Dto.Message>(1)
{
	new global::RimTalk.Memory.AI.Client.Dto.Message
				{
					Role = "user",
					Content = (prompt ?? string.Empty)
				}
			},
			MaxTokens = (maxTokens ?? RimTalkMemoryPatchMod.Settings.SummaryMaxTokens)
		});
	}

	private async Task<string> SendRequestAsync(string jsonContent, DownloadHandler downloadHandler = null)
	{
		UnityWebRequest webRequest = new UnityWebRequest(_url, "POST");
		try
		{
			webRequest.uploadHandler = (UploadHandler)new UploadHandlerRaw(Encoding.UTF8.GetBytes(jsonContent));
			DownloadHandler val = downloadHandler;
			if (val == null)
			{
				DownloadHandlerBuffer val2 = new DownloadHandlerBuffer();
				DownloadHandler val3 = (DownloadHandler)val2;
				downloadHandler = (DownloadHandler)val2;
				val = val3;
			}
			webRequest.downloadHandler = val;
			webRequest.SetRequestHeader("Content-Type", "application/json");
			if (!string.IsNullOrEmpty(_apiKey))
			{
				webRequest.SetRequestHeader("Authorization", "Bearer " + _apiKey);
			}
			bool hasStartedReceiving = false;
			float inactivityTimer = 0f;
			ulong lastBytes = 0uL;
			UnityWebRequestAsyncOperation asyncOp = webRequest.SendWebRequest();
			while (!((AsyncOperation)asyncOp).isDone)
			{
				if (Current.Game == null)
				{
					webRequest.Abort();
					throw new GameExitException();
				}
				await Task.Delay(100);
				ulong downloadedBytes = webRequest.downloadedBytes;
				inactivityTimer = ((downloadedBytes > lastBytes) ? 0f : (inactivityTimer + 0.1f));
				lastBytes = downloadedBytes;
				hasStartedReceiving = hasStartedReceiving || downloadedBytes != 0;
				if (!hasStartedReceiving && inactivityTimer > 120f)
				{
					webRequest.Abort();
					throw new ConnectTimeoutException();
				}
				if (hasStartedReceiving && inactivityTimer > 60f)
				{
					webRequest.Abort();
					throw new ReadTimeoutException();
				}
			}
			string text = downloadHandler.text;
			long responseCode = webRequest.responseCode;
			bool flag = responseCode >= 400;
			if (!flag)
			{
				UnityWebRequest.Result result = webRequest.result;
				bool flag2 = (int)result - 2 <= 1;
				flag = flag2;
			}
			if (flag)
			{
				throw new ResponseException(responseCode, text);
			}
			return text;
		}
		finally
		{
			((IDisposable)webRequest)?.Dispose();
		}
	}

	private Payload ParseSuccessResponse(string responseText, Payload payload)
	{
		if (!string.IsNullOrWhiteSpace(responseText) && JsonUtil.TryDeserializeFromJson<OpenAIResponse>(responseText, out var result, out var _))
		{
			List<Choice> choices = result.Choices;
			if (choices != null && choices.Count != 0 && result?.Error == null)
			{
				payload.IsValid = true;
				payload.Response = choices[0]?.Message?.Content;
				payload.TokenCount = result?.Usage?.TotalTokens;
				return payload;
			}
		}
		if (RimTalkMemoryPatchMod.Settings.EnableAILog)
		{
			payload.ErrorMessage = "Could not read the reply";
			payload.Response = responseText;
		}
		return payload;
	}

	private static string ExtractErrorMessage(string jsonResponse)
	{
		if (string.IsNullOrEmpty(jsonResponse))
		{
			return null;
		}
		if (JsonUtil.TryDeserializeFromJson<ErrorResponse>(jsonResponse, out var result, out var exception))
		{
			ErrorDetail errorDetail = result?.Error;
			if (errorDetail != null)
			{
				return FormatError(errorDetail);
			}
		}
		if (JsonUtil.TryDeserializeFromJson<ErrorDetail>(jsonResponse, out var result2, out exception) && result2 != null)
		{
			return FormatError(result2);
		}
		return null;
	}

	private static string FormatError(ErrorDetail detail)
	{
		string text = detail.Message;
		if (string.IsNullOrEmpty(text))
		{
			text = detail.Status;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = detail.Type;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (string.IsNullOrEmpty(detail.Code))
		{
			return text;
		}
		return "[" + detail.Code + "] " + text;
	}
}
