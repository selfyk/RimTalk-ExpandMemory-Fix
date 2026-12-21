using HarmonyLib;
using RimTalk.Memory.Capture;
using Verse;
using Verse.AI;

namespace RimTalk.Memory.Patches.Capture;

[HarmonyPatch(typeof(Pawn_JobTracker), "StartJob")]
public static class Pawn_JobTracker_StartJob_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Job ___curJob, Pawn ___pawn)
	{
		JobMemoryCapturer.ExtractJobInfoEnter(___curJob, ___pawn);
	}
}
