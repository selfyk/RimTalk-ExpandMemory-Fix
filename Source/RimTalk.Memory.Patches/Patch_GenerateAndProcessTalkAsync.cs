using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimTalk.Memory.API;
using RimTalk.Memory.VectorDB;
using RimTalk.MemoryPatch;
using RimWorld.Planet;
using Verse;

namespace RimTalk.Memory.Patches;

[HarmonyPatch]
public static class Patch_GenerateAndProcessTalkAsync
{
	[HarmonyTargetMethod]
	public static MethodBase TargetMethod()
	{
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == "RimTalk");
		if (assembly == null)
		{
			Log.Warning("[RimTalk Memory] RimTalk assembly not found for GenerateAndProcessTalkAsync patch");
			return null;
		}
		Type type = assembly.GetType("RimTalk.Service.TalkService");
		if (type == null)
		{
			Log.Warning("[RimTalk Memory] TalkService type not found");
			return null;
		}
		MethodInfo method = type.GetMethod("GenerateAndProcessTalkAsync", BindingFlags.Static | BindingFlags.NonPublic);
		if (method == null)
		{
			Log.Warning("[RimTalk Memory] GenerateAndProcessTalkAsync method not found");
			return null;
		}
		Log.Message("[RimTalk Memory] ✓ Found GenerateAndProcessTalkAsync for patching");
		return method;
	}

	[HarmonyPrefix]
	public static void Prefix(object talkRequest)
	{
		try
		{
			RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
			if (!settings.enableVectorEnhancement)
			{
				return;
			}
			KnowledgeVariableProvider.KnowledgeInjectionContext lastContext = KnowledgeVariableProvider.GetLastContext();
			if (lastContext == null)
			{
				return;
			}
			Type type = talkRequest.GetType();
			PropertyInfo property = type.GetProperty("PromptMessages");
			PropertyInfo property2 = type.GetProperty("Context");
			string dialogueType = lastContext.DialogueType;
			string matchText = lastContext.MatchText;
			Pawn speaker = lastContext.Speaker;
			Pawn listener = lastContext.Listener;
			string keywordKnowledge = lastContext.KeywordKnowledge;
			if (string.IsNullOrEmpty(dialogueType))
			{
				return;
			}
			string text = null;
			try
			{
				List<(string, float)> result = VectorService.Instance.FindBestLoreIdsAsync(dialogueType, settings.maxVectorResults, settings.vectorSimilarityThreshold).Result;
				if (result != null && result.Count > 0)
				{
					World world = Find.World;
					MemoryManager memoryManager = ((world != null) ? world.GetComponent<MemoryManager>() : null);
					if (memoryManager != null)
					{
						HashSet<string> hashSet = new HashSet<string>();
						try
						{
							memoryManager.CommonKnowledge.InjectKnowledgeWithDetails(matchText, settings.maxVectorResults, out var scores, speaker, listener);
							if (scores != null)
							{
								foreach (KnowledgeScore item2 in scores)
								{
									hashSet.Add(item2.Entry.id);
								}
							}
						}
						catch
						{
						}
						List<CommonKnowledgeEntry> list = memoryManager.CommonKnowledge.Entries.ToList();
						List<(CommonKnowledgeEntry, float, float)> list2 = new List<(CommonKnowledgeEntry, float, float)>();
						foreach (var item3 in result)
						{
							var (id, num) = item3;
							if (!hashSet.Contains(id))
							{
								CommonKnowledgeEntry commonKnowledgeEntry = GenCollection.FirstOrDefault<CommonKnowledgeEntry>(list, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.id == id));
								if (commonKnowledgeEntry != null)
								{
									float item = num + commonKnowledgeEntry.importance * 0.2f;
									list2.Add((commonKnowledgeEntry, num, item));
								}
							}
						}
						List<(CommonKnowledgeEntry, float, float)> list3 = list2.OrderByDescending(((CommonKnowledgeEntry Entry, float Similarity, float Score) x) => x.Score).ToList();
						if (list3.Count > 0)
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.AppendLine();
							stringBuilder.AppendLine("#### Vector Enhanced:");
							int num2 = 1;
							foreach (var item4 in list3)
							{
								stringBuilder.AppendLine($"{num2}. [{item4.Item1.tag}] {item4.Item1.content}");
								num2++;
							}
							text = stringBuilder.ToString();
							string arg = string.Join(", ", list3.Select(((CommonKnowledgeEntry Entry, float Similarity, float Score) r) => $"{r.Entry.tag}:{r.Similarity:F3}"));
							Log.Message($"[RimTalk Memory] Vector matched {list3.Count} knowledge entries. Similarities: {arg}");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Warning("[RimTalk Memory] Vector search error: " + ex.Message);
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			bool flag = false;
			if (property2 != null && !flag)
			{
				try
				{
					string text2 = property2.GetValue(talkRequest) as string;
					if (!string.IsNullOrEmpty(text2) && text2.Contains("(No matching knowledge found)"))
					{
						string value = text2.Replace("(No matching knowledge found)", "(No matching knowledge found)" + text);
						property2.SetValue(talkRequest, value);
						flag = true;
					}
					else if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(keywordKnowledge) && text2.Contains(keywordKnowledge))
					{
						int startIndex = text2.IndexOf(keywordKnowledge) + keywordKnowledge.Length;
						string value2 = text2.Insert(startIndex, text);
						property2.SetValue(talkRequest, value2);
						flag = true;
					}
				}
				catch
				{
				}
			}
			if (property != null && !flag)
			{
				try
				{
					object value3 = property.GetValue(talkRequest);
					if (value3 != null && value3 is IList { Count: >0 } list4)
					{
						Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == "RimTalk");
						Type type2 = assembly?.GetType("RimTalk.Source.Data.Role");
						if (type2 == null)
						{
							type2 = assembly?.GetType("RimTalk.Data.Role");
						}
						if (type2 != null)
						{
							object obj3 = Enum.Parse(type2, "System");
							int num3 = -1;
							string text3 = null;
							object obj4 = null;
							bool flag2 = false;
							bool flag3 = false;
							string value4 = ((!string.IsNullOrEmpty(keywordKnowledge) && keywordKnowledge.Length > 10) ? keywordKnowledge.Substring(0, Math.Min(50, keywordKnowledge.Length)) : null);
							for (int num4 = 0; num4 < list4.Count; num4++)
							{
								object obj5 = list4[num4];
								Type type3 = obj5.GetType();
								FieldInfo fieldInfo = type3.GetField("Item2") ?? type3.GetField("content");
								FieldInfo fieldInfo2 = type3.GetField("Item1") ?? type3.GetField("role");
								if (fieldInfo != null)
								{
									string text4 = (fieldInfo.GetValue(obj5) as string) ?? "";
									if (!string.IsNullOrEmpty(value4) && text4.Contains(value4))
									{
										num3 = num4;
										text3 = text4;
										obj4 = fieldInfo2?.GetValue(obj5);
										flag2 = true;
										break;
									}
									if (text4.Contains("(No matching knowledge found)"))
									{
										num3 = num4;
										text3 = text4;
										obj4 = fieldInfo2?.GetValue(obj5);
										flag3 = true;
									}
								}
							}
							if (flag2 && num3 >= 0 && text3 != null)
							{
								int num5 = text3.IndexOf(keywordKnowledge) + keywordKnowledge.Length;
								if (num5 > 0 && num5 <= text3.Length)
								{
									string text5 = text3.Insert(num5, text);
									object value5 = Activator.CreateInstance(typeof(ValueTuple<, >).MakeGenericType(type2, typeof(string)), obj4 ?? obj3, text5);
									list4[num3] = value5;
									flag = true;
								}
							}
							else if (flag3 && num3 >= 0 && text3 != null)
							{
								string text6 = text3.Replace("(No matching knowledge found)", "(No matching knowledge found)" + text);
								object value6 = Activator.CreateInstance(typeof(ValueTuple<, >).MakeGenericType(type2, typeof(string)), obj4 ?? obj3, text6);
								list4[num3] = value6;
								flag = true;
							}
							else
							{
								int num6 = list4.Count - 1;
								if (num6 >= 0)
								{
									object obj6 = list4[num6];
									Type type4 = obj6.GetType();
									FieldInfo fieldInfo3 = type4.GetField("Item2") ?? type4.GetField("content");
									FieldInfo fieldInfo4 = type4.GetField("Item1") ?? type4.GetField("role");
									if (fieldInfo3 != null)
									{
										string obj7 = (fieldInfo3.GetValue(obj6) as string) ?? "";
										object obj8 = fieldInfo4?.GetValue(obj6) ?? obj3;
										string text7 = obj7 + "\n" + text;
										object value7 = Activator.CreateInstance(typeof(ValueTuple<, >).MakeGenericType(type2, typeof(string)), obj8, text7);
										list4[num6] = value7;
										flag = true;
									}
								}
							}
						}
					}
				}
				catch
				{
				}
			}
			KnowledgeVariableProvider.ClearContext();
		}
		catch (Exception arg2)
		{
			Log.Error($"[RimTalk Memory] Error in GenerateAndProcessTalkAsync Prefix: {arg2}");
		}
	}
}
