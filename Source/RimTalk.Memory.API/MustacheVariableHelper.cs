using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Verse;

namespace RimTalk.Memory.API;

public static class MustacheVariableHelper
{
	private static Dictionary<string, List<(string name, string description)>> _cachedVariables;

	private static HashSet<string> _cachedPawnProperties;

	private static Assembly _rimTalkAssembly;

	private static Assembly GetRimTalkAssembly()
	{
		if (_rimTalkAssembly == null)
		{
			_rimTalkAssembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == "RimTalk");
		}
		return _rimTalkAssembly;
	}

	public static Dictionary<string, List<(string name, string description)>> GetBuiltinVariables()
	{
		if (_cachedVariables != null)
		{
			return _cachedVariables;
		}
		Assembly rimTalkAssembly = GetRimTalkAssembly();
		if (rimTalkAssembly == null)
		{
			_cachedVariables = GetFallbackVariables();
			return _cachedVariables;
		}
		try
		{
			MethodInfo methodInfo = rimTalkAssembly.GetType("RimTalk.Prompt.VariableDefinitions")?.GetMethod("GetScribanVariables", BindingFlags.Static | BindingFlags.Public);
			if (methodInfo != null)
			{
				_cachedVariables = ConvertDictionaryResult(methodInfo.Invoke(null, null));
				if (_cachedVariables.Count > 0)
				{
					return _cachedVariables;
				}
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Failed to get builtin variables: " + ex.Message);
		}
		_cachedVariables = GetFallbackVariables();
		return _cachedVariables;
	}

	public static Dictionary<string, List<(string name, string description, bool isPawnProperty)>> GetCategorizedMatchingSources()
	{
		Dictionary<string, List<(string, string, bool)>> dictionary = new Dictionary<string, List<(string, string, bool)>>();
		foreach (KeyValuePair<string, List<(string, string)>> builtinVariable in GetBuiltinVariables())
		{
			List<(string, string, bool)> list = new List<(string, string, bool)>();
			foreach (var item2 in builtinVariable.Value)
			{
				if (!(item2.Item1 == "json.format") && !(item2.Item1 == "chat.history") && !item2.Item1.StartsWith("#") && !(item2.Item1 == "knowledge") && !item2.Item1.StartsWith("knowledge."))
				{
					bool flag = item2.Item1.StartsWith("pawn.") && !item2.Item1.StartsWith("pawn.memory");
					string text;
					if (!flag)
					{
						(text, _) = item2;
					}
					else
					{
						text = item2.Item1.Substring(5);
					}
					string item = text;
					list.Add((item, item2.Item2, flag));
				}
			}
			if (list.Count > 0)
			{
				dictionary[builtinVariable.Key] = list;
			}
		}
		return dictionary;
	}

	public static bool IsPawnProperty(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			return false;
		}
		if (_cachedPawnProperties == null)
		{
			_cachedPawnProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, List<(string, string)>> builtinVariable in GetBuiltinVariables())
			{
				foreach (var item in builtinVariable.Value)
				{
					if (item.Item1.StartsWith("pawn.") && !item.Item1.StartsWith("pawn.memory"))
					{
						_cachedPawnProperties.Add(item.Item1.Substring(5));
					}
				}
			}
		}
		return _cachedPawnProperties.Contains(propertyName);
	}

	public static bool TryGetPawnPropertyValue(string propertyName, Pawn pawn, out string value)
	{
		value = null;
		if (pawn == null || string.IsNullOrEmpty(propertyName))
		{
			return false;
		}
		Assembly rimTalkAssembly = GetRimTalkAssembly();
		if (rimTalkAssembly == null)
		{
			return false;
		}
		try
		{
			Type type = rimTalkAssembly.GetType("RimTalk.API.ContextHookRegistry");
			if (type != null)
			{
				MethodInfo method = type.GetMethod("TryGetPawnVariable", BindingFlags.Static | BindingFlags.Public);
				if (method != null)
				{
					// Bersihkan prefix "pawn." kalau kepake dobel
					string cleanName = propertyName.StartsWith("pawn.", StringComparison.OrdinalIgnoreCase)
						? propertyName.Substring(5)
						: propertyName;

					object[] array = new object[3] { cleanName, pawn, null };
					if ((bool)method.Invoke(null, array))
					{
						value = array[2] as string;
						if (!string.IsNullOrEmpty(value))
						{
							return true;
						}
					}
				}
			}
			Type type2 = rimTalkAssembly.GetType("RimTalk.Prompt.ScribanParser");
			Type type3 = rimTalkAssembly.GetType("RimTalk.Prompt.PromptContext");
			if (type2 != null && type3 != null)
			{
				object obj = Activator.CreateInstance(type3, pawn, null);
				string text = "{{pawn." + propertyName + "}}";
				MethodInfo method2 = type2.GetMethod("Render", BindingFlags.Static | BindingFlags.Public);
				if (method2 != null)
				{
					string text2 = method2.Invoke(null, new object[3] { text, obj, false }) as string;
					if (!string.IsNullOrEmpty(text2) && text2 != text)
					{
						value = text2;
						return true;
					}
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			if (Prefs.DevMode)
			{
				Log.Warning("[MemoryPatch] TryGetPawnPropertyValue failed: " + ex.Message);
			}
			return false;
		}
	}

	public static void ClearCache()
	{
		_cachedVariables = null;
		_cachedPawnProperties = null;
		_rimTalkAssembly = null;
	}

	private static Dictionary<string, List<(string, string)>> ConvertDictionaryResult(object result)
	{
		Dictionary<string, List<(string, string)>> dictionary = new Dictionary<string, List<(string, string)>>();
		if (result == null)
		{
			return dictionary;
		}
		try
		{
			if (result is Dictionary<string, List<(string, string)>> result2)
			{
				return result2;
			}
			if (result is IDictionary dictionary2)
			{
				foreach (object key in dictionary2.Keys)
				{
					string text = key?.ToString() ?? "";
					if (string.IsNullOrEmpty(text) || !(dictionary2[key] is IEnumerable enumerable))
					{
						continue;
					}
					List<(string, string)> list = new List<(string, string)>();
					foreach (object item2 in enumerable)
					{
						Type type = item2.GetType();
						string text2 = type.GetField("Item1")?.GetValue(item2)?.ToString() ?? "";
						string item = type.GetField("Item2")?.GetValue(item2)?.ToString() ?? "";
						if (!string.IsNullOrEmpty(text2))
						{
							list.Add((text2, item));
						}
					}
					if (list.Count > 0)
					{
						dictionary[text] = list;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Failed to convert result: " + ex.Message);
		}
		return dictionary;
	}

	private static Dictionary<string, List<(string, string)>> GetFallbackVariables()
	{
		return new Dictionary<string, List<(string, string)>>
		{
			["Context"] = new List<(string, string)>
			{
				("prompt", "Full dialogue prompt"),
				("context", "Pawn context"),
				("ctx.DialogueType", "Dialogue type"),
				("ctx.DialogueStatus", "Dialogue status")
			},
			["Pawn Shorthands"] = new List<(string, string)>
			{
				("pawn.name", "Name"),
				("pawn.backstory", "Backstory"),
				("pawn.traits", "Traits"),
				("pawn.mood", "Mood"),
				("pawn.job", "Current job"),
				("pawn.health", "Health"),
				("pawn.skills", "Skills")
			},
			["System"] = new List<(string, string)>
			{
				("hour", "Current hour"),
				("season", "Current season"),
				("weather", "Current weather")
			}
		};
	}

	public static List<(string name, string category, string description)> GetFlattenedVariables()
	{
		List<(string, string, string)> list = new List<(string, string, string)>();
		foreach (KeyValuePair<string, List<(string, string)>> builtinVariable in GetBuiltinVariables())
		{
			foreach (var item in builtinVariable.Value)
			{
				list.Add((item.Item1, builtinVariable.Key, item.Item2));
			}
		}
		return list;
	}

	public static List<(string propertyName, string description, bool isPawnProperty)> GetMatchingPropertyCategories()
	{
		List<(string, string, bool)> list = new List<(string, string, bool)>();
		foreach (KeyValuePair<string, List<(string, string, bool)>> categorizedMatchingSource in GetCategorizedMatchingSources())
		{
			list.AddRange(categorizedMatchingSource.Value);
		}
		return list;
	}

	public static List<(string name, string description)> GetMatchingSourceVariables()
	{
		List<(string, string)> list = new List<(string, string)>();
		foreach (KeyValuePair<string, List<(string, string)>> builtinVariable in GetBuiltinVariables())
		{
			foreach (var item in builtinVariable.Value)
			{
				if (!item.Item1.StartsWith("#") && item.Item1 != "json.format" && item.Item1 != "chat.history")
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static List<(string name, string description)> GetExtensionPawnVariables()
	{
		List<(string, string)> list = new List<(string, string)>();
		Assembly rimTalkAssembly = GetRimTalkAssembly();
		if (rimTalkAssembly == null)
		{
			return list;
		}
		try
		{
			MethodInfo methodInfo = rimTalkAssembly.GetType("RimTalk.API.ContextHookRegistry")?.GetMethod("GetAllCustomVariables", BindingFlags.Static | BindingFlags.Public);
			if (methodInfo != null && methodInfo.Invoke(null, null) is IEnumerable enumerable)
			{
				foreach (object item2 in enumerable)
				{
					Type type = item2.GetType();
					string text = type.GetField("Item1")?.GetValue(item2)?.ToString() ?? "";
					string text2 = type.GetField("Item4")?.GetValue(item2)?.ToString() ?? "";
					string item = type.GetField("Item3")?.GetValue(item2)?.ToString() ?? "";
					if (text2 == "Pawn" && !string.IsNullOrEmpty(text))
					{
						if (text.StartsWith("pawn.", StringComparison.OrdinalIgnoreCase))
						{
							text = text.Substring(5);
						}
						list.Add((text, item));
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<(string name, string description)> GetExtensionContextVariables()
	{
		List<(string, string)> list = new List<(string, string)>();
		Assembly rimTalkAssembly = GetRimTalkAssembly();
		if (rimTalkAssembly == null)
		{
			return list;
		}
		try
		{
			MethodInfo methodInfo = rimTalkAssembly.GetType("RimTalk.API.ContextHookRegistry")?.GetMethod("GetAllCustomVariables", BindingFlags.Static | BindingFlags.Public);
			if (methodInfo != null && methodInfo.Invoke(null, null) is IEnumerable enumerable)
			{
				foreach (object item2 in enumerable)
				{
					Type type = item2.GetType();
					string text = type.GetField("Item1")?.GetValue(item2)?.ToString() ?? "";
					string text2 = type.GetField("Item4")?.GetValue(item2)?.ToString() ?? "";
					string item = type.GetField("Item3")?.GetValue(item2)?.ToString() ?? "";
					if (text2 == "Context" && !string.IsNullOrEmpty(text))
					{
						list.Add((text, item));
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}
}
