using System.Collections.Generic;
using System.Threading.Tasks;
using RimTalk.Memory.Utils;
using Verse;

namespace RimTalk.Memory.AI.Client;

public class ClientPool : IAIClient
{
	private readonly List<IAIClient> _clients = new List<IAIClient>();

	private AIClientFactory _clientFactory = new AIClientFactory();

	public async Task<Payload> GetChatCompletionAsync(string prompt)
	{
		Payload payload = null;
		for (int i = 0; i < 100; i++)
		{
			if (i > _clients.Count)
			{
				Log.Message("[RimTalk.Memory.AI.Client] ClientPool was reset during a task; starting over");
				i = -1;
				continue;
			}
			if (i == _clients.Count)
			{
				if (!_clientFactory.TryGetNewClient(out var client))
				{
					Log.Error($"[RimTalk.Memory.AI.Client] No working AI client is left; the request failed. Clients tried: {_clients.Count}.");
					return payload;
				}
				_clients.Add(client);
			}
			payload = await _clients[i].GetChatCompletionAsync(prompt);
			if (payload != null && payload.IsValid)
			{
				return payload;
			}
			Log.Warning($"[RimTalk.Memory.AI.Client] Client #{i} did not give a valid answer");
		}
		Log.Error("[RimTalk.Memory.AI.Client] ClientPool loop error");
		return null;
	}

	public async Task<bool> ValidateAsync()
	{
		for (int i = 0; i < 100; i++)
		{
			if (i > _clients.Count)
			{
				Log.Message("[RimTalk.Memory.AI.Client] ClientPool was reset during a task; starting over");
				i = -1;
				continue;
			}
			if (i == _clients.Count)
			{
				if (!_clientFactory.TryGetNewClient(out var client))
				{
					return false;
				}
				_clients.Add(client);
			}
			if (await _clients[i].ValidateAsync())
			{
				return true;
			}
		}
		MessageUtil.MessageAndError("[RimTalk.Memory.AI.Client] None of the configured AI entries passed validation");
		return false;
	}

	public void Reset()
	{
		_clients.Clear();
		_clientFactory = new AIClientFactory();
	}
}
