using HarmonyLib;
using RimTalk.Memory.Injection;
using RimTalk.Prompt;

namespace RimTalk.Memory.Patches.Injection;

[HarmonyPatch(typeof(PromptManager), "BuildMessagesFromPreset")]
public static class PromptManager_BuildMessagesFromPreset_Patch
{
	[HarmonyPrefix]
	private static void Prefix()
	{
		ABMCollector.ResetDuplicateCache();
	}
}
