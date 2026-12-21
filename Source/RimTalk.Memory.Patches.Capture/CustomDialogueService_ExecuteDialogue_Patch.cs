using System;
using HarmonyLib;
using RimTalk.Service;
using Verse;

namespace RimTalk.Memory.Patches.Capture;

[HarmonyPatch(typeof(CustomDialogueService), "ExecuteDialogue", new Type[]
{
	typeof(Pawn),
	typeof(Pawn),
	typeof(string),
	typeof(bool),
	typeof(string)
})]
public static class CustomDialogueService_ExecuteDialogue_Patch
{
	[HarmonyPostfix]
	private static void Postfix(Pawn initiator, string message)
	{
		RoundMemoryManager.CapturePlayerDialogue(initiator, message);
	}
}
