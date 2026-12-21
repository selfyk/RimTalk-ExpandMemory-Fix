using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimTalk.Memory.Injection;

public static class ELSCollector
{
	public static List<MemoryEntry> Collect(Pawn pawn, string context, int maxCount)
	{
		List<MemoryEntry> result = new List<MemoryEntry>();
		if (pawn == null || maxCount <= 0)
		{
			return result;
		}
		FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
		if (fourLayerMemoryComp == null)
		{
			return result;
		}
		DynamicMemoryInjection.InjectMemoriesWithDetails(fourLayerMemoryComp, context, maxCount, out var scores);
		if (scores == null || scores.Count == 0)
		{
			return result;
		}
		result = scores.Select((DynamicMemoryInjection.MemoryScore s) => s.Memory).ToList();
		if (Prefs.DevMode && result.Count > 0)
		{
			Log.Message($"[ELSCollector] Collected {result.Count} memories for {((Entity)pawn).LabelShort}");
		}
		return result;
	}

	public static List<MemoryEntry> CollectELSOnly(Pawn pawn, string context, int maxCount)
	{
		return (from m in Collect(pawn, context, maxCount * 2)
			where m.Layer == MemoryLayer.EventLog
			select m).Take(maxCount).ToList();
	}

	public static List<MemoryEntry> CollectCLPAOnly(Pawn pawn, string context, int maxCount)
	{
		return (from m in Collect(pawn, context, maxCount * 2)
			where m.Layer == MemoryLayer.Archive
			select m).Take(maxCount).ToList();
	}
}
