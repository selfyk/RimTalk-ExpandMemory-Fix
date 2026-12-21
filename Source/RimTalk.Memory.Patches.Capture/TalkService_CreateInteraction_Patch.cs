using HarmonyLib;
using RimTalk.Data;
using RimTalk.MemoryPatch;
using RimTalk.Service;
using RimTalk.Source.Data;

namespace RimTalk.Memory.Patches.Capture;

[HarmonyPatch(typeof(TalkService), "CreateInteraction")]
public static class TalkService_CreateInteraction_Patch
{
	[HarmonyPostfix]
	private static void Postfix(TalkResponse talk)
	{
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		if (settings == null || !settings.enableConversationMemory)
		{
			return;
		}
		RimTalkMemoryPatchSettings settings2 = RimTalkMemoryPatchMod.Settings;
		if (settings2 == null || !settings2.IsRoundMemoryActive || talk == null)
		{
			return;
		}
		ApiLog apiLog = ApiHistory.GetApiLog(talk.Id);
		if (apiLog != null && apiLog.Channel != Channel.User && apiLog.SpokenTick > 0)
		{
			TalkRequest talkRequest = apiLog.TalkRequest;
			if (talkRequest != null)
			{
				string name = talk.Name;
				RoundMemoryManager.StreamingBuildRoundMemory(talkRequest, (string.IsNullOrWhiteSpace(name) ? "???" : name) + ": " + talk.Text, talkRequest.Participants, talk.TalkType.IsFromUser());
			}
		}
	}
}
