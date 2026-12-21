using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public static class CommonKnowledgeUIHelpers
{
	private static readonly Color ColorInstructions = new Color(0.3f, 0.8f, 0.3f);

	private static readonly Color ColorLore = new Color(0.8f, 0.6f, 0.3f);

	private static readonly Color ColorPawnStatus = new Color(0.3f, 0.6f, 0.9f);

	private static readonly Color ColorHistory = new Color(0.7f, 0.5f, 0.7f);

	private static readonly Color ColorOther = Color.white;

	public static string GetCategoryLabel(KnowledgeCategory category)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		return category switch
		{
			KnowledgeCategory.All => (Translator.Translate("RimTalk_Knowledge_CategoryAll")),
			KnowledgeCategory.Instructions => (Translator.Translate("RimTalk_Knowledge_CategoryInstructions")),
			KnowledgeCategory.Lore => (Translator.Translate("RimTalk_Knowledge_CategoryLore")),
			KnowledgeCategory.PawnStatus => (Translator.Translate("RimTalk_Knowledge_CategoryPawnStatus")),
			KnowledgeCategory.History => (Translator.Translate("RimTalk_Knowledge_CategoryHistory")),
			KnowledgeCategory.Other => (Translator.Translate("RimTalk_Knowledge_CategoryOther")),
			_ => (Translator.Translate("RimTalk_Knowledge_CategoryUnknown")),
		};
	}

	public static Color GetCategoryColor(CommonKnowledgeEntry entry)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		return GetEntryCategory(entry) switch
		{
			KnowledgeCategory.Instructions => ColorInstructions,
			KnowledgeCategory.Lore => ColorLore,
			KnowledgeCategory.PawnStatus => ColorPawnStatus,
			KnowledgeCategory.History => ColorHistory,
			_ => ColorOther,
		};
	}

	public static KnowledgeCategory GetEntryCategory(CommonKnowledgeEntry entry)
	{
		if (entry.category != KnowledgeEntryCategory.None)
		{
			return ExplicitCategoryToKnowledgeCategory(entry.category);
		}
		if (string.IsNullOrEmpty(entry.tag))
		{
			return KnowledgeCategory.Other;
		}
		string text = entry.tag.ToLower();
		if (text.Contains("guideline") || text.Contains("instructions") || text.Contains("instruction") || text.Contains("rule"))
		{
			return KnowledgeCategory.Instructions;
		}
		if (text.Contains("colonist status") || text.Contains("pawnstatus") || text.Contains("colonist") || text.Contains("status"))
		{
			return KnowledgeCategory.PawnStatus;
		}
		if (text.Contains("event") || text.Contains("history") || text.Contains("past") || text.Contains("record"))
		{
			return KnowledgeCategory.History;
		}
		if (text.Contains("world") || text.Contains("lore") || text.Contains("background") || text.Contains("backstory") || text.Contains("setting"))
		{
			return KnowledgeCategory.Lore;
		}
		return KnowledgeCategory.Other;
	}

	public static KnowledgeCategory ExplicitCategoryToKnowledgeCategory(KnowledgeEntryCategory cat)
	{
		return cat switch
		{
			KnowledgeEntryCategory.Instructions => KnowledgeCategory.Instructions,
			KnowledgeEntryCategory.Lore => KnowledgeCategory.Lore,
			KnowledgeEntryCategory.PawnStatus => KnowledgeCategory.PawnStatus,
			KnowledgeEntryCategory.History => KnowledgeCategory.History,
			KnowledgeEntryCategory.Other => KnowledgeCategory.Other,
			_ => KnowledgeCategory.Other,
		};
	}

	public static KnowledgeEntryCategory KnowledgeCategoryToExplicit(KnowledgeCategory cat)
	{
		return cat switch
		{
			KnowledgeCategory.Instructions => KnowledgeEntryCategory.Instructions,
			KnowledgeCategory.Lore => KnowledgeEntryCategory.Lore,
			KnowledgeCategory.PawnStatus => KnowledgeEntryCategory.PawnStatus,
			KnowledgeCategory.History => KnowledgeEntryCategory.History,
			KnowledgeCategory.Other => KnowledgeEntryCategory.Other,
			_ => KnowledgeEntryCategory.None,
		};
	}

	public static string GetExplicitCategoryLabel(KnowledgeEntryCategory cat)
	{
		return cat switch
		{
			KnowledgeEntryCategory.None => "Auto-detect",
			KnowledgeEntryCategory.Instructions => "Instructions / rules",
			KnowledgeEntryCategory.Lore => "Lore / setting",
			KnowledgeEntryCategory.PawnStatus => "Colonist status",
			KnowledgeEntryCategory.History => "History",
			KnowledgeEntryCategory.Other => "Other",
			_ => "Unknown",
		};
	}

	public static string GetVisibilityText(CommonKnowledgeEntry entry)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (entry.targetPawnId == -1)
		{
			return (Translator.Translate("RimTalk_Knowledge_VisibilityGlobal"));
		}
		Pawn val = Find.Maps?.SelectMany((Map m) => m.mapPawns.FreeColonists).FirstOrDefault((Pawn p) => ((Thing)p).thingIDNumber == entry.targetPawnId);
		return ((val != null) ? TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_VisibilityExclusive", (((Entity)val).LabelShort)) : TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_VisibilityDeleted", (entry.targetPawnId)));
	}

	public static void DrawDetailField(Rect rect, string label, string value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		float num = 100f;
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.7f, 0.7f, 0.7f);
		Widgets.Label(new Rect(rect.x, rect.y, num, rect.height), EnsureColon(label));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		Widgets.Label(new Rect(rect.x + num, rect.y, rect.width - num, rect.height), value);
	}

	public static string EnsureColon(string label)
	{
		if (string.IsNullOrEmpty(label))
		{
			return ":";
		}
		if (!label.EndsWith(":") && !label.EndsWith(":"))
		{
			return label + ":";
		}
		return label;
	}

	public static void DrawColoredCheckbox(Rect rect, string label, ref bool value, Color color)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(new Rect(rect.x, rect.y + 2f, 3f, rect.height - 4f), color);
		Widgets.CheckboxLabeled(new Rect(rect.x + 8f, rect.y, rect.width - 8f, rect.height), label, ref value, false, (Texture2D)null, (Texture2D)null, false, false);
	}

	public static bool DrawCategoryButton(Rect rect, KnowledgeCategory category, bool isSelected, int count)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		string categoryLabel = GetCategoryLabel(category);
		string text = $"{categoryLabel} ({count})";
		if (isSelected)
		{
			Widgets.DrawHighlightSelected(rect);
		}
		else if (Mouse.IsOver(rect))
		{
			Widgets.DrawHighlight(rect);
		}
		return Widgets.ButtonText(rect, text, false, true, true, null);
	}

	public static void DrawAutoGenerateSettings(Rect rect, Action onGeneratePawnStatus, Action onGenerateEventRecord)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.1f, 0.1f, 0.1f, 0.3f));
		Rect val = GenUI.ContractedBy(rect, 5f);
		float y = val.y;
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		bool enablePawnStatusKnowledge = settings.enablePawnStatusKnowledge;
		Widgets.CheckboxLabeled(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_PawnStatus")), ref enablePawnStatusKnowledge, false, (Texture2D)null, (Texture2D)null, false, false);
		settings.enablePawnStatusKnowledge = enablePawnStatusKnowledge;
		y += 30f;
		if (Widgets.ButtonText(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_GenerateNow")), true, true, true, null))
		{
			onGeneratePawnStatus?.Invoke();
		}
		y += 30f;
		bool enableEventRecordKnowledge = settings.enableEventRecordKnowledge;
		Widgets.CheckboxLabeled(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_EventRecord")), ref enableEventRecordKnowledge, false, (Texture2D)null, (Texture2D)null, false, false);
		settings.enableEventRecordKnowledge = enableEventRecordKnowledge;
		y += 30f;
		if (Widgets.ButtonText(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_GenerateNow")), true, true, true, null))
		{
			onGenerateEventRecord?.Invoke();
		}
	}

	public static void ShowPawnSelectionMenu(Action<int> onSelected)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		list.Add(new FloatMenuOption((Translator.Translate("RimTalk_Knowledge_GlobalAll")), (Action)(() =>
		{
			onSelected(-1);
		}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		List<Pawn> list2 = Find.Maps?.SelectMany((Map m) => m.mapPawns.FreeColonists).ToList();
		if (list2 != null && list2.Count > 0)
		{
			foreach (Pawn item in list2.OrderBy((Pawn p) => ((Entity)p).LabelShort))
			{
				int pawnId = ((Thing)item).thingIDNumber;
				list.Add(new FloatMenuOption((TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_ExclusiveTo", (((Entity)item).LabelShort))), (Action)(() =>
				{
					onSelected(pawnId);
				}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
			}
		}
		Find.WindowStack.Add((Window)new FloatMenu(list));
	}

	static CommonKnowledgeUIHelpers()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
	}
}
