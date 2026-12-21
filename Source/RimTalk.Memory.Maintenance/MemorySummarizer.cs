using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.Memory.AI;
using RimTalk.Memory.Utils;
using RimTalk.MemoryPatch;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.Maintenance;

public class MemorySummarizer
{
	private readonly FourLayerMemoryComp _memoryComp;

	private int _lastSummarizeTick = -1;

	private const int SummarizeIntervalTicks = 60000;

	private HashSet<MemoryEntry> _summarizingMemories;

	private ThingWithComps Parent => ((ThingComp)_memoryComp).parent;

	private int LastSummarizeTick
	{
		get
		{
			if (_lastSummarizeTick == -1)
			{
				return _lastSummarizeTick = ComputeLatestPotentialSummarizeTick();
			}
			return _lastSummarizeTick;
		}
	}

	private HashSet<MemoryEntry> SummarizingMemories => _summarizingMemories ?? (_summarizingMemories = new HashSet<MemoryEntry>());

	private List<MemoryEntry> ABMList => _memoryComp.ActiveMemories;

	private List<MemoryEntry> SCMList => _memoryComp.SituationalMemories;

	private List<MemoryEntry> ELSList => _memoryComp.EventLogMemories;

	private List<MemoryEntry> CLPAList => _memoryComp.ArchiveMemories;

	private HashSet<long> SummarizedIds => _memoryComp.SummarizedIds;

	public MemorySummarizer(FourLayerMemoryComp memoryComp)
	{
		_memoryComp = memoryComp;
	}

	public void DailySummarize()
	{
		if (!RimTalkMemoryPatchMod.Settings.EnableDailySummarization)
		{
			return;
		}
		ThingWithComps parent = Parent;
		Pawn val = (Pawn)(object)((parent is Pawn) ? parent : null);
		if (val != null && val.IsColonist && GenTicks.TicksGame - LastSummarizeTick >= 60000)
		{
			int num = ComputeLatestPotentialSummarizeTick();
			if (num > _lastSummarizeTick)
			{
				AutoSummarize(num);
				_lastSummarizeTick = num;
			}
		}
	}

	public void AutoSummarize(int latestPotentialSummarizeTick = -1)
	{
		if (latestPotentialSummarizeTick == -1)
		{
			latestPotentialSummarizeTick = ComputeLatestPotentialSummarizeTick();
		}
		foreach (IGrouping<int, MemoryEntry> item in from m in ABMList.Where(IsSummarizable).Concat(SCMList.Where(IsSummarizable))
			group m by (latestPotentialSummarizeTick - m.GameTick) / 60000 into g
			orderby g.Key descending
			select g)
		{
			SummarizeInternal(item);
		}
		bool IsSummarizable(MemoryEntry memory)
		{
			if (memory != null && !SummarizedIds.Contains(memory.OriginId) && memory.GameTick < latestPotentialSummarizeTick)
			{
				return !SummarizingMemories.Contains(memory);
			}
			return false;
		}
	}

	public void ManualSummarize(IEnumerable<MemoryEntry> source)
	{
		HashSet<MemoryEntry> sourceHashSet;
		if (source != null && source.Any())
		{
			sourceHashSet = source.ToHashSet();
			List<MemoryEntry> list = new List<MemoryEntry>();
			list.AddRange(ABMList.Where(IsSummarizable));
			list.AddRange(SCMList.Where(IsSummarizable));
			List<MemoryEntry> list2 = list;
			if (list2.Count == 0)
			{
				Messages.Message("Nothing here can be summed up", MessageTypeDefOf.RejectInput, false);
			}
			else
			{
				SummarizeInternal(list2);
			}
		}
		bool IsSummarizable(MemoryEntry memory)
		{
			if (memory != null && sourceHashSet.Contains(memory))
			{
				return !SummarizingMemories.Contains(memory);
			}
			return false;
		}
	}

	private void SummarizeInternal(IEnumerable<MemoryEntry> memories)
	{
		List<MemoryEntry> memoryList = memories.OrderBy((MemoryEntry m) => m.GameTick).ToList();
		string text = BuildPrompt(memoryList, RimTalkMemoryPatchMod.Settings.SummarizePrompt, "Memory summary for the colonist {0}.\n\nTheir memories, oldest first:\n{1}\n\nSum these up as one short note in plain English, past tense.\nKeep who, where and what happened, and anything that hurt, angered or pleased them; keep names as they are.\nMerge repeated chores into one mention and say how often.\nNo more than 45 words.\nReply with the note only: no heading, no list, no quotes.", showHour: true);
		if (string.IsNullOrWhiteSpace(text))
		{
			Log.Error("[RimTalk.Memory.Maintenance] Could not build the summary prompt");
			return;
		}
		MemoryEntry summaryMemory = BuildEmptySummary(memoryList, MemoryLayer.EventLog);
		foreach (MemoryEntry item in memoryList)
		{
			SummarizingMemories.Add(item);
		}
		try
		{
			AIService.EnqueueAIRequest(text, (string result) =>
			{
				if (string.IsNullOrWhiteSpace(result))
				{
					Log.Error("[RimTalk.Memory.Maintenance] The AI returned an empty summary; nothing was summarized");
					return;
				}
				summaryMemory.Content = result;
				ELSList?.Add(summaryMemory);
				foreach (MemoryEntry item2 in memoryList)
				{
					if (item2 != null)
					{
						SummarizedIds.Add(item2.OriginId);
					}
				}
			}, () =>
			{
				foreach (MemoryEntry item3 in memoryList)
				{
					SummarizingMemories.Remove(item3);
				}
			});
		}
		catch (Exception ex)
		{
			foreach (MemoryEntry item4 in memoryList)
			{
				SummarizingMemories.Remove(item4);
			}
			Log.Error("[RimTalk.Memory.Maintenance] Error while summarizing: " + ex.Message);
		}
	}

	public void PeriodicArchive()
	{
		if (RimTalkMemoryPatchMod.Settings.EnableAutoArchive)
		{
			ThingWithComps parent = Parent;
			Pawn val = (Pawn)(object)((parent is Pawn) ? parent : null);
			if (val != null && val.IsColonist && Gen.IsHashIntervalTick((Thing)(object)Parent, 60000 * RimTalkMemoryPatchMod.Settings.ArchiveIntervalDays))
			{
				Archive();
			}
		}
	}

	public void Archive(IEnumerable<MemoryEntry> source = null)
	{
		List<MemoryEntry> list = source?.Where((MemoryEntry m) => m != null && m.Type == MemoryType.Summarization && !SummarizingMemories.Contains(m)).ToList() ?? ELSList.Where((MemoryEntry m) => m != null && !SummarizedIds.Contains(m.OriginId) && !SummarizingMemories.Contains(m)).ToList();
		if (list.Count == 0)
		{
			if (source != null)
			{
				Messages.Message("Nothing here can be archived", MessageTypeDefOf.RejectInput, false);
			}
		}
		else
		{
			ArchiveInternal(list);
		}
	}

	private void ArchiveInternal(IEnumerable<MemoryEntry> memories)
	{
		List<MemoryEntry> memoryList = memories.OrderBy((MemoryEntry m) => m.GameTick).ToList();
		string text = BuildPrompt(memoryList, RimTalkMemoryPatchMod.Settings.ArchivePrompt, "Long-term memory archive for the colonist {0}.\n\nTheir day summaries, oldest first:\n{1}\n\nBoil these down into one short note in plain English, past tense.\nKeep what defines this person and the milestones: deaths, fights, bonds, grudges, big changes.\nMerge similar days and bring out the long trend.\nNo more than 35 words.\nReply with the note only: no heading, no list, no quotes.");
		if (string.IsNullOrWhiteSpace(text))
		{
			Log.Error("[RimTalk.Memory.Maintenance] Could not build the archive prompt");
			return;
		}
		MemoryEntry archiveMemory = BuildEmptySummary(memoryList, MemoryLayer.Archive);
		foreach (MemoryEntry item in memoryList)
		{
			SummarizingMemories.Add(item);
		}
		try
		{
			AIService.EnqueueAIRequest(text, (string result) =>
			{
				if (string.IsNullOrWhiteSpace(result))
				{
					Log.Error("[RimTalk.Memory.Maintenance] The AI returned an empty archive note; nothing was archived");
					return;
				}
				archiveMemory.Content = result;
				CLPAList?.Add(archiveMemory);
				foreach (MemoryEntry item2 in memoryList)
				{
					if (item2 != null)
					{
						SummarizedIds.Add(item2.OriginId);
					}
				}
			}, () =>
			{
				foreach (MemoryEntry item3 in memoryList)
				{
					SummarizingMemories.Remove(item3);
				}
			});
		}
		catch (Exception ex)
		{
			foreach (MemoryEntry item4 in memoryList)
			{
				SummarizingMemories.Remove(item4);
			}
			Log.Error("[RimTalk.Memory.Maintenance] Error while archiving: " + ex.Message);
		}
	}

	public bool CheckSummarizing(MemoryEntry memory)
	{
		return SummarizingMemories.Contains(memory);
	}

	public bool CheckSummarized(MemoryEntry memory)
	{
		return SummarizedIds.Contains(memory?.OriginId ?? 0);
	}

	private int ComputeLatestPotentialSummarizeTick()
	{
		TickManager tickManager = Find.TickManager;
		if (tickManager == null)
		{
			return -1;
		}
		int num = GenTicks.TicksGame - GenLocalDate.DayTick((Thing)(object)Parent) + RimTalkMemoryPatchMod.Settings.summarizationHour * 2500;
		if (num > tickManager.TicksGame)
		{
			return num - 60000;
		}
		return num;
	}

	private string BuildPrompt(List<MemoryEntry> memoryList, string template, string backUp = null, bool showHour = false)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(template))
		{
			if (backUp == null)
			{
				return string.Empty;
			}
			template = backUp;
		}
		Vector2 val;
		if (!showHour)
		{
			val = Vector2.zero;
		}
		else
		{
			WorldGrid worldGrid = Find.WorldGrid;
			val = ((worldGrid != null) ? worldGrid.LongLatOf(((Thing)Parent).Tile) : Vector2.zero);
		}
		Vector2 location = val;
		string arg = string.Join("\n\n", from m in memoryList
			where !string.IsNullOrWhiteSpace(m.Content)
			select m.AgeString + (showHour ? (", " + ComputeHour(m)) : string.Empty) + "\n" + m.Content);
		try
		{
			string format = template;
			string labelShort = ((Entity)Parent).LabelShort;
			ThingWithComps parent = Parent;
			Pawn val2 = (Pawn)(object)((parent is Pawn) ? parent : null);
			string text;
			if (val2 == null)
			{
				text = string.Empty;
			}
			else
			{
				object arg2 = val2.gender;
				Pawn_AgeTracker ageTracker = val2.ageTracker;
				text = $"({arg2}, {((ageTracker != null) ? new int?(ageTracker.AgeBiologicalYears) : ((int?)null))})";
			}
			return string.Format(format, labelShort + text, arg);
		}
		catch (Exception ex)
		{
			if (backUp == null)
			{
				return string.Empty;
			}
			Log.Error("[RimTalk.Memory.Maintenance] The prompt template is not valid, trying the default one: " + ex.Message);
			string labelShort2 = ((Entity)Parent).LabelShort;
			ThingWithComps parent2 = Parent;
			Pawn val3 = (Pawn)(object)((parent2 is Pawn) ? parent2 : null);
			string text2;
			if (val3 == null)
			{
				text2 = string.Empty;
			}
			else
			{
				object arg3 = val3.gender;
				Pawn_AgeTracker ageTracker2 = val3.ageTracker;
				text2 = $"({arg3}, {((ageTracker2 != null) ? new int?(ageTracker2.AgeBiologicalYears) : ((int?)null))})";
			}
			return string.Format(backUp, labelShort2 + text2, arg);
		}
		string ComputeHour(MemoryEntry memory)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return GenDateExtension.GetInGameHour12HString(GenDate.TickGameToAbs(memory.GameTick), location);
		}
	}

	private MemoryEntry BuildEmptySummary(List<MemoryEntry> memoryList, MemoryLayer targetLayer)
	{
		bool flag = targetLayer == MemoryLayer.Archive;
		MemoryEntry memoryEntry = new MemoryEntry(null, MemoryType.Summarization, targetLayer, memoryList.Average((MemoryEntry m) => m.Importance));
		int gameTick;
		if (!flag)
		{
			gameTick = memoryList[memoryList.Count - 1].GameTick;
		}
		else
		{
			gameTick = memoryList[0].GameTick;
		}
		memoryEntry.GameTick = gameTick;
		memoryEntry.tags = memoryList.SelectMany((MemoryEntry m) => m.tags).Distinct().ToList();
		memoryEntry.keywords = memoryList.SelectMany((MemoryEntry m) => m.keywords).Distinct().ToList();
		MemoryEntry memoryEntry2 = memoryEntry;
		if (flag)
		{
			memoryEntry2.EndGameTick = memoryList[memoryList.Count - 1].GameTick;
		}
		return memoryEntry2;
	}
}
