using System.Collections.Generic;
using System.Linq;

namespace RimTalk.Memory.AI.Integration;

public static class RimTalkApiConfigGetter
{
	public static List<ApiConfig> GetRimTalkApiConfigs()
	{
		RimTalkSettings rimTalkSettings = Settings.Get();
		if (rimTalkSettings == null)
		{
			return new List<ApiConfig>();
		}
		if (rimTalkSettings.UseSimpleConfig)
		{
			return new List<ApiConfig>(1)
			{
				new ApiConfig
				{
					Provider = rimTalkSettings.SimpleProvider.Convert(),
					ApiKey = rimTalkSettings.SimpleApiKey,
					CustomModelName = rimTalkSettings.GetCurrentModel()
				}
			};
		}
		List<global::RimTalk.ApiConfig> cloudConfigs = rimTalkSettings.CloudConfigs;
		if (cloudConfigs == null || cloudConfigs.Count <= 0)
		{
			return new List<ApiConfig>();
		}
		return (from rimTalkApiConfig in cloudConfigs
			where rimTalkApiConfig != null
			select new ApiConfig
			{
				IsEnabled = rimTalkApiConfig.IsEnabled,
				Provider = rimTalkApiConfig.Provider.Convert(),
				ApiKey = rimTalkApiConfig.ApiKey,
				CustomUrl = rimTalkApiConfig.BaseUrl,
				CustomModelName = (string.IsNullOrWhiteSpace(rimTalkApiConfig.CustomModelName) ? rimTalkApiConfig.SelectedModel : rimTalkApiConfig.CustomModelName)
			}).ToList();
	}

	private static AIProvider Convert(this global::RimTalk.AIProvider provider)
	{
		return provider switch
		{
			global::RimTalk.AIProvider.Google => AIProvider.Google, 
			global::RimTalk.AIProvider.OpenAI => AIProvider.OpenAI, 
			global::RimTalk.AIProvider.DeepSeek => AIProvider.DeepSeek, 
			global::RimTalk.AIProvider.Grok => AIProvider.Grok, 
			global::RimTalk.AIProvider.GLM => AIProvider.GLM, 
			global::RimTalk.AIProvider.GLMCoding => AIProvider.GLMCoding, 
			global::RimTalk.AIProvider.AlibabaIntl => AIProvider.AlibabaIntl, 
			global::RimTalk.AIProvider.AlibabaCN => AIProvider.AlibabaCN, 
			global::RimTalk.AIProvider.Player2 => AIProvider.Player2, 
			_ => AIProvider.Custom, 
		};
	}
}
