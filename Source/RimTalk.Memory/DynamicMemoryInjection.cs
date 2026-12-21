using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public static class DynamicMemoryInjection
{
	public static class Weights
	{
		public static float LayerBonus = 0.2f;

		public static float PinnedBonus = 0.5f;

		public static float UserEditedBonus = 0.3f;
	}

	private class ScoredMemory
	{
		public MemoryEntry Memory;

		public float Score;
	}

	public class MemoryScore
	{
		public MemoryEntry Memory;

		public float TotalScore;

		public float TimeScore;

		public float ImportanceScore;

		public float KeywordScore;

		public float BonusScore;
	}

	public static string InjectMemoriesWithDetails(FourLayerMemoryComp memoryComp, string context, int maxMemories, out List<MemoryScore> scores, MemoryLayer? layerA = null, MemoryLayer? layerB = null)
	{
		scores = new List<MemoryScore>();
		if (memoryComp == null)
		{
			return string.Empty;
		}
		ThingWithComps parent = ((ThingComp)memoryComp).parent;
		Pawn val = (Pawn)(object)((parent is Pawn) ? parent : null);
		if (val == null)
		{
			return string.Empty;
		}
		SceneType sceneType = DetermineScene(val, context);
		SceneAnalysisResult sceneAnalysisResult = SceneAnalyzer.AnalyzeScene(context);
		DynamicWeights sceneWeights = SceneAnalyzer.GetDynamicWeights(sceneType, sceneAnalysisResult.Confidence);
		if (Prefs.DevMode)
		{
			Log.Message("[Memory Injection] Scene: " + SceneAnalyzer.GetSceneDisplayName(sceneType));
			Log.Message($"[Memory Injection] Confidence: {sceneAnalysisResult.Confidence:P0}");
			Log.Message($"[Memory Injection] Weights: {sceneWeights}");
		}
		List<string> contextKeywords = ExtractKeywords(context);
		List<MemoryEntry> list = new List<MemoryEntry>();
		if (IsMatch(MemoryLayer.Situational))
		{
			list.AddRange(memoryComp.SituationalMemories);
		}
		if (IsMatch(MemoryLayer.EventLog))
		{
			list.AddRange(memoryComp.EventLogMemories);
		}
		if (IsMatch(MemoryLayer.Archive) && (sceneType == SceneType.Social || sceneType == SceneType.Event || ShouldIncludeArchive(context)))
		{
			list.AddRange(memoryComp.ArchiveMemories.Take(20));
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		float threshold = RimTalkMemoryPatchMod.Settings?.memoryScoreThreshold ?? 0.15f;
		List<ScoredMemory> list2 = (from m in list
									select new ScoredMemory
									{
										Memory = m,
										Score = CalculateMemoryScore(m, contextKeywords, sceneWeights, memoryComp)
									} into sm
									where sm.Score >= threshold
									orderby sm.Score descending
									select sm).Take(maxMemories).ToList();
		if (list2.Count == 0)
		{
			if (Prefs.DevMode)
			{
				Log.Message($"[Memory Injection] No memories met threshold ({threshold:F2}), returning null");
			}
			return null;
		}
		foreach (ScoredMemory item in list2)
		{
			float timeScore = CalculateTimeDecayScore(item.Memory, sceneWeights.TimeDecay, sceneWeights.RecencyWindow);
			float importanceScore = item.Memory.Importance * sceneWeights.Importance;
			float keywordScore = CalculateKeywordMatchScore(item.Memory, contextKeywords) * sceneWeights.KeywordMatch;
			float num = GetLayerBonus(item.Memory.Layer) * Weights.LayerBonus;
			float num2 = CalculateRelationshipBonus(item.Memory, val) * sceneWeights.RelationshipBonus;
			num += num2;
			if (item.Memory.IsPinned)
			{
				num += Weights.PinnedBonus;
			}
			if (item.Memory.IsUserEdited)
			{
				num += Weights.UserEditedBonus;
			}
			scores.Add(new MemoryScore
			{
				Memory = item.Memory,
				TotalScore = item.Score,
				TimeScore = timeScore,
				ImportanceScore = importanceScore,
				KeywordScore = keywordScore,
				BonusScore = num
			});
		}
		return string.Empty;
		bool IsMatch(MemoryLayer target)
		{
			if ((layerA ?? layerB).HasValue && layerA != target)
			{
				return layerB == target;
			}
			return true;
		}
	}

	private static SceneType DetermineScene(Pawn pawn, string context)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		if (pawn == null)
		{
			return SceneType.Neutral;
		}
		if (pawn.Drafted || pawn.mindState?.enemyTarget != null)
		{
			return SceneType.Combat;
		}
		if (!pawn.Downed)
		{
			Pawn_HealthTracker health = pawn.health;
			if (health == null || (int)health.State != 1)
			{
				if (pawn.CurJob?.def?.defName != null && pawn.CurJob.def.defName.Contains("Lovin"))
				{
					return SceneType.Social;
				}
				if (pawn.CurJob?.def != null)
				{
					string defName = ((Def)pawn.CurJob.def).defName;
					if (defName.Contains("Research"))
					{
						return SceneType.Research;
					}
					if (defName.Contains("Doctor") || defName.Contains("Tend") || defName.Contains("Surgery"))
					{
						return SceneType.Medical;
					}
					if (defName.Contains("Construct") || defName.Contains("Plant") || defName.Contains("Haul") || defName.Contains("Cook") || defName.Contains("Mine") || defName.Contains("Clean"))
					{
						return SceneType.Work;
					}
				}
				if (!string.IsNullOrEmpty(context))
				{
					return SceneAnalyzer.AnalyzeScene(context).PrimaryScene;
				}
				return SceneType.Neutral;
			}
		}
		return SceneType.Medical;
	}

	private static float CalculateMemoryScore(MemoryEntry memory, List<string> contextKeywords, DynamicWeights sceneWeights, FourLayerMemoryComp memoryComp)
	{
		float num = 0f;
		float num2 = CalculateTimeDecayScore(memory, sceneWeights.TimeDecay, sceneWeights.RecencyWindow);
		num += num2;
		num += memory.Importance * sceneWeights.Importance;
		float num3 = CalculateKeywordMatchScore(memory, contextKeywords);
		num += num3 * sceneWeights.KeywordMatch;
		float layerBonus = GetLayerBonus(memory.Layer);
		num += layerBonus * Weights.LayerBonus;
		ThingWithComps parent = ((ThingComp)memoryComp).parent;
		Pawn currentPawn = (Pawn)(object)((parent is Pawn) ? parent : null);
		float num4 = CalculateRelationshipBonus(memory, currentPawn);
		num += num4 * sceneWeights.RelationshipBonus;
		if (memory.IsPinned)
		{
			num += Weights.PinnedBonus;
		}
		if (memory.IsUserEdited)
		{
			num += Weights.UserEditedBonus;
		}
		return num + memory.Activity * 0.1f;
	}

	private static float CalculateTimeDecayScore(MemoryEntry memory, float decayRate, int recencyWindow)
	{
		int num = Find.TickManager.TicksGame - memory.GameTick;
		if (num > recencyWindow)
		{
			return Mathf.Exp((0f - (float)(num - recencyWindow) / 60000f) * 2f) * 0.1f;
		}
		return Mathf.Exp((0f - (float)num / 60000f) * decayRate);
	}

	private static float CalculateKeywordMatchScore(MemoryEntry memory, List<string> contextKeywords)
	{
		if (contextKeywords == null || contextKeywords.Count == 0)
		{
			return 0f;
		}
		if (memory.keywords == null || memory.keywords.Count == 0)
		{
			return 0f;
		}
		int num = memory.keywords.Intersect(contextKeywords).Count();
		int num2 = memory.keywords.Union(contextKeywords).Count();
		if (num2 == 0)
		{
			return 0f;
		}
		float num3 = (float)num / (float)num2;
		float num4 = 0f;
		foreach (string contextKeyword in contextKeywords)
		{
			if (memory.Content.Contains(contextKeyword))
			{
				num4 += 0.2f;
			}
		}
		return Mathf.Min(num3 + num4, 1f);
	}

	private static float CalculateRelationshipBonus(MemoryEntry memory, Pawn currentPawn)
	{
		if (string.IsNullOrEmpty(memory.relatedPawnId) || currentPawn == null)
		{
			return 0f;
		}
		Pawn relatedPawn = null;
		foreach (Map map in Find.Maps)
		{
			relatedPawn = GenCollection.FirstOrDefault<Pawn>(map.mapPawns.AllPawns, (Predicate<Pawn>)((Pawn p) => ((Thing)p).ThingID == memory.relatedPawnId || ((Entity)p).LabelShort == memory.relatedPawnName));
			if (relatedPawn != null)
			{
				break;
			}
		}
		if (relatedPawn == null)
		{
			return 0f;
		}
		if (currentPawn.relations == null || relatedPawn.relations == null)
		{
			return 0f;
		}
		List<DirectPawnRelation> list = currentPawn.relations.DirectRelations.Where((DirectPawnRelation r) => r.otherPawn == relatedPawn).ToList();
		if (GenCollection.Any<DirectPawnRelation>(list))
		{
			if (GenCollection.Any<DirectPawnRelation>(list, (Predicate<DirectPawnRelation>)((DirectPawnRelation r) => r.def == PawnRelationDefOf.Spouse || r.def == PawnRelationDefOf.Lover)))
			{
				return 1f;
			}
			if (GenCollection.Any<DirectPawnRelation>(list, (Predicate<DirectPawnRelation>)((DirectPawnRelation r) => r.def == PawnRelationDefOf.Parent || r.def == PawnRelationDefOf.Child || r.def == PawnRelationDefOf.Sibling)))
			{
				return 0.6f;
			}
			return 0.3f;
		}
		int num = currentPawn.relations.OpinionOf(relatedPawn);
		if (num > 50)
		{
			return 0.5f;
		}
		if (num > 20)
		{
			return 0.3f;
		}
		if (num < -20)
		{
			return 0.2f;
		}
		return 0f;
	}

	private static float GetLayerBonus(MemoryLayer layer)
	{
		return layer switch
		{
			MemoryLayer.Active => 1f,
			MemoryLayer.Situational => 0.7f,
			MemoryLayer.EventLog => 0.4f,
			MemoryLayer.Archive => 0.2f,
			_ => 0f,
		};
	}

	private static bool ShouldIncludeArchive(string context)
	{
		if (string.IsNullOrEmpty(context))
		{
			return false;
		}
		string[] array = new string[8] { "the past", "before", "used to", "remember", "memor", "history", "back then", "at that time" };
		foreach (string value in array)
		{
			if (context.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	private static List<string> ExtractKeywords(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return new List<string>();
		}
		if (text.Length > 500)
		{
			text = text.Substring(0, 500);
		}
		List<WeightedKeyword> list = SuperKeywordEngine.ExtractKeywords(text);
		if (list.Count == 0)
		{
			return new List<string>();
		}
		List<WeightedKeyword> source = list.OrderByDescending((WeightedKeyword kw) => kw.Word.Length).ThenBy((WeightedKeyword kw) => kw.Word, StringComparer.Ordinal).ToList();
		List<WeightedKeyword> source2 = source.Take(10).ToList();
		List<WeightedKeyword> list2 = source.Skip(10).ToList();
		List<WeightedKeyword> source3 = new List<WeightedKeyword>();
		if (list2.Count > 0)
		{
			source3 = list2.OrderBy((WeightedKeyword kw) => kw.Word, StringComparer.Ordinal).Take(10).ToList();
		}
		List<string> list3 = new List<string>();
		list3.AddRange(source2.Select((WeightedKeyword kw) => kw.Word));
		list3.AddRange(source3.Select((WeightedKeyword kw) => kw.Word));
		return list3;
	}
}
