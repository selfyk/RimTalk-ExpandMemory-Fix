using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace RimTalk.Memory.Patches;

[HarmonyPatch(typeof(ThingWithComps), "InitializeComps")]
public static class ThingWithComps_InitializeComps_Patch
{
	private static readonly CompProperties_PawnMemory _pawnMemoryProps = new CompProperties_PawnMemory();

	[HarmonyPostfix]
	public static void Postfix(ThingWithComps __instance, ref List<ThingComp> ___comps)
	{
		Pawn val = (Pawn)(object)((__instance is Pawn) ? __instance : null);
		if (val == null)
		{
			return;
		}
		RaceProperties raceProps = val.RaceProps;
		if (raceProps != null && raceProps.Humanlike && ((ThingWithComps)val).GetComp<PawnMemoryComp>() == null)
		{
			PawnMemoryComp pawnMemoryComp = new PawnMemoryComp();
			((ThingComp)pawnMemoryComp).parent = __instance;
			if (___comps == null)
			{
				___comps = new List<ThingComp>();
			}
			___comps.Add((ThingComp)(object)pawnMemoryComp);
			((ThingComp)pawnMemoryComp).Initialize((CompProperties)(object)_pawnMemoryProps);
		}
	}
}
