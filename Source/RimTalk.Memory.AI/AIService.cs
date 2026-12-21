using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RimTalk.Memory.AI.Client;
using RimTalk.Memory.Utils;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory.AI;

public class AIService : GameComponent
{
	private static AIService _instance;

	private readonly Queue<(string prompt, Action<string> callback, Action dispose)> _aiRequestQueue = new Queue<(string, Action<string>, Action)>();

	private float _lastActiveTime;

	private const float RequestInterval = 10f;

	private readonly ClientPool _clientPool = new ClientPool();

	public AIService(Game game)
	{
		_instance = this;
	}

	public static void EnqueueAIRequest(string prompt, Action<string> callback, Action dispose = null)
	{
		_instance?._aiRequestQueue.Enqueue((prompt, callback, dispose));
	}

	public static async Task<bool> ValidateAIConfigAsync()
	{
		return await (_instance?._clientPool.ValidateAsync() ?? Task.FromResult(result: false));
	}

	public static void ResetClientPool()
	{
		_instance?._clientPool.Reset();
	}

	public override void GameComponentUpdate()
	{
		ProcessAIRequestQueue();
	}

	private void ProcessAIRequestQueue()
	{
		if (_aiRequestQueue.Count != 0 && !(RealTime.LastRealTime - _lastActiveTime < 10f))
		{
			(string, Action<string>, Action) task = _aiRequestQueue.Dequeue();
			ExecuteTask(task);
			_lastActiveTime = RealTime.LastRealTime;
		}
	}

	private async void ExecuteTask((string prompt, Action<string> callback, Action dispose) task)
	{
		try
		{
			Payload payload = await ((IAIClient)_clientPool).GetChatCompletionAsync(task.prompt);
			if (payload == null)
			{
				MessageUtil.MessageAndError("[RimTalk.Memory.AI] The memory request to the AI failed (no reply came back).");
				return;
			}
			if (RimTalkMemoryPatchMod.Settings.EnableAILog)
			{
				Log.Message(payload.ToString());
			}
			if (!payload.IsValid)
			{
				MessageUtil.MessageAndError("[RimTalk.Memory.AI] The memory request to the AI failed (the AI service returned an error).");
			}
			else
			{
				task.callback?.Invoke(payload.Response);
			}
		}
		finally
		{
			task.dispose?.Invoke();
		}
	}
}
