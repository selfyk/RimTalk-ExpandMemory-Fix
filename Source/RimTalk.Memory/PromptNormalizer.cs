using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory;

public static class PromptNormalizer
{
	private sealed class NormalizerSnapshot
	{
		public readonly List<RimTalkMemoryPatchSettings.ReplacementRule> Rules;

		public readonly Dictionary<string, Regex> Cache;

		public NormalizerSnapshot(List<RimTalkMemoryPatchSettings.ReplacementRule> rules, Dictionary<string, Regex> cache)
		{
			Rules = rules;
			Cache = cache;
		}
	}

	private static volatile NormalizerSnapshot _snapshot = new NormalizerSnapshot(new List<RimTalkMemoryPatchSettings.ReplacementRule>(), new Dictionary<string, Regex>());

	public static void UpdateRules(List<RimTalkMemoryPatchSettings.ReplacementRule> rules)
	{
		List<RimTalkMemoryPatchSettings.ReplacementRule> list = ((rules == null) ? new List<RimTalkMemoryPatchSettings.ReplacementRule>() : rules.Where((RimTalkMemoryPatchSettings.ReplacementRule r) => r?.isEnabled ?? false).ToList());
		Dictionary<string, Regex> dictionary = new Dictionary<string, Regex>();
		foreach (RimTalkMemoryPatchSettings.ReplacementRule item in list)
		{
			if (!string.IsNullOrEmpty(item.pattern))
			{
				try
				{
					Regex value = new Regex(item.pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
					dictionary[item.pattern] = value;
				}
				catch (Exception ex)
				{
					Log.Warning("[PromptNormalizer] Invalid regex pattern '" + item.pattern + "': " + ex.Message);
				}
			}
		}
		_snapshot = new NormalizerSnapshot(list, dictionary);
	}

	public static string Normalize(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		NormalizerSnapshot snapshot = _snapshot;
		if (snapshot.Rules.Count == 0)
		{
			return text;
		}
		string text2 = text;
		foreach (RimTalkMemoryPatchSettings.ReplacementRule rule in snapshot.Rules)
		{
			if (string.IsNullOrEmpty(rule.pattern) || rule.replacement == null)
			{
				continue;
			}
			try
			{
				if (snapshot.Cache.TryGetValue(rule.pattern, out var value))
				{
					text2 = value.Replace(text2, rule.replacement);
				}
			}
			catch (Exception ex)
			{
				Log.Warning("[PromptNormalizer] Error applying rule '" + rule.pattern + "': " + ex.Message);
			}
		}
		return text2;
	}

	public static int GetActiveRuleCount()
	{
		return _snapshot.Rules.Count;
	}
}
