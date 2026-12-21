using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.Memory.VectorDB;
using RimTalk.MemoryPatch;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public static class CommonKnowledgeAPI
{
	public static string AddKnowledge(string tag, string content, float importance = 0.5f)
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				Log.Warning("[CommonKnowledgeAPI] Failed to get library");
				return null;
			}
			CommonKnowledgeEntry commonKnowledgeEntry = new CommonKnowledgeEntry(tag, content)
			{
				importance = Mathf.Clamp01(importance),
				isEnabled = true,
				isUserEdited = false
			};
			commonKnowledge.AddEntry(commonKnowledgeEntry);
			return commonKnowledgeEntry.id;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] AddKnowledge failed: {arg}");
			return null;
		}
	}

	public static string AddKnowledgeEx(string tag, string content, float importance = 0.5f, KeywordMatchMode matchMode = KeywordMatchMode.Any, int targetPawnId = -1, bool canBeExtracted = false, bool canBeMatched = false)
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				Log.Warning("[CommonKnowledgeAPI] Failed to get library");
				return null;
			}
			CommonKnowledgeEntry commonKnowledgeEntry = new CommonKnowledgeEntry(tag, content)
			{
				importance = Mathf.Clamp01(importance),
				matchMode = matchMode,
				targetPawnId = targetPawnId,
				isEnabled = true,
				isUserEdited = false
			};
			ExtendedKnowledgeEntry.SetCanBeExtracted(commonKnowledgeEntry, canBeExtracted);
			ExtendedKnowledgeEntry.SetCanBeMatched(commonKnowledgeEntry, canBeMatched);
			commonKnowledge.AddEntry(commonKnowledgeEntry);
			return commonKnowledgeEntry.id;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] AddKnowledgeEx failed: {arg}");
			return null;
		}
	}

	public static int AddKnowledgeBatch(List<(string tag, string content)> knowledgeList, float importance = 0.5f)
	{
		if (knowledgeList == null || knowledgeList.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (var (tag, content) in knowledgeList)
		{
			if (AddKnowledge(tag, content, importance) != null)
			{
				num++;
			}
		}
		return num;
	}

	public static bool UpdateKnowledge(string id, string newContent)
	{
		try
		{
			CommonKnowledgeEntry commonKnowledgeEntry = FindKnowledgeById(id);
			if (commonKnowledgeEntry == null)
			{
				Log.Warning("[CommonKnowledgeAPI] Knowledge not found: " + id);
				return false;
			}
			commonKnowledgeEntry.content = newContent;
			commonKnowledgeEntry.InvalidateCache();
			try
			{
				if (RimTalkMemoryPatchMod.Settings.enableVectorEnhancement)
				{
					VectorService.Instance.UpdateKnowledgeVector(commonKnowledgeEntry.id, commonKnowledgeEntry.content);
				}
			}
			catch (Exception ex)
			{
				Log.Warning("[CommonKnowledgeAPI] Failed to update vector: " + ex.Message);
			}
			return true;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] UpdateKnowledge failed: {arg}");
			return false;
		}
	}

	public static bool UpdateKnowledgeTag(string id, string newTag)
	{
		try
		{
			CommonKnowledgeEntry commonKnowledgeEntry = FindKnowledgeById(id);
			if (commonKnowledgeEntry == null)
			{
				return false;
			}
			commonKnowledgeEntry.tag = newTag;
			commonKnowledgeEntry.InvalidateCache();
			return true;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] UpdateKnowledgeTag failed: {arg}");
			return false;
		}
	}

	public static bool UpdateKnowledgeImportance(string id, float newImportance)
	{
		try
		{
			CommonKnowledgeEntry commonKnowledgeEntry = FindKnowledgeById(id);
			if (commonKnowledgeEntry == null)
			{
				return false;
			}
			commonKnowledgeEntry.importance = Mathf.Clamp01(newImportance);
			return true;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] UpdateKnowledgeImportance failed: {arg}");
			return false;
		}
	}

	public static bool SetKnowledgeEnabled(string id, bool enabled)
	{
		try
		{
			CommonKnowledgeEntry commonKnowledgeEntry = FindKnowledgeById(id);
			if (commonKnowledgeEntry == null)
			{
				return false;
			}
			commonKnowledgeEntry.isEnabled = enabled;
			return true;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] SetKnowledgeEnabled failed: {arg}");
			return false;
		}
	}

	public static CommonKnowledgeEntry FindKnowledgeById(string id)
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return null;
			}
			return GenCollection.FirstOrDefault<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.id == id));
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] FindKnowledgeById failed: {arg}");
			return null;
		}
	}

	public static List<CommonKnowledgeEntry> FindKnowledge(string tag)
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return new List<CommonKnowledgeEntry>();
			}
			return commonKnowledge.Entries.Where((CommonKnowledgeEntry e) => e.tag.IndexOf(tag, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] FindKnowledge failed: {arg}");
			return new List<CommonKnowledgeEntry>();
		}
	}

	public static List<CommonKnowledgeEntry> FindKnowledgeByContent(string content)
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return new List<CommonKnowledgeEntry>();
			}
			return commonKnowledge.Entries.Where((CommonKnowledgeEntry e) => e.content.IndexOf(content, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] FindKnowledgeByContent failed: {arg}");
			return new List<CommonKnowledgeEntry>();
		}
	}

	public static List<CommonKnowledgeEntry> GetAllKnowledge()
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return new List<CommonKnowledgeEntry>();
			}
			return commonKnowledge.Entries.ToList();
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] GetAllKnowledge failed: {arg}");
			return new List<CommonKnowledgeEntry>();
		}
	}

	public static int GetKnowledgeCount()
	{
		try
		{
			return MemoryManager.GetCommonKnowledge()?.Entries.Count ?? 0;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] GetKnowledgeCount failed: {arg}");
			return 0;
		}
	}

	public static bool RemoveKnowledge(string id)
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return false;
			}
			CommonKnowledgeEntry commonKnowledgeEntry = GenCollection.FirstOrDefault<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.id == id));
			if (commonKnowledgeEntry == null)
			{
				return false;
			}
			commonKnowledge.RemoveEntry(commonKnowledgeEntry);
			return true;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] RemoveKnowledge failed: {arg}");
			return false;
		}
	}

	public static int RemoveKnowledgeByTag(string tag)
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return 0;
			}
			List<CommonKnowledgeEntry> list = commonKnowledge.Entries.Where((CommonKnowledgeEntry e) => e.tag.IndexOf(tag, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
			int num = 0;
			foreach (CommonKnowledgeEntry item in list)
			{
				commonKnowledge.RemoveEntry(item);
				num++;
			}
			return num;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] RemoveKnowledgeByTag failed: {arg}");
			return 0;
		}
	}

	public static bool ClearAllKnowledge()
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return false;
			}
			commonKnowledge.Clear();
			return true;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] ClearAllKnowledge failed: {arg}");
			return false;
		}
	}

	public static int ImportFromText(string text, bool clearExisting = false)
	{
		try
		{
			return MemoryManager.GetCommonKnowledge()?.ImportFromText(text, clearExisting) ?? 0;
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] ImportFromText failed: {arg}");
			return 0;
		}
	}

	public static string ExportToText()
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return string.Empty;
			}
			return commonKnowledge.ExportToText();
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] ExportToText failed: {arg}");
			return string.Empty;
		}
	}

	public static bool ExistsKnowledge(string id)
	{
		return FindKnowledgeById(id) != null;
	}

	public static KnowledgeStats GetStats()
	{
		try
		{
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return default;
			}
			return new KnowledgeStats
			{
				TotalCount = commonKnowledge.Entries.Count,
				EnabledCount = GenCollection.Count<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.isEnabled)),
				DisabledCount = GenCollection.Count<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => !e.isEnabled)),
				UserEditedCount = GenCollection.Count<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.isUserEdited)),
				GlobalCount = GenCollection.Count<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.targetPawnId == -1)),
				PawnSpecificCount = GenCollection.Count<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.targetPawnId != -1))
			};
		}
		catch (Exception arg)
		{
			Log.Error($"[CommonKnowledgeAPI] GetStats failed: {arg}");
			return default;
		}
	}
}
