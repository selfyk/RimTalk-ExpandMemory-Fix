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
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
	}

	public RoundMemory(HashSet<Pawn> pawns, string content = null)
		: base(string.Empty, MemoryType.Conversation, MemoryLayer.Active)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		Pawns = pawns ?? new HashSet<Pawn>();
		Pawns.RemoveWhere((Pawn p) => p == null);
		RoundMemoryUniqueID = RoundMemoryManager.GetNewRoundMemoryId();
		TickManager tickManager = Find.TickManager;
		AbsTick = ((tickManager != null) ? tickManager.TicksAbs : (-1));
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!planetTile.Valid || AbsTick == -1)
		{
			return "Unknown Date";
		}
		WorldGrid worldGrid = Find.WorldGrid;
		Vector2 val = ((worldGrid != null) ? worldGrid.LongLatOf(planetTile) : Vector2.zero);
		return GenDate.DateFullStringAt(AbsTick, val) + " " + GenDateExtension.GetInGameHour12HString(AbsTick, val);
	}

	public string GetParticipantsRoster()
	{
		return string.Join(", ", from p in Pawns
			select (p == null) ? null : ((Entity)p).LabelShort into n
			where n != null
			select n);
	}

	public override void ExposeData()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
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
		}
	}

	public string GetUniqueLoadID()
	{
		return $"RoundMemory_{RoundMemoryUniqueID}";
	}
}
