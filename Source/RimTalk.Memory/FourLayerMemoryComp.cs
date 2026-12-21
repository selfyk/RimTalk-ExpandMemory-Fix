using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimTalk.Memory.Capture;
using RimTalk.Memory.Maintenance;
using Verse;

namespace RimTalk.Memory;

public class FourLayerMemoryComp : ThingComp
{
	private List<MemoryEntry> activeMemories = new List<MemoryEntry>();

	private List<MemoryEntry> situationalMemories = new List<MemoryEntry>();

	private List<MemoryEntry> eventLogMemories = new List<MemoryEntry>();

	private List<MemoryEntry> archiveMemories = new List<MemoryEntry>();

	private HashSet<long> _summarizedIds;

	private readonly JobMemoryCapturer _jobCapturer;

	private readonly CombatMemoryCapturer _combatCapturer;

	private readonly MemoryMaintainer _maintainer;

	private readonly MemorySummarizer _summarizer;

	private bool _summarizedIdsInitialized = true;

	private bool _alreadyUpdateSummarizationType = true;

	internal HashSet<long> SummarizedIds => _summarizedIds ?? (_summarizedIds = new HashSet<long>());

	public List<MemoryEntry> ActiveMemories => activeMemories;

	public List<MemoryEntry> SituationalMemories => situationalMemories;

	public List<MemoryEntry> EventLogMemories => eventLogMemories;

	public List<MemoryEntry> ArchiveMemories => archiveMemories;

	public JobMemoryCapturer JobCapturer => _jobCapturer;

	public CombatMemoryCapturer CombatCapturer => _combatCapturer;

	public MemoryMaintainer Maintainer => _maintainer;

	public MemorySummarizer Summarizer => _summarizer;

	public FourLayerMemoryComp()
	{
		_jobCapturer = new JobMemoryCapturer(this);
		_combatCapturer = new CombatMemoryCapturer(this);
		_maintainer = new MemoryMaintainer(this);
		_summarizer = new MemorySummarizer(this);
	}

	public override void PostExposeData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		if ((int)Scribe.mode == 1)
		{
			_summarizedIds?.IntersectWith(from m in activeMemories.Concat(situationalMemories).Concat(eventLogMemories).Concat(archiveMemories)
										  where m != null
										  select m.OriginId);
		}
		Scribe_Collections.Look<MemoryEntry>(ref activeMemories, "activeMemories", (LookMode)2, Array.Empty<object>());
		Scribe_Collections.Look<MemoryEntry>(ref situationalMemories, "situationalMemories", (LookMode)2, Array.Empty<object>());
		Scribe_Collections.Look<MemoryEntry>(ref eventLogMemories, "eventLogMemories", (LookMode)2, Array.Empty<object>());
		Scribe_Collections.Look<MemoryEntry>(ref archiveMemories, "archiveMemories", (LookMode)2, Array.Empty<object>());
		Scribe_Collections.Look<long>(ref _summarizedIds, "summarizedIds", (LookMode)1);
		Scribe_Values.Look<bool>(ref _summarizedIdsInitialized, "summarizedIdsInitialized", false, false);
		Scribe_Values.Look<bool>(ref _alreadyUpdateSummarizationType, "AlreadyUpdateSummarizationType", false, false);
		if (activeMemories == null)
		{
			activeMemories = new List<MemoryEntry>();
		}
		if (situationalMemories == null)
		{
			situationalMemories = new List<MemoryEntry>();
		}
		if (eventLogMemories == null)
		{
			eventLogMemories = new List<MemoryEntry>();
		}
		if (archiveMemories == null)
		{
			archiveMemories = new List<MemoryEntry>();
		}
		if ((int)Scribe.mode != 4)
		{
			return;
		}
		if (!_summarizedIdsInitialized)
		{
			SummarizedIds.UnionWith(from m in activeMemories.Concat(situationalMemories).Concat(eventLogMemories)
									where m != null
									select m.OriginId);
			_summarizedIdsInitialized = true;
		}
		if (_alreadyUpdateSummarizationType)
		{
			return;
		}
		foreach (MemoryEntry item in EventLogMemories.Concat(ArchiveMemories))
		{
			if (item != null)
			{
				item.Type = MemoryType.Summarization;
			}
		}
		_alreadyUpdateSummarizationType = true;
	}

	public override void CompTickRare()
	{
		if (Gen.IsHashIntervalTick((Thing)(object)base.parent, 2500))
		{
			_summarizer.DailySummarize();
			_maintainer.RunDecay();
			_maintainer.ConvertActiveMemories();
			_maintainer.CleanupLowActivityMemories();
		}
		if (Gen.IsHashIntervalTick((Thing)(object)base.parent, 60000))
		{
			_summarizer.PeriodicArchive();
			_maintainer.EnforceMemoryLimits();
		}
	}

	public List<MemoryEntry> RetrieveMemories(MemoryQuery query)
	{
		List<MemoryEntry> list = new List<MemoryEntry>();
		IOrderedEnumerable<MemoryEntry> collection = from m in activeMemories
													 where MatchesQuery(m, query)
													 orderby m.GameTick descending
													 select m;
		list.AddRange(collection);
		if (situationalMemories.Count > 0)
		{
			IEnumerable<MemoryEntry> collection2 = (from m in situationalMemories
													where MatchesQuery(m, query)
													orderby m.CalculateRetrievalScore(null, query.keywords) descending, m.Id
													select m).Take(5);
			list.AddRange(collection2);
		}
		if (query.includeContext && list.Count < query.maxCount)
		{
			IEnumerable<MemoryEntry> collection3 = (from m in eventLogMemories
													where MatchesQuery(m, query)
													orderby m.CalculateRetrievalScore(null, query.keywords) descending, m.Id
													select m).Take(query.maxCount - list.Count);
			list.AddRange(collection3);
		}
		if (query.layer == MemoryLayer.Archive)
		{
			IEnumerable<MemoryEntry> collection4 = (from m in archiveMemories
													where MatchesQuery(m, query)
													orderby m.Importance descending, m.Id
													select m).Take(3);
			list.AddRange(collection4);
		}
		return list.Take(query.maxCount).ToList();
	}

	private bool MatchesQuery(MemoryEntry memory, MemoryQuery query)
	{
		if (query.type.HasValue && memory.Type != query.type.Value)
		{
			return false;
		}
		if (query.layer.HasValue && memory.Layer != query.layer.Value)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(query.relatedPawn) && memory.relatedPawnName != query.relatedPawn)
		{
			return false;
		}
		if (GenCollection.Any<string>(query.tags) && !GenCollection.Any<string>(query.tags, (Predicate<string>)((string t) => memory.tags.Contains(t))))
		{
			return false;
		}
		return true;
	}

	public string GetMemoryContext(int count = 5)
	{
		MemoryQuery query = new MemoryQuery
		{
			maxCount = count,
			includeContext = true
		};
		List<MemoryEntry> list = RetrieveMemories(query);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (MemoryEntry item in list)
		{
			stringBuilder.AppendLine("- [" + item.TypeName + "] " + item.Content + " (" + item.AgeString + ")");
		}
		return stringBuilder.ToString();
	}

	public List<MemoryEntry> GetRelevantMemories(int count = 5)
	{
		MemoryQuery query = new MemoryQuery
		{
			maxCount = count,
			includeContext = true
		};
		return RetrieveMemories(query);
	}
}
