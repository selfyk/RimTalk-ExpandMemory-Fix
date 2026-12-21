using HarmonyLib;
using RimTalk.Memory.Injection;

namespace RimTalk.Memory.Patches.Injection;

[HarmonyPatch(typeof(PresetPreviewGenerator), "GeneratePreview")]
public static class PresetPreviewGenerator_GeneratePreview_Patch
{
	[HarmonyPrefix]
	private static void Prefix()
	{
		ABMCollector.ResetDuplicateCache();
	}
}
