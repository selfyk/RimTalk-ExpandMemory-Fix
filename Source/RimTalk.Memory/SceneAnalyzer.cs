using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimTalk.Memory;

public static class SceneAnalyzer
{
	private static readonly Dictionary<SceneType, List<string>> SceneKeywords = new Dictionary<SceneType, List<string>>
	{
		{
			SceneType.Combat,
			new List<string>
			{
				"raider", "raid", "assault", "attack", "battle", "combat", "fight", "hostile", "enemy", "siege",
				"invasion", "defend", "defense", "hurt", "injured", "injury", "wound", " dying", "death", "died",
				"killed", "blood", "bleeding", "collapsed", "downed", "knocked out", "unconscious", "rifle", "weapon", "pistol",
				"gun", "shot", "shoot", "grenade", "explosion", "sandbag", "cover", "flee", "retreat", "ambush",
				"reinforcement"
			}
		},
		{
			SceneType.Social,
			new List<string>
			{
				"gossip", "chat", "talk", "chitchat", "conversation", "says", "said", "tells", "told", "question",
				"asked", "answer", "replied", "fond of", "like", "crush", "love", "dislike", "hate", "buddy",
				"friend", "romance", "lover", "partner", "spouse", "bond", "relationship", "feud", "friendship", "insult",
				"argument", "apolog", "reconcile", "glad", "happy", "cheer", "joyful", "grief", "sad", "lonely",
				"upset", "furious", "angry", "annoyed", "mad", "worried", "anxious", "jealous", "mood", "trust",
				"feel", "laugh", "emotion"
			}
		},
		{
			SceneType.Work,
			new List<string>
			{
				"built", "construct", "floor", "building", "tailor", "craft", "smelt", "manufacture", "fix", "repair",
				"uninstall", "deconstruct", "sow", "plant", "grow", "harvest", "farm", "crop", "garden", "field",
				"quarry", "mining", "drill", "dig", "carry", "haul", "stockpile", "transport", "shelf", "storage",
				"sweep", "clean", "butcher", "cook", "cooking", "work", "meal", "chore", "food"
			}
		},
		{
			SceneType.Medical,
			new List<string>
			{
				"doctor", "treat", "medicine", "medical", "surgeon", "surgery", "implant", "operation", "stitch", "bandage",
				"nurse", "tend", "patient", "care", "sick", "disease", "illness", "plague", "infection", "toxic",
				"fever", "sore", "pain", "crippled", "disability", "hospital", "health", "bed rest", "recover", "remedy",
				"heal", "malaria", "rehabilitation"
			}
		},
		{
			SceneType.Research,
			new List<string>
			{
				"study", "research", "science", "technology", "prototype", "invention", "theory", "breakthrough", "figure out", "discovery",
				"techprint", "experiment", "lesson", "learn", "exercise", "train", "rehearse", "practice", "talent", "skill",
				"progress", "improve", "expert", "master", "book", "knowledge", "school", "teach"
			}
		},
		{
			SceneType.Event,
			new List<string>
			{
				"bride", "wedding", "married", "marry", "propose", "engaged", "anniversary", "birthday", "feast", "celebrate",
				"concert", "party", "mourning", "funeral", "buried", "burial", "ritual", "memorial", "speech", "ceremony",
				"holiday", "festival", "gathering", "event"
			}
		}
	};

	private static readonly Dictionary<SceneType, float> ScenePriority = new Dictionary<SceneType, float>
	{
		{
			SceneType.Combat,
			1f
		},
		{
			SceneType.Medical,
			0.9f
		},
		{
			SceneType.Event,
			0.85f
		},
		{
			SceneType.Social,
			0.7f
		},
		{
			SceneType.Research,
			0.6f
		},
		{
			SceneType.Work,
			0.5f
		},
		{
			SceneType.Neutral,
			0.3f
		}
	};

	public static SceneAnalysisResult AnalyzeScene(string context)
	{
		if (string.IsNullOrEmpty(context))
		{
			return new SceneAnalysisResult
			{
				PrimaryScene = SceneType.Neutral,
				SceneScores = new Dictionary<SceneType, float> { 
				{
					SceneType.Neutral,
					1f
				} },
				Confidence = 0f
			};
		}
		string lowerContext = context.ToLower();
		Dictionary<SceneType, float> dictionary = new Dictionary<SceneType, float>();
		foreach (KeyValuePair<SceneType, List<string>> sceneKeyword in SceneKeywords)
		{
			SceneType key = sceneKeyword.Key;
			List<string> value = sceneKeyword.Value;
			int num = GenCollection.Count<string>(value, (Predicate<string>)((string kw) => lowerContext.Contains(kw.ToLower())));
			float num2 = ((num > 0) ? ((float)num / (float)value.Count) : 0f);
			num2 *= ScenePriority[key];
			if (num2 > 0f)
			{
				dictionary[key] = num2;
			}
		}
		if (dictionary.Count == 0)
		{
			return new SceneAnalysisResult
			{
				PrimaryScene = SceneType.Neutral,
				SceneScores = new Dictionary<SceneType, float> { 
				{
					SceneType.Neutral,
					1f
				} },
				Confidence = 0f
			};
		}
		float totalScore = dictionary.Values.Sum();
		Dictionary<SceneType, float> dictionary2 = dictionary.ToDictionary((KeyValuePair<SceneType, float> kvp) => kvp.Key, (KeyValuePair<SceneType, float> kvp) => kvp.Value / totalScore);
		KeyValuePair<SceneType, float> keyValuePair = dictionary2.OrderByDescending((KeyValuePair<SceneType, float> kvp) => kvp.Value).First();
		float value2 = keyValuePair.Value;
		return new SceneAnalysisResult
		{
			PrimaryScene = keyValuePair.Key,
			SceneScores = dictionary2,
			Confidence = value2
		};
	}

	public static DynamicWeights GetDynamicWeights(SceneType scene, float confidence = 1f)
	{
		DynamicWeights dynamicWeights = new DynamicWeights();
		switch (scene)
		{
		case SceneType.Combat:
			dynamicWeights.TimeDecay = 0.8f;
			dynamicWeights.Importance = 0.5f;
			dynamicWeights.KeywordMatch = 0.4f;
			dynamicWeights.RelationshipBonus = 0.1f;
			dynamicWeights.RecencyWindow = 15000;
			break;
		case SceneType.Social:
			dynamicWeights.TimeDecay = 0.05f;
			dynamicWeights.Importance = 0.2f;
			dynamicWeights.KeywordMatch = 0.25f;
			dynamicWeights.RelationshipBonus = 0.6f;
			dynamicWeights.RecencyWindow = 1800000;
			break;
		case SceneType.Work:
			dynamicWeights.TimeDecay = 0.3f;
			dynamicWeights.Importance = 0.3f;
			dynamicWeights.KeywordMatch = 0.35f;
			dynamicWeights.RelationshipBonus = 0.15f;
			dynamicWeights.RecencyWindow = 180000;
			break;
		case SceneType.Medical:
			dynamicWeights.TimeDecay = 0.15f;
			dynamicWeights.Importance = 0.45f;
			dynamicWeights.KeywordMatch = 0.35f;
			dynamicWeights.RelationshipBonus = 0.2f;
			dynamicWeights.RecencyWindow = 420000;
			break;
		case SceneType.Research:
			dynamicWeights.TimeDecay = 0.02f;
			dynamicWeights.Importance = 0.4f;
			dynamicWeights.KeywordMatch = 0.4f;
			dynamicWeights.RelationshipBonus = 0.1f;
			dynamicWeights.RecencyWindow = 3600000;
			break;
		case SceneType.Event:
			dynamicWeights.TimeDecay = 0.1f;
			dynamicWeights.Importance = 0.5f;
			dynamicWeights.KeywordMatch = 0.3f;
			dynamicWeights.RelationshipBonus = 0.4f;
			dynamicWeights.RecencyWindow = 900000;
			break;
		default:
			dynamicWeights.TimeDecay = 0.25f;
			dynamicWeights.Importance = 0.3f;
			dynamicWeights.KeywordMatch = 0.3f;
			dynamicWeights.RelationshipBonus = 0.25f;
			dynamicWeights.RecencyWindow = 240000;
			break;
		}
		if (confidence < 0.6f)
		{
			float t = 1f - confidence;
			DynamicWeights dynamicWeights2 = GetDynamicWeights(SceneType.Neutral);
			dynamicWeights.TimeDecay = Lerp(dynamicWeights.TimeDecay, dynamicWeights2.TimeDecay, t);
			dynamicWeights.Importance = Lerp(dynamicWeights.Importance, dynamicWeights2.Importance, t);
			dynamicWeights.KeywordMatch = Lerp(dynamicWeights.KeywordMatch, dynamicWeights2.KeywordMatch, t);
			dynamicWeights.RelationshipBonus = Lerp(dynamicWeights.RelationshipBonus, dynamicWeights2.RelationshipBonus, t);
		}
		return dynamicWeights;
	}

	private static float Lerp(float a, float b, float t)
	{
		return a + (b - a) * t;
	}

	public static string GetSceneDisplayName(SceneType scene)
	{
		return scene switch
		{
			SceneType.Combat => "Combat / emergency", 
			SceneType.Social => "Social / emotional", 
			SceneType.Work => "Work / daily life", 
			SceneType.Medical => "Medical / health", 
			SceneType.Research => "Research / learning", 
			SceneType.Event => "Special event", 
			SceneType.Neutral => "Neutral / general", 
			_ => "Unknown", 
		};
	}
}
