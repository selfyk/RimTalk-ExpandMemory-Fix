using System;
using System.Text;
using HarmonyLib;
using RimTalk.Memory;
using RimTalk.Memory.AI;
using UnityEngine;
using Verse;

namespace RimTalk.MemoryPatch;

public class RimTalkMemoryPatchMod : Mod
{
	public static RimTalkMemoryPatchSettings _settings;

	private int _apiSettingsHash;

	public static RimTalkMemoryPatchSettings Settings
	{
		get
		{
			if (_settings == null)
			{
				throw new Exception("[RimTalk.Memory] RimTalkMemoryPatchSettings is null");
			}
			return _settings;
		}
	}

	public RimTalkMemoryPatchMod(ModContentPack content)
		: base(content)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		_settings = ((Mod)this).GetSettings<RimTalkMemoryPatchSettings>();
		_apiSettingsHash = GetApiSettingsHash(_settings);
		PromptNormalizer.UpdateRules(Settings.normalizationRules);
		new Harmony("cj.rimtalk.expandmemory").PatchAll();
		Log.Message("[RimTalk-Expand Memory] Loaded successfully");
		if (Prefs.DevMode)
		{
			Log.Message($"[PromptNormalizer] Initialized with {PromptNormalizer.GetActiveRuleCount()} active rules");
		}
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Settings.DoSettingsWindowContents(inRect);
		((Mod)this).DoSettingsWindowContents(inRect);
	}

	public override string SettingsCategory()
	{
		return "RimTalk-Expand Memory";
	}

	public override void WriteSettings()
	{
		((Mod)this).WriteSettings();
		PromptNormalizer.UpdateRules(Settings.normalizationRules);
		RimTalkMemoryPatchSettings settings = Settings;
		int apiSettingsHash = GetApiSettingsHash(settings);
		if (apiSettingsHash != _apiSettingsHash)
		{
			_apiSettingsHash = apiSettingsHash;
			AIService.ResetClientPool();
			Log.Message("[RimTalk-Expand Memory] AI config changed, client pool reset.");
		}
	}

	private int GetApiSettingsHash(RimTalkMemoryPatchSettings settings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(settings.UseRimTalkAIConfig.ToString());
		if (settings.ApiConfigs != null)
		{
			foreach (global::RimTalk.Memory.AI.ApiConfig apiConfig in settings.ApiConfigs)
			{
				stringBuilder.AppendLine(apiConfig.Provider.ToString());
				stringBuilder.AppendLine(apiConfig.ApiKey);
				stringBuilder.AppendLine(apiConfig.CustomModelName);
				stringBuilder.AppendLine(apiConfig.CustomUrl);
				stringBuilder.AppendLine(apiConfig.IsEnabled.ToString());
			}
		}
		return stringBuilder.ToString().GetHashCode();
	}
}
