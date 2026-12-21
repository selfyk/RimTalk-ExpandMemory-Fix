using System;
using System.Collections.Generic;
using RimTalk.Memory;
using RimTalk.Memory.AI;
using RimTalk.Memory.Debug;
using RimTalk.Memory.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.MemoryPatch;

public class RimTalkMemoryPatchSettings : ModSettings
{
	public class ReplacementRule : IExposable
	{
		public string pattern = "";

		public string replacement = "";

		public bool isEnabled = true;

		public ReplacementRule()
		{
		}

		public ReplacementRule(string pattern, string replacement, bool isEnabled = true)
		{
			this.pattern = pattern;
			this.replacement = replacement;
			this.isEnabled = isEnabled;
		}

		public void ExposeData()
		{
			Scribe_Values.Look<string>(ref pattern, "pattern", "", false);
			Scribe_Values.Look<string>(ref replacement, "replacement", "", false);
			Scribe_Values.Look<bool>(ref isEnabled, "isEnabled", true, false);
		}
	}

	private class AdvancedSettingsWindow : Window
	{
		private readonly RimTalkMemoryPatchSettings settings;

		private Vector2 scrollPos;

		public override Vector2 InitialSize
		{
			get
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				return new Vector2(900f, 760f);
			}
		}

		public AdvancedSettingsWindow(RimTalkMemoryPatchSettings settings)
			: base((IWindowDrawing)null)
		{
			this.settings = settings;
			base.doCloseX = true;
			base.doCloseButton = true;
			base.absorbInputAroundWindow = true;
			base.closeOnClickedOutside = false;
		}

		public override void DoWindowContents(Rect inRect)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected Obj, but got Unknown
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			Listing_Standard listing = new Listing_Standard();
			Rect val = new Rect(0f, 0f, inRect.width - 20f, 2200f);
			Widgets.BeginScrollView(inRect, ref scrollPos, val, true);
			((Listing)listing).Begin(val);
			Text.Font = (GameFont)2;
			listing.Label(Translator.Translate("RimTalk_Settings_AdvancedSettingsTitle"), -1f, (string)null);
			Text.Font = (GameFont)1;
			GUI.color = Color.gray;
			listing.Label(Translator.Translate("RimTalk_Settings_AdvancedSettingsDesc"), -1f, (string)null);
			GUI.color = Color.white;
			((Listing)listing).GapLine(12f);
			settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_DynamicInjectionSection")), ref expandDynamicInjection, () =>
			{
				settings.DrawDynamicInjectionSettings(listing);
			});
			settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_MemoryCapacitySection")), ref expandMemoryCapacity, () =>
			{
				settings.DrawMemoryCapacitySettings(listing);
			});
			settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_MemoryDecaySection")), ref expandDecayRates, () =>
			{
				settings.DrawDecaySettings(listing);
			});
			settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_SummarizationSection")), ref expandSummarization, () =>
			{
				settings.DrawSummarizationSettings(listing);
			});
			if (settings.useAISummarization)
			{
				settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_AIConfigSection")), ref expandAIConfig, () =>
				{
					settings.DrawAIConfigSettings(listing);
				});
			}
			settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_MemoryTypesSection")), ref expandMemoryTypes, () =>
			{
				settings.DrawMemoryTypesSettings(listing);
			});
			settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_VectorEnhancementSection")), ref expandVectorEnhancement, () =>
			{
				settings.DrawVectorEnhancementSettings(listing);
			});
			settings.DrawCollapsibleSection(listing, (Translator.Translate("RimTalk_Settings_ExperimentalSection")), ref expandExperimentalFeatures, () =>
			{
				settings.DrawExperimentalFeaturesSettings(listing);
			});
			((Listing)listing).End();
			Widgets.EndScrollView();
		}
	}

	private class PromptNormalizationWindow : Window
	{
		private readonly RimTalkMemoryPatchSettings settings;

		private Vector2 scrollPos;

		public override Vector2 InitialSize
		{
			get
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				return new Vector2(750f, 520f);
			}
		}

		public PromptNormalizationWindow(RimTalkMemoryPatchSettings settings)
			: base((IWindowDrawing)null)
		{
			this.settings = settings;
			base.doCloseX = true;
			base.doCloseButton = true;
			base.absorbInputAroundWindow = true;
			base.closeOnClickedOutside = false;
		}

		public override void DoWindowContents(Rect inRect)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			Listing_Standard val = new Listing_Standard();
			Rect val2 = new Rect(0f, 0f, inRect.width - 20f, 420f);
			Widgets.BeginScrollView(inRect, ref scrollPos, val2, true);
			((Listing)val).Begin(val2);
			Text.Font = (GameFont)2;
			val.Label(Translator.Translate("RimTalk_Settings_PromptReplacementTitle"), -1f, (string)null);
			Text.Font = (GameFont)1;
			GUI.color = Color.gray;
			val.Label(Translator.Translate("RimTalk_Settings_PromptReplacementDesc"), -1f, (string)null);
			GUI.color = Color.white;
			((Listing)val).Gap(6f);
			settings.DrawPromptNormalizationSettings(val);
			((Listing)val).End();
			Widgets.EndScrollView();
			PromptNormalizer.UpdateRules(settings.normalizationRules);
		}
	}

	public List<ReplacementRule> normalizationRules = new List<ReplacementRule>();

	public int maxActiveMemories = 6;

	public int maxSituationalMemories = 20;

	public int maxEventLogMemories = 50;

	public bool IsPlayerDialogueInject = true;

	public bool IsRoundMemoryActive = true;

	public int maxABMInjectionRounds = 3;

	public float ScmDecayRate = 0.05f;

	public const float DefaultScmDecayRate = 0.05f;

	public float ElsDecayRate = 0.00384f;

	public const float DefaultElsDecayRate = 0.00384f;

	public float ClpaDecayRate = 0.00128f;

	public const float DefaultClpaDecayRate = 0.00128f;

	public int AbmLifespanHours = 24;

	public bool EnableDailySummarization = true;

	public int summarizationHour;

	public bool useAISummarization = true;

	public int maxSummaryLength = 80;

	public bool EnableAutoArchive = true;

	public int ArchiveIntervalDays = 15;

	public int maxArchiveMemories = 50;

	public bool EnableAILog;

	public bool UseRimTalkAIConfig = true;

	public List<global::RimTalk.Memory.AI.ApiConfig> ApiConfigs = new List<global::RimTalk.Memory.AI.ApiConfig>();

	public string SummarizePrompt = "Memory summary for the colonist {0}.\n\nTheir memories, oldest first:\n{1}\n\nSum these up as one short note in plain English, past tense.\nKeep who, where and what happened, and anything that hurt, angered or pleased them; keep names as they are.\nMerge repeated chores into one mention and say how often.\nNo more than 45 words.\nReply with the note only: no heading, no list, no quotes.";

	public const string DefaultSummarizePrompt = "Memory summary for the colonist {0}.\n\nTheir memories, oldest first:\n{1}\n\nSum these up as one short note in plain English, past tense.\nKeep who, where and what happened, and anything that hurt, angered or pleased them; keep names as they are.\nMerge repeated chores into one mention and say how often.\nNo more than 45 words.\nReply with the note only: no heading, no list, no quotes.";

	public string ArchivePrompt = "Long-term memory archive for the colonist {0}.\n\nTheir day summaries, oldest first:\n{1}\n\nBoil these down into one short note in plain English, past tense.\nKeep what defines this person and the milestones: deaths, fights, bonds, grudges, big changes.\nMerge similar days and bring out the long trend.\nNo more than 35 words.\nReply with the note only: no heading, no list, no quotes.";

	public const string DefaultArchivePrompt = "Long-term memory archive for the colonist {0}.\n\nTheir day summaries, oldest first:\n{1}\n\nBoil these down into one short note in plain English, past tense.\nKeep what defines this person and the milestones: deaths, fights, bonds, grudges, big changes.\nMerge similar days and bring out the long trend.\nNo more than 35 words.\nReply with the note only: no heading, no list, no quotes.";

	public int SummaryMaxTokens = 8000;

	public bool enableMemoryUI = true;

	public bool EnableActionMemory = true;

	public bool EnableCombatMemory = true;

	public bool enableConversationMemory = true;

	public bool enablePawnStatusKnowledge;

	public bool enableEventRecordKnowledge;

	public bool enableConversationCache = true;

	public int conversationCacheSize = 200;

	public int conversationCacheExpireDays = 14;

	public bool enablePromptCache = true;

	public int promptCacheSize = 100;

	public int promptCacheExpireMinutes = 60;

	public bool useDynamicInjection = true;

	public int maxInjectedMemories = 10;

	public int maxInjectedKnowledge = 5;

	public float weightTimeDecay = 0.3f;

	public float weightImportance = 0.3f;

	public float weightKeywordMatch = 0.4f;

	public float memoryScoreThreshold = 0.15f;

	public float knowledgeScoreThreshold = 0.1f;

	public bool enableAdaptiveThreshold;

	public bool autoApplyAdaptiveThreshold;

	public bool enableProactiveRecall;

	public float recallTriggerChance = 0.15f;

	public bool enableVectorEnhancement;

	public float vectorSimilarityThreshold = 0.75f;

	public int maxVectorResults = 5;

	public string embeddingApiKey = "";

	public string embeddingApiUrl = "https://api.siliconflow.cn/v1/embeddings";

	public string embeddingModel = "BAAI/bge-m3";

	public bool enableKnowledgeChaining;

	public int maxChainingRounds = 2;

	public List<string> knowledgeMatchingSources = new List<string> { "prompt", "fullname", "role", "age", "gender", "backstory", "traits", "skills", "relations" };

	private static bool expandDynamicInjection = true;

	private static bool expandMemoryCapacity = false;

	private static bool expandDecayRates = false;

	private static bool expandSummarization = false;

	private static bool expandAIConfig = true;

	private static bool expandMemoryTypes = false;

	private static bool expandVectorEnhancement = true;

	private static bool expandExperimentalFeatures = true;

	private static Vector2 scrollPosition = Vector2.zero;

	public override void ExposeData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Invalid comparison between Unknown and I4
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Invalid comparison between Unknown and I4
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Invalid comparison between Unknown and I4
		((ModSettings)this).ExposeData();
		Scribe_Collections.Look<ReplacementRule>(ref normalizationRules, "normalizationRules", (LookMode)2, Array.Empty<object>());
		if ((int)Scribe.mode == 4 && normalizationRules == null)
		{
			normalizationRules = new List<ReplacementRule>();
		}
		int num = 6;
		Scribe_Values.Look<int>(ref num, "fourLayer_maxActiveMemories", 6, false);
		Scribe_Values.Look<int>(ref maxSituationalMemories, "fourLayer_maxSituationalMemories", 20, false);
		Scribe_Values.Look<int>(ref maxEventLogMemories, "fourLayer_maxEventLogMemories", 50, false);
		Scribe_Values.Look<int>(ref maxABMInjectionRounds, "fourLayer_maxABMInjectionRounds", 0, false);
		Scribe_Values.Look<bool>(ref IsPlayerDialogueInject, "fourLayer_isPlayerDialogueInject", true, false);
		Scribe_Values.Look<bool>(ref IsRoundMemoryActive, "fourLayer_IsRoundMemoryActive", true, false);
		Scribe_Values.Look<float>(ref ScmDecayRate, "fourLayer_scmDecayRate", 0.05f, false);
		Scribe_Values.Look<float>(ref ElsDecayRate, "fourLayer_elsDecayRate", 0.00384f, false);
		Scribe_Values.Look<float>(ref ClpaDecayRate, "fourLayer_clpaDecayRate", 0.00128f, false);
		Scribe_Values.Look<int>(ref AbmLifespanHours, "fourLayer_abmLifespanHours", 24, false);
		Scribe_Values.Look<bool>(ref EnableDailySummarization, "fourLayer_enableDailySummarization", true, false);
		Scribe_Values.Look<int>(ref summarizationHour, "fourLayer_summarizationHour", 0, false);
		Scribe_Values.Look<bool>(ref useAISummarization, "fourLayer_useAISummarization", true, false);
		Scribe_Values.Look<int>(ref maxSummaryLength, "fourLayer_maxSummaryLength", 80, false);
		Scribe_Values.Look<bool>(ref EnableAutoArchive, "fourLayer_enableAutoArchive", true, false);
		Scribe_Values.Look<int>(ref ArchiveIntervalDays, "fourLayer_archiveIntervalDays", 15, false);
		Scribe_Values.Look<int>(ref maxArchiveMemories, "fourLayer_maxArchiveMemories", 50, false);
		Scribe_Values.Look<bool>(ref EnableAILog, "EnableAILog", false, false);
		Scribe_Values.Look<bool>(ref UseRimTalkAIConfig, "UseRimTalkConfig", true, false);
		Scribe_Collections.Look<global::RimTalk.Memory.AI.ApiConfig>(ref ApiConfigs, "ApiConfigs", (LookMode)2, Array.Empty<object>());
		if ((int)Scribe.mode == 4 && ApiConfigs == null)
		{
			ApiConfigs = new List<global::RimTalk.Memory.AI.ApiConfig>();
		}
		Scribe_Values.Look<string>(ref SummarizePrompt, "ai_dailySummaryPrompt", "", false);
		Scribe_Values.Look<string>(ref ArchivePrompt, "ai_deepArchivePrompt", "", false);
		Scribe_Values.Look<int>(ref SummaryMaxTokens, "ai_summaryMaxTokens", 8000, false);
		Scribe_Values.Look<bool>(ref enableMemoryUI, "memoryPatch_enableMemoryUI", true, false);
		Scribe_Values.Look<bool>(ref EnableActionMemory, "memoryPatch_enableActionMemory", true, false);
		Scribe_Values.Look<bool>(ref EnableCombatMemory, "EnableCombatMemory", true, false);
		Scribe_Values.Look<bool>(ref enableConversationMemory, "memoryPatch_enableConversationMemory", true, false);
		Scribe_Values.Look<bool>(ref enablePawnStatusKnowledge, "pawnStatus_enablePawnStatusKnowledge", false, false);
		Scribe_Values.Look<bool>(ref enableEventRecordKnowledge, "eventRecord_enableEventRecordKnowledge", false, false);
		Scribe_Values.Look<bool>(ref enableConversationCache, "cache_enableConversationCache", true, false);
		Scribe_Values.Look<int>(ref conversationCacheSize, "cache_conversationCacheSize", 200, false);
		Scribe_Values.Look<int>(ref conversationCacheExpireDays, "cache_conversationCacheExpireDays", 14, false);
		Scribe_Values.Look<bool>(ref enablePromptCache, "cache_enablePromptCache", true, false);
		Scribe_Values.Look<int>(ref promptCacheSize, "cache_promptCacheSize", 100, false);
		Scribe_Values.Look<int>(ref promptCacheExpireMinutes, "cache_promptCacheExpireMinutes", 60, false);
		Scribe_Values.Look<bool>(ref useDynamicInjection, "dynamic_useDynamicInjection", true, false);
		Scribe_Values.Look<int>(ref maxInjectedMemories, "dynamic_maxInjectedMemories", 10, false);
		Scribe_Values.Look<int>(ref maxInjectedKnowledge, "dynamic_maxInjectedKnowledge", 5, false);
		Scribe_Values.Look<float>(ref weightTimeDecay, "dynamic_weightTimeDecay", 0.3f, false);
		Scribe_Values.Look<float>(ref weightImportance, "dynamic_weightImportance", 0.3f, false);
		Scribe_Values.Look<float>(ref weightKeywordMatch, "dynamic_weightKeywordMatch", 0.4f, false);
		Scribe_Values.Look<float>(ref memoryScoreThreshold, "dynamic_memoryScoreThreshold", 0.15f, false);
		Scribe_Values.Look<float>(ref knowledgeScoreThreshold, "dynamic_knowledgeScoreThreshold", 0.1f, false);
		Scribe_Values.Look<bool>(ref enableAdaptiveThreshold, "adaptive_enableAdaptiveThreshold", false, false);
		Scribe_Values.Look<bool>(ref autoApplyAdaptiveThreshold, "adaptive_autoApplyAdaptiveThreshold", false, false);
		Scribe_Values.Look<bool>(ref enableProactiveRecall, "recall_enableProactiveRecall", false, false);
		Scribe_Values.Look<float>(ref recallTriggerChance, "recall_triggerChance", 0.15f, false);
		Scribe_Values.Look<bool>(ref enableVectorEnhancement, "vector_enableVectorEnhancement", false, false);
		Scribe_Values.Look<float>(ref vectorSimilarityThreshold, "vector_vectorSimilarityThreshold", 0.75f, false);
		Scribe_Values.Look<int>(ref maxVectorResults, "vector_maxVectorResults", 5, false);
		Scribe_Values.Look<string>(ref embeddingApiKey, "vector_embeddingApiKey", "", false);
		Scribe_Values.Look<string>(ref embeddingApiUrl, "vector_embeddingApiUrl", "https://api.siliconflow.cn/v1/embeddings", false);
		Scribe_Values.Look<string>(ref embeddingModel, "vector_embeddingModel", "BAAI/bge-m3", false);
		Scribe_Values.Look<bool>(ref enableKnowledgeChaining, "knowledge_enableKnowledgeChaining", false, false);
		Scribe_Values.Look<int>(ref maxChainingRounds, "knowledge_maxChainingRounds", 2, false);
		Scribe_Collections.Look<string>(ref knowledgeMatchingSources, "knowledgeMatchingSources", (LookMode)1, Array.Empty<object>());
		if ((int)Scribe.mode == 4 && (knowledgeMatchingSources == null || knowledgeMatchingSources.Count == 0))
		{
			knowledgeMatchingSources = new List<string> { "prompt", "fullname", "role", "age", "gender", "backstory", "traits", "skills", "relations" };
		}
		if ((int)Scribe.mode == 4 && knowledgeMatchingSources != null)
		{
			int num2 = knowledgeMatchingSources.RemoveAll((string s) => s == "knowledge" || s.StartsWith("knowledge.", StringComparison.OrdinalIgnoreCase));
			if (num2 > 0)
			{
				Log.Message($"[MemoryPatch] Removed {num2} 'knowledge' entries from matching sources to prevent self-referencing.");
			}
		}
	}

	public void DoSettingsWindowContents(Rect inRect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Listing_Standard val = new Listing_Standard();
		Rect val2 = new Rect(0f, 0f, inRect.width - 20f, 1400f);
		Widgets.BeginScrollView(inRect, ref scrollPosition, val2, true);
		((Listing)val).Begin(val2);
		DrawPresetConfiguration(val);
		((Listing)val).Gap(12f);
		DrawQuickActionButtons(val);
		((Listing)val).GapLine(12f);
		Text.Font = (GameFont)2;
		val.Label(Translator.Translate("RimTalk_Settings_APIConfigTitle"), -1f, (string)null);
		Text.Font = (GameFont)1;
		DrawAIConfigSettings(val);
		((Listing)val).GapLine(12f);
		if (Widgets.ButtonText(((Listing)val).GetRect(40f, 1f), (Translator.Translate("RimTalk_Settings_AdvancedSettings")), true, true, true, null))
		{
			Find.WindowStack.Add((Window)(object)new AdvancedSettingsWindow(this));
		}
		((Listing)val).End();
		Widgets.EndScrollView();
	}

	private void DrawPresetConfiguration(Listing_Standard listing)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		Text.Font = (GameFont)2;
		listing.Label(Translator.Translate("RimTalk_Settings_PresetConfig"), -1f, (string)null);
		Text.Font = (GameFont)1;
		GUI.color = Color.gray;
		listing.Label(Translator.Translate("RimTalk_Settings_PresetConfigDesc"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)listing).Gap(6f);
		Rect rect = ((Listing)listing).GetRect(95f, 1f);
		float num = 10f;
		float num2 = (rect.width - num * 2f) / 3f;
		float height = rect.height;
		DrawPresetCard(new Rect(rect.x, rect.y, num2, height), (Translator.Translate("RimTalk_Settings_PresetLight")), 3, 2, 250);
		DrawPresetCard(new Rect(rect.x + num2 + num, rect.y, num2, height), (Translator.Translate("RimTalk_Settings_PresetBalanced")), 6, 4, 520);
		DrawPresetCard(new Rect(rect.x + 2f * (num2 + num), rect.y, num2, height), (Translator.Translate("RimTalk_Settings_PresetEnhanced")), 10, 6, 850);
		((Listing)listing).GapLine(12f);
	}

	private void DrawPresetCard(Rect rect, string title, int memoryCount, int knowledgeCount, int tokenEstimate)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.18f, 0.18f, 0.18f, 0.6f));
		Widgets.DrawHighlightIfMouseover(rect);
		Text.Anchor = (TextAnchor)4;
		GUI.color = new Color(0.8f, 0.9f, 1f);
		Widgets.Label(rect, TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_PresetCardContent", (title), (memoryCount), (knowledgeCount), (tokenEstimate)));
		GUI.color = Color.white;
		Text.Anchor = (TextAnchor)0;
		TooltipHandler.TipRegion(rect, (TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_PresetCardTooltip", (memoryCount), (knowledgeCount), (tokenEstimate))));
		if (Widgets.ButtonInvisible(rect, true))
		{
			useDynamicInjection = true;
			maxInjectedMemories = memoryCount;
			maxInjectedKnowledge = knowledgeCount;
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_PresetApplied", (title), (memoryCount), (knowledgeCount))), MessageTypeDefOf.PositiveEvent, true);
		}
	}

	private void DrawQuickActionButtons(Listing_Standard listing)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		Text.Font = (GameFont)2;
		listing.Label(Translator.Translate("RimTalk_Settings_FeatureEntries"), -1f, (string)null);
		Text.Font = (GameFont)1;
		((Listing)listing).Gap(4f);
		Rect rect = ((Listing)listing).GetRect(60f, 1f);
		float num = 10f;
		float num2 = (rect.width - num * 2f) / 3f;
		float height = rect.height;
		DrawActionButton(new Rect(rect.x, rect.y, num2, height), (Translator.Translate("RimTalk_Settings_KnowledgeLibrary")), (Translator.Translate("RimTalk_Settings_KnowledgeLibraryTip")), () =>
		{
			OpenCommonKnowledgeDialog();
		});
		DrawActionButton(new Rect(rect.x + num2 + num, rect.y, num2, height), (Translator.Translate("RimTalk_Settings_PromptReplacement")), (Translator.Translate("RimTalk_Settings_PromptReplacementTip")), () =>
		{
			Find.WindowStack.Add((Window)(object)new PromptNormalizationWindow(this));
		});
		DrawActionButton(new Rect(rect.x + 2f * (num2 + num), rect.y, num2, height), (Translator.Translate("RimTalk_Settings_InjectionPreviewer")), (Translator.Translate("RimTalk_Settings_InjectionPreviewerTip")), () =>
		{
			Find.WindowStack.Add((Window)(object)new Dialog_InjectionPreview());
		});
	}

	private void DrawActionButton(Rect rect, string label, string tip, Action onClick)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (Widgets.ButtonText(rect, label, true, true, true, null))
		{
			onClick?.Invoke();
		}
		TooltipHandler.TipRegion(rect, (tip));
	}

	private void DrawCollapsibleSection(Listing_Standard listing, string title, ref bool expanded, Action drawContent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = ((Listing)listing).GetRect(30f, 1f);
		Widgets.DrawBoxSolid(rect, new Color(0.2f, 0.2f, 0.2f, 0.5f));
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(rect.x + 30f, rect.y + 3f, rect.width - 30f, rect.height), title);
		Text.Font = (GameFont)1;
		if (Widgets.ButtonImage(new Rect(rect.x + 5f, rect.y + 7f, 20f, 20f), expanded ? TexButton.Collapse : TexButton.Reveal, true, (string)null))
		{
			expanded = !expanded;
		}
		((Listing)listing).Gap(3f);
		if (expanded)
		{
			((Listing)listing).Gap(3f);
			drawContent?.Invoke();
			((Listing)listing).Gap(6f);
		}
		((Listing)listing).GapLine(12f);
	}

	private void DrawDynamicInjectionSettings(Listing_Standard listing)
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
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_EnableDynamicInjection")), ref useDynamicInjection, (string)null, 0f, 1f);
		if (!useDynamicInjection)
		{
			return;
		}
		GUI.color = new Color(0.8f, 1f, 0.8f);
		listing.Label("  " + Translator.Translate("RimTalk_Settings_DynamicInjectionDesc"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)listing).Gap(12f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_MaxABMInjectionRoundsLabel", (maxABMInjectionRounds)), -1f, (string)null);
		maxABMInjectionRounds = (int)listing.Slider((float)maxABMInjectionRounds, 1f, 10f);
		GUI.color = Color.gray;
		listing.Label("  " + Translator.Translate("RimTalk_Settings_MaxABMInjectionRoundsDesc"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)listing).Gap(12f);
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_IsPlayerDialogueInject")), ref IsPlayerDialogueInject, (string)null, 0f, 1f);
		GUI.color = Color.gray;
		listing.Label("  " + Translator.Translate("RimTalk_Settings_IsPlayerDialogueInjectDesc"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)listing).Gap(12f);
		bool isRoundMemoryActive = IsRoundMemoryActive;
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_IsRoundMemoryActive")), ref IsRoundMemoryActive, (string)null, 0f, 1f);
		GUI.color = Color.gray;
		listing.Label("  " + Translator.Translate("RimTalk_Settings_IsRoundMemoryActiveDesc"), -1f, (string)null);
		GUI.color = Color.white;
		if (isRoundMemoryActive != IsRoundMemoryActive)
		{
			if (IsRoundMemoryActive)
			{
				maxABMInjectionRounds = 3;
			}
			else
			{
				maxABMInjectionRounds = 0;
			}
		}
		((Listing)listing).Gap(12f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_MaxInjectedMemoriesLabel", (maxInjectedMemories)), -1f, (string)null);
		maxInjectedMemories = (int)listing.Slider((float)maxInjectedMemories, 1f, 20f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_MaxInjectedKnowledgeLabel", (maxInjectedKnowledge)), -1f, (string)null);
		Rect rect = ((Listing)listing).GetRect(28f, 1f);
		Rect val = new Rect(rect.x, rect.y, rect.width - 70f, 28f);
		Rect val2 = new Rect(rect.xMax - 60f, rect.y, 60f, 24f);
		maxInjectedKnowledge = (int)Widgets.HorizontalSlider(val, (float)maxInjectedKnowledge, 0f, 100f, true, (string)null, (string)null, (string)null, -1f);
		string text = maxInjectedKnowledge.ToString();
		text = Widgets.TextField(val2, text);
		if (int.TryParse(text, out var result))
		{
			maxInjectedKnowledge = Mathf.Clamp(result, 0, 100);
		}
		((Listing)listing).Gap(12f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_MemoryScoreThresholdLabel", (memoryScoreThreshold.ToString("P0"))), -1f, (string)null);
		memoryScoreThreshold = listing.Slider(memoryScoreThreshold, 0f, 1f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_KnowledgeScoreThresholdLabel", (knowledgeScoreThreshold.ToString("P0"))), -1f, (string)null);
		knowledgeScoreThreshold = listing.Slider(knowledgeScoreThreshold, 0f, 1f);
	}

	private void DrawMemoryCapacitySettings(Listing_Standard listing)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_SCMCapacityLabel", (maxSituationalMemories)), -1f, (string)null);
		maxSituationalMemories = (int)listing.Slider((float)maxSituationalMemories, 10f, 50f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_ELSCapacityLabel", (maxEventLogMemories)), -1f, (string)null);
		maxEventLogMemories = (int)listing.Slider((float)maxEventLogMemories, 20f, 100f);
	}

	private void DrawDecaySettings(Listing_Standard listing)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_SCMDecayLabel", (ScmDecayRate.ToString("P1"))), -1f, (string)null);
		ScmDecayRate = listing.Slider(ScmDecayRate, 0.01f, 0.1f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_ELSDecayLabel", (ElsDecayRate.ToString("P1"))), -1f, (string)null);
		ElsDecayRate = listing.Slider(ElsDecayRate, 0.001f, 0.01f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_CLPADecayLabel", (ClpaDecayRate.ToString("P1"))), -1f, (string)null);
		ClpaDecayRate = listing.Slider(ClpaDecayRate, 0.0005f, 0.0015f);
		listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_ABMLifespanLabel", (AbmLifespanHours)), -1f, (string)null);
		AbmLifespanHours = (int)listing.Slider((float)AbmLifespanHours, 12f, 72f);
	}

	private void DrawSummarizationSettings(Listing_Standard listing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_EnableDailySummarization")), ref EnableDailySummarization, (string)null, 0f, 1f);
		if (EnableDailySummarization)
		{
			listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_TriggerTimeLabel", (summarizationHour)), -1f, (string)null);
			summarizationHour = (int)listing.Slider((float)summarizationHour, 0f, 23f);
		}
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_EnableAutoArchive")), ref EnableAutoArchive, (string)null, 0f, 1f);
	}

	private void DrawAIConfigSettings(Listing_Standard listing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_EnableAILog")), ref EnableAILog, (string)null, 0f, 1f);
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_PreferRimTalkAI")), ref UseRimTalkAIConfig, (string)null, 0f, 1f);
		if (UseRimTalkAIConfig)
		{
			GUI.color = new Color(0.8f, 1f, 0.8f);
			listing.Label("  " + Translator.Translate("RimTalk_Settings_WillFollowRimTalkConfig"), -1f, (string)null);
			GUI.color = Color.white;
			((Listing)listing).Gap(12f);
		}
		else
		{
			GUI.color = Color.gray;
			listing.Label("  " + Translator.Translate("RimTalk_Settings_FallbackEnabledDesc"), -1f, (string)null);
			GUI.color = Color.white;
			((Listing)listing).Gap(12f);
		}
		((Listing)listing).GapLine(12f);
		SettingsUIDrawers.DrawRimTalkStyleApiConfigs(listing, this);
		((Listing)listing).Gap(12f);
		if (Current.Game == null)
		{
			GUI.color = Color.gray;
			listing.Label(Translator.Translate("RimTalk_Settings_ValidateInSaveOnly"), -1f, (string)null);
			GUI.color = Color.white;
			return;
		}
		if (Widgets.ButtonText(((Listing)listing).GetRect(35f, 1f), (Translator.Translate("RimTalk_Settings_ValidateConfig")), true, true, true, null))
		{
			ValidateAIConfig();
		}
		GUI.color = Color.gray;
		listing.Label(Translator.Translate("RimTalk_Settings_ValidateConfigTip"), -1f, (string)null);
		GUI.color = Color.white;
	}

	private async void ValidateAIConfig()
	{
		AIService.ResetClientPool();
		Messages.Message((Translator.Translate("RimTalk_Settings_Validating")), MessageTypeDefOf.CautionInput, false);
		if (await AIService.ValidateAIConfigAsync())
		{
			Messages.Message((Translator.Translate("RimTalk_Settings_ValidationSuccessAny")), MessageTypeDefOf.PositiveEvent, false);
		}
		else
		{
			Messages.Message((Translator.Translate("RimTalk_Settings_ValidationFailed")), MessageTypeDefOf.NegativeEvent, false);
		}
	}

	private void DrawMemoryTypesSettings(Listing_Standard listing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_ActionMemory")), ref EnableActionMemory, (string)null, 0f, 1f);
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_ConversationMemory")), ref enableConversationMemory, (string)null, 0f, 1f);
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_CombatMemory")), ref EnableCombatMemory, (string)null, 0f, 1f);
	}

	private void DrawExperimentalFeaturesSettings(Listing_Standard listing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		listing.CheckboxLabeled((Translator.Translate("RimTalk_Settings_EnableProactiveRecall")), ref enableProactiveRecall, (string)null, 0f, 1f);
		if (enableProactiveRecall)
		{
			listing.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_Settings_TriggerChanceLabel", (recallTriggerChance.ToString("P0"))), -1f, (string)null);
			recallTriggerChance = listing.Slider(recallTriggerChance, 0.05f, 0.6f);
		}
		((Listing)listing).Gap(12f);
		((Listing)listing).GapLine(12f);
		SettingsUIDrawers.DrawKnowledgeMatchingSourcesSettings(listing, this);
		SettingsUIDrawers.DrawKnowledgeChainingSettings(listing, this);
	}

	private void DrawVectorEnhancementSettings(Listing_Standard listing)
	{
		SettingsUIDrawers.DrawSiliconFlowSettings(listing, this);
	}

	private void OpenCommonKnowledgeDialog()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (Current.Game == null)
		{
			Messages.Message((Translator.Translate("RimTalk_Settings_MustEnterGame")), MessageTypeDefOf.RejectInput, true);
			return;
		}
		MemoryManager component = Find.World.GetComponent<MemoryManager>();
		if (component == null)
		{
			Messages.Message((Translator.Translate("RimTalk_Settings_CannotFindManager")), MessageTypeDefOf.RejectInput, true);
		}
		else
		{
			Find.WindowStack.Add((Window)(object)new Dialog_CommonKnowledge(component.CommonKnowledge));
		}
	}

	private void DrawPromptNormalizationSettings(Listing_Standard listing)
	{
		SettingsUIDrawers.DrawPromptNormalizationSettings(listing, this);
	}

	static RimTalkMemoryPatchSettings()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
	}
}
