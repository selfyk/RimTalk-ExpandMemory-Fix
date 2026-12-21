using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.Memory.AI;
using RimTalk.Memory.API;
using RimTalk.MemoryPatch;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public static class SettingsUIDrawers
{
	private static Dictionary<string, List<(string name, string description, bool isPawnProperty)>> _cachedCategorizedSources = null;

	private static Vector2 _matchingSourcesScrollPosition = Vector2.zero;

	public static void DrawRimTalkStyleApiConfigs(Listing_Standard listing, RimTalkMemoryPatchSettings settings)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		if (settings.ApiConfigs == null)
		{
			settings.ApiConfigs = new List<global::RimTalk.Memory.AI.ApiConfig>();
		}
		if (settings.ApiConfigs.Count == 0)
		{
			settings.ApiConfigs.Add(new global::RimTalk.Memory.AI.ApiConfig
			{
				Provider = global::RimTalk.Memory.AI.AIProvider.Player2,
				IsEnabled = true
			});
		}
		Rect rect = ((Listing)listing).GetRect(24f, 1f);
		float num = 24f;
		Rect val = new Rect(rect.xMax - num, rect.y, num, num);
		rect.width -= num + 5f;
		Widgets.Label(rect, Translator.Translate("RimTalk_Settings_CloudApiConfigurations"));
		Text.Font = (GameFont)0;
		GUI.color = Color.gray;
		Rect rect2 = ((Listing)listing).GetRect(Text.LineHeight * 2f, 1f);
		rect2.width -= 35f;
		Widgets.Label(rect2, Translator.Translate("RimTalk_Settings_CloudApiConfigurationsDesc"));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		Color color = GUI.color;
		GUI.color = new Color(0.3f, 0.9f, 0.3f);
		if (Widgets.ButtonText(val, "+", true, true, true, null))
		{
			settings.ApiConfigs.Add(new global::RimTalk.Memory.AI.ApiConfig());
		}
		GUI.color = color;
		((Listing)listing).Gap(6f);
		Rect rect3 = ((Listing)listing).GetRect(20f, 1f);
		float x = rect3.x;
		float y = rect3.y;
		float height = rect3.height;
		float width = rect3.width;
		Widgets.Label(new Rect(x, y, 90f, height), Translator.Translate("RimTalk_Settings_ProviderHeader"));
		Widgets.Label(new Rect(x + 90f + 5f, y, 200f, height), Translator.Translate("RimTalk_Settings_ApiKeyHeader"));
		Widgets.Label(new Rect(x + width - 100f - 190f - 5f, y, 190f, height), Translator.Translate("RimTalk_Settings_ModelHeader"));
		Widgets.Label(new Rect(x + width - 100f + 5f, y, 100f, height), Translator.Translate("RimTalk_Settings_EnabledHeader"));
		((Listing)listing).Gap(3f);
		for (int i = 0; i < settings.ApiConfigs.Count; i++)
		{
			if (DrawApiConfigRow(listing, settings.ApiConfigs[i], i, settings.ApiConfigs))
			{
				settings.ApiConfigs.RemoveAt(i);
				i--;
			}
			((Listing)listing).Gap(2f);
		}
		Text.Font = (GameFont)1;
	}

	private static bool DrawApiConfigRow(Listing_Standard listing, global::RimTalk.Memory.AI.ApiConfig config, int index, List<global::RimTalk.Memory.AI.ApiConfig> configs)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		Text.Font = (GameFont)0;
		Rect rect = ((Listing)listing).GetRect(22f, 1f);
		float x = rect.x;
		float y = rect.y;
		float height = rect.height;
		float width = rect.width;
		float num = width - 90f - 190f - 100f - 15f;
		float num2 = x + 90f + 5f;
		Color color = GUI.color;
		if (!config.IsEnabled)
		{
			GUI.color = new Color(0.7f, 0.7f, 0.7f, 0.8f);
		}
		DrawProviderDropdown(x, y, height, 90f, config);
		if (config.Provider == global::RimTalk.Memory.AI.AIProvider.Player2)
		{
			GUI.color = Color.gray;
			Widgets.Label(new Rect(num2, y, num + 190f + 5f, height), "Player2 client manages connection automatically");
			GUI.color = color;
		}
		else if (config.Provider == global::RimTalk.Memory.AI.AIProvider.Custom)
		{
			float num3 = num * 0.4f - 2.5f;
			float width2 = num * 0.6f - 2.5f;
			DrawApiKeyInput(num2, y, height, num3, config);
			DrawBaseUrlInput(num2 + num3 + 5f, y, height, width2, config);
		}
		else
		{
			DrawApiKeyInput(num2, y, height, num, config);
		}
		if (config.Provider != global::RimTalk.Memory.AI.AIProvider.Player2)
		{
			DrawModelTextInput(num2 + num + 5f, y, height, 190f, config);
		}
		GUI.color = color;
		float num4 = 22f;
		float num5 = 2f;
		float num6 = x + width - num4;
		float num7 = num6 - num5 - num4 - num5 - num4;
		float num8 = x + width - 100f;
		float num9 = num7 - num8;
		float num10 = num8 + (num9 - 24f) / 2f;
		Rect val = new Rect(num10, y, 24f, height);
		Widgets.Checkbox(new Vector2(val.x, val.y), ref config.IsEnabled, 20f, false, false, (Texture2D)null, (Texture2D)null);
		if (Mouse.IsOver(val))
		{
			TooltipHandler.TipRegion(val, (Translator.Translate("RimTalk_Settings_EnableDisableTooltip")));
		}
		if (Widgets.ButtonText(new Rect(num7, y, num4, height), "▲", true, true, true, null) && index > 0)
		{
			List<global::RimTalk.Memory.AI.ApiConfig> list = configs;
			int index2 = index;
			int index3 = index - 1;
			global::RimTalk.Memory.AI.ApiConfig value = configs[index - 1];
			global::RimTalk.Memory.AI.ApiConfig value2 = configs[index];
			list[index2] = value;
			configs[index3] = value2;
		}
		if (Widgets.ButtonText(new Rect(num7 + num4 + num5, y, num4, height), "▼", true, true, true, null) && index < configs.Count - 1)
		{
			List<global::RimTalk.Memory.AI.ApiConfig> list = configs;
			int index3 = index;
			int index2 = index + 1;
			global::RimTalk.Memory.AI.ApiConfig value2 = configs[index + 1];
			global::RimTalk.Memory.AI.ApiConfig value = configs[index];
			list[index3] = value2;
			configs[index2] = value;
		}
		Rect val2 = new Rect(num6, y, num4, height);
		bool result = false;
		bool flag = configs.Count > 1;
		Color color2 = GUI.color;
		GUI.color = (Color)(flag ? new Color(1f, 0.4f, 0.4f) : Color.gray);
		if (Widgets.ButtonText(val2, "×", true, true, flag, null))
		{
			result = true;
		}
		GUI.color = color2;
		if (config.IsEnabled && !config.IsValid)
		{
			Rect rect2 = ((Listing)listing).GetRect(Text.LineHeight, 1f);
			GUI.color = new Color(1f, 0.45f, 0.35f);
			Widgets.Label(rect2, "  " + Translator.Translate("RimTalk_Settings_ApiConfigInvalid"));
			GUI.color = Color.white;
		}
		Text.Font = (GameFont)0;
		return result;
	}

	private static void DrawProviderDropdown(float x, float y, float height, float width, global::RimTalk.Memory.AI.ApiConfig config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		if (!Widgets.ButtonText(new Rect(x, y, width, height), config.Provider.ToString(), true, true, true, null))
		{
			return;
		}
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		foreach (global::RimTalk.Memory.AI.AIProvider value in Enum.GetValues(typeof(global::RimTalk.Memory.AI.AIProvider)))
		{
			global::RimTalk.Memory.AI.AIProvider captured = value;
			list.Add(new FloatMenuOption(captured.ToString(), (Action)(() =>
			{
				config.Provider = captured;
				config.CustomUrl = "";
				config.CustomModelName = "";
			}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		}
		Find.WindowStack.Add((Window)new FloatMenu(list));
	}

	private static void DrawApiKeyInput(float x, float y, float height, float width, global::RimTalk.Memory.AI.ApiConfig config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = new Rect(x, y, width, height);
		config.ApiKey = DrawTextFieldWithPlaceholder(rect, config.ApiKey, (Translator.Translate("RimTalk_Settings_PlaceholderApiKey")));
	}

	private static void DrawBaseUrlInput(float x, float y, float height, float width, global::RimTalk.Memory.AI.ApiConfig config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(x, y, width, height);
		config.CustomUrl = DrawTextFieldWithPlaceholder(val, config.CustomUrl, "https://...");
		if (Mouse.IsOver(val))
		{
			TooltipHandler.TipRegion(val, (Translator.Translate("RimTalk_Settings_BaseUrlTooltip")));
		}
	}

	private static void DrawModelTextInput(float x, float y, float height, float width, global::RimTalk.Memory.AI.ApiConfig config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = new Rect(x, y, width, height);
		config.CustomModelName = DrawTextFieldWithPlaceholder(rect, config.CustomModelName, (Translator.Translate("RimTalk_Settings_PlaceholderModelId")));
	}

	private static string DrawTextFieldWithPlaceholder(Rect rect, string text, string placeholder)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		string text2 = Widgets.TextField(rect, text ?? string.Empty);
		if (string.IsNullOrEmpty(text2))
		{
			TextAnchor anchor = Text.Anchor;
			Color color = GUI.color;
			Text.Anchor = (TextAnchor)3;
			GUI.color = new Color(0.6f, 0.6f, 0.6f, 0.7f);
			Widgets.Label(new Rect(rect.x + 5f, rect.y, rect.width - 5f, rect.height), placeholder);
			GUI.color = color;
			Text.Anchor = anchor;
		}
		return text2;
	}

	public static void DrawKnowledgeMatchingSourcesSettings(Listing_Standard listing, RimTalkMemoryPatchSettings settings)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		GUI.color = new Color(0.8f, 1f, 0.8f);
		listing.Label(Translator.Translate("RimTalk_Settings_KnowledgeMatchingSources"), -1f, (string)null);
		GUI.color = Color.white;
		GUI.color = Color.gray;
		listing.Label("  " + Translator.Translate("RimTalk_Settings_KnowledgeMatchingSourcesDesc"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)listing).Gap(12f);
		Rect rect = ((Listing)listing).GetRect(25f, 1f);
		if (Widgets.ButtonText(new Rect(rect.x, rect.y, 120f, 25f), (Translator.Translate("RimTalk_Settings_RefreshList")), true, true, true, null))
		{
			MustacheVariableHelper.ClearCache();
			_cachedCategorizedSources = null;
			Messages.Message((Translator.Translate("RimTalk_Settings_ListRefreshed")), MessageTypeDefOf.NeutralEvent, true);
		}
		Dictionary<string, List<(string name, string description, bool isPawnProperty)>> categorizedSources = GetCachedCategorizedSources();
		int num = categorizedSources.Sum((KeyValuePair<string, List<(string name, string description, bool isPawnProperty)>> c) => c.Value.Count);
		int num2 = categorizedSources.Sum((KeyValuePair<string, List<(string name, string description, bool isPawnProperty)>> c) => GenCollection.Count<(string, string, bool)>(c.Value, (Predicate<(string, string, bool)>)(((string name, string description, bool isPawnProperty) v) => v.isPawnProperty)));
		Rect val = new Rect(rect.x + 130f, rect.y, 250f, 25f);
		GUI.color = Color.gray;
		Widgets.Label(val, TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_VariableCount", (num), (num2)));
		GUI.color = Color.white;
		((Listing)listing).Gap(12f);
		if (settings.knowledgeMatchingSources == null || settings.knowledgeMatchingSources.Count == 0)
		{
			settings.knowledgeMatchingSources = new List<string> { "dialogue", "context" };
		}
		float num3 = 22f;
		float num4 = 26f;
		float num5 = 0f;
		foreach (KeyValuePair<string, List<(string, string, bool)>> item in categorizedSources)
		{
			num5 += num4;
			num5 += (float)item.Value.Count * num3 + 2f;
		}
		float num6 = Mathf.Min(num5 + 10f, 320f);
		Rect rect2 = ((Listing)listing).GetRect(num6, 1f);
		Widgets.DrawBoxSolid(rect2, new Color(0.12f, 0.12f, 0.12f, 0.5f));
		Rect val2 = GenUI.ContractedBy(rect2, 5f);
		Rect val3 = new Rect(0f, 0f, val2.width - 16f, num5);
		Widgets.BeginScrollView(val2, ref _matchingSourcesScrollPosition, val3, true);
		float num7 = 0f;
		float width = val3.width;
		foreach (KeyValuePair<string, List<(string, string, bool)>> item2 in categorizedSources)
		{
			Widgets.DrawBoxSolid(new Rect(0f, num7, width, num4 - 2f), new Color(0.2f, 0.25f, 0.3f, 0.8f));
			GUI.color = new Color(0.9f, 0.95f, 1f);
			Widgets.Label(new Rect(8f, num7 + 3f, width - 16f, 20f), $"{item2.Key} ({item2.Value.Count})");
			GUI.color = Color.white;
			num7 += num4;
			foreach (var item3 in item2.Value)
			{
				bool flag = settings.knowledgeMatchingSources.Contains(item3.Item1);
				bool flag2 = flag;
				Rect val4 = new Rect(0f, num7, width, num3 - 2f);
				if (flag)
				{
					Widgets.DrawBoxSolid(val4, new Color(0.2f, 0.4f, 0.2f, 0.3f));
				}
				if (Mouse.IsOver(val4))
				{
					Widgets.DrawHighlight(val4);
				}
				Widgets.Checkbox(new Vector2(8f, num7 + 1f), ref flag2, 24f, false, false, (Texture2D)null, (Texture2D)null);
				float num8 = 32f;
				if (item3.Item3)
				{
					Rect val5 = new Rect(num8, num7 + 2f, 45f, 18f);
					Widgets.DrawBoxSolid(val5, new Color(0.3f, 0.5f, 0.7f, 0.5f));
					GUI.color = new Color(0.7f, 0.9f, 1f);
					Text.Font = (GameFont)0;
					Widgets.Label(new Rect(val5.x + 3f, num7 + 3f, 40f, 16f), "Pawn");
					Text.Font = (GameFont)1;
					GUI.color = Color.white;
					num8 += 50f;
				}
				GUI.color = (flag ? new Color(0.5f, 1f, 0.5f) : new Color(0.9f, 0.9f, 0.7f));
				Widgets.Label(new Rect(num8, num7 + 1f, 140f, 20f), item3.Item1);
				GUI.color = Color.white;
				Text.Font = (GameFont)0;
				GUI.color = Color.gray;
				string text = ((item3.Item2.Length > 30) ? (item3.Item2.Substring(0, 27) + "...") : item3.Item2);
				Widgets.Label(new Rect(num8 + 145f, num7 + 2f, width - num8 - 150f, 18f), text);
				Text.Font = (GameFont)1;
				GUI.color = Color.white;
				string text2 = (item3.Item3 ? TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_PawnPropertyTooltip", (item3.Item1), (item3.Item2)) : TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_VariableTooltip", (item3.Item1), (item3.Item2)));
				TooltipHandler.TipRegion(val4, (text2));
				if (flag2 != flag)
				{
					if (flag2)
					{
						if (!settings.knowledgeMatchingSources.Contains(item3.Item1))
						{
							settings.knowledgeMatchingSources.Add(item3.Item1);
						}
					}
					else
					{
						settings.knowledgeMatchingSources.Remove(item3.Item1);
						if (settings.knowledgeMatchingSources.Count == 0)
						{
							settings.knowledgeMatchingSources.Add("dialogue");
							Messages.Message((Translator.Translate("RimTalk_Settings_AtLeastOneSource")), MessageTypeDefOf.RejectInput, true);
						}
					}
				}
				num7 += num3;
			}
			num7 += 2f;
		}
		Widgets.EndScrollView();
		((Listing)listing).Gap(12f);
		int num9 = GenCollection.Count<string>(settings.knowledgeMatchingSources, (Predicate<string>)((string s) => categorizedSources.Any((KeyValuePair<string, List<(string name, string description, bool isPawnProperty)>> c) => GenCollection.Any<(string, string, bool)>(c.Value, (Predicate<(string, string, bool)>)(((string name, string description, bool isPawnProperty) v) => v.name == s && v.isPawnProperty)))));
		int num10 = settings.knowledgeMatchingSources.Count - num9;
		GUI.color = new Color(0.7f, 0.9f, 1f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_SelectedCount", (settings.knowledgeMatchingSources.Count), (num9), (num10)), -1f, (string)null);
		string text3 = ((settings.knowledgeMatchingSources.Count <= 4) ? string.Join(", ", settings.knowledgeMatchingSources) : string.Format("{0}... (+{1})", string.Join(", ", settings.knowledgeMatchingSources.Take(3)), settings.knowledgeMatchingSources.Count - 3));
		GUI.color = Color.gray;
		listing.Label((TaggedString)("  " + text3), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)listing).Gap(12f);
		((Listing)listing).GapLine(12f);
	}

	private static Dictionary<string, List<(string name, string description, bool isPawnProperty)>> GetCachedCategorizedSources()
	{
		if (_cachedCategorizedSources == null)
		{
			_cachedCategorizedSources = MustacheVariableHelper.GetCategorizedMatchingSources();
		}
		return _cachedCategorizedSources;
	}

	public static void DrawKnowledgeChainingSettings(Listing_Standard listing, RimTalkMemoryPatchSettings settings)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_EnableKnowledgeChaining")), ref settings.enableKnowledgeChaining, (string)null, 0f, 1f);
		if (settings.enableKnowledgeChaining)
		{
			GUI.color = new Color(1f, 0.8f, 0.5f);
			listing.Label("  " + Translator.Translate("RimTalk_Settings_KnowledgeChainingDesc"), -1f, (string)null);
			GUI.color = Color.white;
			((Listing)listing).Gap(12f);
			listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_MaxChainingRoundsLabel", (settings.maxChainingRounds)), -1f, (string)null);
			settings.maxChainingRounds = (int)listing.Slider((float)settings.maxChainingRounds, 1f, 5f);
		}
		((Listing)listing).Gap(12f);
	}

	public static void DrawPromptNormalizationSettings(Listing_Standard listing, RimTalkMemoryPatchSettings settings)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = ((Listing)listing).GetRect(300f, 1f);
		Widgets.DrawBoxSolid(rect, new Color(0.15f, 0.15f, 0.15f, 0.5f));
		Listing_Standard val = new Listing_Standard();
		((Listing)val).Begin(GenUI.ContractedBy(rect, 10f));
		Text.Font = (GameFont)1;
		GUI.color = new Color(1f, 0.9f, 0.7f);
		val.Label(Translator.Translate("RimTalk_Settings_ReplacementRulesList"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)val).Gap(5f);
		if (settings.normalizationRules == null)
		{
			settings.normalizationRules = new List<RimTalkMemoryPatchSettings.ReplacementRule>();
		}
		for (int i = 0; i < settings.normalizationRules.Count; i++)
		{
			RimTalkMemoryPatchSettings.ReplacementRule replacementRule = settings.normalizationRules[i];
			Rect rect2 = ((Listing)val).GetRect(30f, 1f);
			Rect val2 = new Rect(rect2.x, rect2.y, 24f, 24f);
			Widgets.Checkbox(val2.position, ref replacementRule.isEnabled, 24f, false, false, (Texture2D)null, (Texture2D)null);
			Rect val3 = new Rect(rect2.x + 30f, rect2.y, 200f, 25f);
			replacementRule.pattern = Widgets.TextField(val3, replacementRule.pattern ?? "");
			Widgets.Label(new Rect(rect2.x + 235f, rect2.y, 30f, 25f), " → ");
			Rect val4 = new Rect(rect2.x + 270f, rect2.y, 150f, 25f);
			replacementRule.replacement = Widgets.TextField(val4, replacementRule.replacement ?? "");
			Rect val5 = new Rect(rect2.x + 430f, rect2.y, 30f, 25f);
			GUI.color = new Color(1f, 0.3f, 0.3f);
			if (Widgets.ButtonText(val5, "×", true, true, true, null))
			{
				settings.normalizationRules.RemoveAt(i);
				i--;
			}
			GUI.color = Color.white;
			((Listing)val).Gap(3f);
		}
		if (Widgets.ButtonText(((Listing)val).GetRect(30f, 1f), (Translator.Translate("RimTalk_Settings_AddNewRule")), true, true, true, null))
		{
			settings.normalizationRules.Add(new RimTalkMemoryPatchSettings.ReplacementRule("", ""));
		}
		((Listing)val).Gap(5f);
		int num = GenCollection.Count<RimTalkMemoryPatchSettings.ReplacementRule>(settings.normalizationRules, (Predicate<RimTalkMemoryPatchSettings.ReplacementRule>)((RimTalkMemoryPatchSettings.ReplacementRule r) => r.isEnabled));
		GUI.color = Color.gray;
		val.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_EnabledRulesCount", (num), (settings.normalizationRules.Count)), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)val).Gap(3f);
		GUI.color = new Color(0.7f, 0.9f, 1f);
		val.Label(Translator.Translate("RimTalk_Settings_RuleExample"), -1f, (string)null);
		val.Label("   " + Translator.Translate("RimTalk_Settings_RegexSupport"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)val).End();
	}

	public static void DrawSiliconFlowSettings(Listing_Standard listing, RimTalkMemoryPatchSettings settings)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_EnableVectorEnhancement")), ref settings.enableVectorEnhancement, (string)null, 0f, 1f);
		if (settings.enableVectorEnhancement)
		{
			GUI.color = new Color(0.8f, 1f, 0.8f);
			listing.Label("  " + Translator.Translate("RimTalk_Settings_VectorEnhancementDesc"), -1f, (string)null);
			GUI.color = Color.white;
			((Listing)listing).Gap(12f);
			listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_SimilarityThresholdLabel", (settings.vectorSimilarityThreshold.ToString("F2"))), -1f, (string)null);
			settings.vectorSimilarityThreshold = listing.Slider(settings.vectorSimilarityThreshold, 0.5f, 1f);
			listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_MaxVectorResultsLabel", (settings.maxVectorResults)), -1f, (string)null);
			settings.maxVectorResults = (int)listing.Slider((float)settings.maxVectorResults, 1f, 15f);
			((Listing)listing).Gap(12f);
			GUI.color = new Color(1f, 0.9f, 0.7f);
			listing.Label(Translator.Translate("RimTalk_Settings_CloudEmbeddingConfig"), -1f, (string)null);
			GUI.color = Color.white;
			listing.Label(Translator.Translate("RimTalk_Settings_EmbeddingAPIKey") + ":", -1f, (string)null);
			settings.embeddingApiKey = listing.TextEntry(settings.embeddingApiKey, 1);
			listing.Label(Translator.Translate("RimTalk_Settings_EmbeddingAPIURL") + ":", -1f, (string)null);
			settings.embeddingApiUrl = listing.TextEntry(settings.embeddingApiUrl, 1);
			listing.Label(Translator.Translate("RimTalk_Settings_EmbeddingModel") + ":", -1f, (string)null);
			settings.embeddingModel = listing.TextEntry(settings.embeddingModel, 1);
			GUI.color = Color.gray;
			listing.Label(Translator.Translate("RimTalk_Settings_EmbeddingAPIKeyTip"), -1f, (string)null);
			GUI.color = Color.white;
		}
		((Listing)listing).Gap(12f);
	}

	static SettingsUIDrawers()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
