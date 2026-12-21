using System;
using System.Collections.Generic;
using HarmonyLib;
using RimTalk.MemoryPatch;
using RimWorld;
using Verse;

namespace RimTalk.Memory.Patches;

[HarmonyPatch(typeof(IncidentWorker), "TryExecute")]
public static class IncidentPatch
{
	private class RaidEventInfo
	{
		public string entryId;

		public string factionName;

		public string raidType;

		public int startTick;

		public string initialText;
	}

	private static Dictionary<int, RaidEventInfo> activeRaids = new Dictionary<int, RaidEventInfo>();

	private static bool raidCheckActive = false;

	[HarmonyPostfix]
	public static void Postfix(IncidentWorker __instance, IncidentParms parms, bool __result)
	{
		if (!__result || !RimTalkMemoryPatchMod.Settings.enableEventRecordKnowledge)
		{
			return;
		}
		try
		{
			IncidentDef def = __instance.def;
			if (def == null)
			{
				return;
			}
			if (IsRaidIncident(def))
			{
				HandleRaidStart(def, parms);
				return;
			}
			float num = CalculateIncidentImportance(def);
			if (!(num < 0.5f))
			{
				string text = GenerateEventDescription(def, parms);
				if (!string.IsNullOrEmpty(text))
				{
					AddOrUpdateKnowledge(null, text, num);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[EventRecord] Error in IncidentPatch: " + ex.Message);
		}
	}

	private static bool IsRaidIncident(IncidentDef incidentDef)
	{
		string defName = ((Def)incidentDef).defName;
		if (!defName.Contains("Raid") && !defName.Contains("Siege") && (!defName.Contains("Mech") || !defName.Contains("Cluster")))
		{
			return incidentDef.category == IncidentCategoryDefOf.ThreatBig;
		}
		return true;
	}

	private static void HandleRaidStart(IncidentDef incidentDef, IncidentParms parms)
	{
		int ticksGame = GenTicks.TicksGame;
		string text = "unknown enemies";
		if (parms.faction != null && !string.IsNullOrEmpty(parms.faction.Name))
		{
			text = parms.faction.Name;
		}
		string raidType = GetRaidType(incidentDef);
		string text2 = "Today: " + text + " launched " + raidType;
		CommonKnowledgeEntry commonKnowledgeEntry = AddOrUpdateKnowledge(null, text2, 0.9f);
		if (commonKnowledgeEntry != null)
		{
			activeRaids[ticksGame] = new RaidEventInfo
			{
				entryId = commonKnowledgeEntry.id,
				factionName = text,
				raidType = raidType,
				startTick = GenTicks.TicksGame,
				initialText = text2
			};
			if (!raidCheckActive)
			{
				raidCheckActive = true;
			}
			if (Prefs.DevMode)
			{
				Log.Message($"[EventRecord] ?? Raid started: {text2} (ID: {ticksGame})");
			}
		}
	}

	private static string GetRaidType(IncidentDef incidentDef)
	{
		string defName = ((Def)incidentDef).defName;
		if (defName.Contains("Siege"))
		{
			return "a siege";
		}
		if (defName.Contains("Mech"))
		{
			return "a mechanoid attack";
		}
		if (defName.Contains("Sapper"))
		{
			return "a sapper raid";
		}
		if (defName.Contains("Breacher"))
		{
			return "a breacher raid";
		}
		return "a raid";
	}

	public static void CheckRaidStatus()
	{
		if (!raidCheckActive || activeRaids.Count == 0)
		{
			return;
		}
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return;
			}
			int ticksGame = GenTicks.TicksGame;
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, RaidEventInfo> activeRaid in activeRaids)
			{
				int key = activeRaid.Key;
				RaidEventInfo value = activeRaid.Value;
				int num = ticksGame - value.startTick;
				if (num > 10000)
				{
					UpdateRaidOutcome(commonKnowledge, value, defeated: true);
					list.Add(key);
				}
				else if (!CheckForEnemies() && num > 1000)
				{
					UpdateRaidOutcome(commonKnowledge, value, defeated: true);
					list.Add(key);
				}
			}
			foreach (int item in list)
			{
				activeRaids.Remove(item);
			}
			if (activeRaids.Count == 0)
			{
				raidCheckActive = false;
			}
		}
		catch (Exception ex)
		{
			Log.Error("[EventRecord] Error checking raid status: " + ex.Message);
		}
	}

	private static bool CheckForEnemies()
	{
		if (Find.CurrentMap == null)
		{
			return false;
		}
		foreach (Pawn item in Find.CurrentMap.mapPawns.AllPawnsSpawned)
		{
			if (GenHostility.HostileTo((Thing)(object)item, Faction.OfPlayer) && !item.Dead && !item.Downed)
			{
				return true;
			}
		}
		return false;
	}

	private static void UpdateRaidOutcome(CommonKnowledgeLibrary library, RaidEventInfo raidInfo, bool defeated)
	{
		CommonKnowledgeEntry commonKnowledgeEntry = GenCollection.FirstOrDefault<CommonKnowledgeEntry>(library.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.id == raidInfo.entryId));
		if (commonKnowledgeEntry != null)
		{
			if (defeated)
			{
				commonKnowledgeEntry.content = raidInfo.initialText + ", and the colony fought it off";
				commonKnowledgeEntry.importance = 0.95f;
			}
			else
			{
				commonKnowledgeEntry.content = raidInfo.initialText + ", causing heavy losses";
				commonKnowledgeEntry.importance = 1f;
			}
			if (Prefs.DevMode)
			{
				Log.Message("[EventRecord] ? Updated raid outcome: " + commonKnowledgeEntry.content);
			}
		}
	}

	private static CommonKnowledgeEntry AddOrUpdateKnowledge(string existingId, string eventText, float importance)
	{
		CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
		if (commonKnowledge == null)
		{
			return null;
		}
		CommonKnowledgeEntry commonKnowledgeEntry = null;
		if (!string.IsNullOrEmpty(existingId))
		{
			commonKnowledgeEntry = GenCollection.FirstOrDefault<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.id == existingId));
			if (commonKnowledgeEntry != null)
			{
				commonKnowledgeEntry.content = eventText;
				commonKnowledgeEntry.importance = importance;
				return commonKnowledgeEntry;
			}
		}
		if (!GenCollection.Any<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.content.Contains(eventText.Substring(0, Math.Min(15, eventText.Length))))))
		{
			commonKnowledgeEntry = new CommonKnowledgeEntry("event,history", eventText)
			{
				importance = importance,
				isEnabled = true,
				isUserEdited = false
			};
			commonKnowledge.AddEntry(commonKnowledgeEntry);
			if (Prefs.DevMode)
			{
				Log.Message($"[EventRecord] ? Created knowledge: {eventText} (importance: {importance:F2})");
			}
		}
		return commonKnowledgeEntry;
	}

	private static float CalculateIncidentImportance(IncidentDef incidentDef)
	{
		string defName = ((Def)incidentDef).defName;
		string label = ((Def)incidentDef).label;
		if (defName.Contains("Death") || defName.Contains("Dead") || label.Contains("died") || label.Contains("death"))
		{
			return 1f;
		}
		if (defName.Contains("Marriage") || defName.Contains("Wedding") || label.Contains("marriage") || label.Contains("wedding"))
		{
			return 0.85f;
		}
		if (defName.Contains("Funeral") || defName.Contains("Burial") || label.Contains("funeral") || label.Contains("burial") || label.Contains("bury"))
		{
			return 0.9f;
		}
		if (defName.Contains("Birthday") || label.Contains("birthday"))
		{
			return 0.7f;
		}
		if (defName.Contains("Breakthrough") || (defName.Contains("Research") && defName.Contains("Complete")) || label.Contains("breakthrough") || label.Contains("research complete"))
		{
			return 0.8f;
		}
		if (defName.Contains("Anniversary") || label.Contains("anniversary"))
		{
			return 0.7f;
		}
		if (defName.Contains("Join") || defName.Contains("Refugee") || defName.Contains("WandererJoin") || label.Contains("join") || label.Contains("refugee"))
		{
			return 0.8f;
		}
		if (defName.Contains("Infestation") || label.Contains("infestation"))
		{
			return 0.85f;
		}
		if (defName.Contains("Fire") || defName.Contains("Explosion") || defName.Contains("Tornado") || defName.Contains("Eclipse") || label.Contains("fire") || label.Contains("explosion") || label.Contains("tornado"))
		{
			return 0.85f;
		}
		if (defName.Contains("Caravan") || defName.Contains("Visitor") || defName.Contains("Trade") || label.Contains("trade") || label.Contains("visitor"))
		{
			return 0.6f;
		}
		if (defName.Contains("Disease") || label.Contains("disease") || label.Contains("plague"))
		{
			return 0.75f;
		}
		if (defName.Contains("Quest") || label.Contains("quest"))
		{
			return 0.65f;
		}
		return 0.3f;
	}

	private static string GenerateEventDescription(IncidentDef incidentDef, IncidentParms parms)
	{
		string label = ((Def)incidentDef).label;
		string defName = ((Def)incidentDef).defName;
		string text = "Today: ";
		if (defName.Contains("Marriage") || defName.Contains("Wedding"))
		{
			return text + "a wedding was held";
		}
		if (defName.Contains("Funeral") || defName.Contains("Burial"))
		{
			return text + "a funeral was held";
		}
		if (defName.Contains("Birthday"))
		{
			return text + "a birthday was celebrated";
		}
		if (defName.Contains("Breakthrough") || (defName.Contains("Research") && defName.Contains("Complete")))
		{
			return text + "a research breakthrough was made";
		}
		if (defName.Contains("Anniversary"))
		{
			return text + "an anniversary was celebrated";
		}
		if (defName.Contains("WandererJoin") || defName.Contains("RefugeeJoin"))
		{
			return text + "a new member joined the colony";
		}
		if (defName.Contains("Infestation"))
		{
			return text + "an infestation broke out";
		}
		if (defName.Contains("Fire"))
		{
			return text + "a fire broke out";
		}
		if (defName.Contains("Explosion"))
		{
			return text + "there was an explosion";
		}
		if (defName.Contains("Tornado"))
		{
			return text + "a tornado struck";
		}
		if (defName.Contains("Eclipse"))
		{
			return text + "there was an eclipse";
		}
		if (defName.Contains("TraderCaravan") || defName.Contains("VisitorGroup"))
		{
			return null;
		}
		if (!string.IsNullOrEmpty(label))
		{
			return text + label;
		}
		return null;
	}
}
