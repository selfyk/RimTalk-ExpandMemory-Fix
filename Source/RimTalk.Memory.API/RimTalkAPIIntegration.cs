using System;
using System.Reflection;
using RimTalk.Prompt;
using Verse;

namespace RimTalk.Memory.API;

[StaticConstructorOnStartup]
public static class RimTalkAPIIntegration
{
	private const string MOD_ID = "RimTalk.MemoryPatch";

	private const string ENTRY_NAME = "Memory & Knowledge Context";

	private static bool _initialized;

	private static bool _apiAvailable;

	private static Assembly _rimTalkAssembly;

	private static Type _promptAPIType;

	private static Type _promptEntryType;

	private static Type _promptRoleType;

	private static Type _promptPositionType;

	private static Type _promptContextType;

	private static readonly string[] SniffingKeywords;

	private const string CHAT_HISTORY_ENTRY_NAME = "Chat History";

	public static bool IsUsingNewAPI => _apiAvailable;

	static RimTalkAPIIntegration()
	{
		_initialized = false;
		_apiAvailable = false;
		SniffingKeywords = new string[15]
		{
			"pawn.memory", "p.memory", "pawn.ABM", "p.ABM", "pawn.ELS", "p.ELS", "pawn.CLPA", "p.CLPA", "{{knowledge}}", "{{ knowledge }}",
			"knowledge_grouped", "knowledge_rules", "knowledge_lore", "knowledge_status", "knowledge_history"
		};
		LongEventHandler.ExecuteWhenFinished((Action)Initialize);
	}

	private static void Initialize()
	{
		if (_initialized)
		{
			return;
		}
		_initialized = true;
		try
		{
			if (!DetectNewAPI())
			{
				Log.Message("[MemoryPatch] New RimTalk API not detected, using legacy Harmony patches");
				return;
			}
			_apiAvailable = true;
			RegisterVariables();
			RegisterPromptEntry();
			Log.Message("[MemoryPatch] ✓ Integrated via RimTalk API v4.0+");
			Log.Message("[MemoryPatch]   - Registered {{pawn.memory}} variable (combined memories)");
			Log.Message("[MemoryPatch]   - Registered {{pawn.ABM}} variable (active buffer - raw)");
			Log.Message("[MemoryPatch]   - Registered {{pawn.ELS}} variable (event log - raw)");
			Log.Message("[MemoryPatch]   - Registered {{pawn.CLPA}} variable (archive - raw)");
			Log.Message("[MemoryPatch]   - Registered {{pawn.matchELS}} variable (event log - matched)");
			Log.Message("[MemoryPatch]   - Registered {{pawn.matchCLPA}} variable (archive - matched)");
			Log.Message("[MemoryPatch]   - Registered {{knowledge}} variable");
			Log.Message("[MemoryPatch]   - Added PromptEntry: Memory & Knowledge Context");
		}
		catch (Exception ex)
		{
			Log.Error("[MemoryPatch] API integration failed: " + ex.Message);
			Log.Message("[MemoryPatch] Falling back to legacy Harmony patches");
			_apiAvailable = false;
		}
	}

	private static bool DetectNewAPI()
	{
		_rimTalkAssembly = GetRimTalkAssembly();
		if (_rimTalkAssembly == null)
		{
			Log.Warning("[MemoryPatch] RimTalk assembly not found");
			return false;
		}
		_promptAPIType = _rimTalkAssembly.GetType("RimTalk.API.RimTalkPromptAPI");
		_promptEntryType = _rimTalkAssembly.GetType("RimTalk.Prompt.PromptEntry");
		_promptRoleType = _rimTalkAssembly.GetType("RimTalk.Prompt.PromptRole");
		_promptPositionType = _rimTalkAssembly.GetType("RimTalk.Prompt.PromptPosition");
		_promptContextType = _rimTalkAssembly.GetType("RimTalk.Prompt.PromptContext") ?? _rimTalkAssembly.GetType("RimTalk.Prompt.MustacheContext");
		if (_promptAPIType == null)
		{
			Log.Message("[MemoryPatch] RimTalk.API.RimTalkPromptAPI not found - old RimTalk version");
			return false;
		}
		MethodInfo method = _promptAPIType.GetMethod("RegisterPawnVariable");
		MethodInfo method2 = _promptAPIType.GetMethod("RegisterContextVariable");
		MethodInfo method3 = _promptAPIType.GetMethod("AddPromptEntry");
		if (method == null || method2 == null || method3 == null)
		{
			Log.Warning("[MemoryPatch] RimTalk API methods not found");
			return false;
		}
		Log.Message("[MemoryPatch] Detected RimTalk API v4.0+ with Scriban/Mustache support");
		return true;
	}

	private static Assembly GetRimTalkAssembly()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (assembly.GetName().Name == "RimTalk")
			{
				return assembly;
			}
		}
		return null;
	}

	private static void RegisterVariables()
	{
		MethodInfo method = _promptAPIType.GetMethod("RegisterPawnVariable");
		if (method != null)
		{
			try
			{
				Func<Pawn, string> func = MemoryVariableProvider.GetPawnMemory;
				method.Invoke(null, new object[5] { "RimTalk.MemoryPatch", "memory", func, "Character's personal memories and experiences", 100 });
				if (Prefs.DevMode)
				{
					Log.Message("[MemoryPatch] ✓ Registered {{pawn.memory}} variable");
				}
			}
			catch (Exception ex)
			{
				Log.Warning("[MemoryPatch] Failed to register pawn.memory: " + ex.Message);
			}
			try
			{
				Func<Pawn, string> func2 = MemoryVariableProvider.GetPawnABM;
				method.Invoke(null, new object[5] { "RimTalk.MemoryPatch", "ABM", func2, "Character's active buffer memories (recent conversations)", 100 });
				if (Prefs.DevMode)
				{
					Log.Message("[MemoryPatch] ✓ Registered {{pawn.ABM}} variable");
				}
			}
			catch (Exception ex2)
			{
				Log.Warning("[MemoryPatch] Failed to register pawn.ABM: " + ex2.Message);
			}
			try
			{
				Func<Pawn, string> func3 = MemoryVariableProvider.GetPawnELS;
				method.Invoke(null, new object[5] { "RimTalk.MemoryPatch", "ELS", func3, "Character's event log summary (mid-term memories)", 100 });
				if (Prefs.DevMode)
				{
					Log.Message("[MemoryPatch] ✓ Registered {{pawn.ELS}} variable");
				}
			}
			catch (Exception ex3)
			{
				Log.Warning("[MemoryPatch] Failed to register pawn.ELS: " + ex3.Message);
			}
			try
			{
				Func<Pawn, string> func4 = MemoryVariableProvider.GetPawnCLPA;
				method.Invoke(null, new object[5] { "RimTalk.MemoryPatch", "CLPA", func4, "Character's persona archive (long-term memories)", 100 });
				if (Prefs.DevMode)
				{
					Log.Message("[MemoryPatch] ✓ Registered {{pawn.CLPA}} variable");
				}
			}
			catch (Exception ex4)
			{
				Log.Warning("[MemoryPatch] Failed to register pawn.CLPA: " + ex4.Message);
			}
			try
			{
				Func<Pawn, string> func5 = MemoryVariableProvider.GetPawnMatchELS;
				method.Invoke(null, new object[5] { "RimTalk.MemoryPatch", "matchELS", func5, "Context-matched event log memories (mid-term)", 100 });
				if (Prefs.DevMode)
				{
					Log.Message("[MemoryPatch] ✓ Registered {{pawn.matchELS}} variable");
				}
			}
			catch (Exception ex5)
			{
				Log.Warning("[MemoryPatch] Failed to register pawn.matchELS: " + ex5.Message);
			}
			try
			{
				Func<Pawn, string> func6 = MemoryVariableProvider.GetPawnMatchCLPA;
				method.Invoke(null, new object[5] { "RimTalk.MemoryPatch", "matchCLPA", func6, "Context-matched archive memories (long-term)", 100 });
				if (Prefs.DevMode)
				{
					Log.Message("[MemoryPatch] ✓ Registered {{pawn.matchCLPA}} variable");
				}
			}
			catch (Exception ex6)
			{
				Log.Warning("[MemoryPatch] Failed to register pawn.matchCLPA: " + ex6.Message);
			}
		}
		MethodInfo method2 = _promptAPIType.GetMethod("RegisterContextVariable");
		if (method2 != null)
		{
			RegisterOneContextVariable(method2, "knowledge", KnowledgeVariableProvider.GetMatchedKnowledge, "World knowledge matched to conversation context", 100);
			RegisterOneContextVariable(method2, "knowledge_grouped", KnowledgeVariableProvider.GetGroupedKnowledge, "World knowledge grouped by category headers", 101);
			RegisterOneContextVariable(method2, "knowledge_rules", KnowledgeVariableProvider.GetKnowledgeRules, "Knowledge: rules and instructions", 102);
			RegisterOneContextVariable(method2, "knowledge_lore", KnowledgeVariableProvider.GetKnowledgeLore, "Knowledge: world lore and background", 103);
			RegisterOneContextVariable(method2, "knowledge_status", KnowledgeVariableProvider.GetKnowledgeStatus, "Knowledge: pawn/colonist status", 104);
			RegisterOneContextVariable(method2, "knowledge_history", KnowledgeVariableProvider.GetKnowledgeHistory, "Knowledge: historical events", 105);
			RegisterOneContextVariable(method2, "knowledge_other", KnowledgeVariableProvider.GetKnowledgeOther, "Knowledge: uncategorized", 106);
		}
	}

	private static void RegisterOneContextVariable(MethodInfo registerMethod, string name, Func<object, string> provider, string description, int priority)
	{
		try
		{
			registerMethod.Invoke(null, new object[5] { "RimTalk.MemoryPatch", name, provider, description, priority });
			if (Prefs.DevMode)
			{
				Log.Message("[MemoryPatch] ✓ Registered {{" + name + "}} variable");
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Failed to register " + name + ": " + ex.Message);
		}
	}

	private static void RegisterPromptEntry()
	{
		try
		{
			string deterministicId = GetDeterministicId("RimTalk.MemoryPatch", "Memory & Knowledge Context");
			MethodInfo method = _promptAPIType.GetMethod("GetActivePreset");
			object obj = null;
			if (method != null)
			{
				obj = method.Invoke(null, null);
				if (obj != null)
				{
					MethodInfo method2 = obj.GetType().GetMethod("GetEntry");
					if (method2 != null)
					{
						object obj2 = method2.Invoke(obj, new object[1] { deterministicId });
						if (obj2 != null)
						{
							SetProperty(obj2, "Content", GetMemoryEntryContent());
							Log.Message("[MemoryPatch] ✓ Updated existing PromptEntry: Memory & Knowledge Context");
							DisableChatHistoryIfEnabled(obj);
							return;
						}
					}
					if (obj is PromptPreset { Entries: not null } promptPreset)
					{
						foreach (PromptEntry entry in promptPreset.Entries)
						{
							string content = entry.Content;
							if (string.IsNullOrEmpty(content))
							{
								continue;
							}
							string[] sniffingKeywords = SniffingKeywords;
							foreach (string text in sniffingKeywords)
							{
								if (content.Contains(text))
								{
									Log.Message("[MemoryPatch] Detected custom memory variable '" + text + "' in active preset. Skipping auto-injection.");
									return;
								}
							}
						}
					}
				}
			}
			object obj3 = Activator.CreateInstance(_promptEntryType);
			if (obj3 == null)
			{
				Log.Warning("[MemoryPatch] Failed to create PromptEntry instance");
				return;
			}
			SetProperty(obj3, "SourceModId", "RimTalk.MemoryPatch");
			SetProperty(obj3, "Name", "Memory & Knowledge Context");
			SetProperty(obj3, "Content", GetMemoryEntryContent());
			SetProperty(obj3, "Enabled", true);
			if (_promptRoleType != null)
			{
				object value = Enum.Parse(_promptRoleType, "System");
				SetProperty(obj3, "Role", value);
			}
			if (_promptPositionType != null)
			{
				object value2 = Enum.Parse(_promptPositionType, "Relative");
				SetProperty(obj3, "Position", value2);
			}
			MethodInfo method3 = _promptAPIType.GetMethod("InsertPromptEntryAfterName");
			if (method3 != null)
			{
				object obj4 = method3.Invoke(null, new object[2] { obj3, "Chat History" });
				if (obj4 is bool)
				{
					if ((bool)obj4)
					{
						Log.Message("[MemoryPatch] ✓ Inserted PromptEntry after 'Chat History': Memory & Knowledge Context");
					}
					else
					{
						Log.Message("[MemoryPatch] ✓ Added PromptEntry at end ('Chat History' not found): Memory & Knowledge Context");
					}
					if (obj != null)
					{
						DisableChatHistoryIfEnabled(obj);
					}
				}
				return;
			}
			MethodInfo method4 = _promptAPIType.GetMethod("AddPromptEntry");
			if (method4 != null)
			{
				object obj5 = method4.Invoke(null, new object[1] { obj3 });
				bool flag = default;
				int num;
				if (obj5 is bool)
				{
					flag = (bool)obj5;
					num = 1;
				}
				else
				{
					num = 0;
				}
				if (((uint)num & (flag ? 1u : 0u)) != 0)
				{
					Log.Message("[MemoryPatch] ✓ Added PromptEntry: Memory & Knowledge Context");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Failed to register PromptEntry: " + ex.Message);
		}
	}

	private static void DisableChatHistoryIfEnabled(object preset)
	{
		try
		{
			if (preset == null)
			{
				return;
			}
			MethodInfo method = preset.GetType().GetMethod("FindEntryIdByName");
			if (method == null)
			{
				if (Prefs.DevMode)
				{
					Log.Warning("[MemoryPatch] FindEntryIdByName method not found");
				}
				return;
			}
			string text = method.Invoke(preset, new object[1] { "Chat History" }) as string;
			if (string.IsNullOrEmpty(text))
			{
				if (Prefs.DevMode)
				{
					Log.Message("[MemoryPatch] 'Chat History' entry not found in preset");
				}
				return;
			}
			MethodInfo method2 = preset.GetType().GetMethod("GetEntry");
			if (method2 == null)
			{
				if (Prefs.DevMode)
				{
					Log.Warning("[MemoryPatch] GetEntry method not found");
				}
				return;
			}
			object obj = method2.Invoke(preset, new object[1] { text });
			if (obj == null)
			{
				if (Prefs.DevMode)
				{
					Log.Warning("[MemoryPatch] Chat History entry is null");
				}
				return;
			}
			PropertyInfo property = obj.GetType().GetProperty("Enabled");
			FieldInfo field = obj.GetType().GetField("Enabled");
			bool flag = false;
			if (property != null)
			{
				flag = (bool)property.GetValue(obj);
			}
			else
			{
				if (!(field != null))
				{
					if (Prefs.DevMode)
					{
						Log.Warning("[MemoryPatch] Enabled property/field not found on PromptEntry");
					}
					return;
				}
				flag = (bool)field.GetValue(obj);
			}
			if (flag)
			{
				if (property != null)
				{
					property.SetValue(obj, false);
				}
				else if (field != null)
				{
					field.SetValue(obj, false);
				}
				Log.Message("[MemoryPatch] ✓ Disabled 'Chat History' to avoid conflict with Memory & Knowledge injection");
			}
			else if (Prefs.DevMode)
			{
				Log.Message("[MemoryPatch] 'Chat History' is already disabled");
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Failed to disable Chat History: " + ex.Message);
			if (Prefs.DevMode)
			{
				Log.Warning("[MemoryPatch] Stack trace: " + ex.StackTrace);
			}
		}
	}

	private static string GetMemoryEntryContent()
	{
		return "---\n# Memory Context\n{{-for p in pawns }}\n## {{ p.name }}'s Memories:\n{{ p.memory }}\n{{- end }}\n\n# World Knowledge:\n{{knowledge}}\n---";
	}

	private static void SetProperty(object obj, string propertyName, object value)
	{
		PropertyInfo property = obj.GetType().GetProperty(propertyName);
		if (property != null && property.CanWrite)
		{
			property.SetValue(obj, value);
			return;
		}
		FieldInfo field = obj.GetType().GetField(propertyName);
		if (field != null)
		{
			field.SetValue(obj, value);
		}
	}

	public static void Cleanup()
	{
		if (!_apiAvailable)
		{
			return;
		}
		try
		{
			string deterministicId = GetDeterministicId("RimTalk.MemoryPatch", "Memory & Knowledge Context");
			MethodInfo methodInfo = _promptAPIType?.GetMethod("RemovePromptEntry");
			if (methodInfo != null)
			{
				methodInfo.Invoke(null, new object[1] { deterministicId });
				Log.Message("[MemoryPatch] Removed PromptEntry: " + deterministicId);
			}
			MethodInfo methodInfo2 = _promptAPIType?.GetMethod("UnregisterAllHooks");
			if (methodInfo2 != null)
			{
				methodInfo2.Invoke(null, new object[1] { "RimTalk.MemoryPatch" });
			}
			Log.Message("[MemoryPatch] Cleaned up RimTalk API registrations");
		}
		catch (Exception ex)
		{
			Log.Warning("[MemoryPatch] Cleanup failed: " + ex.Message);
		}
	}

	private static string GetDeterministicId(string modId, string name)
	{
		if (_promptEntryType != null)
		{
			MethodInfo method = _promptEntryType.GetMethod("GenerateDeterministicId", BindingFlags.Static | BindingFlags.Public);
			if (method != null)
			{
				try
				{
					if (method.Invoke(null, new object[2] { modId, name }) is string result)
					{
						return result;
					}
				}
				catch
				{
				}
			}
		}
		string text = modId.Replace(".", "_").Replace("-", "_").Replace(" ", "_");
		string text2 = name.Replace(" ", "_").Replace("-", "_");
		return "mod_" + text + "_" + text2;
	}
}
