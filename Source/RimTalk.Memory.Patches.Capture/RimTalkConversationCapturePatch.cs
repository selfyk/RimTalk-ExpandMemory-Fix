using HarmonyLib;
using RimTalk.Data;
using RimTalk.MemoryPatch;
using RimTalk.Service;
using Verse;

namespace RimTalk.Memory.Patches.Capture;

[HarmonyPatch(typeof(TalkService), "CreateInteraction")]
public static class RimTalkConversationCapturePatch
{
	[HarmonyPostfix]
	private static void Postfix(Pawn pawn, TalkResponse talk)
	{
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		if (settings == null || !settings.enableConversationMemory)
		{
			return;
		}
		RimTalkMemoryPatchSettings settings2 = RimTalkMemoryPatchMod.Settings;
		if (settings2 == null || settings2.IsRoundMemoryActive || talk == null)
		{
			return;
		}
		string text = talk.Text;
		if (text == null || string.IsNullOrEmpty(text) || pawn == null)
		{
			return;
		}
		FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
		if (fourLayerMemoryComp != null)
		{
			Pawn target = talk.GetTarget();
			bool flag = target == null || target == pawn;
			fourLayerMemoryComp.ActiveMemories.Add(new MemoryEntry("Said to " + (flag ? "self" : ((Entity)target).LabelShort) + ": " + text, MemoryType.Conversation, MemoryLayer.Active));
			if (!flag)
			{
				ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)target)?.ActiveMemories.Add(new MemoryEntry(((Entity)pawn).LabelShort + " said: " + text, MemoryType.Conversation, MemoryLayer.Active));
			}
		}
	}
}
