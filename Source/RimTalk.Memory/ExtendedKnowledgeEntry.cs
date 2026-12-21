using System;
using System.Collections.Generic;
using Verse;

namespace RimTalk.Memory;

public static class ExtendedKnowledgeEntry
{
	public class ExtendedProperties
	{
		public bool canBeExtracted;

		public bool canBeMatched;
	}

	private static Dictionary<string, ExtendedProperties> extendedProps = new Dictionary<string, ExtendedProperties>();

	public static ExtendedProperties GetExtendedProperties(CommonKnowledgeEntry entry)
	{
		if (entry == null)
		{
			return new ExtendedProperties();
		}
		if (!extendedProps.ContainsKey(entry.id))
		{
			extendedProps[entry.id] = new ExtendedProperties();
		}
		return extendedProps[entry.id];
	}

	public static void SetCanBeExtracted(CommonKnowledgeEntry entry, bool value)
	{
		if (entry != null)
		{
			GetExtendedProperties(entry).canBeExtracted = value;
		}
	}

	public static void SetCanBeMatched(CommonKnowledgeEntry entry, bool value)
	{
		if (entry != null)
		{
			GetExtendedProperties(entry).canBeMatched = value;
		}
	}

	public static bool CanBeExtracted(CommonKnowledgeEntry entry)
	{
		if (entry == null)
		{
			return false;
		}
		return GetExtendedProperties(entry).canBeExtracted;
	}

	public static bool CanBeMatched(CommonKnowledgeEntry entry)
	{
		if (entry == null)
		{
			return false;
		}
		return GetExtendedProperties(entry).canBeMatched;
	}

	public static void CleanupDeletedEntries(CommonKnowledgeLibrary library)
	{
		if (library == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (CommonKnowledgeEntry entry in library.Entries)
		{
			if (entry != null)
			{
				hashSet.Add(entry.id);
			}
		}
		List<string> list = new List<string>();
		foreach (string key in extendedProps.Keys)
		{
			if (!hashSet.Contains(key))
			{
				list.Add(key);
			}
		}
		foreach (string item in list)
		{
			extendedProps.Remove(item);
		}
	}

	public static void ExposeData()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		List<string> list = null;
		List<bool> list2 = null;
		List<bool> list3 = null;
		if ((int)Scribe.mode == 1)
		{
			list = new List<string>(extendedProps.Keys);
			list2 = new List<bool>();
			list3 = new List<bool>();
			foreach (string item in list)
			{
				list2.Add(extendedProps[item].canBeExtracted);
				list3.Add(extendedProps[item].canBeMatched);
			}
		}
		Scribe_Collections.Look<string>(ref list, "extendedKnowledgeKeys", (LookMode)1, Array.Empty<object>());
		Scribe_Collections.Look<bool>(ref list2, "canBeExtractedList", (LookMode)1, Array.Empty<object>());
		Scribe_Collections.Look<bool>(ref list3, "canBeMatchedList", (LookMode)1, Array.Empty<object>());
		if (((int)Scribe.mode == 2 || (int)Scribe.mode == 4) && list != null && list2 != null && list3 != null)
		{
			extendedProps.Clear();
			for (int i = 0; i < list.Count && i < list2.Count && i < list3.Count; i++)
			{
				extendedProps[list[i]] = new ExtendedProperties
				{
					canBeExtracted = list2[i],
					canBeMatched = list3[i]
				};
			}
			Log.Message($"[RimTalk-ExpandMemory] Loaded extended properties for {list.Count} knowledge entries");
		}
	}
}
