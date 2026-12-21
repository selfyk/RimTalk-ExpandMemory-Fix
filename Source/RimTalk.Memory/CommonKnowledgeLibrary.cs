using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimTalk.Memory.VectorDB;
using RimTalk.MemoryPatch;
using RimWorld;
using Verse;

namespace RimTalk.Memory;

public class CommonKnowledgeLibrary : IExposable
{
	private List<CommonKnowledgeEntry> entries = new List<CommonKnowledgeEntry>();

	private List<string> vectorIds;

	private List<string> vectorDataSerialized;

	private List<string> vectorHashes;

	public List<CommonKnowledgeEntry> Entries => entries;

	public void ExposeData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		Scribe_Collections.Look<CommonKnowledgeEntry>(ref entries, "commonKnowledge", (LookMode)2, Array.Empty<object>());
		ExtendedKnowledgeEntry.ExposeData();
		if ((int)Scribe.mode == 1 && RimTalkMemoryPatchMod.Settings.enableVectorEnhancement)
		{
			try
			{
				VectorService.Instance.ExportVectorsForSave(out vectorIds, out var vectors, out vectorHashes);
				vectorDataSerialized = new List<string>();
				if (vectors != null)
				{
					foreach (List<float> item in vectors)
					{
						if (item != null)
						{
							vectorDataSerialized.Add(string.Join(",", item));
						}
						else
						{
							vectorDataSerialized.Add("");
						}
					}
				}
			}
			catch (Exception arg)
			{
				Log.Error($"[RimTalk-ExpandMemory] Failed to export vectors for save: {arg}");
				vectorIds = null;
				vectorDataSerialized = null;
				vectorHashes = null;
			}
		}
		Scribe_Collections.Look<string>(ref vectorIds, "vectorIds", (LookMode)1, Array.Empty<object>());
		Scribe_Collections.Look<string>(ref vectorDataSerialized, "vectorDataSerialized", (LookMode)1, Array.Empty<object>());
		Scribe_Collections.Look<string>(ref vectorHashes, "vectorHashes", (LookMode)1, Array.Empty<object>());
		if ((int)Scribe.mode != 4)
		{
			return;
		}
		if (entries == null)
		{
			entries = new List<CommonKnowledgeEntry>();
		}
		if (!RimTalkMemoryPatchMod.Settings.enableVectorEnhancement)
		{
			return;
		}
		try
		{
			if (vectorIds != null && vectorDataSerialized != null && vectorHashes != null && vectorIds.Count > 0)
			{
				Log.Message($"[RimTalk-ExpandMemory] Restoring {vectorIds.Count} vectors from save...");
				List<List<float>> list = new List<List<float>>();
				foreach (string item2 in vectorDataSerialized)
				{
					if (!string.IsNullOrEmpty(item2))
					{
						List<float> list2 = new List<float>();
						string[] array = item2.Split(',', StringSplitOptions.None);
						for (int i = 0; i < array.Length; i++)
						{
							if (float.TryParse(array[i], out var result))
							{
								list2.Add(result);
							}
						}
						list.Add(list2);
					}
					else
					{
						list.Add(new List<float>());
					}
				}
				VectorService.Instance.ImportVectorsFromLoad(vectorIds, list, vectorHashes);
			}
			else
			{
				Log.Message("[RimTalk-ExpandMemory] No saved vectors found, will perform full sync.");
			}
			Log.Message("[RimTalk-ExpandMemory] Syncing knowledge library to vector database...");
			VectorService.Instance.SyncKnowledgeLibrary(this);
		}
		catch (Exception arg2)
		{
			Log.Error($"[RimTalk-ExpandMemory] Failed to restore/sync vectors on game load: {arg2}");
		}
	}

	public void AddEntry(CommonKnowledgeEntry entry)
	{
		if (entry == null || entries.Contains(entry))
		{
			return;
		}
		entries.Add(entry);
		if (!RimTalkMemoryPatchMod.Settings.enableVectorEnhancement)
		{
			return;
		}
		try
		{
			if (entry.isEnabled)
			{
				VectorService.Instance.UpdateKnowledgeVector(entry.id, entry.content);
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[RimTalk-ExpandMemory] Failed to sync vector on AddEntry: " + ex.Message);
		}
	}

	public void AddEntry(string tag, string content)
	{
		CommonKnowledgeEntry entry = new CommonKnowledgeEntry(tag, content);
		AddEntry(entry);
	}

	public void RemoveEntry(CommonKnowledgeEntry entry)
	{
		if (entry == null)
		{
			return;
		}
		entries.Remove(entry);
		if (RimTalkMemoryPatchMod.Settings.enableVectorEnhancement)
		{
			try
			{
				VectorService.Instance.RemoveKnowledgeVector(entry.id);
			}
			catch (Exception ex)
			{
				Log.Warning("[RimTalk-ExpandMemory] Failed to remove vector on RemoveEntry: " + ex.Message);
			}
		}
		ExtendedKnowledgeEntry.CleanupDeletedEntries(this);
	}

	public void Clear()
	{
		entries.Clear();
		if (RimTalkMemoryPatchMod.Settings.enableVectorEnhancement)
		{
			try
			{
				VectorService.Instance.SyncKnowledgeLibrary(this);
			}
			catch (Exception ex)
			{
				Log.Warning("[RimTalk-ExpandMemory] Failed to clear vectors on Clear: " + ex.Message);
			}
		}
		ExtendedKnowledgeEntry.CleanupDeletedEntries(this);
	}

	public int ImportFromText(string text, bool clearExisting = false)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		if (clearExisting)
		{
			entries.Clear();
		}
		int num = 0;
		string[] array = text.Split(new char[2] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (!string.IsNullOrEmpty(text2))
			{
				CommonKnowledgeEntry commonKnowledgeEntry = ParseLine(text2);
				if (commonKnowledgeEntry != null)
				{
					entries.Add(commonKnowledgeEntry);
					num++;
				}
			}
		}
		if (RimTalkMemoryPatchMod.Settings.enableVectorEnhancement)
		{
			try
			{
				VectorService.Instance.SyncKnowledgeLibrary(this);
			}
			catch (Exception ex)
			{
				Log.Warning("[RimTalk-ExpandMemory] Failed to sync vectors on ImportFromText: " + ex.Message);
			}
		}
		return num;
	}

	private CommonKnowledgeEntry ParseLine(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return null;
		}
		int num = line.IndexOf('[');
		int num2 = -1;
		if (num >= 0)
		{
			num2 = line.IndexOf(']', num + 1);
			if (num2 == -1)
			{
				int num3 = line.IndexOf('}', num + 1);
				if (num3 > num)
				{
					num2 = num3;
					Log.Warning("[CommonKnowledge] Wrong tag format (curly braces were used): " + line.Substring(0, Math.Min(50, line.Length)));
				}
			}
		}
		if (num == -1 || num2 == -1 || num2 <= num)
		{
			return new CommonKnowledgeEntry("general", line)
			{
				importance = 0.5f
			};
		}
		string text = line.Substring(num + 1, num2 - num - 1).Trim();
		string text2 = line.Substring(num2 + 1).Trim();
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		string[] array = text.Split('|', StringSplitOptions.None);
		string tag = ((array.Length != 0) ? array[0].Trim() : "general");
		float result = 0.5f;
		KeywordMatchMode result2 = KeywordMatchMode.Any;
		bool result3 = false;
		bool result4 = false;
		if (array.Length > 1)
		{
			string text3 = array[1].Trim();
			if (!float.TryParse(text3, out result))
			{
				result = 0.5f;
				Log.Warning("[CommonKnowledge] Failed to parse importance '" + text3 + "' in line: " + line.Substring(0, Math.Min(50, line.Length)));
			}
			result = Math.Max(0f, Math.Min(1f, result));
		}
		if (array.Length > 2)
		{
			string text4 = array[2].Trim();
			if (!Enum.TryParse<KeywordMatchMode>(text4, ignoreCase: true, out result2))
			{
				result2 = KeywordMatchMode.Any;
				Log.Warning("[CommonKnowledge] Failed to parse matchMode '" + text4 + "', using default 'Any'");
			}
		}
		if (array.Length > 3 && !bool.TryParse(array[3].Trim(), out result3))
		{
			result3 = false;
		}
		if (array.Length > 4 && !bool.TryParse(array[4].Trim(), out result4))
		{
			result4 = false;
		}
		CommonKnowledgeEntry commonKnowledgeEntry = new CommonKnowledgeEntry(tag, text2)
		{
			importance = result,
			matchMode = result2
		};
		ExtendedKnowledgeEntry.SetCanBeExtracted(commonKnowledgeEntry, result3);
		ExtendedKnowledgeEntry.SetCanBeMatched(commonKnowledgeEntry, result4);
		return commonKnowledgeEntry;
	}

	public string ExportToText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CommonKnowledgeEntry entry in entries)
		{
			if (entry != null)
			{
				stringBuilder.AppendLine(entry.FormatForExport());
			}
		}
		return stringBuilder.ToString();
	}

	public string InjectKnowledge(string context, int maxEntries = 5)
	{
		List<KnowledgeScore> scores;
		return InjectKnowledgeWithDetails(context, maxEntries, out scores);
	}

	public string InjectKnowledgeWithDetails(string context, int maxEntries, out List<KnowledgeScore> scores, Pawn currentPawn = null, Pawn targetPawn = null)
	{
		List<KnowledgeScoreDetail> allScores;
		KeywordExtractionInfo keywordInfo;
		return InjectKnowledgeWithDetails(context, maxEntries, out scores, out allScores, out keywordInfo, currentPawn, targetPawn);
	}

	public string InjectKnowledgeWithDetails(string context, int maxEntries, out List<KnowledgeScore> scores, out KeywordExtractionInfo keywordInfo, Pawn currentPawn = null, Pawn targetPawn = null)
	{
		List<KnowledgeScoreDetail> allScores;
		return InjectKnowledgeWithDetails(context, maxEntries, out scores, out allScores, out keywordInfo, currentPawn, targetPawn);
	}

	public string InjectKnowledgeWithDetails(string context, int maxEntries, out List<KnowledgeScore> scores, out List<KnowledgeScoreDetail> allScores, out KeywordExtractionInfo keywordInfo, Pawn currentPawn = null, Pawn targetPawn = null)
	{
		scores = new List<KnowledgeScore>();
		allScores = new List<KnowledgeScoreDetail>();
		keywordInfo = new KeywordExtractionInfo();
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(context);
		if (currentPawn != null)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(BuildCompletePawnInfoText(currentPawn));
			PawnKeywordInfo pawnKeywordInfo = KeywordExtractionHelper.ExtractPawnKeywords(new List<string>(), currentPawn);
			keywordInfo.PawnInfo = pawnKeywordInfo;
			keywordInfo.PawnKeywordsCount = pawnKeywordInfo.TotalCount;
		}
		if (targetPawn != null && targetPawn != currentPawn)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(BuildCompletePawnInfoText(targetPawn));
		}
		string text = stringBuilder.ToString();
		string text2 = text;
		keywordInfo.ContextKeywords = new List<string> { context };
		keywordInfo.TotalKeywords = 1;
		HashSet<CommonKnowledgeEntry> hashSet = new HashSet<CommonKnowledgeEntry>();
		int num = ((!settings.enableKnowledgeChaining) ? 1 : settings.maxChainingRounds);
		for (int i = 0; i < num; i++)
		{
			if (string.IsNullOrEmpty(text2))
			{
				break;
			}
			bool isChaining = i > 0;
			string matchText = ((i == 0) ? text : text2);
			List<CommonKnowledgeEntry> list = MatchKnowledgeByTags(matchText, currentPawn, hashSet, isChaining);
			if (list.Count == 0)
			{
				break;
			}
			foreach (CommonKnowledgeEntry item in list)
			{
				hashSet.Add(item);
			}
			if (!settings.enableKnowledgeChaining || i >= num - 1)
			{
				break;
			}
			text2 = BuildMatchTextFromKnowledge(list);
		}
		List<KnowledgeScore> scoredEntries = new List<KnowledgeScore>();
		foreach (CommonKnowledgeEntry item2 in hashSet)
		{
			KnowledgeMatchType matchType = KnowledgeMatchType.Keyword;
			float num2 = 0.5f;
			float num3 = num2 + item2.importance;
			allScores.Add(new KnowledgeScoreDetail
			{
				Entry = item2,
				IsEnabled = item2.isEnabled,
				TotalScore = num3,
				BaseScore = item2.importance,
				ManualBonus = 0f,
				MatchTypeScore = num2,
				MatchType = matchType,
				MatchedTags = item2.GetTags(),
				FailReason = "Pending"
			});
			scoredEntries.Add(new KnowledgeScore
			{
				Entry = item2,
				Score = num3
			});
		}
		scoredEntries.Sort((KnowledgeScore a, KnowledgeScore b) => b.Score.CompareTo(a.Score));
		int i2;
		for (i2 = 0; i2 < scoredEntries.Count; i2++)
		{
			KnowledgeScoreDetail knowledgeScoreDetail = GenCollection.FirstOrDefault<KnowledgeScoreDetail>(allScores, (Predicate<KnowledgeScoreDetail>)((KnowledgeScoreDetail d) => d.Entry == scoredEntries[i2].Entry));
			if (knowledgeScoreDetail != null)
			{
				if (i2 < maxEntries)
				{
					knowledgeScoreDetail.FailReason = "Selected";
					scores.Add(scoredEntries[i2]);
				}
				else
				{
					knowledgeScoreDetail.FailReason = "ExceedMaxEntries";
				}
			}
		}
		List<CommonKnowledgeEntry> list2 = scores.Select((KnowledgeScore s) => s.Entry).ToList();
		if (list2.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		int num4 = 1;
		foreach (CommonKnowledgeEntry item3 in list2)
		{
			stringBuilder2.AppendLine($"{num4}. [{item3.tag}] {item3.content}");
			num4++;
		}
		return stringBuilder2.ToString();
	}

	private List<CommonKnowledgeEntry> MatchKnowledgeByTags(string matchText, Pawn currentPawn, HashSet<CommonKnowledgeEntry> alreadyMatched, bool isChaining = false)
	{
		List<CommonKnowledgeEntry> list = new List<CommonKnowledgeEntry>();
		if (string.IsNullOrEmpty(matchText))
		{
			return list;
		}
		foreach (CommonKnowledgeEntry entry in entries)
		{
			if (!alreadyMatched.Contains(entry) && entry.isEnabled && (!isChaining || ExtendedKnowledgeEntry.CanBeMatched(entry)) && (entry.targetPawnId == -1 || (currentPawn != null && entry.targetPawnId == ((Thing)currentPawn).thingIDNumber)) && IsMatched(matchText, entry))
			{
				list.Add(entry);
			}
		}
		return list;
	}

	private bool IsMatched(string text, CommonKnowledgeEntry entry)
	{
		List<string> tags = entry.GetTags();
		if (tags == null || tags.Count == 0)
		{
			return false;
		}
		switch (entry.matchMode)
		{
			case KeywordMatchMode.Any:
				foreach (string item in tags)
				{
					if (!string.IsNullOrWhiteSpace(item) && text.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
				return false;
			case KeywordMatchMode.All:
				foreach (string item2 in tags)
				{
					if (!string.IsNullOrWhiteSpace(item2) && text.IndexOf(item2, StringComparison.OrdinalIgnoreCase) < 0)
					{
						return false;
					}
				}
				return true;
			default:
				return false;
		}
	}

	private string BuildMatchTextFromKnowledge(List<CommonKnowledgeEntry> entries)
	{
		if (entries == null || entries.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CommonKnowledgeEntry entry in entries)
		{
			if (ExtendedKnowledgeEntry.CanBeExtracted(entry) && !string.IsNullOrEmpty(entry.content))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" ");
				}
				stringBuilder.Append(entry.content);
			}
		}
		return stringBuilder.ToString();
	}

	private string BuildCompletePawnInfoText(Pawn pawn)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		if (pawn == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			Name name = pawn.Name;
			if (!string.IsNullOrEmpty((name != null) ? name.ToStringShort : null))
			{
				stringBuilder.Append(pawn.Name.ToStringShort);
				stringBuilder.Append(" ");
			}
			if (pawn.RaceProps != null && pawn.RaceProps.Humanlike)
			{
				float ageBiologicalYearsFloat = pawn.ageTracker.AgeBiologicalYearsFloat;
				if (ageBiologicalYearsFloat < 3f)
				{
					stringBuilder.Append("baby infant ");
				}
				else if (ageBiologicalYearsFloat < 13f)
				{
					stringBuilder.Append("child kid ");
				}
				else if (ageBiologicalYearsFloat < 18f)
				{
					stringBuilder.Append("teenager ");
				}
				else
				{
					stringBuilder.Append("adult ");
				}
			}
			stringBuilder.Append(GenderUtility.GetLabel(pawn.gender, false));
			stringBuilder.Append(" ");
			if (((Thing)pawn).def != null)
			{
				stringBuilder.Append(((Def)((Thing)pawn).def).label);
				stringBuilder.Append(" ");
				try
				{
					if (pawn.genes != null && pawn.genes.Xenotype != null)
					{
						string value = ((Def)pawn.genes.Xenotype).label ?? ((Def)pawn.genes.Xenotype).defName;
						if (!string.IsNullOrEmpty(value))
						{
							stringBuilder.Append(value);
							stringBuilder.Append(" ");
						}
					}
				}
				catch
				{
				}
			}
			if (pawn.IsColonist)
			{
				stringBuilder.Append("colonist ");
			}
			else if (pawn.IsPrisoner)
			{
				stringBuilder.Append("prisoner ");
			}
			else if (pawn.IsSlaveOfColony)
			{
				stringBuilder.Append("slave ");
			}
			else if (pawn.HostFaction == Faction.OfPlayer)
			{
				stringBuilder.Append("guest visitor ");
			}
			else if (((Thing)pawn).Faction != null && ((Thing)pawn).Faction != Faction.OfPlayer)
			{
				stringBuilder.Append(((Thing)pawn).Faction.Name);
				stringBuilder.Append(" ");
			}
			if (pawn.story?.traits != null)
			{
				foreach (Trait allTrait in pawn.story.traits.allTraits)
				{
					if (allTrait != null && allTrait.def?.label != null)
					{
						stringBuilder.Append(((Def)allTrait.def).label);
						stringBuilder.Append(" ");
					}
				}
			}
			if (pawn.skills != null)
			{
				foreach (SkillRecord skill in pawn.skills.skills)
				{
					if (skill.TotallyDisabled || skill.def?.label == null)
					{
						continue;
					}
					int level = skill.Level;
					if (level >= 5)
					{
						stringBuilder.Append(skill.def.label);
						stringBuilder.Append(level);
						stringBuilder.Append(" ");
						if (level >= 15)
						{
							stringBuilder.Append((skill.def).label);
							stringBuilder.Append(" expert ");
						}
						else if (level >= 10)
						{
							stringBuilder.Append((skill.def).label);
							stringBuilder.Append(" adept ");
						}
					}
				}
			}
			if (pawn.health != null)
			{
				if (GenCollection.Any<BodyPartRecord>(pawn.health.hediffSet.GetInjuredParts()))
				{
					stringBuilder.Append("injured ");
				}
				else if (!pawn.health.HasHediffsNeedingTend(false))
				{
					stringBuilder.Append("healthy ");
				}
			}
			if (pawn.relations != null)
			{
				foreach (Pawn item in pawn.relations.RelatedPawns.Take(5))
				{
					Name name2 = item.Name;
					if (!string.IsNullOrEmpty((name2 != null) ? name2.ToStringShort : null))
					{
						stringBuilder.Append(item.Name.ToStringShort);
						stringBuilder.Append(" ");
					}
				}
			}
			Pawn_StoryTracker story = pawn.story;
			if (((story != null) ? story.Adulthood : null) != null)
			{
				string value2 = pawn.story.Adulthood.TitleFor(pawn.gender);
				if (!string.IsNullOrEmpty(value2))
				{
					stringBuilder.Append(value2);
					stringBuilder.Append(" ");
				}
			}
			Pawn_StoryTracker story2 = pawn.story;
			if (((story2 != null) ? story2.Childhood : null) != null)
			{
				string value3 = pawn.story.Childhood.TitleFor(pawn.gender);
				if (!string.IsNullOrEmpty(value3))
				{
					stringBuilder.Append(value3);
					stringBuilder.Append(" ");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[RimTalk-ExpandMemory] Error building complete pawn info text: " + ex.Message);
		}
		return stringBuilder.ToString().Trim();
	}
}
