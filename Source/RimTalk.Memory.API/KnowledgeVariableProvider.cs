using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using RimTalk.Memory.UI;
using RimTalk.MemoryPatch;
using RimWorld.Planet;
using Verse;

namespace RimTalk.Memory.API;

public static class KnowledgeVariableProvider
{
	public class KnowledgeInjectionContext
	{
		public string MatchText { get; set; }

		public string DialogueType { get; set; }

		public string KeywordKnowledge { get; set; }

		public Pawn Speaker { get; set; }

		public Pawn Listener { get; set; }

		public int Tick { get; set; }
	}

	private static KnowledgeInjectionContext _lastContext;

	private static readonly object _contextLock = new object();

	private static List<KnowledgeScore> _cachedScores;

	private static object _cachedContext;

	private static int _cachedTick = -1;

	private static readonly object _cacheLock = new object();

	public static KnowledgeInjectionContext GetLastContext()
	{
		lock (_contextLock)
		{
			return _lastContext;
		}
	}

	public static void ClearContext()
	{
		lock (_contextLock)
		{
			_lastContext = null;
		}
	}

	public static string GetMatchedKnowledge(object promptContext)
	{
		if (promptContext == null)
		{
			return "";
		}
		try
		{
			RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
			string text = BuildMatchText(promptContext, settings);
			if (string.IsNullOrEmpty(text))
			{
				return "(No context available for matching)";
			}
			Pawn propertyValue = GetPropertyValue<Pawn>(promptContext, "CurrentPawn");
			Pawn val = null;
			List<Pawn> propertyValue2 = GetPropertyValue<List<Pawn>>(promptContext, "AllPawns");
			if (propertyValue2 != null && propertyValue2.Count > 1)
			{
				val = propertyValue2[1];
			}
			World world = Find.World;
			MemoryManager memoryManager = ((world != null) ? world.GetComponent<MemoryManager>() : null);
			if (memoryManager?.CommonKnowledge == null)
			{
				return "(No world knowledge available)";
			}
			string text2 = memoryManager.CommonKnowledge.InjectKnowledgeWithDetails(text, settings.maxInjectedKnowledge, out var _, propertyValue, val);
			string variableValue = GetVariableValue(promptContext, "DialogueType");
			lock (_contextLock)
			{
				KnowledgeInjectionContext knowledgeInjectionContext = new KnowledgeInjectionContext
				{
					MatchText = text,
					DialogueType = variableValue,
					KeywordKnowledge = text2,
					Speaker = propertyValue,
					Listener = val
				};
				TickManager tickManager = Find.TickManager;
				knowledgeInjectionContext.Tick = ((tickManager != null) ? tickManager.TicksGame : 0);
				_lastContext = knowledgeInjectionContext;
			}
			if (string.IsNullOrEmpty(text2))
			{
				return "(No matching knowledge found)";
			}
			return PromptNormalizer.Normalize(text2);
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting knowledge: " + ex.Message);
			return "";
		}
	}

	public static string GetGroupedKnowledge(object promptContext)
	{
		if (promptContext == null)
		{
			return "";
		}
		try
		{
			List<KnowledgeScore> matchedScores = GetMatchedScores(promptContext);
			if (matchedScores == null || matchedScores.Count == 0)
			{
				return "(No matching knowledge found)";
			}
			return PromptNormalizer.Normalize(FormatGroupedKnowledge(matchedScores));
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Error getting grouped knowledge: " + ex.Message);
			return "";
		}
	}

	public static string GetKnowledgeByCategory(object promptContext, KnowledgeCategory category)
	{
		if (promptContext == null)
		{
			return "";
		}
		try
		{
			List<KnowledgeScore> matchedScores = GetMatchedScores(promptContext);
			if (matchedScores == null || matchedScores.Count == 0)
			{
				return "";
			}
			List<KnowledgeScore> list = matchedScores.Where((KnowledgeScore s) => CommonKnowledgeUIHelpers.GetEntryCategory(s.Entry) == category).ToList();
			if (list.Count == 0)
			{
				return "";
			}
			return PromptNormalizer.Normalize(FormatCategoryEntries(list));
		}
		catch (Exception ex)
		{
			Log.Warning($"[MemoryPatch] Error getting knowledge for category {category}: {ex.Message}");
			return "";
		}
	}

	public static string GetKnowledgeRules(object ctx)
	{
		return GetKnowledgeByCategory(ctx, KnowledgeCategory.Instructions);
	}

	public static string GetKnowledgeLore(object ctx)
	{
		return GetKnowledgeByCategory(ctx, KnowledgeCategory.Lore);
	}

	public static string GetKnowledgeStatus(object ctx)
	{
		return GetKnowledgeByCategory(ctx, KnowledgeCategory.PawnStatus);
	}

	public static string GetKnowledgeHistory(object ctx)
	{
		return GetKnowledgeByCategory(ctx, KnowledgeCategory.History);
	}

	public static string GetKnowledgeOther(object ctx)
	{
		return GetKnowledgeByCategory(ctx, KnowledgeCategory.Other);
	}

	private static List<KnowledgeScore> GetMatchedScores(object promptContext)
	{
		TickManager tickManager = Find.TickManager;
		int num = ((tickManager != null) ? tickManager.TicksGame : 0);
		lock (_cacheLock)
		{
			if (_cachedScores != null && _cachedTick == num && ReferenceEquals(_cachedContext, promptContext))
			{
				return _cachedScores;
			}
		}
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		string text = BuildMatchText(promptContext, settings);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		Pawn propertyValue = GetPropertyValue<Pawn>(promptContext, "CurrentPawn");
		Pawn val = null;
		List<Pawn> propertyValue2 = GetPropertyValue<List<Pawn>>(promptContext, "AllPawns");
		if (propertyValue2 != null && propertyValue2.Count > 1)
		{
			val = propertyValue2[1];
		}
		World world = Find.World;
		MemoryManager memoryManager = ((world != null) ? world.GetComponent<MemoryManager>() : null);
		if (memoryManager?.CommonKnowledge == null)
		{
			return null;
		}
		memoryManager.CommonKnowledge.InjectKnowledgeWithDetails(text, settings.maxInjectedKnowledge, out var scores, propertyValue, val);
		string variableValue = GetVariableValue(promptContext, "DialogueType");
		lock (_contextLock)
		{
			_lastContext = new KnowledgeInjectionContext
			{
				MatchText = text,
				DialogueType = variableValue,
				KeywordKnowledge = FormatCategoryEntries(scores),
				Speaker = propertyValue,
				Listener = val,
				Tick = num
			};
		}
		lock (_cacheLock)
		{
			_cachedScores = scores;
			_cachedTick = num;
			_cachedContext = promptContext;
			return scores;
		}
	}

	private static string GetCategoryDisplayName(KnowledgeCategory category)
	{
		return category switch
		{
			KnowledgeCategory.Instructions => "Rules",
			KnowledgeCategory.Lore => "Lore",
			KnowledgeCategory.PawnStatus => "Colonist status",
			KnowledgeCategory.History => "History",
			KnowledgeCategory.Other => "Other",
			_ => "Unknown",
		};
	}

	private static string GetFirstTag(CommonKnowledgeEntry entry)
	{
		if (string.IsNullOrEmpty(entry.tag))
		{
			return "";
		}
		List<string> tags = entry.GetTags();
		if (tags.Count <= 0)
		{
			return entry.tag;
		}
		return tags[0];
	}

	private static string FormatGroupedKnowledge(List<KnowledgeScore> scores)
	{
		if (scores == null || scores.Count == 0)
		{
			return "";
		}
		Dictionary<KnowledgeCategory, List<KnowledgeScore>> dictionary = new Dictionary<KnowledgeCategory, List<KnowledgeScore>>();
		foreach (KnowledgeScore score in scores)
		{
			KnowledgeCategory entryCategory = CommonKnowledgeUIHelpers.GetEntryCategory(score.Entry);
			if (!dictionary.ContainsKey(entryCategory))
			{
				dictionary[entryCategory] = new List<KnowledgeScore>();
			}
			dictionary[entryCategory].Add(score);
		}
		KnowledgeCategory[] array = new KnowledgeCategory[5]
		{
			KnowledgeCategory.Instructions,
			KnowledgeCategory.Lore,
			KnowledgeCategory.PawnStatus,
			KnowledgeCategory.History,
			KnowledgeCategory.Other
		};
		StringBuilder stringBuilder = new StringBuilder();
		KnowledgeCategory[] array2 = array;
		foreach (KnowledgeCategory knowledgeCategory in array2)
		{
			if (!dictionary.ContainsKey(knowledgeCategory))
			{
				continue;
			}
			List<KnowledgeScore> list = dictionary[knowledgeCategory];
			stringBuilder.AppendLine("## " + GetCategoryDisplayName(knowledgeCategory));
			foreach (KnowledgeScore item in list)
			{
				stringBuilder.AppendLine("- " + item.Entry.content);
			}
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString().TrimEnd();
	}

	private static string FormatCategoryEntries(List<KnowledgeScore> scores)
	{
		if (scores == null || scores.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KnowledgeScore score in scores)
		{
			stringBuilder.AppendLine("- " + score.Entry.content);
		}
		return stringBuilder.ToString().TrimEnd();
	}

	private static string BuildMatchText(object promptContext, RimTalkMemoryPatchSettings settings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<string> list = settings.knowledgeMatchingSources;
		if (list == null || list.Count == 0)
		{
			list = new List<string> { "prompt" };
		}
		List<Pawn> propertyValue = GetPropertyValue<List<Pawn>>(promptContext, "AllPawns");
		_ = propertyValue?.Count;
		foreach (string item in list)
		{
			if (item.Equals("knowledge", StringComparison.OrdinalIgnoreCase) || item.StartsWith("knowledge_", StringComparison.OrdinalIgnoreCase) || item.StartsWith("knowledge.", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (MustacheVariableHelper.IsPawnProperty(item))
			{
				if (propertyValue == null)
				{
					continue;
				}
				foreach (Pawn item2 in propertyValue)
				{
					if (item2 != null && MustacheVariableHelper.TryGetPawnPropertyValue(item, item2, out var value) && !string.IsNullOrEmpty(value))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.AppendLine();
						}
						stringBuilder.Append(value);
					}
				}
				continue;
			}
			string variableValue = GetVariableValue(promptContext, item);
			if (!string.IsNullOrEmpty(variableValue))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(variableValue);
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetVariableValue(object ctx, string variableName)
	{
		try
		{
			string directContextProperty = GetDirectContextProperty(ctx, variableName);
			if (!string.IsNullOrEmpty(directContextProperty))
			{
				return directContextProperty;
			}
			string text = TryParseScribanVariable(ctx, variableName);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static string GetDirectContextProperty(object ctx, string variableName)
	{
		switch (variableName)
		{
			case "DialoguePrompt":
			case "prompt":
				return GetPropertyValue<string>(ctx, "DialoguePrompt");
			case "DialogueType":
				return GetPropertyValue<string>(ctx, "DialogueType");
			case "DialogueStatus":
				return GetPropertyValue<string>(ctx, "DialogueStatus");
			case "pawn.context":
			case "context":
				return GetPropertyValue<string>(ctx, "PawnContext");
			default:
				return null;
		}
	}

	private static string TryParseScribanVariable(object ctx, string variableName)
	{
		try
		{
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == "RimTalk");
			if (assembly == null)
			{
				return null;
			}
			Type type = assembly.GetType("RimTalk.Prompt.ScribanParser") ?? assembly.GetType("RimTalk.Prompt.MustacheParser");
			if (type == null)
			{
				return null;
			}
			string text = "{{" + variableName + "}}";
			MethodInfo methodInfo = type.GetMethod("Render", BindingFlags.Static | BindingFlags.Public) ?? type.GetMethod("Parse", BindingFlags.Static | BindingFlags.Public);
			if (methodInfo != null)
			{
				object[] parameters = ((methodInfo.GetParameters().Length < 3) ? new object[2] { text, ctx } : new object[3] { text, ctx, true });
				string text2 = methodInfo.Invoke(null, parameters) as string;
				if (!string.IsNullOrEmpty(text2) && text2 != text)
				{
					return text2;
				}
			}
			return null;
		}
		catch (Exception ex)
		{
			if (Prefs.DevMode)
			{
				Log.Warning("[MemoryPatch] TryParseScribanVariable failed: " + ex.Message);
			}
			return null;
		}
	}

	private static T GetPropertyValue<T>(object obj, string propertyName) where T : class
	{
		if (obj == null)
		{
			return null;
		}
		PropertyInfo property = obj.GetType().GetProperty(propertyName);
		if (property != null)
		{
			return property.GetValue(obj) as T;
		}
		return null;
	}

	private static Pawn GetCurrentPawn(object ctx)
	{
		return GetPropertyValue<Pawn>(ctx, "CurrentPawn");
	}

	private static Pawn GetPawn2(object ctx)
	{
		List<Pawn> propertyValue = GetPropertyValue<List<Pawn>>(ctx, "AllPawns");
		if (propertyValue == null || propertyValue.Count <= 1)
		{
			return null;
		}
		return propertyValue[1];
	}

	private static Map GetMap(object ctx)
	{
		return GetPropertyValue<Map>(ctx, "Map");
	}
}
