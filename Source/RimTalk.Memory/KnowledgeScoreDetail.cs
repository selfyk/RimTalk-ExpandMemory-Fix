using System.Collections.Generic;

namespace RimTalk.Memory;

public class KnowledgeScoreDetail
{
	public CommonKnowledgeEntry Entry;

	public bool IsEnabled;

	public float TotalScore;

	public float BaseScore;

	public float ManualBonus;

	public float MatchTypeScore;

	public KnowledgeMatchType MatchType;

	public float JaccardScore;

	public float TagScore;

	public float ImportanceScore;

	public int KeywordMatchCount;

	public List<string> MatchedKeywords = new List<string>();

	public List<string> MatchedTags = new List<string>();

	public string FailReason;
}
