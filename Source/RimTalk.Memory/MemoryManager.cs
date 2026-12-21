using System;
using RimTalk.MemoryPatch;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public class MemoryManager : WorldComponent
{
	private int lastDecayTick;

	private const int DecayInterval = 2500;

	private int sessionStartTick = -1;

	private const int COLD_START_DELAY = 200;

	private CommonKnowledgeLibrary commonKnowledge;

	private PromptCache promptCache;

	public CommonKnowledgeLibrary CommonKnowledge
	{
		get
		{
			if (commonKnowledge == null)
			{
				commonKnowledge = new CommonKnowledgeLibrary();
			}
			return commonKnowledge;
		}
	}

	public PromptCache PromptCache
	{
		get
		{
			if (promptCache == null)
			{
				promptCache = new PromptCache();
			}
			return promptCache;
		}
	}

	static MemoryManager()
	{
	}

	public static CommonKnowledgeLibrary GetCommonKnowledge()
	{
		if (Current.Game == null)
		{
			return new CommonKnowledgeLibrary();
		}
		return Find.World.GetComponent<MemoryManager>()?.CommonKnowledge ?? new CommonKnowledgeLibrary();
	}

	public static PromptCache GetPromptCache()
	{
		if (Current.Game == null)
		{
			return new PromptCache();
		}
		return Find.World.GetComponent<MemoryManager>()?.PromptCache ?? new PromptCache();
	}

	public MemoryManager(World world)
		: base(world)
	{
		commonKnowledge = new CommonKnowledgeLibrary();
	}

	public override void WorldComponentTick()
	{
		((WorldComponent)this).WorldComponentTick();
		if (sessionStartTick == -1)
		{
			sessionStartTick = Find.TickManager.TicksGame;
		}
		if (Find.TickManager.TicksGame - sessionStartTick >= 200 && Find.TickManager.TicksGame - lastDecayTick >= 2500)
		{
			lastDecayTick = Find.TickManager.TicksGame;
			if (RimTalkMemoryPatchMod.Settings.enablePawnStatusKnowledge)
			{
				PawnStatusKnowledgeGenerator.UpdateAllColonistStatus();
			}
			PawnStatusKnowledgeGenerator.CleanupUpdateRecords();
		}
	}

	public override void ExposeData()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		((WorldComponent)this).ExposeData();
		Scribe_Values.Look<int>(ref lastDecayTick, "lastDecayTick", 0, false);
		Scribe_Deep.Look<CommonKnowledgeLibrary>(ref commonKnowledge, "commonKnowledge", Array.Empty<object>());
		Scribe_Deep.Look<PromptCache>(ref promptCache, "promptCache", Array.Empty<object>());
		if ((int)Scribe.mode == 4)
		{
			if (commonKnowledge == null)
			{
				commonKnowledge = new CommonKnowledgeLibrary();
				Log.Warning("[RimTalk Memory] commonKnowledge was null, initialized new instance");
			}
			if (promptCache == null)
			{
				promptCache = new PromptCache();
				Log.Warning("[RimTalk Memory] promptCache was null, initialized new instance");
			}
			_ = GenDate.DaysPassed;
			Log.Message("[RimTalk Memory] MemoryManager loaded successfully.");
		}
	}

	private void UpdateEventKnowledgeTimePrefixes()
	{
		if (commonKnowledge == null || commonKnowledge.Entries == null)
		{
			return;
		}
		int ticksGame = Find.TickManager.TicksGame;
		int num = 0;
		foreach (CommonKnowledgeEntry entry in commonKnowledge.Entries)
		{
			if (entry.creationTick >= 0 && !string.IsNullOrEmpty(entry.originalEventText))
			{
				string content = entry.content;
				entry.UpdateEventTimePrefix(ticksGame);
				if (entry.content != content)
				{
					num++;
				}
			}
		}
		if (Prefs.DevMode && num > 0 && UnityEngine.Random.value < 0.1f)
		{
			Log.Message($"[RimTalk Memory] Updated {num} event knowledge time prefixes");
		}
	}

	private static bool IsColonyAnimalWithVocalLink(Pawn pawn)
	{
		if (pawn == null || ((Thing)pawn).Faction != Faction.OfPlayer)
		{
			return false;
		}
		RaceProperties raceProps = pawn.RaceProps;
		if (raceProps != null && raceProps.Humanlike)
		{
			return false;
		}
		try
		{
			HediffDef named = DefDatabase<HediffDef>.GetNamed("VocalLinkImplant", false);
			int result;
			if (named != null)
			{
				Pawn_HealthTracker health = pawn.health;
				if (health == null)
				{
					result = 0;
				}
				else
				{
					HediffSet hediffSet = health.hediffSet;
					result = ((((hediffSet != null) ? new bool?(hediffSet.HasHediff(named, false)) : ((bool?)null)) == true) ? 1 : 0);
				}
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}
		catch
		{
			return false;
		}
	}
}
