using System;
using System.Linq;
using HarmonyLib;
using Verse;

namespace RimTalk.Memory.Debug;

public static class DialogueDebugLogConfig
{
    // Main toggle: link this to ModSettings once the UI is ready
    public static bool EnableChatDebugLog = false;
}

[HarmonyPatch]
public static class PlayerChatDebugPatch
{
    private static bool Prepare()
    {
        var type = AccessTools.TypeByName("RimTalk.Service.CustomDialogueService");
        return type != null && AccessTools.Method(
            type,
            "ExecuteDialogue",
            new[] { typeof(Pawn), typeof(Pawn), typeof(string), typeof(bool), typeof(string) }) != null;
    }

    private static System.Reflection.MethodBase TargetMethod()
    {
        var type = AccessTools.TypeByName("RimTalk.Service.CustomDialogueService");
        if (type == null) return null;

        var method = AccessTools.Method(
            type,
            "ExecuteDialogue",
            new[] { typeof(Pawn), typeof(Pawn), typeof(string), typeof(bool), typeof(string) });

        if (DialogueDebugLogConfig.EnableChatDebugLog)
        {
            Log.Message($"[MemoryDebugLog] Hooked ExecuteDialogue: {method != null} | Params={string.Join(", ", method?.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name) ?? Array.Empty<string>())}");
        }
        return method;
    }

    private static void Postfix(object[] __args)
    {
        if (!DialogueDebugLogConfig.EnableChatDebugLog || __args == null)
            return;

        string message = __args.OfType<string>().FirstOrDefault(s => !string.IsNullOrWhiteSpace(s));
        if (string.IsNullOrWhiteSpace(message))
            return;

        var pawns = __args.OfType<Pawn>().ToList();
        string from = pawns.ElementAtOrDefault(0)?.LabelShort ?? "Player";
        // Check the 4th argument (bool) to detect announcements/broadcasts
        bool isAnnounce = __args.Length > 3 && __args[3] is bool b && b;
        string to = isAnnounce ? "Everyone" : (pawns.ElementAtOrDefault(1)?.LabelShort ?? "None");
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
        if (type == null) return null;

        var method = AccessTools.Method(type, "AddResponsesToHistory");
        if (DialogueDebugLogConfig.EnableChatDebugLog)
        {
            Log.Message($"[MemoryDebugLog] Hooked AddResponsesToHistory: {method != null} | Params={string.Join(", ", method?.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name) ?? Array.Empty<string>())}");
        }
        return method;
    }

    private static void Postfix(object[] __args)
    {
        if (!DialogueDebugLogConfig.EnableChatDebugLog || __args == null)
            return;

        // Unpack the response list to read each pawn's Name and Text
        if (__args.Length > 0 && __args[0] is System.Collections.IList responses)
        {
            foreach (var resp in responses)
            {
                if (resp == null) continue;
                var type = resp.GetType();
                string name = AccessTools.Property(type, "Name")?.GetValue(resp, null) as string ?? "Unknown";
                string text = AccessTools.Property(type, "Text")?.GetValue(resp, null) as string ?? "";
                if (!string.IsNullOrEmpty(text))
                {
                    Log.Message($"[MemoryDebugLog] PawnChat | From={name} | Text={text}");
                }
            }
            return;
        }

        // Fallback if the argument structure does not match IList
        Log.Message($"[MemoryDebugLog] PawnChat | Args={__args.Length} | Data={string.Join(" | ", __args.Select(a => a?.ToString() ?? "null"))}");
    }
}
