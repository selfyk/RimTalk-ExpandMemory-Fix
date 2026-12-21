using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using RimTalk.MemoryPatch;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

public static class EventRecordKnowledgeGenerator
{
	private static HashSet<int> processedLogIDs = new HashSet<int>();

	private static readonly Dictionary<string, float> ImportantKeywords = new Dictionary<string, float>
	{
		{ "passed away", 1f },
		{ "downed", 1f },
		{ "was killed", 1f },
		{ "slain", 1f },
		{ "sacrificed", 1f },
		{ "died", 1f },
		{ "killed", 1f },
		{ "death", 1f },
		{ "dead", 1f },
		{ "raided", 0.9f },
		{ "assault", 0.9f },
		{ "defended", 0.9f },
		{ "raid", 0.9f },
		{ "attack", 0.9f },
		{ "repelled", 0.85f },
		{ "victory", 0.85f },
		{ "defeated", 0.85f },
		{ "mourning", 0.9f },
		{ "buried", 0.9f },
		{ "was buried", 0.9f },
		{ "funeral", 0.9f },
		{ "burial", 0.9f },
		{ "held a funeral", 0.9f },
		{ "laid to rest", 0.9f },
		{ "marriage", 0.85f },
		{ "engagement", 0.85f },
		{ "married", 0.85f },
		{ "engaged", 0.85f },
		{ "bride", 0.85f },
		{ "wedding", 0.85f },
		{ "held a wedding", 0.85f },
		{ "broke up", 0.75f },
		{ "divorce", 0.75f },
		{ "breakup", 0.75f },
		{ "years old", 0.7f },
		{ "birthday", 0.7f },
		{ "celebrated", 0.6f },
		{ "celebration", 0.6f },
		{ "had a birthday", 0.7f },
		{ "birthday party", 0.7f },
		{ "discovered", 0.8f },
		{ "breakthrough", 0.8f },
		{ "finished research", 0.8f },
		{ "research complete", 0.8f },
		{ "research finished", 0.8f },
		{ "invented", 0.8f },
		{ "invention", 0.8f },
		{ "a year since", 0.7f },
		{ "anniversary", 0.7f },
		{ "commemorat", 0.7f },
		{ "joins", 0.8f },
		{ "escaped", 0.8f },
		{ "left the colony", 0.8f },
		{ "joined", 0.8f },
		{ "fled", 0.8f },
		{ "new recruit", 0.75f },
		{ "recruited", 0.75f },
		{ "new member", 0.8f },
		{ "exploded", 0.85f },
		{ "smoke", 0.85f },
		{ "burned", 0.85f },
		{ "explosion", 0.85f },
		{ "fire", 0.85f },
		{ "poison ship", 0.85f },
		{ "twister", 0.85f },
		{ "tornado", 0.85f },
		{ "plague", 0.85f },
		{ "famine", 0.8f },
		{ "starved", 0.8f },
		{ "starvation", 0.8f },
		{ "solar flare", 0.75f },
		{ "eclipse", 0.75f },
		{ "insects", 0.85f },
		{ "infestation", 0.85f },
		{ "trader", 0.6f },
		{ "caravan", 0.6f },
		{ "visitor", 0.6f },
		{ "errand", 0.65f },
		{ "quest", 0.65f }
	};

	public static void ScanRecentPlayLog()
	{
		if (!RimTalkMemoryPatchMod.Settings.enableEventRecordKnowledge)
		{
			return;
		}
		try
		{
			PlayLog playLog = Find.PlayLog;
			if (playLog == null || playLog.AllEntries == null)
			{
				return;
			}
			CommonKnowledgeLibrary commonKnowledge = MemoryManager.GetCommonKnowledge();
			if (commonKnowledge == null)
			{
				return;
			}
			UpdateEventKnowledgeTimePrefix(commonKnowledge);
			int num = 0;
			int ticksGame = Find.TickManager.TicksGame;
			int num2 = ticksGame - 2500;
			List<LogEntry> allEntries = playLog.AllEntries;
			int count = allEntries.Count;
			int num3 = 0;
			int num4 = Math.Min(50, count);
			int num5 = count - 1;
			while (num5 >= 0 && num3 < num4)
			{
				try
				{
					LogEntry val = allEntries[num5];
					if (val != null)
					{
						num3++;
						if (val.Age < num2)
						{
							break;
						}
						int hashCode = ((object)val).GetHashCode();
						if (!processedLogIDs.Contains(hashCode))
						{
							processedLogIDs.Add(hashCode);
							if (processedLogIDs.Count > 2000)
							{
								foreach (int item in processedLogIDs.Take(1000).ToList())
								{
									processedLogIDs.Remove(item);
								}
							}
							string eventText = ExtractEventInfo(val);
							if (!string.IsNullOrEmpty(eventText) && !GenCollection.Any<CommonKnowledgeEntry>(commonKnowledge.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.content.Contains(eventText.Substring(0, Math.Min(15, eventText.Length))))))
							{
								float importance = CalculateImportance(eventText);
								string originalEventText = ExtractOriginalEventText(eventText);
								CommonKnowledgeEntry entry = new CommonKnowledgeEntry("event,history", eventText)
								{
									importance = importance,
									isEnabled = true,
									isUserEdited = false,
									creationTick = ticksGame,
									originalEventText = originalEventText
								};
								commonKnowledge.AddEntry(entry);
								num++;
								if (Prefs.DevMode && UnityEngine.Random.value < 0.1f)
								{
									Log.Message("[EventRecord] Created event knowledge: " + eventText.Substring(0, Math.Min(50, eventText.Length)) + "...");
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					if (Prefs.DevMode && UnityEngine.Random.value < 0.2f)
					{
						Log.Warning("[EventRecord] Error processing log entry: " + ex.Message);
					}
				}
				num5--;
			}
			if (num > 0 && Prefs.DevMode && UnityEngine.Random.value < 0.1f)
			{
				Log.Message($"[EventRecord] Scanned {num3} entries, processed {num} new events (total: {count})");
			}
		}
		catch (Exception ex2)
		{
			if (Prefs.DevMode && UnityEngine.Random.value < 0.2f)
			{
				Log.Error("[EventRecord] Error scanning PlayLog: " + ex2.Message);
			}
		}
	}

	private static string ExtractEventInfo(LogEntry logEntry)
	{
		if (logEntry == null)
		{
			return null;
		}
		try
		{
			if (((object)logEntry).GetType().Name == "PlayLogEntry_Interaction")
			{
				return null;
			}
			if (((object)logEntry).GetType().Name == "PlayLogEntry_Incident")
			{
				string text = logEntry.ToGameStringFromPOV((Thing)null, false);
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				if (!text.Contains("passed away") && !text.Contains("died") && !text.Contains("killed") && !text.Contains("dead") && !text.Contains("death") && !text.Contains("funeral") && !text.Contains("burial") && !text.Contains("buried") && !text.Contains("marriage") && !text.Contains("wedding") && !text.Contains("married") && !text.Contains("birthday") && !text.Contains("birthday") && !text.Contains("breakthrough") && !text.Contains("breakthrough"))
				{
					return null;
				}
			}
			string text2 = logEntry.ToGameStringFromPOV((Thing)null, false);
			if (string.IsNullOrEmpty(text2))
			{
				return null;
			}
			if (text2.Length < 10 || text2.Length > 200)
			{
				return null;
			}
			if (IsBoringMessage(text2))
			{
				return null;
			}
			if (!ImportantKeywords.Keys.Any((string k) => text2.Contains(k)) && !(((object)logEntry).GetType().Name == "PlayLogEntry_Incident"))
			{
				return null;
			}
			if (IsConversationContent(text2))
			{
				return null;
			}
			string text3 = ExtractKeyInformation(text2);
			if (string.IsNullOrEmpty(text3))
			{
				return null;
			}
			int num = (Find.TickManager.TicksGame - logEntry.Age) / 60000;
			string text4 = "";
			if (num < 1)
			{
				text4 = "Today: ";
			}
			else if (num < 3)
			{
				text4 = $"{num}d ago: ";
			}
			else
			{
				if (num >= 7)
				{
					return null;
				}
				text4 = $"~{num}d ago: ";
			}
			return text4 + text3;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string ExtractKeyInformation(string fullText)
	{
		if (string.IsNullOrEmpty(fullText))
		{
			return null;
		}
		try
		{
			fullText = CleanBillText(fullText);
			string text = ExtractMainPerson(fullText);
			string text2 = ExtractMainAction(fullText);
			string text3 = ExtractTarget(fullText, text);
			string text4 = ExtractQuantity(fullText);
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(text2);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				list.Add(text3);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				list.Add(text4);
			}
			if (list.Count < 2)
			{
				return (fullText.Length > 40) ? fullText.Substring(0, 40) : fullText;
			}
			return string.Join(" ", list);
		}
		catch (Exception ex)
		{
			if (Prefs.DevMode)
			{
				Log.Warning("[EventRecord] Key info extraction failed: " + ex.Message);
			}
			return (fullText.Length > 40) ? fullText.Substring(0, 40) : fullText;
		}
	}

	private static string CleanBillText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		try
		{
			Match match = Regex.Match(text, "finished (target\\.[A-Za-z0-9]+|.+?) bill[\\-](.+?)(?:[,.\\s]|$)", RegexOptions.IgnoreCase);
			if (match.Success)
			{
				string input = match.Groups[2].Value.Trim();
				input = Regex.Replace(input, "[\\(].*?[\\)]", "").Trim();
				string[] array = text.Split(new char[3] { '完', '成', ' ' }, StringSplitOptions.RemoveEmptyEntries);
				string text2 = ((array.Length != 0) ? array[0].Trim() : "");
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(input))
				{
					return text2 + " made items at " + input + "";
				}
				if (!string.IsNullOrEmpty(input))
				{
					return "Items were made at " + input + "";
				}
			}
			text = Regex.Replace(text, "target\\.[A-Za-z0-9]+", "", RegexOptions.IgnoreCase);
			return text.Trim();
		}
		catch (Exception ex)
		{
			if (Prefs.DevMode)
			{
				Log.Warning("[EventRecord] Bill text cleaning failed: " + ex.Message);
			}
			return text;
		}
	}

	private static string ExtractMainPerson(string text)
	{
		string[] array = new string[9] { " at ", "'s ", " will ", " was ", " to ", " with ", " and ", " on ", " " };
		foreach (string value in array)
		{
			int num = text.IndexOf(value);
			if (num > 0 && num < 15)
			{
				string text2 = text.Substring(0, num).Trim();
				if (text2.Length >= 2 && text2.Length <= 8 && !text2.Any((char c) => char.IsPunctuation(c) || char.IsDigit(c)))
				{
					return text2;
				}
			}
		}
		if (text.Length >= 2)
		{
			string text3 = text.Substring(0, Math.Min(5, text.Length)).Trim();
			if (!text3.Any((char c) => char.IsPunctuation(c)))
			{
				return text3;
			}
		}
		return null;
	}

	private static string ExtractMainAction(string text)
	{
		List<string> list = (from k in ImportantKeywords.Keys
							 where text.Contains(k)
							 orderby ImportantKeywords[k] descending, k.Length descending
							 select k).ToList();
		if (GenCollection.Any<string>(list))
		{
			return list.First();
		}
		string[] array = new string[14]
		{
			"planted", "built", "finished", "killed", "attacked", "defended", "made", "cooked", "researched", "treated",
			"joined", "left", "died", "was hurt"
		};
		foreach (string text2 in array)
		{
			if (text.Contains(text2))
			{
				return text2;
			}
		}
		return null;
	}

	private static string ExtractTarget(string text, string mainPerson)
	{
		string text2 = text;
		if (!string.IsNullOrEmpty(mainPerson))
		{
			int num = text.IndexOf(mainPerson);
			if (num >= 0)
			{
				text2 = text.Substring(num + mainPerson.Length);
			}
		}
		string[] array = new string[8] { "killed by ", "killed ", "attacked ", "built ", "made ", "finished ", "treated ", " by " };
		foreach (string text3 in array)
		{
			int num2 = text2.IndexOf(text3);
			if (num2 < 0)
			{
				continue;
			}
			int num3 = num2 + text3.Length;
			if (num3 < text2.Length)
			{
				string text4 = text2.Substring(num3, Math.Min(15, text2.Length - num3));
				text4 = text4.Split('，', '。', '、', '；', '的', '在', '和', ' ')[0].Trim();
				if (text4.Length >= 2 && text4.Length <= 10)
				{
					return text4;
				}
			}
		}
		return null;
	}

	private static string ExtractQuantity(string text)
	{
		Match match = Regex.Match(text, "\\d+");
		if (match.Success)
		{
			int num = int.Parse(match.Value);
			if (num > 1 && num < 10000)
			{
				return $"×{num}";
			}
		}
		return null;
	}

	public static void CleanupProcessedRecords()
	{
		if (processedLogIDs.Count <= 2000)
		{
			return;
		}
		foreach (int item in processedLogIDs.Take(1000).ToList())
		{
			processedLogIDs.Remove(item);
		}
	}

	private static void UpdateEventKnowledgeTimePrefix(CommonKnowledgeLibrary library)
	{
		if (library == null)
		{
			return;
		}
		try
		{
			int ticksGame = Find.TickManager.TicksGame;
			int num = 0;
			foreach (CommonKnowledgeEntry item in (from e in library.Entries
												   where e.tag != null && (e.tag.Contains("event") || e.tag.Contains("history"))
												   where e.creationTick >= 0
												   select e).ToList())
			{
				item.UpdateEventTimePrefix(ticksGame);
				num++;
			}
			if (num > 0 && Prefs.DevMode && UnityEngine.Random.value < 0.05f)
			{
				Log.Message($"[EventRecord] Updated time prefix for {num} event knowledge entries");
			}
		}
		catch (Exception ex)
		{
			Log.Error("[EventRecord] Error updating event time prefix: " + ex.Message);
		}
	}

	private static string ExtractOriginalEventText(string eventText)
	{
		if (string.IsNullOrEmpty(eventText))
		{
			return eventText;
		}
		string[] array = new string[12]
		{
			"Today: ", "1d ago: ", "2d ago: ", "3d ago: ", "4d ago: ", "5d ago: ", "6d ago: ", "~3d ago: ", "~4d ago: ", "~5d ago: ",
			"~6d ago: ", "~7d ago: "
		};
		foreach (string text in array)
		{
			if (eventText.StartsWith(text))
			{
				return eventText.Substring(text.Length);
			}
		}
		return eventText;
	}

	private static bool IsConversationContent(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		return new string[20]
		{
			"says:", "said:", "say:", "said \"", "says \"", "asks:", "asked:", "ask:", "asked \"", "asks \"",
			"answers:", "replied:", "answered:", "replied \"", "answers \"", "shouts:", "shouted:", "yells:", "yelled:", "cried:"
		}.Any((string marker) => text.Contains(marker));
	}

	private static bool IsBoringMessage(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		return new string[11]
		{
			"walked", "had a meal", "slept", "relaxing", "wandered", "took a nap", "walking", "eating", "sleeping", "recreation",
			"wandering"
		}.Any((string k) => text.Contains(k));
	}

	private static float CalculateImportance(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0.5f;
		}
		KeyValuePair<string, float> keyValuePair = (from kv in ImportantKeywords
													where text.Contains(kv.Key)
													orderby kv.Value descending
													select kv).FirstOrDefault();
		if (keyValuePair.Key != null)
		{
			return keyValuePair.Value;
		}
		return 0.4f;
	}
}
