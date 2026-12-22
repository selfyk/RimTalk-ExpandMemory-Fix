using System.Collections.Generic;
using System.Linq;
using RimTalk.Memory.Utils;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public class RoundMemory : MemoryEntry, IExposable
{
	public long RoundMemoryUniqueID = -1L;

	private long AbsTick = -1L;

	private PlanetTile planetTile = PlanetTile.Invalid;

	public bool IsHomeMap;

	public HashSet<Pawn> Pawns = new HashSet<Pawn>();

	public RoundMemory()
	{
	}

	public RoundMemory(HashSet<Pawn> pawns, string content = null)
		: base(string.Empty, MemoryType.Conversation, MemoryLayer.Active)
	{
		Pawns = pawns ?? new HashSet<Pawn>();
		Pawns.RemoveWhere((Pawn p) => p == null || p.Destroyed); RoundMemoryUniqueID = RoundMemoryManager.GetNewRoundMemoryId();
		TickManager tickManager = Find.TickManager;
		AbsTick = ((tickManager != null) ? tickManager.TicksAbs : (-1L));
		if (Pawns.Count == 0)
		{
			Log.Warning("[RoundMemory] No participants found while creating a RoundMemory");
			return;
		}
		Pawn val = Pawns.FirstOrDefault();
		planetTile = ((val != null) ? ((Thing)val).Tile : PlanetTile.Invalid);
		Map val2 = Pawns.Select((Pawn p) => ((Thing)p).Map).FirstOrDefault((Map m) => m != null);
		IsHomeMap = val2 != null && val2.IsPlayerHome;
		Content = "[Participants: " + GetParticipantsRoster() + "]" + ((content == null) ? string.Empty : ("\n" + content));
	}

	public void AppendLine(string line)
	{
		if (!string.IsNullOrWhiteSpace(line))
		{
			Content = Content + "\n" + line;
		}
	}

	public override MemoryEntry Privatize()
	{
		return new MemoryEntry(string.Empty, Type, Layer, Importance)
		{
			OriginId = Id,
			Content = Content,
			GameTick = GameTick,
			EndGameTick = EndGameTick,
			relatedPawnId = relatedPawnId,
			relatedPawnName = relatedPawnName,
			location = location,
			tags = new List<string>(tags ?? new List<string>()),
			keywords = new List<string>(keywords ?? new List<string>()),
			IsUserEdited = IsUserEdited,
			IsPinned = IsPinned,
			Notes = Notes
		};
	}

	public string GetDateAndTime()
	{
		if (!planetTile.Valid || AbsTick == -1L)
		{
			return "Unknown Date";
		}
		WorldGrid worldGrid = Find.WorldGrid;
		Vector2 val = ((worldGrid != null) ? worldGrid.LongLatOf(planetTile) : Vector2.zero);
		return GenDate.DateFullStringAt(AbsTick, val) + " " + GenDateExtension.GetInGameHour12HString(AbsTick, val);
	}

	private static string FormatParticipantEntry(Pawn p)
	{
		if (p == null)
		{
			return null;
		}
		string name = ((Entity)p).LabelShort;
		if (string.IsNullOrWhiteSpace(name))
		{
			return null;
		}
		string pronounTag = p.gender switch
		{
			Gender.Female => "Female, she/her",
			Gender.Male => "Male, he/him",
			_ => "they/them"
		};
		return $"{name} ({pronounTag})";
	}

	public string GetParticipantsRoster()
	{
		return GetParticipantsRoster(includeGender: true);
	}

	public string GetParticipantsRoster(bool includeGender)
	{
		if (Pawns == null || Pawns.Count == 0)
		{
			return string.Empty;
		}
		if (!includeGender)
		{
			return string.Join(", ", from p in Pawns
									 select (p == null) ? null : ((Entity)p).LabelShort into n
									 where !string.IsNullOrWhiteSpace(n)
									 select n);
		}
		return string.Join(", ", Pawns
			.Select(FormatParticipantEntry)
			.Where((string s) => s != null));
	}

	public void RefreshParticipantsHeaderInContent()
	{
		if (Pawns == null || Pawns.Count == 0 || string.IsNullOrEmpty(Content))
		{
			return;
		}
		string newHeader = "[Participants: " + GetParticipantsRoster(includeGender: true) + "]";
		if (Content.StartsWith("[Participants:"))
		{
			int newlineIdx = Content.IndexOf('\n');
			Content = (newlineIdx >= 0) ? (newHeader + Content.Substring(newlineIdx)) : newHeader;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look<long>(ref RoundMemoryUniqueID, "RoundMemoryUniqueID", -1L, false);
		Scribe_Values.Look<long>(ref AbsTick, "AbsTick", -1L, false);
		Scribe_Values.Look<PlanetTile>(ref planetTile, "Tile", PlanetTile.Invalid, false);
		Scribe_Values.Look<bool>(ref IsHomeMap, "IsHomeMap", false, false);
		Scribe_Collections.Look<Pawn>(ref Pawns, "Pawns", (LookMode)3);
		if (Pawns == null)
		{
			Log.Warning($"[RoundMemory] ExposeData for RoundMemory: tick={AbsTick} has no Pawns");
			Pawns = new HashSet<Pawn>();
		}
		if ((int)Scribe.mode == 4)
		{
			Pawns.RemoveWhere((Pawn p) => p == null);
			if (!IsUserEdited)
			{
				RefreshParticipantsHeaderInContent();
			}
		}
	}

	public string GetUniqueLoadID()
	{
		return $"RoundMemory_{RoundMemoryUniqueID}";
	}
}