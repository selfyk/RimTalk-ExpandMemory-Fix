using HarmonyLib;
using RimTalk.Memory.Capture;
using Verse;

namespace RimTalk.Memory.Patches.Capture;

[HarmonyPatch(typeof(Pawn), "Notify_UsedVerb")]
public static class Pawn_Notify_UsedVerb_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Pawn __instance, Verb verb)
	{
		CombatMemoryCapturer.CaptureAttackEnter(__instance, verb);
	}
}
