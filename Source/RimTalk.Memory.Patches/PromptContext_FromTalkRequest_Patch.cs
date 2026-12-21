using System.Collections.Generic;
using HarmonyLib;
using RimTalk.Data;
using RimTalk.Prompt;
using Verse;

namespace RimTalk.Memory.Patches;

[HarmonyPatch(typeof(PromptContext), "FromTalkRequest")]
public static class PromptContext_FromTalkRequest_Patch
{
	[HarmonyPrefix]
	private static void Prefix(TalkRequest request, List<Pawn> pawns)
	{
		if (request != null)
		{
			request.Participants = pawns;
		}
	}
}
