using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory.Patches.RimChat;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public static class RpgNpcDialogueArchiveManager_FinalizeSession_Patch
{
	private static Type chatMessageDataType;

	private static AccessTools.FieldRef<object, string> roleRef;

	private static AccessTools.FieldRef<object, string> contentRef;

	private static bool IsEnable => RimTalkMemoryPatchMod.Settings?.IsRoundMemoryActive ?? false;

	[HarmonyPrepare]
	private static bool Prepare()
	{
		try
		{
			chatMessageDataType = AccessTools.TypeByName("RimChat.AI.ChatMessageData");
			if ((object)chatMessageDataType == null)
			{
				Log.Message("[RimTalk.Memory.Patches.RimChat]: ChatMessageData type not found; this patch is switched off.");
				return false;
			}
			roleRef = AccessTools.FieldRefAccess<string>(chatMessageDataType, "role");
			contentRef = AccessTools.FieldRefAccess<string>(chatMessageDataType, "content");
			Log.Message("[RimTalk.Memory.Patches.RimChat]: Field accessors ready.");
			return true;
		}
		catch
		{
			Log.Error("[RimTalk.Memory.Patches.RimChat]: Error while setting up the RimChat patch");
			return false;
		}
	}

	[HarmonyPrefix]
	private static void Prefix(Pawn initiator, Pawn targetNpc, IList chatHistory)
	{
		if (!IsEnable || chatHistory == null || chatHistory.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string value = ((initiator != null) ? ((Entity)initiator).LabelShort : null) ?? "???";
		string value2 = ((targetNpc != null) ? ((Entity)targetNpc).LabelShort : null) ?? "???";
		foreach (object item in chatHistory)
		{
			if (item == null)
			{
				continue;
			}
			string text = roleRef.Invoke(item);
			if (!(text == "user"))
			{
				if (text == "assistant")
				{
					stringBuilder.Append(value2).Append(": ").AppendLine(contentRef.Invoke(item));
				}
			}
			else
			{
				stringBuilder.Append(value).Append(": ").AppendLine(contentRef.Invoke(item));
			}
		}
		if (stringBuilder.Length != 0)
		{
			string content = stringBuilder.ToString().TrimEnd();
			RoundMemoryManager.BuildRoundMemory(new HashSet<Pawn> { initiator, targetNpc }, content);
		}
	}
}
