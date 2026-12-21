using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Verse;

namespace RimTalk.Memory;

public static class SuperKeywordEngine
{
	private static readonly Regex EnglishWordRegex = new Regex("\\b[a-zA-Z][a-zA-Z0-9]{1,}\\b", RegexOptions.Compiled);

	private static readonly HashSet<string> StopWords = new HashSet<string>
	{
		"that", "with", "have", "this", "from", "they", "will", "would", "there", "their",
		"what", "about", "which", "when", "your", "them", "been", "were", "into", "than",
		"then", "some", "could", "other", "only", "just", "also", "very", "much", "more",
		"most", "here", "over", "such", "even", "does", "done", "being", "because", "while",
		"where", "after", "before", "these", "those", "each", "every", "both", "many", "should",
		"might", "must", "still", "well", "really", "going", "want", "need", "know", "think",
		"thing", "something", "anything", "nothing", "someone", "also", "yeah"
	};

	private static readonly HashSet<string> ImportantPrefixes = new HashSet<string>
	{
		"kill", "dead", "wound", "colon", "fight", "injur", "death", "love", "friend", "hate",
		"quest", "build", "plant", "mine", "research", "medic", "raid", "defen", "trade", "negotia"
	};

	public static List<WeightedKeyword> ExtractKeywords(string text, int maxKeywords = 100)
	{
		if (string.IsNullOrEmpty(text))
		{
			return new List<WeightedKeyword>();
		}
		if (text.Length > 500)
		{
			text = text.Substring(0, 500);
		}
		Dictionary<string, KeywordScore> dictionary = new Dictionary<string, KeywordScore>();
		ExtractEnglishWords(text, dictionary);
		ExtractChineseWords(text, dictionary);
		int num = dictionary.Values.Sum((KeywordScore s) => s.Frequency);
		foreach (KeywordScore value in dictionary.Values)
		{
			float num2 = (float)value.Frequency / (float)num;
			float num3 = 1f + (float)(value.Length - 2) * 0.3f;
			float num4 = 1f - (float)value.FirstPosition / (float)text.Length * 0.3f;
			float num5 = 1f;
			foreach (string importantPrefix in ImportantPrefixes)
			{
				if (value.Word.StartsWith(importantPrefix))
				{
					num5 = 1.5f;
					break;
				}
			}
			value.Weight = num2 * num3 * num4 * num5;
		}
		return (from s in dictionary.Values.OrderByDescending((KeywordScore s) => s.Weight).ThenBy((KeywordScore s) => s.Word, StringComparer.Ordinal).Take(maxKeywords)
			select new WeightedKeyword
			{
				Word = s.Word,
				Weight = s.Weight
			}).ToList();
	}

	private static void ExtractEnglishWords(string text, Dictionary<string, KeywordScore> keywordScores)
	{
		foreach (Match item in EnglishWordRegex.Matches(text))
		{
			string value = item.Value;
			int index = item.Index;
			if (!IsLowQualityKeyword(value) && !StopWords.Contains(value.ToLower()))
			{
				if (!keywordScores.ContainsKey(value))
				{
					keywordScores[value] = new KeywordScore
					{
						Word = value,
						Length = value.Length,
						FirstPosition = index
					};
				}
				keywordScores[value].Frequency++;
			}
		}
	}

	private static void ExtractChineseWords(string text, Dictionary<string, KeywordScore> keywordScores)
	{
		for (int i = 2; i <= 6; i++)
		{
			for (int j = 0; j <= text.Length - i; j++)
			{
				string text2 = text.Substring(j, i);
				if (ContainsChinese(text2) && !StopWords.Contains(text2))
				{
					if (!keywordScores.ContainsKey(text2))
					{
						keywordScores[text2] = new KeywordScore
						{
							Word = text2,
							Length = i,
							FirstPosition = j
						};
					}
					keywordScores[text2].Frequency++;
				}
			}
		}
	}

	private static bool ContainsChinese(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		foreach (char c in text)
		{
			if (c >= '一' && c <= '龥')
			{
				return true;
			}
		}
		return false;
	}

	public static float CalculateBM25Score(List<WeightedKeyword> queryKeywords, string document, List<string> documentKeywords, float k1 = 1.5f, float b = 0.75f)
	{
		if (queryKeywords.Count == 0 || string.IsNullOrEmpty(document))
		{
			return 0f;
		}
		float num = 0f;
		int length = document.Length;
		float num2 = 100f;
		foreach (WeightedKeyword queryKw in queryKeywords)
		{
			int num3 = GenCollection.Count<string>(documentKeywords, (Predicate<string>)((string kw) => kw == queryKw.Word));
			if (num3 != 0)
			{
				float num4 = (float)Math.Log(1.0 + 1.0 / ((double)num3 + 0.5));
				float num5 = (float)num3 * (k1 + 1f) / ((float)num3 + k1 * (1f - b + b * (float)length / num2));
				num += num4 * num5 * queryKw.Weight;
			}
		}
		return num;
	}

	public static bool FuzzyMatch(string word1, string word2, float threshold = 0.8f)
	{
		if (word1 == word2)
		{
			return true;
		}
		int num = LevenshteinDistance(word1, word2);
		int num2 = Math.Max(word1.Length, word2.Length);
		return 1f - (float)num / (float)num2 >= threshold;
	}

	private static int LevenshteinDistance(string s, string t)
	{
		int length = s.Length;
		int length2 = t.Length;
		int[,] array = new int[length + 1, length2 + 1];
		if (length == 0)
		{
			return length2;
		}
		if (length2 == 0)
		{
			return length;
		}
		for (int i = 0; i <= length; i++)
		{
			array[i, 0] = i;
		}
		for (int j = 0; j <= length2; j++)
		{
			array[0, j] = j;
		}
		for (int k = 1; k <= length; k++)
		{
			for (int l = 1; l <= length2; l++)
			{
				int num = ((t[l - 1] != s[k - 1]) ? 1 : 0);
				array[k, l] = Math.Min(Math.Min(array[k - 1, l] + 1, array[k, l - 1] + 1), array[k - 1, l - 1] + num);
			}
		}
		return array[length, length2];
	}

	private static bool IsLowQualityKeyword(string word)
	{
		if (string.IsNullOrEmpty(word))
		{
			return true;
		}
		if (word.Length <= 2 && word.All(char.IsDigit))
		{
			return true;
		}
		if (word.Length <= 3 && word.All((char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')) && !new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "AI", "HP", "DPS", "XP", "UI", "API", "CPU", "GPU", "RAM", "SSD" }.Contains(word))
		{
			return true;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"tion", "ment", "ing", "ed", "er", "ly", "ness", "ity", "able", "ible",
			"al", "ful", "less", "ous", "ive", "ant", "ent", "ism", "ist", "ship"
		};
		if (word.Length <= 4 && hashSet.Contains(word))
		{
			return true;
		}
		if (word.Length == 2)
		{
			bool flag = word.Any(char.IsDigit);
			bool flag2 = word.Any((char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'));
			if (flag & flag2)
			{
				return true;
			}
		}
		if (word.All((char c) => !char.IsLetterOrDigit(c)))
		{
			return true;
		}
		if (word.Trim().Length == 1)
		{
			return true;
		}
		return false;
	}
}
