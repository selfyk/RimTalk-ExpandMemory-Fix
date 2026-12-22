using HarmonyLib;
using RimTalk.Memory.Capture;
using Verse;
using Verse.AI;

namespace RimTalk.Memory.Patches.Capture;

[HarmonyPatch(typeof(Pawn_JobTracker), "CleanupCurrentJob")]
public static class Pawn_JobTracker_CleanupCurrentJob_Patch
{
	[HarmonyPrefix]
	public static void Prefix(JobCondition condition, Job ___curJob, Pawn ___pawn)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		JobMemoryCapturer.BuildJobMemoryEnter(condition, ___curJob, ___pawn);
		RoundMemoryManager.CleanupCompletedOrdersForPawn(___pawn, ___curJob, condition);
	}
}
