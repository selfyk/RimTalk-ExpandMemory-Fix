using System.Collections.Generic;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory.Injection;

public static class UnifiedMemoryInjector
{
	public static string Inject(Pawn pawn, string dialogueContext)
	{
		if (pawn == null || pawn.Destroyed || !pawn.Spawned || pawn.Map == null)
		{
			return string.Empty;
		}
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		int num = settings?.maxABMInjectionRounds ?? 3;
		int num2 = settings?.maxInjectedMemories ?? 10;
		List<MemoryEntry> list = ABMCollector.Collect(pawn, num);
		if (Prefs.DevMode)
		{
			Log.Message($"[UnifiedMemoryInjector] ABM collected: {list.Count}/{num} for {((Entity)pawn).LabelShort}");
		}
		int num3 = num2 - list.Count;
		List<MemoryEntry> list2 = new List<MemoryEntry>();
		if (num3 > 0)
		{
			list2 = ELSCollector.Collect(pawn, dialogueContext, num3);
			if (Prefs.DevMode)
			{
				Log.Message($"[UnifiedMemoryInjector] ELS/CLPA collected: {list2.Count}/{num3} for {((Entity)pawn).LabelShort}");
			}
		}
		List<MemoryEntry> list3 = new List<MemoryEntry>();
		list3.AddRange(list);
		list3.AddRange(list2);
		if (list3.Count == 0)
		{
			return string.Empty;
		}
		if (Prefs.DevMode)
		{
			Log.Message($"[UnifiedMemoryInjector] Total memories: {list3.Count}/{num2} for {((Entity)pawn).LabelShort}");
		}
		return MemoryFormatter.Format(list3);
	}

	public static string InjectWithDetails(Pawn pawn, string dialogueContext, out int abmCount, out int elsCount, out int totalCount)
	{
		abmCount = 0;
		elsCount = 0;
		totalCount = 0;
		if (pawn == null || pawn.Destroyed || !pawn.Spawned || pawn.Map == null)
		{
			return string.Empty;
		}

		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		int maxRounds = settings?.maxABMInjectionRounds ?? 3;
		int num = settings?.maxInjectedMemories ?? 10;
		List<MemoryEntry> list = ABMCollector.Collect(pawn, maxRounds);
		abmCount = list.Count;
		int num2 = num - list.Count;
		List<MemoryEntry> list2 = new List<MemoryEntry>();
		if (num2 > 0)
		{
			list2 = ELSCollector.Collect(pawn, dialogueContext, num2);
		}
		elsCount = list2.Count;
		List<MemoryEntry> list3 = new List<MemoryEntry>();
		list3.AddRange(list);
		list3.AddRange(list2);
		totalCount = list3.Count;
		if (list3.Count == 0)
		{
			return string.Empty;
		}
		return MemoryFormatter.Format(list3);
	}

	public static string InjectABMOnly(Pawn pawn)
	{
		if (pawn == null || pawn.Destroyed || !pawn.Spawned || pawn.Map == null)
		{
			return string.Empty;
		}
		int maxRounds = RimTalkMemoryPatchMod.Settings?.maxABMInjectionRounds ?? 3;
		List<MemoryEntry> list = ABMCollector.Collect(pawn, maxRounds);
		if (list.Count == 0)
		{
			return "(No ABM memories)";
		}
		return MemoryFormatter.Format(list);
	}
}
