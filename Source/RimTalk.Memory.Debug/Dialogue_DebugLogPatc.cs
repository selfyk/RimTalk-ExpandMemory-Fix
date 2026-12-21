using System;
using System.Collections;
using System.Linq;
using HarmonyLib;
using Verse;

namespace RimTalk.Memory.Debug;

public static class DialogueDebugLogConfig
{
    // Toggle utama: hubungkan ke ModSettings kamu kalau nanti sudah ada UI-nya
    public static bool EnableChatDebugLog = true;
}

[HarmonyPatch]
public static class PlayerChatDebugPatch
{
    private static bool Prepare()
    {
        return AccessTools.TypeByName("RimTalk.Service.CustomDialogueService") != null;
    }

    private static System.Reflection.MethodBase TargetMethod()
    {
        return AccessTools.Method(
            AccessTools.TypeByName("RimTalk.Service.CustomDialogueService"),
            "ExecuteDialogue");
    }

    private static void Postfix(Pawn initiator, Pawn recipient, string message)
    {
        if (!DialogueDebugLogConfig.EnableChatDebugLog || string.IsNullOrWhiteSpace(message))
            return;

        string from = initiator?.LabelShort ?? "Player";
        string to = recipient?.LabelShort ?? "None";
        Log.Message($"[MemoryDebugLog] PlayerChat | From={from} -> To={to} | Text={message}");
    }
}

[HarmonyPatch]
public static class PawnChatDebugPatch
{
    private static bool Prepare()
    {
        var type = AccessTools.TypeByName("RimTalk.Service.TalkService");
        return type != null && AccessTools.Method(type, "AddResponsesToHistory") != null;
    }

    private static System.Reflection.MethodBase TargetMethod()
    {
        var type = AccessTools.TypeByName("RimTalk.Service.TalkService");
        return AccessTools.Method(type, "AddResponsesToHistory");
    }

    private static void Postfix(object[] __args)
    {
        if (!DialogueDebugLogConfig.EnableChatDebugLog)
            return;

        if (__args == null || __args.Length == 0 || __args[0] is not IList responses)
            return;

        foreach (object response in responses)
        {
            if (response == null) continue;

            var respType = response.GetType();
            string text = AccessTools.Property(respType, "Text")?.GetValue(response, null) as string;
            if (string.IsNullOrWhiteSpace(text)) continue;

            string speaker =
                AccessTools.Property(respType, "Name")?.GetValue(response, null) as string ??
                (AccessTools.Property(respType, "Pawn")?.GetValue(response, null) as Pawn)?.LabelShort ??
                "Unknown";

            Log.Message($"[MemoryDebugLog] PawnReply | From={speaker} | Text={text}");
        }
    }
}
