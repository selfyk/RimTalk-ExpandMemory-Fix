using System;

namespace RimTalk.Memory;

public static class CommonKnowledgeEntryExtensions
{
	public static bool IsCompleteWordMatch(string text, string word)
	{
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(word))
		{
			return false;
		}
		if (string.Equals(text, word, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		int startIndex = 0;
		while ((startIndex = text.IndexOf(word, startIndex, StringComparison.OrdinalIgnoreCase)) >= 0)
		{
			bool num = startIndex == 0 || IsWordBoundary(text[startIndex - 1]);
			int num2 = startIndex + word.Length;
			bool flag = num2 == text.Length || IsWordBoundary(text[num2]);
			if (num & flag)
			{
				return true;
			}
			startIndex += word.Length;
		}
		return false;
	}

	public static bool IsWordBoundary(char c)
	{
		if (char.IsWhiteSpace(c) || c == ',' || c == '，' || c == '、' || c == ';' || c == '；' || c == '.' || c == '。' || c == '!' || c == '！' || c == '?' || c == '？' || c == ':' || c == '：' || c == '-' || c == '_' || c == '/' || c == '\\' || c == '(' || c == ')' || c == '（' || c == '）' || c == '[' || c == ']' || c == '{' || c == '}' || c == '<' || c == '>' || c == '「' || c == '」' || c == '『' || c == '』' || c == '【' || c == '】')
		{
			return true;
		}
		if (char.IsPunctuation(c) || char.IsSymbol(c))
		{
			return true;
		}
		return false;
	}

	public static bool IsRuleKnowledge(this CommonKnowledgeEntry entry)
	{
		if (entry == null || string.IsNullOrEmpty(entry.tag))
		{
			return false;
		}
		string text = entry.tag.ToLower();
		if (!text.Contains("guideline") && !text.Contains("instructions"))
		{
			return text.Contains("rule");
		}
		return true;
	}
}
