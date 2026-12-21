using System.Collections.Generic;
using System.Text;

namespace RimTalk.Memory.Injection;

public static class MemoryFormatter
{
	public static string Format(List<MemoryEntry> memories, int startIndex = 1)
	{
		if (memories == null || memories.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = startIndex;
		foreach (MemoryEntry memory in memories)
		{
			string memoryTypeTag = GetMemoryTypeTag(memory.Type);
			string timeString = GetTimeString(memory);
			stringBuilder.AppendLine($"{num}. [{memoryTypeTag}] {memory.Content} ({timeString})");
			num++;
		}
		return stringBuilder.ToString().TrimEnd();
	}

	public static string FormatSingle(MemoryEntry memory, int index)
	{
		if (memory == null)
		{
			return string.Empty;
		}
		string memoryTypeTag = GetMemoryTypeTag(memory.Type);
		string timeString = GetTimeString(memory);
		return $"{index}. [{memoryTypeTag}] {memory.Content} ({timeString})";
	}

	private static string GetTimeString(MemoryEntry memory)
	{
		return memory.AgeString;
	}

	public static string GetMemoryTypeTag(MemoryType type)
	{
		return type switch
		{
			MemoryType.Conversation => "Conversation", 
			MemoryType.Action => "Action", 
			MemoryType.Summarization => "Summarization", 
			MemoryType.Event => "Event", 
			MemoryType.Emotion => "Emotion", 
			MemoryType.Relationship => "Relationship", 
			_ => "Memory", 
		};
	}
}
