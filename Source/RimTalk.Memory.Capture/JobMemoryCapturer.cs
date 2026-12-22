using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimTalk.Memory.Capture;

public class JobMemoryCapturer
{
	private static readonly HashSet<JobDef> _jobsToIgnore;

	private static readonly HashSet<JobDef> _jobsAlwaysCapture;

	private static readonly Dictionary<JobDef, string> _dictAggregatedJobToDesc;

	private static readonly Dictionary<JobDef, float> _dictJobToImportance;

	private const int SessionTimeoutTicks = 5000;

	private const int SessionMaxDurationTicks = 30000;

	private readonly FourLayerMemoryComp _memoryComp;

	private int _startGameTick;

	private int _lastActiveTick;

	private int _repeatCount;

	private HashSet<string> _targetNames;

	private MemoryEntry _lastJobMemory;

	private string _lastJobReport;

	private string _lastJobAggregateDesc;

	private System.WeakReference<Job> _curJobWeakRef;

	private string _curJobReport;

	private string _curJobTargetAName;

	private ThingWithComps Parent => ((ThingComp)_memoryComp).parent;

	private HashSet<string> TargetNames => _targetNames ?? (_targetNames = new HashSet<string>());

	private Job CurJob
	{
		get
		{
			if (_curJobWeakRef == null)
			{
				_curJobWeakRef = new System.WeakReference<Job>(null);
			}
			_curJobWeakRef.TryGetTarget(out var target);
			return target;
		}
		set
		{
			if (_curJobWeakRef == null)
			{
				_curJobWeakRef = new System.WeakReference<Job>(null);
			}
			_curJobWeakRef.SetTarget(value);
		}
	}

	static JobMemoryCapturer()
	{
		_jobsToIgnore = new HashSet<JobDef>();
		_jobsAlwaysCapture = new HashSet<JobDef>();
		_dictAggregatedJobToDesc = new Dictionary<JobDef, string>();
		_dictJobToImportance = new Dictionary<JobDef, float>();
		_jobsToIgnore.UnionWith(new _003C_003Ez__ReadOnlyArray<JobDef>(new JobDef[12]
		{
			JobDefOf.Goto,
			JobDefOf.GotoWander,
			JobDefOf.Wait,
			JobDefOf.Wait_Wander,
			JobDefOf.Wait_Combat,
			JobDefOf.Wait_MaintainPosture,
			JobDefOf.Wait_Asleep,
			JobDefOf.Wait_AsleepDormancy,
			JobDefOf.Wait_WithSleeping,
			JobDefOf.LayDown,
			JobDefOf.LayDownAwake,
			JobDefOf.LayDownResting
		}));
		_jobsAlwaysCapture.UnionWith(new _003C_003Ez__ReadOnlyArray<JobDef>(new JobDef[5]
		{
			JobDefOf.AttackMelee,
			JobDefOf.AttackStatic,
			JobDefOf.CastAbilityOnThing,
			JobDefOf.CastAbilityOnWorldTile,
			JobDefOf.Lovin
		}));
		_jobsAlwaysCapture.Remove(null);
		foreach (JobDef item in DefDatabase<JobDef>.AllDefsListForReading)
		{
			if (item != null)
			{
				string defName = ((Def)item).defName;
				string empty = string.Empty;
				string text = (defName.Contains("Haul") ? "hauled" : (defName.Contains("Harvest") ? "harvested" : (defName.Contains("CutPlant") ? "cut" : (defName.Contains("Mine") ? "mined" : (defName.Contains("Repair") ? "repaired" : (defName.Contains("Milk") ? "milked" : (defName.Contains("Shear") ? "sheared" : ((!defName.Contains("Deconstruct") && !defName.Contains("RemoveFloor") && !defName.Contains("RemoveRoof") && !defName.Contains("Uninstall")) ? ((!defName.Contains("Frame") && !defName.Contains("BuildRoof") && !defName.Contains("Smooth")) ? ((!defName.Contains("Sow") && !defName.Contains("Replant") && !defName.Contains("PlantSeed")) ? ((!defName.Contains("Clean") && !defName.Contains("Clear")) ? empty : "cleaned up") : "planted") : "built") : "removed"))))))));
				empty = text;
				if (!string.IsNullOrEmpty(empty))
				{
					_dictAggregatedJobToDesc[item] = empty;
				}
			}
		}
		AddToAggregatedDict(JobDefOf.AttackMelee, "struck");
		AddToAggregatedDict(JobDefOf.AttackStatic, "shot at");
		AddToImportanceDict(JobDefOf.AttackMelee, 0.9f);
		AddToImportanceDict(JobDefOf.AttackStatic, 0.9f);
		AddToImportanceDict(JobDefOf.SocialFight, 0.85f);
		AddToImportanceDict(JobDefOf.MarryAdjacentPawn, 1f);
		AddToImportanceDict(JobDefOf.SpectateCeremony, 0.7f);
		AddToImportanceDict(JobDefOf.Lovin, 0.6f);
		static void AddToAggregatedDict(JobDef jobDef, string desc)
		{
			if (jobDef != null)
			{
				_dictAggregatedJobToDesc[jobDef] = desc;
			}
		}
		static void AddToImportanceDict(JobDef jobDef, float importance)
		{
			if (jobDef != null)
			{
				_dictJobToImportance[jobDef] = importance;
			}
		}
	}

	public JobMemoryCapturer(FourLayerMemoryComp memoryComp)
	{
		_memoryComp = memoryComp;
	}

	public static void ExtractJobInfoEnter(Job job, Pawn pawn)
	{
		if (RimTalkMemoryPatchMod.Settings.EnableActionMemory && pawn != null && pawn.IsColonist && pawn.Spawned && !pawn.Destroyed && pawn.Map != null)
		{
			JobDef val = job?.def;
			if (val != null && !_jobsToIgnore.Contains(val))
			{
				((ThingWithComps)pawn).GetComp<FourLayerMemoryComp>()?.JobCapturer?.ExtractJobInfo(job);
			}
		}
	}

	public static void BuildJobMemoryEnter(JobCondition condition, Job job, Pawn pawn)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (RimTalkMemoryPatchMod.Settings.EnableActionMemory && pawn != null && pawn.IsColonist && pawn.Spawned && !pawn.Destroyed && pawn.Map != null)
		{
			JobDef val = job?.def;
			if (val != null && !_jobsToIgnore.Contains(val) && ((int)condition == 2 || _jobsAlwaysCapture.Contains(val)))
			{
				((ThingWithComps)pawn).GetComp<FourLayerMemoryComp>()?.JobCapturer?.BuildJobMemory(job);
			}
		}
	}

	private void ExtractJobInfo(Job job)
	{
		CurJob = job;
		_curJobReport = GetJobReport(job);
		_curJobTargetAName = (_dictAggregatedJobToDesc.ContainsKey(job.def) ? GetTargetAName(job) : null);
	}

	private void BuildJobMemory(Job job)
	{
		bool? sharedConditionCache = null;
		string report = null;
		if (TargetNames.Count <= 1 && getReport() == _lastJobReport && sharedCondition())
		{
			_lastJobMemory.Importance += ImportanceIncrement();
			UpdateSession();
			_lastJobMemory.Content = BuildExactContent();
			return;
		}
		JobDef def = job.def;
		bool flag = _dictAggregatedJobToDesc.TryGetValue(def, out var value);
		if (flag && value == _lastJobAggregateDesc && sharedCondition())
		{
			_lastJobMemory.Importance += ImportanceIncrement();
			UpdateSession(GetTargetANameCached(job));
			_lastJobMemory.Content = BuildFuzzyContent();
		}
		else
		{
			string text = getReport();
			MemoryEntry memoryEntry = new MemoryEntry(text, MemoryType.Action, MemoryLayer.Active, _dictJobToImportance.TryGetValue(def, out var value2) ? value2 : 0.5f);
			_memoryComp.ActiveMemories.Add(memoryEntry);
			StartNewSession(memoryEntry, text, value, flag ? GetTargetANameCached(job) : null);
		}
		string getReport()
		{
			return report ?? (report = GetJobReportCached(job));
		}
		bool sharedCondition()
		{
			bool valueOrDefault = sharedConditionCache == true;
			if (!sharedConditionCache.HasValue)
			{
				valueOrDefault = GenTicks.TicksGame - _lastActiveTick <= 5000 && GenTicks.TicksGame - _startGameTick <= 30000 && _lastJobMemory != null;
				sharedConditionCache = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	private void StartNewSession(MemoryEntry newMemory, string report, string jobAggregateDesc, string targetName = null)
	{
		_startGameTick = (_lastActiveTick = GenTicks.TicksGame);
		_repeatCount = 1;
		TargetNames.Clear();
		if (!string.IsNullOrEmpty(targetName))
		{
			TargetNames.Add(targetName);
		}
		_lastJobMemory = newMemory;
		_lastJobReport = report;
		_lastJobAggregateDesc = jobAggregateDesc;
	}

	private void UpdateSession(string targetName = null)
	{
		_lastActiveTick = GenTicks.TicksGame;
		_repeatCount++;
		if (!string.IsNullOrEmpty(targetName))
		{
			TargetNames.Add(targetName);
		}
	}

	private string GetJobReportCached(Job job)
	{
		if (CurJob == job && !string.IsNullOrEmpty(_curJobReport))
		{
			return _curJobReport;
		}
		return GetJobReport(job);
	}

	private string GetJobReport(Job job)
	{
		ThingWithComps parent = Parent;
		Pawn val = (Pawn)(object)((parent is Pawn) ? parent : null);
		if (val == null)
		{
			return string.Empty;
		}
		string text = null;
		try
		{
			text = job.GetReport(val);
		}
		catch
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (text.StartsWith("正在"))
		{
			text = text.Substring(2);
		}
		return text;
	}

	private string GetTargetANameCached(Job job)
	{
		if (CurJob == job && !string.IsNullOrEmpty(_curJobTargetAName))
		{
			return _curJobTargetAName;
		}
		return GetTargetAName(job);
	}

	private string GetTargetAName(Job job)
	{
		if (!job.targetA.HasThing)
		{
			return string.Empty;
		}
		Thing thing = job.targetA.Thing;
		if ((object)thing == Parent)
		{
			return "self";
		}
		try
		{
			if ((thing is Blueprint || thing is Frame) ? true : false)
			{
				return thing.def?.entityDefToBuild?.label ?? string.Empty;
			}
			return ((Entity)thing).LabelShort ?? thing.def?.label ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private string BuildExactContent()
	{
		return $"{GetDurationDesc()}, {_repeatCount} times: {_lastJobReport}";
	}

	private string BuildFuzzyContent()
	{
		return string.Format("{0}, {2} times: {1} {3}{4}", GetDurationDesc(), _lastJobAggregateDesc, _repeatCount, string.Join(", ", TargetNames.Take(3)), (TargetNames.Count > 3) ? " and more" : "");
	}

	private string GetDurationDesc()
	{
		int num = GenTicks.TicksGame - _startGameTick;
		if (num <= 20000)
		{
			if (num <= 5000)
			{
				if (num <= 2500)
				{
					return "In a row";
				}
				return "Within two hours";
			}
			if (num <= 10000)
			{
				return "Over a few hours";
			}
			return "Over part of the day";
		}
		if (num <= 30000)
		{
			return "Over most of the day";
		}
		return "Over a whole day";
	}

	private float ImportanceIncrement()
	{
		float num = (float)(GenTicks.TicksGame - _lastActiveTick) * 8E-06f;
		if (_repeatCount <= 20)
		{
			num += 0.01f;
		}
		return num;
	}
}
