using System;

namespace RimTalk.Memory;

public enum MemoryType
{
	Conversation,
	[Obsolete("已废弃，保留以确保 enum 运作")]
	Interaction,
	Action,
	Summarization,
	Event,
	Emotion,
	Relationship,
	Internal
}
