using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory.Maintenance;

public class MemoryMaintainer
{
	private readonly FourLayerMemoryComp _memoryComp;

	private List<MemoryEntry> ABMList => _memoryComp.ActiveMemories;

	private List<MemoryEntry> SCMList => _memoryComp.SituationalMemories;

	private List<MemoryEntry> ELSList => _memoryComp.EventLogMemories;

	private List<MemoryEntry> CLPAList => _memoryComp.ArchiveMemories;

	public MemoryMaintainer(FourLayerMemoryComp memoryComp)
	{
		_memoryComp = memoryComp;
	}

	public void RunDecay()
	{
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		foreach (MemoryEntry sCM in SCMList)
		{
			sCM?.Decay(settings.ScmDecayRate);
		}
		foreach (MemoryEntry eLS in ELSList)
		{
			eLS?.Decay(settings.ElsDecayRate);
		}
		foreach (MemoryEntry cLPA in CLPAList)
		{
			cLPA?.Decay(settings.ClpaDecayRate);
		}
	}

	public void ConvertActiveMemories()
	{
		TickManager tickManager = Find.TickManager;
		if (tickManager == null)
		{
			return;
		}
		int abmLifespanHours = RimTalkMemoryPatchMod.Settings.AbmLifespanHours;
		if (abmLifespanHours <= 0)
		{
			return;
		}
		List<MemoryEntry> aBMList = ABMList;
		if (aBMList == null || aBMList.Count == 0)
		{
			return;
		}
		int i = 0;
		int ticksGame = tickManager.TicksGame;
		int num = abmLifespanHours * 2500;
		for (; i < aBMList.Count; i++)
		{
			MemoryEntry memoryEntry = aBMList[i];
			if (memoryEntry != null)
			{
				if (ticksGame - memoryEntry.GameTick <= num)
				{
					break;
				}
				if (memoryEntry.Type != MemoryType.Action)
				{
					memoryEntry = memoryEntry.Privatize();
					memoryEntry.Layer = MemoryLayer.Situational;
					SCMList.Add(memoryEntry);
				}
			}
		}
		ABMList.RemoveRange(0, i);
	}

	public void CleanupLowActivityMemories()
	{
		SCMList.RemoveAll((MemoryEntry m) => m?.ShouldBeCleaned ?? true);
		ELSList.RemoveAll((MemoryEntry m) => m?.ShouldBeCleaned ?? true);
		CLPAList.RemoveAll((MemoryEntry m) => m?.ShouldBeCleaned ?? true);
	}

	public void EnforceMemoryLimits()
	{
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		TrimToCapacity(SCMList, settings.maxSituationalMemories);
		TrimToCapacity(ELSList, settings.maxEventLogMemories);
		TrimToCapacity(CLPAList, settings.maxArchiveMemories);
	}

	private static void TrimToCapacity(List<MemoryEntry> memoryList, int max)
	{
		memoryList.RemoveAll((MemoryEntry m) => m == null);
		List<MemoryEntry> list = memoryList.Where((MemoryEntry m) => !m.IsPinned).ToList();
		int num = list.Count - max;
		if (num > 0)
		{
			HashSet<MemoryEntry> hashSet = (from m in list
				orderby m.Activity, m.GameTick
				select m).Take(num).ToHashSet();
			memoryList.RemoveAll(hashSet.Contains);
		}
	}

	public void PinMemory(MemoryEntry memory, bool isPinned)
	{
		if (memory != null)
		{
			if (isPinned && memory.Layer == MemoryLayer.Active)
			{
				ABMList.Remove(memory);
				memory = memory.Privatize();
				memory.Layer = MemoryLayer.Situational;
				SCMList.Add(memory);
			}
			memory.IsPinned = isPinned;
		}
	}

	public bool Remove(MemoryEntry memory)
	{
		if (memory == null)
		{
			return false;
		}
		return (ABMList.RemoveAll((MemoryEntry m) => m == memory) > 0) | (SCMList.RemoveAll((MemoryEntry m) => m == memory) > 0) | (ELSList.RemoveAll((MemoryEntry m) => m == memory) > 0) | (CLPAList.RemoveAll((MemoryEntry m) => m == memory) > 0);
	}
}
