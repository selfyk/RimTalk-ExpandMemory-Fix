using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimTalk.Memory;

public static class AdvancedScoringSystem
{
	public enum ConversationSceneType
	{
		Casual,
		EmotionalTalk,
		WorkDiscussion,
		HistoryRecall,
		Emergency,
		Introduction
	}

	public class ScoringWeights
	{
		public float ContextRelevance = 0.4f;

		public float Recency = 0.2f;

		public float Importance = 0.2f;

		public float Diversity = 0.1f;

		public float LayerPriority = 0.1f;

		public float EmotionalBoost = 1.3f;

		public float RelationshipBoost = 1.2f;

		public float ConversationBoost = 1.1f;
	}

	public class ContextFeatures
	{
		public List<string> Keywords = new List<string>();

		public List<string> Entities = new List<string>();

		public List<string> Topics = new List<string>();

		public HashSet<string> EmotionWords = new HashSet<string>();

		public ConversationSceneType Scene;
	}

	private static ScoringWeights defaultWeights = new ScoringWeights();

	public static List<ScoredItem<MemoryEntry>> ScoreMemories(List<MemoryEntry> memories, string context, Pawn speaker = null, Pawn listener = null)
	{
		if (memories == null || memories.Count == 0)
		{
			return new List<ScoredItem<MemoryEntry>>();
		}
		ScoringWeights weights = AdjustWeightsForScene(IdentifyScene(context), defaultWeights);
		ContextFeatures features = ExtractContextFeatures(context, speaker, listener);
		List<ScoredItem<MemoryEntry>> list = new List<ScoredItem<MemoryEntry>>();
		foreach (MemoryEntry memory in memories)
		{
			float score = ScoreSingleMemory(memory, features, weights, speaker, listener);
			list.Add(new ScoredItem<MemoryEntry>
			{
				Item = memory,
				Score = score,
				Breakdown = new ScoreBreakdown
				{
					ContextRelevance = CalculateContextRelevance(memory, features),
					Recency = CalculateRecency(memory),
					Importance = memory.Importance,
					Diversity = 0f,
					LayerPriority = GetLayerPriority(memory.Layer)
				}
			});
		}
		ApplyDiversityBoost(list);
		return list.OrderByDescending((ScoredItem<MemoryEntry> s) => s.Score).ToList();
	}

	public static List<ScoredItem<CommonKnowledgeEntry>> ScoreKnowledge(List<CommonKnowledgeEntry> knowledge, string context, Pawn speaker = null, Pawn listener = null)
	{
		if (knowledge == null || knowledge.Count == 0)
		{
			return new List<ScoredItem<CommonKnowledgeEntry>>();
		}
		ContextFeatures features = ExtractContextFeatures(context, speaker, listener);
		List<ScoredItem<CommonKnowledgeEntry>> list = new List<ScoredItem<CommonKnowledgeEntry>>();
		foreach (CommonKnowledgeEntry item in knowledge)
		{
			if (item.isEnabled)
			{
				float score = ScoreSingleKnowledge(item, features, speaker);
				list.Add(new ScoredItem<CommonKnowledgeEntry>
				{
					Item = item,
					Score = score,
					Breakdown = new ScoreBreakdown
					{
						ContextRelevance = CalculateKnowledgeRelevance(item, features),
						Importance = item.importance,
						Diversity = 0f
					}
				});
			}
		}
		ApplyDiversityBoost(list);
		return list.OrderByDescending((ScoredItem<CommonKnowledgeEntry> s) => s.Score).ToList();
	}

	private static ConversationSceneType IdentifyScene(string context)
	{
		if (string.IsNullOrEmpty(context))
		{
			return ConversationSceneType.Casual;
		}
		context = context.ToLower();
		if (ContainsAny(context, new string[7] { " raid", "enem", "danger", "bleeding", " dying", "hurry", "rescue" }))
		{
			return ConversationSceneType.Emergency;
		}
		if (ContainsAny(context, new string[6] { "in the past", "used to", "back when", "remember", "back then", "at that time" }))
		{
			return ConversationSceneType.HistoryRecall;
		}
		if (ContainsAny(context, new string[7] { "feel", "mood", "upset", "happy", "wish", "love", " hate" }))
		{
			return ConversationSceneType.EmotionalTalk;
		}
		if (ContainsAny(context, new string[6] { "work", "task", "build", "plant", "research", "haul" }))
		{
			return ConversationSceneType.WorkDiscussion;
		}
		if (ContainsAny(context, new string[5] { "who are you", "your name", "come from", "background", "good at" }))
		{
			return ConversationSceneType.Introduction;
		}
		return ConversationSceneType.Casual;
	}

	private static ScoringWeights AdjustWeightsForScene(ConversationSceneType scene, ScoringWeights baseWeights)
	{
		ScoringWeights scoringWeights = new ScoringWeights
		{
			ContextRelevance = baseWeights.ContextRelevance,
			Recency = baseWeights.Recency,
			Importance = baseWeights.Importance,
			Diversity = baseWeights.Diversity,
			LayerPriority = baseWeights.LayerPriority
		};
		switch (scene)
		{
		case ConversationSceneType.Emergency:
			scoringWeights.Recency = 0.5f;
			scoringWeights.ContextRelevance = 0.3f;
			scoringWeights.Importance = 0.15f;
			break;
		case ConversationSceneType.HistoryRecall:
			scoringWeights.Recency = 0.1f;
			scoringWeights.LayerPriority = 0.25f;
			scoringWeights.ContextRelevance = 0.45f;
			break;
		case ConversationSceneType.EmotionalTalk:
			scoringWeights.EmotionalBoost = 1.5f;
			scoringWeights.RelationshipBoost = 1.4f;
			break;
		case ConversationSceneType.WorkDiscussion:
			scoringWeights.ContextRelevance = 0.5f;
			scoringWeights.Recency = 0.25f;
			break;
		case ConversationSceneType.Introduction:
			scoringWeights.LayerPriority = 0.3f;
			scoringWeights.ContextRelevance = 0.35f;
			scoringWeights.Importance = 0.25f;
			break;
		}
		return scoringWeights;
	}

	private static ContextFeatures ExtractContextFeatures(string context, Pawn speaker, Pawn listener)
	{
		ContextFeatures contextFeatures = new ContextFeatures
		{
			Scene = IdentifyScene(context)
		};
		if (string.IsNullOrEmpty(context))
		{
			return contextFeatures;
		}
		contextFeatures.Keywords = ExtractImportantKeywords(context);
		if (speaker != null)
		{
			contextFeatures.Entities.Add(((Entity)speaker).LabelShort);
		}
		if (listener != null && listener != speaker)
		{
			contextFeatures.Entities.Add(((Entity)listener).LabelShort);
		}
		contextFeatures.Topics = ExtractTopics(context);
		contextFeatures.EmotionWords = ExtractEmotionWords(context);
		return contextFeatures;
	}

	private static List<string> ExtractImportantKeywords(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return new List<string>();
		}
		return (from k in SuperKeywordEngine.ExtractKeywords(text, 30)
			select k.Word).ToList();
	}

	private static List<string> ExtractTopics(string context)
	{
		List<string> list = new List<string>();
		if (ContainsAny(context, new string[4] { "work", "task", "build", "plant" }))
		{
			list.Add("work");
		}
		if (ContainsAny(context, new string[4] { "combat", " raid", "enem", "weapon" }))
		{
			list.Add("combat");
		}
		if (ContainsAny(context, new string[4] { "chat", "friend", "relationship", "love" }))
		{
			list.Add("social");
		}
		if (ContainsAny(context, new string[4] { "injur", "doctor", "sick", "health" }))
		{
			list.Add("health");
		}
		return list;
	}

	private static HashSet<string> ExtractEmotionWords(string context)
	{
		HashSet<string> hashSet = new HashSet<string>();
		string[] array = new string[16]
		{
			"happy", "glad", "joy", "cheerful", "upset", " sad", "heartbroken", "in pain", "angry", "furious",
			"annoyed", " hate", "afraid", "fear", "worried", "anxious"
		};
		foreach (string text in array)
		{
			if (context.Contains(text))
			{
				hashSet.Add(text);
			}
		}
		return hashSet;
	}

	private static float ScoreSingleMemory(MemoryEntry memory, ContextFeatures features, ScoringWeights weights, Pawn speaker, Pawn listener)
	{
		float num = CalculateContextRelevance(memory, features);
		float num2 = 0f + num * weights.ContextRelevance;
		float num3 = CalculateRecency(memory);
		float num4 = num2 + num3 * weights.Recency + memory.Importance * weights.Importance;
		float layerPriority = GetLayerPriority(memory.Layer);
		float num5 = num4 + layerPriority * weights.LayerPriority;
		float typeBoost = GetTypeBoost(memory.Type, weights);
		float num6 = num5 * typeBoost;
		if (memory.IsPinned)
		{
			num6 *= 1.5f;
		}
		if (memory.IsUserEdited)
		{
			num6 *= 1.3f;
		}
		if (!string.IsNullOrEmpty(memory.relatedPawnName) && listener != null && memory.relatedPawnName == ((Entity)listener).LabelShort)
		{
			num6 *= 1.2f;
		}
		return num6;
	}

	private static float ScoreSingleKnowledge(CommonKnowledgeEntry entry, ContextFeatures features, Pawn speaker)
	{
		float num = CalculateKnowledgeRelevance(entry, features);
		return 0f + num * 0.6f + entry.importance * 0.4f;
	}

	private static float CalculateContextRelevance(MemoryEntry memory, ContextFeatures features)
	{
		float num = 0f;
		int num2 = 0;
		int num3 = 0;
		if (memory.keywords != null && memory.keywords.Count > 0)
		{
			int num4 = memory.keywords.Intersect(features.Keywords).Count();
			if (features.Keywords.Count > 0)
			{
				num += (float)num4 / (float)features.Keywords.Count * 0.4f;
				num2 += num4;
				num3 += features.Keywords.Count;
			}
		}
		foreach (string item in features.Keywords.Take(10))
		{
			if (memory.Content.Contains(item))
			{
				num += 0.1f;
			}
		}
		foreach (string topic in features.Topics)
		{
			if (memory.tags.Contains(topic) || memory.Content.Contains(topic))
			{
				num += 0.15f;
			}
		}
		if (memory.Type == MemoryType.Emotion)
		{
			foreach (string emotionWord in features.EmotionWords)
			{
				if (memory.Content.Contains(emotionWord))
				{
					num += 0.2f;
				}
			}
		}
		return Math.Min(num, 1f);
	}

	private static float CalculateKnowledgeRelevance(CommonKnowledgeEntry entry, ContextFeatures features)
	{
		float num = 0f;
		foreach (string tag in entry.GetTags())
		{
			if (GenCollection.Any<string>(features.Topics, (Predicate<string>)((string t) => t.Contains(tag) || tag.Contains(t))))
			{
				num += 0.3f;
			}
		}
		int num2 = 0;
		foreach (string item in features.Keywords.Take(15))
		{
			if (entry.content.Contains(item))
			{
				num2++;
			}
		}
		if (features.Keywords.Count > 0)
		{
			num += (float)num2 / (float)features.Keywords.Count * 0.5f;
		}
		return Math.Min(num, 1f);
	}

	private static float CalculateRecency(MemoryEntry memory)
	{
		int num = Find.TickManager.TicksGame - memory.GameTick;
		if (num < 2500)
		{
			return 1f;
		}
		if (num < 15000)
		{
			return 0.9f;
		}
		if (num < 60000)
		{
			return 0.7f;
		}
		if (num < 300000)
		{
			return 0.5f;
		}
		if (num < 900000)
		{
			return 0.3f;
		}
		return 0.1f;
	}

	private static float GetLayerPriority(MemoryLayer layer)
	{
		return layer switch
		{
			MemoryLayer.Active => 1f, 
			MemoryLayer.Situational => 0.8f, 
			MemoryLayer.EventLog => 0.5f, 
			MemoryLayer.Archive => 0.3f, 
			_ => 0f, 
		};
	}

	private static float GetTypeBoost(MemoryType type, ScoringWeights weights)
	{
		return type switch
		{
			MemoryType.Emotion => weights.EmotionalBoost, 
			MemoryType.Relationship => weights.RelationshipBoost, 
			MemoryType.Conversation => weights.ConversationBoost, 
			_ => 1f, 
		};
	}

	private static void ApplyDiversityBoost<T>(List<ScoredItem<T>> scored) where T : class
	{
		if (scored.Count == 0)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (ScoredItem<T> item in scored)
		{
			string itemType = GetItemType(item.Item);
			if (!dictionary.ContainsKey(itemType))
			{
				dictionary[itemType] = 0;
			}
			dictionary[itemType]++;
			float num = 1f / (1f + (float)dictionary[itemType] * 0.1f);
			item.Breakdown.Diversity = num - 1f;
			item.Score *= num;
		}
	}

	private static string GetItemType(object item)
	{
		if (item is MemoryEntry memoryEntry)
		{
			return memoryEntry.Type.ToString();
		}
		if (item is CommonKnowledgeEntry commonKnowledgeEntry)
		{
			return commonKnowledgeEntry.GetTags().FirstOrDefault() ?? "unknown";
		}
		return "unknown";
	}

	private static bool ContainsAny(string text, string[] keywords)
	{
		foreach (string value in keywords)
		{
			if (text.Contains(value))
			{
				return true;
			}
		}
		return false;
	}
}
