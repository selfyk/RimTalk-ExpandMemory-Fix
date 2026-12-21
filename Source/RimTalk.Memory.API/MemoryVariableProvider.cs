using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimTalk.Memory.Injection;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory.API;

public static class MemoryVariableProvider
{
	[ThreadStatic]
	private static Dictionary<string, string> _pawnMemoryCache;

	[ThreadStatic]
	private static int _memoryCacheTick;

	private const int MEMORY_CACHE_EXPIRE_TICKS = 120;

	public static string GetPawnMemory(Pawn pawn)
	{
		if (pawn == null)
		{
			return "";
		}
		try
		{
			RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
			FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
			if (fourLayerMemoryComp != null)
			{
				return GetFourLayerMemories(pawn, fourLayerMemoryComp, settings);
			}
			PawnMemoryComp pawnMemoryComp = ThingCompUtility.TryGetComp<PawnMemoryComp>((Thing)(object)pawn);
			if (pawnMemoryComp != null)
			{
				return PromptNormalizer.Normalize(GetLegacyMemories(pawnMemoryComp, settings));
			}
			return "(No memory component)";
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting pawn memory for " + ((pawn != null) ? ((Entity)pawn).LabelShort : null) + ": " + ex.Message);
			return "";
		}
	}

	private static string GetFourLayerMemories(Pawn pawn, FourLayerMemoryComp comp, RimTalkMemoryPatchSettings settings)
	{
		string thingID = ((Thing)pawn).ThingID;
		TickManager tickManager = Find.TickManager;
		int num = ((tickManager != null) ? tickManager.TicksGame : 0);
		if (_pawnMemoryCache == null || num < _memoryCacheTick || num - _memoryCacheTick > 120)
		{
			_pawnMemoryCache = new Dictionary<string, string>();
			_memoryCacheTick = num;
		}
		if (_pawnMemoryCache.TryGetValue(thingID, out var value))
		{
			if (Prefs.DevMode)
			{
				Log.Message("[Memory] Using cached result for " + ((Entity)pawn).LabelShort);
			}
			return value;
		}
		string currentDialogueContext = GetCurrentDialogueContext();
		string text = UnifiedMemoryInjector.Inject(pawn, currentDialogueContext);
		if (string.IsNullOrEmpty(text))
		{
			text = GetRecentMemories(comp, settings.maxInjectedMemories);
		}
		text = PromptNormalizer.Normalize(text);
		_pawnMemoryCache[thingID] = text;
		return text;
	}

	private static string GetRecentMemories(FourLayerMemoryComp comp, int maxCount)
	{
		List<MemoryEntry> list = new List<MemoryEntry>();
		list.AddRange(comp.SituationalMemories.Take(maxCount / 2));
		list.AddRange(comp.EventLogMemories.Take(maxCount / 2));
		if (list.Count == 0)
		{
			return "(No memories yet)";
		}
		return MemoryFormatter.Format(list.OrderByDescending((MemoryEntry m) => m.GameTick).Take(maxCount).ToList());
	}

	private static string GetLegacyMemories(PawnMemoryComp comp, RimTalkMemoryPatchSettings settings)
	{
		List<MemoryEntry> relevantMemories = comp.GetRelevantMemories(settings.maxInjectedMemories);
		if (relevantMemories == null || relevantMemories.Count == 0)
		{
			return "(No memories yet)";
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		foreach (MemoryEntry item in relevantMemories)
		{
			stringBuilder.AppendLine($"{num}. {item.Content} ({item.AgeString})");
			num++;
		}
		return stringBuilder.ToString().TrimEnd();
	}

	private static string GetCurrentDialogueContext()
	{
		return "";
	}

	public static string GetPawnABM(Pawn pawn)
	{
		if (pawn == null)
		{
			return "";
		}
		try
		{
			return PromptNormalizer.Normalize(UnifiedMemoryInjector.InjectABMOnly(pawn));
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting ABM for " + ((pawn != null) ? ((Entity)pawn).LabelShort : null) + ": " + ex.Message);
			return "";
		}
	}

	public static string GetPawnELS(Pawn pawn)
	{
		if (pawn == null)
		{
			return "";
		}
		try
		{
			FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
			if (fourLayerMemoryComp == null || fourLayerMemoryComp.EventLogMemories == null || fourLayerMemoryComp.EventLogMemories.Count == 0)
			{
				return "(No ELS memories)";
			}
			return PromptNormalizer.Normalize(FormatMemoryList(fourLayerMemoryComp.EventLogMemories, MemoryLayer.EventLog));
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting ELS for " + ((pawn != null) ? ((Entity)pawn).LabelShort : null) + ": " + ex.Message);
			return "";
		}
	}

	public static string GetPawnCLPA(Pawn pawn)
	{
		if (pawn == null)
		{
			return "";
		}
		try
		{
			FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
			if (fourLayerMemoryComp == null || fourLayerMemoryComp.ArchiveMemories == null || fourLayerMemoryComp.ArchiveMemories.Count == 0)
			{
				return "(No CLPA memories)";
			}
			return PromptNormalizer.Normalize(FormatMemoryList(fourLayerMemoryComp.ArchiveMemories, MemoryLayer.Archive));
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting CLPA for " + ((pawn != null) ? ((Entity)pawn).LabelShort : null) + ": " + ex.Message);
			return "";
		}
	}

	private static string FormatMemoryList(List<MemoryEntry> memories, MemoryLayer layer)
	{
		if (memories == null || memories.Count == 0)
		{
			return "";
		}
		int count = RimTalkMemoryPatchMod.Settings?.maxInjectedMemories ?? 10;
		return MemoryFormatter.Format(memories.OrderByDescending((MemoryEntry m) => m.GameTick).Take(count).ToList());
	}

	public static string GetPawnMatchELS(Pawn pawn)
	{
		if (pawn == null)
		{
			return "";
		}
		try
		{
			FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
			if (fourLayerMemoryComp == null || fourLayerMemoryComp.EventLogMemories == null || fourLayerMemoryComp.EventLogMemories.Count == 0)
			{
				return "(No ELS memories)";
			}
			RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
			string currentDialogueContext = GetCurrentDialogueContext();
			string matchedMemoriesForLayer = GetMatchedMemoriesForLayer(pawn, fourLayerMemoryComp, fourLayerMemoryComp.EventLogMemories, MemoryLayer.EventLog, currentDialogueContext, settings?.maxInjectedMemories ?? 10);
			if (string.IsNullOrEmpty(matchedMemoriesForLayer))
			{
				return "(No matched ELS memories)";
			}
			return PromptNormalizer.Normalize(matchedMemoriesForLayer);
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting matchELS for " + ((pawn != null) ? ((Entity)pawn).LabelShort : null) + ": " + ex.Message);
			return "";
		}
	}

	public static string GetPawnMatchCLPA(Pawn pawn)
	{
		if (pawn == null)
		{
			return "";
		}
		try
		{
			FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
			if (fourLayerMemoryComp == null || fourLayerMemoryComp.ArchiveMemories == null || fourLayerMemoryComp.ArchiveMemories.Count == 0)
			{
				return "(No CLPA memories)";
			}
			RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
			string currentDialogueContext = GetCurrentDialogueContext();
			string matchedMemoriesForLayer = GetMatchedMemoriesForLayer(pawn, fourLayerMemoryComp, fourLayerMemoryComp.ArchiveMemories, MemoryLayer.Archive, currentDialogueContext, settings?.maxInjectedMemories ?? 10);
			if (string.IsNullOrEmpty(matchedMemoriesForLayer))
			{
				return "(No matched CLPA memories)";
			}
			return PromptNormalizer.Normalize(matchedMemoriesForLayer);
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting matchCLPA for " + ((pawn != null) ? ((Entity)pawn).LabelShort : null) + ": " + ex.Message);
			return "";
		}
	}

	private static string GetMatchedMemoriesForLayer(Pawn pawn, FourLayerMemoryComp comp, List<MemoryEntry> memories, MemoryLayer layer, string context, int maxCount)
	{
		if (memories == null || memories.Count == 0)
		{
			return null;
		}
		DynamicMemoryInjection.InjectMemoriesWithDetails(comp, context, maxCount, out var scores, layer);
		if (scores == null || scores.Count == 0)
		{
			return null;
		}
		List<MemoryEntry> list = (from s in scores
			orderby s.TotalScore descending
			select s.Memory).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return MemoryFormatter.Format(list);
	}
}
