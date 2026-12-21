using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimTalk.Memory;

public class CommonKnowledgeEntry : IExposable
{
	public string id;

	public string tag;

	public string content;

	public float importance;

	public List<string> keywords;

	public bool isEnabled;

	public bool isUserEdited;

	public int targetPawnId = -1;

	public int creationTick = -1;

	public string originalEventText = "";

	public KeywordMatchMode matchMode;

	public KnowledgeEntryCategory category;

	private List<string> cachedTags;

	public void InvalidateCache()
	{
		cachedTags = null;
	}

	public CommonKnowledgeEntry()
	{
		id = "ck-" + Guid.NewGuid().ToString("N").Substring(0, 12);
		keywords = new List<string>();
		isEnabled = true;
		importance = 0.5f;
		targetPawnId = -1;
		creationTick = -1;
		originalEventText = "";
		matchMode = KeywordMatchMode.Any;
	}

	public CommonKnowledgeEntry(string tag, string content)
		: this()
	{
		this.tag = tag;
		this.content = content;
	}

	public void ExposeData()
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I4
		Scribe_Values.Look<string>(ref id, "id", (string)null, false);
		Scribe_Values.Look<string>(ref tag, "tag", (string)null, false);
		Scribe_Values.Look<string>(ref content, "content", (string)null, false);
		Scribe_Values.Look<float>(ref importance, "importance", 0.5f, false);
		Scribe_Values.Look<bool>(ref isEnabled, "isEnabled", true, false);
		Scribe_Values.Look<bool>(ref isUserEdited, "isUserEdited", false, false);
		Scribe_Values.Look<int>(ref targetPawnId, "targetPawnId", -1, false);
		Scribe_Values.Look<int>(ref creationTick, "creationTick", -1, false);
		Scribe_Values.Look<string>(ref originalEventText, "originalEventText", "", false);
		Scribe_Collections.Look<string>(ref keywords, "keywords", (LookMode)1, Array.Empty<object>());
		Scribe_Values.Look<KeywordMatchMode>(ref matchMode, "matchMode", KeywordMatchMode.Any, false);
		Scribe_Values.Look<KnowledgeEntryCategory>(ref category, "category", KnowledgeEntryCategory.None, false);
		if ((int)Scribe.mode == 4)
		{
			if (keywords == null)
			{
				keywords = new List<string>();
			}
			cachedTags = null;
			if (string.IsNullOrEmpty(originalEventText) && !string.IsNullOrEmpty(content))
			{
				originalEventText = RemoveTimePrefix(content);
			}
		}
	}

	private static string RemoveTimePrefix(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		string[] array = new string[12]
		{
			"Today: ", "1d ago: ", "2d ago: ", "3d ago: ", "4d ago: ", "5d ago: ", "6d ago: ", "~3d ago: ", "~4d ago: ", "~5d ago: ",
			"~6d ago: ", "~7d ago: "
		};
		foreach (string text2 in array)
		{
			if (text.StartsWith(text2))
			{
				return text.Substring(text2.Length);
			}
		}
		return text;
	}

	public void UpdateEventTimePrefix(int currentTick)
	{
		if (creationTick >= 0 && !string.IsNullOrEmpty(originalEventText) && !isUserEdited)
		{
			int num = (currentTick - creationTick) / 60000;
			string text = "";
			if (num < 1)
			{
				text = "Today: ";
			}
			else if (num == 1)
			{
				text = "1d ago: ";
			}
			else if (num == 2)
			{
				text = "2d ago: ";
			}
			else
			{
				text = ((num >= 7) ? "~7d ago: " : $"~{num}d ago: ");
			}
			content = text + originalEventText;
		}
	}

	public List<string> GetTags()
	{
		if (cachedTags != null)
		{
			return cachedTags;
		}
		if (string.IsNullOrEmpty(tag))
		{
			cachedTags = new List<string>();
			return cachedTags;
		}
		cachedTags = (from t in tag.Split(new char[5] { ',', '，', '、', ';', '；' }, StringSplitOptions.RemoveEmptyEntries)
			select t.Trim() into t
			where !string.IsNullOrEmpty(t)
			select t).ToList();
		return cachedTags;
	}

	public string FormatForExport()
	{
		bool flag = ExtendedKnowledgeEntry.CanBeExtracted(this);
		bool flag2 = ExtendedKnowledgeEntry.CanBeMatched(this);
		return $"[{tag}|{importance:F2}|{matchMode}|{flag}|{flag2}]{content}";
	}

	public override string ToString()
	{
		return FormatForExport();
	}

	public bool IsRuleKnowledge()
	{
		if (string.IsNullOrEmpty(tag))
		{
			return false;
		}
		string text = tag.ToLower();
		if (!text.Contains("guideline") && !text.Contains("instructions"))
		{
			return text.Contains("rule");
		}
		return true;
	}
}
