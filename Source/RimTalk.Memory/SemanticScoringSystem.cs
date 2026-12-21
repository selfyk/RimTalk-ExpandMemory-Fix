using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RimTalk.Memory.AI;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public static class SemanticScoringSystem
{
	public static List<ScoredItem<MemoryEntry>> ScoreMemoriesWithSemantics(List<MemoryEntry> memories, string context, Pawn speaker = null, Pawn listener = null)
	{
		if (memories == null || memories.Count == 0)
		{
			return new List<ScoredItem<MemoryEntry>>();
		}
		List<ScoredItem<MemoryEntry>> list = AdvancedScoringSystem.ScoreMemories(memories, context, speaker, listener);
		int count = Math.Max(10, list.Count / 2);
		List<ScoredItem<MemoryEntry>> topCandidates = list.Take(count).ToList();
		if (0 == 0 || !EmbeddingService.IsAvailable())
		{
			return topCandidates;
		}
		Task<List<ScoredItem<MemoryEntry>>> task = Task.Run(async () => await ApplySemanticScoringAsync(topCandidates, context));
		if (task.Wait(800))
		{
			List<ScoredItem<MemoryEntry>> result = task.Result;
			if (result != null && result.Count > 0)
			{
				if (Prefs.DevMode && UnityEngine.Random.value < 0.1f)
				{
					Log.Message($"[Semantic Scoring] Success: {result.Count} memories");
				}
				return result;
			}
		}
		else if (Prefs.DevMode && UnityEngine.Random.value < 0.1f)
		{
			Log.Warning("[Semantic Scoring] Timeout, using keyword fallback");
		}
		return topCandidates;
	}

	private static async Task<List<ScoredItem<MemoryEntry>>> ApplySemanticScoringAsync(List<ScoredItem<MemoryEntry>> candidates, string context)
	{
		_ = 1;
		try
		{
			float[] contextEmbedding = await EmbeddingService.GetEmbeddingAsync(context);
			if (contextEmbedding == null)
			{
				Log.Warning("[Semantic Scoring] Failed to get context embedding");
				return candidates;
			}
			foreach (ScoredItem<MemoryEntry> scored in candidates)
			{
				try
				{
					float[] array = await EmbeddingService.GetEmbeddingAsync(scored.Item.Content);
					if (array != null)
					{
						float num = EmbeddingService.CosineSimilarity(contextEmbedding, array);
						float score = scored.Score * 0.7f + num * 0.3f;
						scored.Score = score;
						if (scored.Breakdown != null)
						{
							scored.Breakdown.TypeBoost = num;
						}
					}
				}
				catch (Exception ex)
				{
					Log.Warning("[Semantic Scoring] Failed to score memory: " + ex.Message);
				}
			}
			return candidates.OrderByDescending((ScoredItem<MemoryEntry> s) => s.Score).ToList();
		}
		catch (Exception ex2)
		{
			Log.Error("[Semantic Scoring] Error: " + ex2.Message);
			return candidates;
		}
	}

	public static List<ScoredItem<CommonKnowledgeEntry>> ScoreKnowledgeWithSemantics(List<CommonKnowledgeEntry> knowledge, string context, Pawn speaker = null, Pawn listener = null)
	{
		if (knowledge == null || knowledge.Count == 0)
		{
			return new List<ScoredItem<CommonKnowledgeEntry>>();
		}
		List<ScoredItem<CommonKnowledgeEntry>> list = AdvancedScoringSystem.ScoreKnowledge(knowledge, context, speaker, listener);
		int count = Math.Max(5, list.Count / 2);
		List<ScoredItem<CommonKnowledgeEntry>> topCandidates = list.Take(count).ToList();
		if (0 == 0 || !EmbeddingService.IsAvailable())
		{
			return topCandidates;
		}
		Task<List<ScoredItem<CommonKnowledgeEntry>>> task = Task.Run(async () => await ApplySemanticScoringToKnowledgeAsync(topCandidates, context));
		if (task.Wait(800))
		{
			List<ScoredItem<CommonKnowledgeEntry>> result = task.Result;
			if (result != null && result.Count > 0)
			{
				if (Prefs.DevMode && UnityEngine.Random.value < 0.1f)
				{
					Log.Message($"[Semantic Scoring] Success: {result.Count} knowledge");
				}
				return result;
			}
		}
		else if (Prefs.DevMode && UnityEngine.Random.value < 0.1f)
		{
			Log.Warning("[Semantic Scoring] Timeout, using keyword fallback");
		}
		return topCandidates;
	}

	private static async Task<List<ScoredItem<CommonKnowledgeEntry>>> ApplySemanticScoringToKnowledgeAsync(List<ScoredItem<CommonKnowledgeEntry>> candidates, string context)
	{
		_ = 1;
		try
		{
			float[] contextEmbedding = await EmbeddingService.GetEmbeddingAsync(context);
			if (contextEmbedding == null)
			{
				return candidates;
			}
			foreach (ScoredItem<CommonKnowledgeEntry> scored in candidates)
			{
				try
				{
					float[] array = await EmbeddingService.GetEmbeddingAsync(scored.Item.content);
					if (array != null)
					{
						float num = EmbeddingService.CosineSimilarity(contextEmbedding, array);
						float score = scored.Score * 0.6f + num * 0.4f;
						scored.Score = score;
					}
				}
				catch (Exception ex)
				{
					Log.Warning("[Semantic Scoring] Failed to score knowledge: " + ex.Message);
				}
			}
			return candidates.OrderByDescending((ScoredItem<CommonKnowledgeEntry> s) => s.Score).ToList();
		}
		catch (Exception ex2)
		{
			Log.Error("[Semantic Scoring] Error: " + ex2.Message);
			return candidates;
		}
	}

	public static async Task PrewarmEmbeddingCacheAsync(FourLayerMemoryComp memoryComp)
	{
		if (memoryComp == null || !EmbeddingService.IsAvailable())
		{
			return;
		}
		try
		{
			List<MemoryEntry> list = new List<MemoryEntry>();
			list.AddRange(memoryComp.SituationalMemories.Where((MemoryEntry m) => m.Importance > 0.7f));
			list.AddRange(memoryComp.EventLogMemories.Where((MemoryEntry m) => m.Importance > 0.7f));
			list.AddRange(from m in memoryComp.ArchiveMemories.Take(10)
						  where m.Importance > 0.7f
						  select m);
			if (list.Count != 0)
			{
				List<string> list2 = (from m in list.Take(20)
									  select m.Content).ToList();
				if (Prefs.DevMode)
				{
					Log.Message($"[Semantic Scoring] Prewarming {list2.Count} memory embeddings...");
				}
				await EmbeddingService.GetEmbeddingsBatchAsync(list2);
				if (Prefs.DevMode)
				{
					Log.Message("[Semantic Scoring] Prewarm complete");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[Semantic Scoring] Prewarm error: " + ex.Message);
		}
	}
}
