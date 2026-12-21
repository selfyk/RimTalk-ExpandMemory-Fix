using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory.Injection;

public static class ABMCollector
{
	private static HashSet<RoundMemory> _roundMemoryCache;

	private const int MaxInjectedLength = 5000;

	public static HashSet<RoundMemory> RoundMemoryCache
	{
		get
		{
			if (_roundMemoryCache == null)
			{
				_roundMemoryCache = new HashSet<RoundMemory>();
			}
			return _roundMemoryCache;
		}
		set
		{
			_roundMemoryCache = value;
		}
	}

	public static bool IsRoundMemoryEnabled => RimTalkMemoryPatchMod.Settings?.IsRoundMemoryActive ?? false;

	public static List<MemoryEntry> Collect(Pawn pawn, int maxRounds)
	{
		List<MemoryEntry> list = new List<MemoryEntry>();
		if (pawn == null || maxRounds <= 0)
		{
			return list;
		}
		FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
		if (fourLayerMemoryComp == null || fourLayerMemoryComp.ActiveMemories == null || fourLayerMemoryComp.ActiveMemories.Count == 0)
		{
			if (Prefs.DevMode)
			{
				Log.Message($"[ABMCollector] {((pawn != null) ? ((Entity)pawn).LabelShort : null)}: No ActiveMemories found (comp={fourLayerMemoryComp != null}, count={(fourLayerMemoryComp?.ActiveMemories?.Count).GetValueOrDefault()})");
			}
			return list;
		}
		List<MemoryEntry> list2 = (from m in fourLayerMemoryComp.ActiveMemories
			orderby (m.Type != MemoryType.Conversation) ? 1 : 0, m.GameTick descending
			select m).ToList();
		int num = 0;
		int num2 = 0;
		if (Prefs.DevMode)
		{
			Log.Message($"[ABMCollector] {((Entity)pawn).LabelShort}: Processing {list2.Count} memories, cache size={RoundMemoryCache?.Count ?? 0}");
		}
		foreach (MemoryEntry item2 in list2)
		{
			if (num2 >= maxRounds || num > 5000)
			{
				break;
			}
			if (item2 is RoundMemory item)
			{
				if (!IsRoundMemoryEnabled)
				{
					continue;
				}
				if (RoundMemoryCache != null && RoundMemoryCache.Contains(item))
				{
					if (Prefs.DevMode)
					{
						Log.Message("[ABMCollector] Skipped duplicate RoundMemory");
					}
					continue;
				}
				RoundMemoryCache?.Add(item);
			}
			int num3 = item2.Content?.Length ?? 0;
			num += num3;
			num2++;
			list.Add(item2);
		}
		return list;
	}

	public static void ResetDuplicateCache()
	{
		RoundMemoryCache.Clear();
		if (Prefs.DevMode)
		{
			Log.Message("[RoundMemory] Duplicate cache reset");
		}
	}

	public static int GetCollectedCount(List<MemoryEntry> collected)
	{
		return collected?.Count ?? 0;
	}
}
