using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RimTalk.MemoryPatch;
using RimWorld;
using Verse;

namespace RimTalk.Memory.VectorDB;

public class VectorService
{
	private static VectorService _instance;

	private static readonly object _instanceLock = new object();

	private Dictionary<string, float[]> _loreVectors = new Dictionary<string, float[]>();

	private Dictionary<string, string> _contentHashes = new Dictionary<string, string>();

	private HttpClient _httpClient;

	private bool _isInitialized;

	private bool _isSyncing;

	public static VectorService Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (_instanceLock)
				{
					if (_instance == null)
					{
						_instance = new VectorService();
					}
				}
			}
			return _instance;
		}
	}

	private VectorService()
	{
		Initialize();
	}

	private void Initialize()
	{
		try
		{
			Log.Message("[RimTalk-ExpandMemory] VectorService: Initializing Cloud Embedding Service...");
			_httpClient = new HttpClient();
			_httpClient.Timeout = TimeSpan.FromSeconds(30.0);
			_isInitialized = true;
			Log.Message("[RimTalk-ExpandMemory] VectorService: Cloud Service Initialized.");
		}
		catch (Exception arg)
		{
			Log.Error($"[RimTalk-ExpandMemory] VectorService: Initialization failed: {arg}");
			_isInitialized = false;
		}
	}

	public async Task<List<(string id, float similarity)>> FindBestLoreIdsAsync(string userMessage, int topK = 5, float threshold = 0.7f)
	{
		List<(string id, float similarity)> results = new List<(string, float)>();
		try
		{
			if (!_isInitialized)
			{
				Log.Warning("[RimTalk-ExpandMemory] VectorService: Service not initialized.");
				return results;
			}
			if (string.IsNullOrWhiteSpace(userMessage))
			{
				return results;
			}
			float[] array = await GetEmbeddingAsync(userMessage).ConfigureAwait(continueOnCapturedContext: false);
			if (array == null || array.Length == 0)
			{
				return results;
			}
			List<(string, float)> list = new List<(string, float)>();
			lock (_loreVectors)
			{
				foreach (KeyValuePair<string, float[]> loreVector in _loreVectors)
				{
					float num = CosineSimilarity(array, loreVector.Value);
					if (num >= threshold)
					{
						list.Add((loreVector.Key, num));
					}
				}
			}
			results = list.OrderByDescending(((string id, float similarity) s) => s.similarity).Take(topK).ToList();
			return results;
		}
		catch (Exception arg)
		{
			Log.Error($"[RimTalk-ExpandMemory] VectorService: Error in FindBestLoreIdsAsync: {arg}");
			return results;
		}
	}

	[Obsolete("Use FindBestLoreIdsAsync instead to avoid blocking")]
	public List<(string id, float similarity)> FindBestLoreIds(string userMessage, int topK = 5, float threshold = 0.7f)
	{
		return FindBestLoreIdsAsync(userMessage, topK, threshold).GetAwaiter().GetResult();
	}

	public void SyncKnowledgeLibrary(CommonKnowledgeLibrary library)
	{
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				if (_isInitialized && library != null && library.Entries != null && !_isSyncing)
				{
					_isSyncing = true;
					List<CommonKnowledgeEntry> list = library.Entries.Where((CommonKnowledgeEntry e) => e != null && e.isEnabled && !string.IsNullOrWhiteSpace(e.content)).ToList();
					List<CommonKnowledgeEntry> entriesToUpdate = new List<CommonKnowledgeEntry>();
					List<string> entriesToRemove = new List<string>();
					lock (_loreVectors)
					{
						foreach (CommonKnowledgeEntry item in list)
						{
							string text = ComputeHash(item.content);
							if (!_contentHashes.ContainsKey(item.id) || _contentHashes[item.id] != text)
							{
								entriesToUpdate.Add(item);
							}
						}
						HashSet<string> hashSet = new HashSet<string>(list.Select((CommonKnowledgeEntry e) => e.id));
						foreach (string item2 in _loreVectors.Keys.ToList())
						{
							if (!hashSet.Contains(item2))
							{
								entriesToRemove.Add(item2);
							}
						}
					}
					if (entriesToUpdate.Count == 0 && entriesToRemove.Count == 0)
					{
						Log.Message("[RimTalk-ExpandMemory] VectorService: No changes detected, skipping sync.");
						_isSyncing = false;
					}
					else
					{
						LongEventHandler.ExecuteWhenFinished((Action)(() =>
						{
							Messages.Message($"Updating the vector store... ({entriesToUpdate.Count} added or changed, {entriesToRemove.Count} removed)", MessageTypeDefOf.NeutralEvent, false);
						}));
						Log.Message($"[RimTalk-ExpandMemory] VectorService: Syncing {entriesToUpdate.Count} updated entries, removing {entriesToRemove.Count} entries...");
						lock (_loreVectors)
						{
							foreach (string item3 in entriesToRemove)
							{
								_loreVectors.Remove(item3);
								_contentHashes.Remove(item3);
							}
						}
						int batchSize = 10;
						int syncedCount = 0;
						for (int i = 0; i < entriesToUpdate.Count; i += batchSize)
						{
							List<CommonKnowledgeEntry> batch = entriesToUpdate.Skip(i).Take(batchSize).ToList();
							List<string> texts = batch.Select((CommonKnowledgeEntry e) => e.content).ToList();
							List<float[]> list2 = await GetEmbeddingsAsync(texts).ConfigureAwait(continueOnCapturedContext: false);
							if (list2 != null && list2.Count == batch.Count)
							{
								lock (_loreVectors)
								{
									for (int num = 0; num < batch.Count; num++)
									{
										_loreVectors[batch[num].id] = list2[num];
										_contentHashes[batch[num].id] = ComputeHash(batch[num].content);
									}
								}
								syncedCount += batch.Count;
							}
							await Task.Delay(200).ConfigureAwait(continueOnCapturedContext: false);
						}
						Log.Message($"[RimTalk-ExpandMemory] VectorService: Sync complete! {syncedCount}/{entriesToUpdate.Count} entries vectorized.");
						LongEventHandler.ExecuteWhenFinished((Action)(() =>
						{
							Messages.Message($"Vector store updated ({syncedCount} entries)", MessageTypeDefOf.PositiveEvent, false);
						}));
					}
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Log.Error($"[RimTalk-ExpandMemory] VectorService: Error syncing library: {ex3}");
				LongEventHandler.ExecuteWhenFinished((Action)(() =>
				{
					Messages.Message("Vector store update failed: " + ex3.Message, MessageTypeDefOf.RejectInput, false);
				}));
			}
			finally
			{
				_isSyncing = false;
			}
		});
	}

	public void UpdateKnowledgeVector(string id, string content)
	{
		Task.Run(async () =>
		{
			try
			{
				if (_isInitialized && !string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(content))
				{
					string currentHash = ComputeHash(content);
					lock (_loreVectors)
					{
						if (_contentHashes.ContainsKey(id) && _contentHashes[id] == currentHash)
						{
							return;
						}
					}
					float[] array = await GetEmbeddingAsync(content).ConfigureAwait(continueOnCapturedContext: false);
					if (array != null)
					{
						lock (_loreVectors)
						{
							_loreVectors[id] = array;
							_contentHashes[id] = currentHash;
						}
						Log.Message("[RimTalk-ExpandMemory] VectorService: Updated vector for entry " + id);
					}
				}
			}
			catch (Exception arg)
			{
				Log.Error($"[RimTalk-ExpandMemory] VectorService: Error updating vector: {arg}");
			}
		});
	}

	public void RemoveKnowledgeVector(string id)
	{
		try
		{
			lock (_loreVectors)
			{
				if (_loreVectors.ContainsKey(id))
				{
					_loreVectors.Remove(id);
					_contentHashes.Remove(id);
					Log.Message("[RimTalk-ExpandMemory] VectorService: Removed vector for entry " + id);
				}
			}
		}
		catch (Exception arg)
		{
			Log.Error($"[RimTalk-ExpandMemory] VectorService: Error removing vector: {arg}");
		}
	}

	public void ExportVectorsForSave(out List<string> ids, out List<List<float>> vectors, out List<string> hashes)
	{
		lock (_loreVectors)
		{
			ids = new List<string>(_loreVectors.Keys);
			vectors = new List<List<float>>();
			hashes = new List<string>();
			foreach (string id in ids)
			{
				vectors.Add(_loreVectors[id].ToList());
				hashes.Add(_contentHashes.ContainsKey(id) ? _contentHashes[id] : "");
			}
			Log.Message($"[RimTalk-ExpandMemory] VectorService: Exported {ids.Count} vectors for save");
		}
	}

	public void ImportVectorsFromLoad(List<string> ids, List<List<float>> vectors, List<string> hashes)
	{
		if (ids == null || vectors == null || hashes == null)
		{
			Log.Warning("[RimTalk-ExpandMemory] VectorService: Cannot import null vector data");
			return;
		}
		lock (_loreVectors)
		{
			_loreVectors.Clear();
			_contentHashes.Clear();
			for (int i = 0; i < ids.Count && i < vectors.Count; i++)
			{
				if (vectors[i] != null)
				{
					_loreVectors[ids[i]] = vectors[i].ToArray();
					if (i < hashes.Count && !string.IsNullOrEmpty(hashes[i]))
					{
						_contentHashes[ids[i]] = hashes[i];
					}
				}
			}
			Log.Message($"[RimTalk-ExpandMemory] VectorService: Imported {_loreVectors.Count} vectors from save");
		}
	}

	private static string ComputeHash(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return string.Empty;
		}
		using SHA256 sHA = SHA256.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(content);
		return Convert.ToBase64String(sHA.ComputeHash(bytes));
	}

	private float[] GetEmbedding(string text)
	{
		return GetEmbeddingAsync(text).GetAwaiter().GetResult();
	}

	private async Task<float[]> GetEmbeddingAsync(string text)
	{
		return (await GetEmbeddingsAsync(new List<string> { text }).ConfigureAwait(continueOnCapturedContext: false))?.FirstOrDefault();
	}

	private async Task<List<float[]>> GetEmbeddingsAsync(List<string> texts)
	{
		_ = 2;
		try
		{
			RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
			string embeddingApiKey = settings.embeddingApiKey;
			string embeddingApiUrl = settings.embeddingApiUrl;
			string embeddingModel = settings.embeddingModel;
			if (string.IsNullOrEmpty(embeddingApiKey))
			{
				Log.Warning("[RimTalk-ExpandMemory] VectorService: API Key is missing. Please configure either Embedding API Key or Independent API Key.");
				return null;
			}
			string text = JsonConvert.SerializeObject(new
			{
				input = texts,
				model = embeddingModel
			});
			Log.Message("[RimTalk-ExpandMemory] VectorService: Sending request to " + embeddingApiUrl);
			Log.Message("[RimTalk-ExpandMemory] VectorService: Model: " + embeddingModel);
			Log.Message($"[RimTalk-ExpandMemory] VectorService: Input count: {texts.Count}");
			Log.Message("[RimTalk-ExpandMemory] VectorService: Request body: " + text);
			StringContent content = new StringContent(text, Encoding.UTF8, "application/json");
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, embeddingApiUrl);
			request.Headers.Add("Authorization", "Bearer " + embeddingApiKey);
			request.Content = content;
			HttpResponseMessage response = await _httpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
			Log.Message($"[RimTalk-ExpandMemory] VectorService: Response status: {(int)response.StatusCode} {response.StatusCode}");
			if (!response.IsSuccessStatusCode)
			{
				string text2 = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
				Log.Error($"[RimTalk-ExpandMemory] VectorService: API request failed: {(int)response.StatusCode} ({response.StatusCode})");
				Log.Error("[RimTalk-ExpandMemory] VectorService: Error response: " + text2);
				return null;
			}
			string text3 = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			Log.Message($"[RimTalk-ExpandMemory] VectorService: Response received, length: {text3.Length}");
			if (!(JObject.Parse(text3)["data"] is JArray jArray))
			{
				Log.Error("[RimTalk-ExpandMemory] VectorService: No 'data' field in response: " + text3);
				return null;
			}
			List<float[]> list = new List<float[]>();
			foreach (JToken item in jArray)
			{
				float[] array = item["embedding"]?.ToObject<float[]>();
				if (array != null)
				{
					list.Add(array);
				}
			}
			Log.Message($"[RimTalk-ExpandMemory] VectorService: Successfully parsed {list.Count} embeddings");
			return list;
		}
		catch (HttpRequestException ex)
		{
			Log.Error("[RimTalk-ExpandMemory] VectorService: HTTP request failed: " + ex.Message);
			Log.Error("[RimTalk-ExpandMemory] VectorService: Stack trace: " + ex.StackTrace);
			return null;
		}
		catch (Exception ex2)
		{
			Log.Error("[RimTalk-ExpandMemory] VectorService: Unexpected error: " + ex2.Message);
			Log.Error("[RimTalk-ExpandMemory] VectorService: Stack trace: " + ex2.StackTrace);
			return null;
		}
	}

	private static float CosineSimilarity(float[] vec1, float[] vec2)
	{
		if (vec1.Length != vec2.Length)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		for (int i = 0; i < vec1.Length; i++)
		{
			num += vec1[i] * vec2[i];
			num2 += vec1[i] * vec1[i];
			num3 += vec2[i] * vec2[i];
		}
		if (num2 == 0f || num3 == 0f)
		{
			return 0f;
		}
		return num / (float)(Math.Sqrt(num2) * Math.Sqrt(num3));
	}

	public void Dispose()
	{
		try
		{
			_httpClient?.Dispose();
			_httpClient = null;
			_isInitialized = false;
			Log.Message("[RimTalk-ExpandMemory] VectorService: Disposed.");
		}
		catch (Exception arg)
		{
			Log.Error($"[RimTalk-ExpandMemory] VectorService: Error during disposal: {arg}");
		}
	}
}
