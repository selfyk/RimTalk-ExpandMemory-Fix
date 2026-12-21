using System.Collections.Generic;

namespace RimTalk.Memory;

public class KeywordExtractionInfo
{
	public List<string> ContextKeywords = new List<string>();

	public int TotalKeywords;

	public int PawnKeywordsCount;

	public PawnKeywordInfo PawnInfo;
}
