using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using RimTalk.Memory.Utils;
using RimTalk.MemoryPatch;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimTalk.Memory;

public class RoundMemoryManager : GameComponent
{
	private static RoundMemoryManager _instance;

	private const int MaxRoundMemory = 256;

	private RimRingBuffer<RoundMemory> _roundMemories = new RimRingBuffer<RoundMemory>(256);

	private List<RoundMemory> _tmpRoundMemories;

	private long _nextRoundMemoryId;

	private string _playerDialogue = string.Empty;

	private readonly ConditionalWeakTable<object, RoundMemory> _dictToRoundMemory = new ConditionalWeakTable<object, RoundMemory>();

	public static RoundMemoryManager Instance
	{
		get
		{
			if (Current.Game == null)
			{
				_instance = null;
				Log.Error("[RoundMemory] Tried to use the RoundMemory manager outside a loaded game");
			}
			return _instance;
		}
	}

	public RimRingBuffer<RoundMemory> RoundMemories => _roundMemories;

	public RoundMemoryManager(Game game)
	{
		_instance = this;
	}

	public static long GetNewRoundMemoryId()
	{
		if (Instance == null)
		{
			Log.Error("[RoundMemory] Warning: no RoundMemory manager while issuing an ID; returning -1");
			return -1L;
		}
		return Interlocked.Increment(ref Instance._nextRoundMemoryId);
	}

	public static void CapturePlayerDialogue(Pawn playerPawn, string playerDialogue)
	{
		if (Instance == null)
		{
			Log.Error("[RoundMemory] Warning: no RoundMemory manager while capturing the player's line");
			return;
		}
		string text = ((playerPawn != null) ? ((Entity)playerPawn).LabelShort : null);
		Instance._playerDialogue = (string.IsNullOrWhiteSpace(text) ? "Player" : text) + ": " + playerDialogue;
		Log.Message("[RoundMemory] Captured the player's line");
	}

	public static void StreamingBuildRoundMemory<T>(T talkRequest, string content, IEnumerable<Pawn> participants = null, bool isPlayerInitiate = false) where T : class
	{
		if (Instance == null)
		{
			Log.Error("[RoundMemory] Warning: no RoundMemory manager while building a round memory");
			return;
		}
		ConditionalWeakTable<object, RoundMemory> dictToRoundMemory = Instance._dictToRoundMemory;
		if (!dictToRoundMemory.TryGetValue(talkRequest, out var value))
		{
			if (participants == null || !participants.Any())
			{
				Log.Warning("[RoundMemory] No participants given for a new streamed round memory; nothing created");
				return;
			}
			string content2 = null;
			if (isPlayerInitiate)
			{
				RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
				if (settings == null || settings.IsPlayerDialogueInject)
				{
					content2 = Instance._playerDialogue;
				}
			}
			HashSet<Pawn> pawns = participants.ToHashSet();
			value = new RoundMemory(pawns, content2);
			dictToRoundMemory.AddOrUpdate((object)talkRequest, value);
			AddRoundMemory(pawns, value);
		}
		value?.AppendLine(content);
	}

	public static void BuildRoundMemory(HashSet<Pawn> pawns, string content)
	{
		if (Instance == null)
		{
			Log.Error("[RoundMemory] Warning: no RoundMemory manager while building a round memory");
			return;
		}
		RoundMemory roundMemory = new RoundMemory(pawns, content);
		AddRoundMemory(pawns, roundMemory);
	}

	private static void AddRoundMemory(HashSet<Pawn> pawns, RoundMemory roundMemory)
	{
		Instance._roundMemories.Add(roundMemory);
		if (pawns == null)
		{
			return;
		}
		foreach (Pawn pawn in pawns)
		{
			if (pawn != null)
			{
				ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn)?.ActiveMemories?.Add(roundMemory);
			}
		}
	}

	public override void ExposeData()
	{
		Scribe_Values.Look<long>(ref _nextRoundMemoryId, "NextRoundMemoryId", 0L, false);
		LookRoundMemories();
		Log.Message($"[RoundMemory] ExposeData for RoundMemory: count={_roundMemories.Count}; NextRoundMemoryId: {_nextRoundMemoryId}");
	}

	private void LookRoundMemories()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		if ((int)Scribe.mode == 1)
		{
			_tmpRoundMemories = new List<RoundMemory>();
			for (int i = 0; i < _roundMemories.Count; i++)
			{
				_tmpRoundMemories.Add(_roundMemories[i]);
			}
		}
		Scribe_Collections.Look<RoundMemory>(ref _tmpRoundMemories, "RoundMemories", (LookMode)2, Array.Empty<object>());
		if ((int)Scribe.mode == 4)
		{
			if (_tmpRoundMemories == null)
			{
				return;
			}
			foreach (RoundMemory tmpRoundMemory in _tmpRoundMemories)
			{
				_roundMemories.Add(tmpRoundMemory);
			}
		}
		if ((int)Scribe.mode == 1 || (int)Scribe.mode == 4)
		{
			_tmpRoundMemories = null;
		}
	}

	public override void FinalizeInit()
	{
		Dictionary<long, RoundMemory> dictionary = new Dictionary<long, RoundMemory>();
		if (_roundMemories == null)
		{
			Log.Warning("[RoundMemory] The RoundMemory list is empty; references cannot be fixed");
			return;
		}
		for (int i = 0; i < _roundMemories.Count; i++)
		{
			RoundMemory roundMemory = _roundMemories[i];
			if (roundMemory == null)
			{
				Log.Warning("[RoundMemory] Found a null entry in RoundMemory; skipped");
			}
			else
			{
				dictionary[roundMemory.RoundMemoryUniqueID] = roundMemory;
			}
		}
		List<Pawn> all_AliveOrDead = PawnsFinder.All_AliveOrDead;
		if (all_AliveOrDead == null)
		{
			return;
		}
		foreach (Pawn item in all_AliveOrDead)
		{
			FourLayerMemoryComp fourLayerMemoryComp = ((item != null) ? ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)item) : null);
			if (fourLayerMemoryComp == null)
			{
				continue;
			}
			List<MemoryEntry> activeMemories = fourLayerMemoryComp.ActiveMemories;
			if (activeMemories == null || activeMemories.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < activeMemories.Count; j++)
			{
				MemoryEntry memoryEntry = activeMemories[j];
				if (memoryEntry != null && memoryEntry is RoundMemory roundMemory2 && dictionary.TryGetValue(roundMemory2.RoundMemoryUniqueID, out var value) && roundMemory2 != value)
				{
					activeMemories[j] = value;
					if (Prefs.DevMode)
					{
						Log.Message("[RoundMemory] ABM reference fixed");
					}
				}
			}
		}
	}

	public static void CleanupCompletedOrdersForPawn(Pawn pawn, Job curJob, JobCondition condition)
	{
		if (pawn == null || curJob?.def == null || Current.Game == null || _instance == null)
		{
			return;
		}

		// Only clean up when a job finishes successfully, not when interrupted/queued.
		if (condition != JobCondition.Succeeded)
		{
			return;
		}

		string defName = curJob.def.defName ?? string.Empty;
		bool isHaulOrChop = defName.IndexOf("Haul", StringComparison.OrdinalIgnoreCase) >= 0
			|| defName.IndexOf("CutPlant", StringComparison.OrdinalIgnoreCase) >= 0
			|| defName.IndexOf("Chop", StringComparison.OrdinalIgnoreCase) >= 0;
		if (!isHaulOrChop)
		{
			return;
		}

		FourLayerMemoryComp comp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)pawn);
		if (comp?.ActiveMemories == null || comp.ActiveMemories.Count == 0)
		{
			return;
		}

		string pawnName = ((Entity)pawn).LabelShort;
		for (int i = comp.ActiveMemories.Count - 1; i >= 0; i--)
		{
			if (comp.ActiveMemories[i] is not RoundMemory rm || string.IsNullOrEmpty(rm.Content))
			{
				continue;
			}

			string[] lines = rm.Content.Split('\n');
			if (lines.Length <= 1)
			{
				continue;
			}

			List<string> kept = new List<string>(lines.Length);
			bool changed = false;
			for (int l = 0; l < lines.Length; l++)
			{
				string line = lines[l];
				bool isStaleOrderLine = l > 0
					&& (line.IndexOf("[PendingOrder", StringComparison.OrdinalIgnoreCase) >= 0
						|| line.IndexOf("WaitingToWake", StringComparison.OrdinalIgnoreCase) >= 0
						|| (line.IndexOf("haul", StringComparison.OrdinalIgnoreCase) >= 0
							&& !string.IsNullOrEmpty(pawnName)
							&& line.IndexOf(pawnName, StringComparison.OrdinalIgnoreCase) >= 0
							&& line.IndexOf("completed", StringComparison.OrdinalIgnoreCase) >= 0));
				if (isStaleOrderLine)
				{
					changed = true;
					continue;
				}
				kept.Add(line);
			}

			if (changed)
			{
				rm.Content = string.Join("\n", kept);
			}
		}
	}
}