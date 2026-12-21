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
		new Harmony("cj.rimtalk.expandmemory").PatchAll(typeof(RimTalkMemoryPatchMod).Assembly); Log.Message("[RimTalk-Expand Memory] Loaded successfully");
		if (Prefs.DevMode)
		{
			Log.Message($"[PromptNormalizer] Initialized with {PromptNormalizer.GetActiveRuleCount()} active rules");
		}
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		Settings?.DoSettingsWindowContents(inRect);
	}

	public override string SettingsCategory()
	{
		return "RimTalk-Expand Memory";
	}

	public override void WriteSettings()
	{
		var settings = Settings;
		if (settings == null)
		{
			return;
		}

		settings.Write();
		PromptNormalizer.UpdateRules(settings.normalizationRules);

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
		if (settings == null)
		{
			return 0;
		}

		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(settings.UseRimTalkAIConfig.ToString());
		if (settings.ApiConfigs != null)
		{
			foreach (global::RimTalk.Memory.AI.ApiConfig apiConfig in settings.ApiConfigs)
			{
				if (apiConfig == null)
				{
					continue;
				}
				stringBuilder.AppendLine(apiConfig.Provider.ToString());
				stringBuilder.AppendLine(apiConfig.ApiKey ?? string.Empty);
				stringBuilder.AppendLine(apiConfig.CustomModelName ?? string.Empty);
				stringBuilder.AppendLine(apiConfig.CustomUrl ?? string.Empty);
				stringBuilder.AppendLine(apiConfig.IsEnabled.ToString());
			}
		}
		return stringBuilder.ToString().GetHashCode();
	}
}
