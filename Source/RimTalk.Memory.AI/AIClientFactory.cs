using System.Collections.Generic;
using RimTalk.Memory.AI.Client;
using RimTalk.Memory.AI.Integration;
using RimTalk.MemoryPatch;

namespace RimTalk.Memory.AI;

public class AIClientFactory
{
	private int _configIndex = -1;

	private List<ApiConfig> _rimTalkApiConfigsCache;

	private List<ApiConfig> RimTalkApiConfigs
	{
		get
		{
			if (_rimTalkApiConfigsCache == null)
			{
				_rimTalkApiConfigsCache = RimTalkApiConfigGetter.GetRimTalkApiConfigs();
			}
			return _rimTalkApiConfigsCache;
		}
	}

	public bool TryGetNewClient(out IAIClient client)
	{
		client = null;
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		List<ApiConfig> list = (settings.UseRimTalkAIConfig ? RimTalkApiConfigs : settings.ApiConfigs);
		if (list == null)
		{
			return false;
		}
		_configIndex++;
		while (_configIndex < list.Count)
		{
			ApiConfig apiConfig = list[_configIndex];
			if (apiConfig != null && apiConfig.IsEnabled && apiConfig.IsValid)
			{
				client = BuildClient(apiConfig);
				return true;
			}
			_configIndex++;
		}
		return false;
	}

	private IAIClient BuildClient(ApiConfig config)
	{
		if (config.Provider != AIProvider.Player2)
		{
			return new OpenAIClient(config);
		}
		return new Player2Client();
	}
}
