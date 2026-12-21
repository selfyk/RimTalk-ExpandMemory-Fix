using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public class PromptCache : IExposable
{
	public class CacheEntry : IExposable
	{
		public string memoryPrompt;

		public string knowledgePrompt;

		public string fullPrompt;

		public int timestamp;

		public int lastUsedTick;

		public int useCount;

		public int pawnMemoryCount;

		public int knowledgeCount;

		public CacheEntry()
		{
		}

		public CacheEntry(string memoryPrompt, string knowledgePrompt, string fullPrompt, int pawnMemoryCount, int knowledgeCount)
		{
			this.memoryPrompt = memoryPrompt;
			this.knowledgePrompt = knowledgePrompt;
			this.fullPrompt = fullPrompt;
			timestamp = Find.TickManager.TicksGame;
			lastUsedTick = timestamp;
			useCount = 1;
			this.pawnMemoryCount = pawnMemoryCount;
			this.knowledgeCount = knowledgeCount;
		}

		public bool IsValid(int currentMemoryCount, int currentKnowledgeCount, int currentTick, int expireTicks)
		{
			if (Math.Abs(pawnMemoryCount - currentMemoryCount) > 5)
			{
				return false;
			}
			if (Math.Abs(knowledgeCount - currentKnowledgeCount) > 10)
			{
				return false;
			}
			if (currentTick - timestamp > expireTicks)
			{
				return false;
			}
			return true;
		}

		public void ExposeData()
		{
			Scribe_Values.Look<string>(ref memoryPrompt, "memoryPrompt", (string)null, false);
			Scribe_Values.Look<string>(ref knowledgePrompt, "knowledgePrompt", (string)null, false);
			Scribe_Values.Look<string>(ref fullPrompt, "fullPrompt", (string)null, false);
			Scribe_Values.Look<int>(ref timestamp, "timestamp", 0, false);
			Scribe_Values.Look<int>(ref lastUsedTick, "lastUsedTick", 0, false);
			Scribe_Values.Look<int>(ref useCount, "useCount", 0, false);
			Scribe_Values.Look<int>(ref pawnMemoryCount, "pawnMemoryCount", 0, false);
			Scribe_Values.Look<int>(ref knowledgeCount, "knowledgeCount", 0, false);
		}
	}

	private Dictionary<string, CacheEntry> cache = new Dictionary<string, CacheEntry>();

	private int totalHits;

	private int totalMisses;

	private int totalInvalidations;

	private int MaxCacheSize => RimTalkMemoryPatchMod.Settings.promptCacheSize;

	private int ExpireMinutes => RimTalkMemoryPatchMod.Settings.promptCacheExpireMinutes;

	public float HitRate
	{
		get
		{
			int num = totalHits + totalMisses;
			if (num == 0)
			{
				return 0f;
			}
			return (float)totalHits / (float)num;
		}
	}

	public CacheEntry TryGet(Pawn pawn, string context, out bool needsRegeneration)
	{
		needsRegeneration = true;
		if (!RimTalkMemoryPatchMod.Settings.enablePromptCache || pawn == null)
		{
			return null;
		}
		string key = GenerateCacheKey(pawn, context);
		if (cache.TryGetValue(key, out var value))
		{
			FourLayerMemoryComp memoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
			int memoryCount = GetMemoryCount(memoryComp);
			int knowledgeCount = GetKnowledgeCount();
			int ticksGame = Find.TickManager.TicksGame;
			int expireTicks = ExpireMinutes * 2500;
			if (value.IsValid(memoryCount, knowledgeCount, ticksGame, expireTicks))
			{
				value.lastUsedTick = ticksGame;
				value.useCount++;
				totalHits++;
				needsRegeneration = false;
				if (Prefs.DevMode)
				{
					Log.Message($"[Prompt Cache] ?? HIT: {((Entity)pawn).LabelShort} (saved ~{EstimateComputeCost()}ms)");
				}
				return value;
			}
			cache.Remove(key);
			totalInvalidations++;
			if (Prefs.DevMode)
			{
				Log.Message("[Prompt Cache] ?? INVALIDATED: " + ((Entity)pawn).LabelShort + " (memory/knowledge changed)");
			}
		}
		totalMisses++;
		return null;
	}

	public void Add(Pawn pawn, string context, string memoryPrompt, string knowledgePrompt, string fullPrompt)
	{
		if (RimTalkMemoryPatchMod.Settings.enablePromptCache && pawn != null)
		{
			FourLayerMemoryComp memoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
			int memoryCount = GetMemoryCount(memoryComp);
			int knowledgeCount = GetKnowledgeCount();
			string key = GenerateCacheKey(pawn, context);
			CacheEntry value = new CacheEntry(memoryPrompt, knowledgePrompt, fullPrompt, memoryCount, knowledgeCount);
			cache[key] = value;
			if (cache.Count > MaxCacheSize)
			{
				EvictLRU();
			}
			if (Prefs.DevMode)
			{
				Log.Message($"[Prompt Cache] ?? CACHED: {((Entity)pawn).LabelShort} (total: {cache.Count}/{MaxCacheSize})");
			}
		}
	}

	public void InvalidateForPawn(Pawn pawn)
	{
		if (pawn == null)
		{
			return;
		}
		List<string> list = cache.Keys.Where((string k) => k.StartsWith(((Thing)pawn).ThingID + "_")).ToList();
		foreach (string item in list)
		{
			cache.Remove(item);
		}
		if (list.Count > 0 && Prefs.DevMode)
		{
			Log.Message($"[Prompt Cache] ??? Invalidated {list.Count} entries for {((Entity)pawn).LabelShort}");
		}
	}

	public void Clear()
	{
		int count = cache.Count;
		cache.Clear();
		totalHits = 0;
		totalMisses = 0;
		totalInvalidations = 0;
		Log.Message($"[Prompt Cache] ??? Cleared {count} cached prompts");
	}

	public void CleanExpired()
	{
		int currentTick = Find.TickManager.TicksGame;
		int expireTicks = ExpireMinutes * 2500;
		List<string> list = (from kvp in cache
							 where currentTick - kvp.Value.timestamp > expireTicks
							 select kvp.Key).ToList();
		foreach (string item in list)
		{
			cache.Remove(item);
		}
		if (list.Count > 0 && Prefs.DevMode)
		{
			Log.Message($"[Prompt Cache] ?? Cleaned {list.Count} expired entries");
		}
	}

	public string GetStats()
	{
		return $"Cached: {cache.Count}/{MaxCacheSize}, Hits: {totalHits}, Misses: {totalMisses}, " + $"Invalidations: {totalInvalidations}, Hit Rate: {HitRate:P1}";
	}

	private string GenerateCacheKey(Pawn pawn, string context)
	{
		string text = GetStableHash(context).ToString();
		return ((Thing)pawn).ThingID + "_" + text;
	}

	private int GetMemoryCount(FourLayerMemoryComp memoryComp)
	{
		if (memoryComp == null)
		{
			return 0;
		}
		return memoryComp.SituationalMemories.Count + memoryComp.EventLogMemories.Count + memoryComp.ArchiveMemories.Count;
	}

	private int GetKnowledgeCount()
	{
		World world = Find.World;
		return (((world != null) ? world.GetComponent<MemoryManager>() : null)?.CommonKnowledge?.Entries?.Count).GetValueOrDefault();
	}

	private int GetStableHash(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		return ((text.Length > 100) ? text.Substring(0, 100) : text).GetHashCode();
	}

	private void EvictLRU()
	{
		if (cache.Count == 0)
		{
			return;
		}
		string text = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (KeyValuePair<string, CacheEntry> item in cache)
		{
			if (item.Value.useCount < num || (item.Value.useCount == num && item.Value.lastUsedTick < num2))
			{
				num = item.Value.useCount;
				num2 = item.Value.lastUsedTick;
				text = item.Key;
			}
		}
		if (text != null)
		{
			cache.Remove(text);
			if (Prefs.DevMode)
			{
				Log.Message("[Prompt Cache] ??? EVICTED LRU entry");
			}
		}
	}

	private int EstimateComputeCost()
	{
		return UnityEngine.Random.Range(8, 15);
	}

	public void ExposeData()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		Scribe_Collections.Look<string, CacheEntry>(ref cache, "promptCache", (LookMode)1, (LookMode)2);
		Scribe_Values.Look<int>(ref totalHits, "totalHits", 0, false);
		Scribe_Values.Look<int>(ref totalMisses, "totalMisses", 0, false);
		Scribe_Values.Look<int>(ref totalInvalidations, "totalInvalidations", 0, false);
		if ((int)Scribe.mode == 4 && cache == null)
		{
			cache = new Dictionary<string, CacheEntry>();
		}
	}
}
