using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using RimWorld;
using Verse;

namespace RimTalk.Memory.Capture;

public class CombatMemoryCapturer
{
	private const int SessionTimeoutTicks = 1250;

	private const int SessionMaxDurationTicks = 5000;

	private const float CombatImportance = 0.9f;

	private const int CellTargetId = -1;

	private const string CellTargetName = "an area";

	private readonly FourLayerMemoryComp _memoryComp;

	private MemoryEntry _lastCombatMemory;

	private int _startGameTick;

	private int _lastActiveTick;

	private bool _lastAttackWasMelee;

	private Dictionary<string, HashSet<int>> _dictTargetNameToIds;

	private Dictionary<string, HashSet<int>> DictTargetNameToIds => _dictTargetNameToIds ?? (_dictTargetNameToIds = new Dictionary<string, HashSet<int>>());

	public CombatMemoryCapturer(FourLayerMemoryComp memoryComp)
	{
		_memoryComp = memoryComp;
	}

	public static void CaptureAttackEnter(Pawn pawn, Verb verb)
	{
		if (!RimTalkMemoryPatchMod.Settings.EnableCombatMemory || pawn == null || !pawn.IsColonist || verb == null || pawn.CurJobDef != JobDefOf.Wait_Combat)
		{
			return;
		}
		if (!verb.IsMeleeAttack)
		{
			VerbProperties verbProps = verb.verbProps;
			if (verbProps == null || !verbProps.Ranged || !verbProps.violent)
			{
				return;
			}
		}
		((ThingWithComps)pawn).GetComp<FourLayerMemoryComp>()?.CombatCapturer?.CaptureAttack(verb);
	}

	private void CaptureAttack(Verb verb)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int ticksGame = GenTicks.TicksGame;
		bool isMeleeAttack = verb.IsMeleeAttack;
		int targetId = GetTargetId(verb.CurrentTarget);
		string targetName = GetTargetName(verb.CurrentTarget);
		if (ticksGame - _startGameTick <= 5000 && ticksGame - _lastActiveTick <= 1250 && isMeleeAttack == _lastAttackWasMelee && _lastCombatMemory != null)
		{
			if (!DictTargetNameToIds.TryGetValue(targetName, out var value))
			{
				HashSet<int> hashSet = (DictTargetNameToIds[targetName] = new HashSet<int>());
				value = hashSet;
			}
			value.Add(targetId);
			_lastActiveTick = ticksGame;
			_lastCombatMemory.Content = BuildContent();
		}
		else
		{
			_startGameTick = (_lastActiveTick = ticksGame);
			_lastAttackWasMelee = isMeleeAttack;
			DictTargetNameToIds.Clear();
			DictTargetNameToIds[targetName] = new HashSet<int> { targetId };
			_lastCombatMemory = new MemoryEntry(BuildContent(), MemoryType.Action, MemoryLayer.Active, 0.9f);
			_memoryComp.ActiveMemories.Add(_lastCombatMemory);
		}
	}

	private static int GetTargetId(LocalTargetInfo target)
	{
		if (!target.HasThing)
		{
			return -1;
		}
		return target.Thing.thingIDNumber;
	}

	private static string GetTargetName(LocalTargetInfo target)
	{
		Thing thing = target.Thing;
		if (thing == null)
		{
			return "an area";
		}
		return ((Entity)thing).LabelShort ?? thing.def?.label ?? "a target";
	}

	private string BuildContent()
	{
		string text = (_lastAttackWasMelee ? "Struck " : "Shot at ");
		if (DictTargetNameToIds.Count == 1)
		{
			KeyValuePair<string, HashSet<int>> keyValuePair = DictTargetNameToIds.First();
			HashSet<int> value = keyValuePair.Value;
			if (value != null && value.Count == 1)
			{
				return text + keyValuePair.Key;
			}
		}
		List<KeyValuePair<string, HashSet<int>>> list = DictTargetNameToIds.OrderByDescending((KeyValuePair<string, HashSet<int>> kv) => kv.Value.Count).ToList();
		return "" + text + "" + string.Join(", ", from kv in list.Take(3)
												  select $"{kv.Value.Count}x {kv.Key}") + ((list.Count > 3) ? " and others" : "");
	}
}
