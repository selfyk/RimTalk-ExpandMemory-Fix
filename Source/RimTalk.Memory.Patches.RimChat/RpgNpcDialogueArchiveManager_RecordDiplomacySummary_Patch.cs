using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimTalk.MemoryPatch;
using RimWorld;
using Verse;

namespace RimTalk.Memory.Patches.RimChat;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public static class RpgNpcDialogueArchiveManager_RecordDiplomacySummary_Patch
{
	private static Type dialogueMessageDataType;

	private static AccessTools.FieldRef<object, bool> isPlayerRef;

	private static AccessTools.FieldRef<object, string> messageRef;

	private static FastInvokeHandler isSystemMessageInvoker;

	private static bool IsEnable => RimTalkMemoryPatchMod.Settings?.IsRoundMemoryActive ?? false;

	[HarmonyPrepare]
	private static bool Prepare()
	{
		try
		{
			dialogueMessageDataType = AccessTools.TypeByName("RimChat.Memory.DialogueMessageData");
			if ((object)dialogueMessageDataType == null)
			{
				Log.Message("[RimTalk.Memory.Patches.RimChat]: DialogueMessageData type not found; this patch is switched off.");
				return false;
			}
			MethodInfo methodInfo = AccessTools.Method(dialogueMessageDataType, "IsSystemMessage", (Type[])null, (Type[])null);
			if ((object)methodInfo == null)
			{
				Log.Message("[RimTalk.Memory.Patches.RimChat]: IsSystemMessage method not found; this patch is switched off.");
				return false;
			}
			isSystemMessageInvoker = HarmonyLib.MethodInvoker.GetHandler(methodInfo, false);
			isPlayerRef = AccessTools.FieldRefAccess<bool>(dialogueMessageDataType, "isPlayer");
			messageRef = AccessTools.FieldRefAccess<string>(dialogueMessageDataType, "message");
			Log.Message("[RimTalk.Memory.Patches.RimChat]: All accessors ready.");
			return true;
		}
		catch
		{
			Log.Error("[RimTalk.Memory.Patches.RimChat]: Error while setting up the RimChat patch");
			return false;
		}
	}

	[HarmonyPrefix]
	private static void Prefix(Pawn negotiator, Faction faction, IList allMessages)
	{
		if (!IsEnable || allMessages == null || allMessages.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string value = ((negotiator != null) ? ((Entity)negotiator).LabelShort : null) ?? "???";
		string value2 = ((faction != null) ? faction.Name : null) ?? "???";
		foreach (object allMessage in allMessages)
		{
			if (allMessage != null && !(bool)isSystemMessageInvoker.Invoke(allMessage, Array.Empty<object>()))
			{
				if (isPlayerRef.Invoke(allMessage))
				{
					stringBuilder.Append(value).Append(": ").AppendLine(messageRef.Invoke(allMessage));
				}
				else
				{
					stringBuilder.Append(value2).Append(": ").AppendLine(messageRef.Invoke(allMessage));
				}
			}
		}
		if (stringBuilder.Length != 0)
		{
			string content = stringBuilder.ToString().TrimEnd();
			RoundMemoryManager.BuildRoundMemory(new HashSet<Pawn> { negotiator }, content);
		}
	}
}
