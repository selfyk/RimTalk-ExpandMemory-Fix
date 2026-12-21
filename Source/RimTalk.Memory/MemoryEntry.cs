using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public class MemoryEntry : IExposable
{
	public long Id;

	private long _originId;

	public int GameTick = -1;

	private int _endGameTick = -1;

	public string Content;

	public MemoryType Type;

	public MemoryLayer Layer;

	private float _importance = -1f;

	public float Activity = -1f;

	public string relatedPawnId;

	public string relatedPawnName;

	public string location;

	public List<string> tags = new List<string>();

	public List<string> keywords = new List<string>();

	public bool IsUserEdited;

	public bool IsPinned;

	public string Notes;

	public long OriginId
	{
		get
		{
			if (_originId != 0L)
			{
				return _originId;
			}
			return Id;
		}
		set
		{
			_originId = value;
		}
	}

	public int EndGameTick
	{
		get
		{
			if (_endGameTick != -1)
			{
				return _endGameTick;
			}
			return GameTick;
		}
		set
		{
			_endGameTick = value;
		}
	}

	public float Importance
	{
		get
		{
			return _importance;
		}
		set
		{
			_importance = Math.Clamp(value, 0f, 1f);
		}
	}

	public string LayerName => Layer switch
	{
		MemoryLayer.Active => "Fresh",
		MemoryLayer.Situational => "Recent",
		MemoryLayer.EventLog => "Day summary",
		MemoryLayer.Archive => "Long-term",
		_ => "Unknown",
	};

	public string TypeName => Type switch
	{
		MemoryType.Conversation => "Conversation",
		MemoryType.Action => "Action",
		MemoryType.Summarization => "Summary",
		MemoryType.Event => "Event",
		MemoryType.Emotion => "Emotion",
		MemoryType.Relationship => "Relationship",
		MemoryType.Internal => "Internal",
		_ => "Unknown",
	};

	public bool ShouldBeCleaned
	{
		get
		{
			if (Activity < 0.025f)
			{
				return !IsPinned;
			}
			return false;
		}
	}

	public string AgeString
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			if (Layer == MemoryLayer.Archive)
			{
				return GenDate.DateMonthYearStringAt((long)GenDate.TickGameToAbs(GameTick), Vector2.zero);
			}
			TickManager tickManager = Find.TickManager;
			int? num = ((tickManager != null) ? new int?(tickManager.TicksGame) : ((int?)null)) - GameTick;
			if (!num.HasValue)
			{
				goto IL_00b6;
			}
			int valueOrDefault = num.GetValueOrDefault();
			string result;
			if (valueOrDefault >= 15000)
			{
				if (valueOrDefault < 120000)
				{
					result = ((valueOrDefault >= 60000) ? "yesterday" : "within the last day");
				}
				else
				{
					result = ((valueOrDefault >= 180000) ? GenDate.DateFullStringAt((long)GenDate.TickGameToAbs(GameTick), Vector2.zero) : "two days ago");
				}
			}
			else
			{
				if (valueOrDefault < 0)
				{
					goto IL_00b6;
				}
				result = ((valueOrDefault >= 2500) ? "a few hours ago" : "just now");
			}
			goto IL_00fd;
		IL_00fd:
			return result;
		IL_00b6:
			result = "unknown time";
			goto IL_00fd;
		}
	}

	public MemoryEntry()
	{
	}

	public MemoryEntry(string content, MemoryType type, MemoryLayer layer, float importance = 0.5f, string relatedPawn = null)
	{
		Id = GenerateId();
		TickManager tickManager = Find.TickManager;
		GameTick = ((tickManager != null) ? tickManager.TicksGame : (-1));
		Content = content;
		Type = type;
		Layer = layer;
		Activity = 1f;
		Importance = importance;
		relatedPawnName = relatedPawn;
		AddTypeTag();
	}

	public virtual void ExposeData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		if ((int)Scribe.mode == 1)
		{
			Scribe_Values.Look<long>(ref Id, "id", 0L, false);
		}
		if ((int)Scribe.mode == 2)
		{
			string serializedId = null;
			Scribe_Values.Look<string>(ref serializedId, "id", (string)null, false);
			Id = ParseId(serializedId);
		}
		Scribe_Values.Look<long>(ref _originId, "OriginId", 0L, false);
		Scribe_Values.Look<int>(ref GameTick, "timestamp", -1, false);
		Scribe_Values.Look<int>(ref _endGameTick, "EndGameTick", 0, false);
		Scribe_Values.Look<string>(ref Content, "content", (string)null, false);
		Scribe_Values.Look<MemoryType>(ref Type, "type", MemoryType.Conversation, false);
		Scribe_Values.Look<MemoryLayer>(ref Layer, "layer", MemoryLayer.Active, false);
		if ((int)Scribe.mode == 2 && Layer == MemoryLayer.Archive && EndGameTick == 0)
		{
			EndGameTick = GameTick + 900000;
		}
		Scribe_Values.Look<float>(ref _importance, "importance", -1f, false);
		Scribe_Values.Look<float>(ref Activity, "activity", -1f, false);
		Scribe_Values.Look<string>(ref relatedPawnId, "relatedPawnId", (string)null, false);
		Scribe_Values.Look<string>(ref relatedPawnName, "relatedPawnName", (string)null, false);
		Scribe_Values.Look<string>(ref location, "location", (string)null, false);
		Scribe_Collections.Look<string>(ref tags, "tags", (LookMode)1, Array.Empty<object>());
		Scribe_Collections.Look<string>(ref keywords, "keywords", (LookMode)1, Array.Empty<object>());
		Scribe_Values.Look<bool>(ref IsUserEdited, "isUserEdited", false, false);
		Scribe_Values.Look<bool>(ref IsPinned, "isPinned", false, false);
		Scribe_Values.Look<string>(ref Notes, "notes", (string)null, false);
		if (tags == null)
		{
			tags = new List<string>();
		}
		if (keywords == null)
		{
			keywords = new List<string>();
		}
	}

	private unsafe static long GenerateId()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Span<byte> val = stackalloc byte[8];
		long num;
		do
		{
			RandomNumberGenerator.Fill(val);
			num = BitConverter.ToInt64(val) & 0x7FFFFFFFFFFFFFFFL;
		}
		while (num == 0L);
		return num;
	}

	private static long ParseId(string serializedId)
	{
		if (serializedId == null)
		{
			Log.Warning("[RimTalk.Memory] Memory ID is null; a new ID was generated");
			return GenerateId();
		}
		if (long.TryParse(serializedId, NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result > 0)
		{
			return result;
		}
		if (serializedId.StartsWith("mem-", StringComparison.Ordinal) && long.TryParse(serializedId.Substring("mem-".Length), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result) && result > 0)
		{
			return result;
		}
		Log.Warning("[RimTalk.Memory] Memory ID \"" + serializedId + "\" is not valid; a new ID was generated");
		return GenerateId();
	}

	private void AddTypeTag()
	{
		AddTag(Type switch
		{
			MemoryType.Conversation => "conversation",
			MemoryType.Action => "action",
			MemoryType.Summarization => "summary",
			MemoryType.Event => "event",
			MemoryType.Emotion => "emotion",
			MemoryType.Relationship => "relationship",
			MemoryType.Internal => "internal context",
			_ => null,
		});
	}

	public void AddTag(string tag)
	{
		if (!string.IsNullOrWhiteSpace(tag) && !tags.Contains(tag))
		{
			tags.Add(tag);
		}
	}

	public void RemoveTag(string tag)
	{
		if (!string.IsNullOrWhiteSpace(tag))
		{
			tags.Remove(tag);
		}
	}

	public void AddKeyword(string keyword)
	{
		if (!string.IsNullOrWhiteSpace(keyword) && !keywords.Contains(keyword))
		{
			keywords.Add(keyword);
		}
	}

	public void RemoveKeyword(string keyword)
	{
		if (!string.IsNullOrWhiteSpace(keyword))
		{
			keywords.Remove(keyword);
		}
	}

	public void Decay(float rate)
	{
		if (!IsPinned)
		{
			Activity *= 1f - rate;
		}
	}

	public float CalculateRetrievalScore(string context, List<string> contextKeywords)
	{
		float num = 0f;
		float num2 = (float)Math.Exp((0f - (float)(Find.TickManager.TicksGame - GameTick)) / 60000f);
		num += num2 * 0.3f;
		num += Importance * 0.3f;
		num += Activity * 0.2f;
		if (contextKeywords != null && contextKeywords.Count > 0)
		{
			int num3 = 0;
			foreach (string keyword in keywords)
			{
				if (contextKeywords.Contains(keyword))
				{
					num3++;
				}
			}
			float num4 = (float)num3 / (float)Math.Max(keywords.Count, contextKeywords.Count);
			num += num4 * 0.2f;
		}
		if (IsPinned)
		{
			num += 0.3f;
		}
		if (IsUserEdited)
		{
			num += 0.2f;
		}
		return num;
	}

	public virtual MemoryEntry Privatize()
	{
		return this;
	}
}
