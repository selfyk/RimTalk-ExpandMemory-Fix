using System;
using System.Collections.Generic;
using System.Linq;
using RimTalk.MemoryPatch;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class ITab_Memory : ITab
{
	private class MemoryListEntry
	{
		public MemoryEntry memory;

		public bool isShortTerm;
	}

	private VirtualListView<MemoryListEntry> virtualList;

	private readonly List<MemoryListEntry> cachedEntries = new List<MemoryListEntry>();

	private MemoryType? filterType;

	private bool showShortTerm = true;

	private bool showLongTerm = true;

	public ITab_Memory()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		this.size = new Vector2(500f, 600f);
		((InspectTabBase)this).labelKey = "RimTalk_TabMemory";
		((InspectTabBase)this).tutorTag = "RimTalkMemory";
		virtualList = new VirtualListView<MemoryListEntry>((MemoryListEntry _) => 80f, (Rect r, MemoryListEntry entry, int _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			DrawMemoryRow(r, entry.memory, entry.isShortTerm);
		})
		{
			ItemSpacing = 5f,
			EmptyLabel = (Translator.Translate("RimTalk_Memory_NoMemories"))
		};
	}

	protected override void FillTab()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Thing singleSelectedThing = Find.Selector.SingleSelectedThing;
		Pawn val = (Pawn)(object)((singleSelectedThing is Pawn) ? singleSelectedThing : null);
		if (val != null)
		{
			PawnMemoryComp pawnMemoryComp = ThingCompUtility.TryGetComp<PawnMemoryComp>((Thing)(object)val);
			if (pawnMemoryComp != null)
			{
				Rect val2 = GenUI.ContractedBy(new Rect(0f, 0f, this.size.x, this.size.y), 10f);
				GUI.BeginGroup(val2);
				Rect val3 = new Rect(0f, 0f, val2.width, 40f);
				Text.Font = (GameFont)2;
				Widgets.Label(val3, TranslatorFormattedStringExtensions.Translate("RimTalk_MemoryTitle", (((Entity)val).LabelShort)));
				Text.Font = (GameFont)1;
				Rect rect = new Rect(0f, 45f, val2.width, 30f);
				DrawFilterButtons(rect);
				Rect rect2 = new Rect(0f, 80f, val2.width, 30f);
				DrawMemoryTypeToggles(rect2);
				Rect rect3 = new Rect(0f, 115f, val2.width, 40f);
				DrawMemoryStats(rect3, pawnMemoryComp);
				Rect rect4 = new Rect(0f, 160f, val2.width, val2.height - 160f);
				DrawMemoryList(rect4, pawnMemoryComp);
				GUI.EndGroup();
			}
		}
	}

	private void DrawFilterButtons(Rect rect)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		List<MemoryType> list = Enum.GetValues(typeof(MemoryType)).Cast<MemoryType>().ToList();
		int num = list.Count + 1;
		float num2 = rect.width / (float)num;
		if (Widgets.ButtonText(new Rect(rect.x, rect.y, num2, rect.height), (Translator.Translate("RimTalk_Filter_All")), true, true, true, null))
		{
			filterType = null;
		}
		for (int i = 0; i < list.Count; i++)
		{
			MemoryType value = list[i];
			Rect val = new Rect(rect.x + num2 * (float)(i + 1), rect.y, num2, rect.height);
			string text = (Translator.Translate("RimTalk_Filter_" + value));
			if (Widgets.ButtonText(val, text, true, true, true, null))
			{
				filterType = value;
			}
		}
	}

	private void DrawMemoryTypeToggles(Rect rect)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		float num = rect.width / 2f;
		Rect val = new Rect(rect.x, rect.y, num - 2f, rect.height);
		string text = (Translator.Translate("RimTalk_ShortTermMemories") + (showShortTerm ? " ✓" : ""));
		if (Widgets.ButtonText(val, text, true, true, true, null))
		{
			bool flag = !showShortTerm;
			if (!flag && !showLongTerm)
			{
				showLongTerm = true;
			}
			showShortTerm = flag;
		}
		Rect val2 = new Rect(rect.x + num + 2f, rect.y, num - 2f, rect.height);
		string text2 = (Translator.Translate("RimTalk_LongTermMemories") + (showLongTerm ? " ✓" : ""));
		if (Widgets.ButtonText(val2, text2, true, true, true, null))
		{
			bool flag2 = !showLongTerm;
			if (!flag2 && !showShortTerm)
			{
				showShortTerm = true;
			}
			showLongTerm = flag2;
		}
	}

	private void DrawMemoryStats(Rect rect, PawnMemoryComp memoryComp)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Text.Anchor = (TextAnchor)3;
		string text = $"SCM: {memoryComp.SituationalMemories.Count}/{RimTalkMemoryPatchMod.Settings.maxSituationalMemories} | " + $"ELS: {memoryComp.EventLogMemories.Count}/{RimTalkMemoryPatchMod.Settings.maxEventLogMemories}";
		Widgets.Label(rect, text);
		Text.Anchor = (TextAnchor)0;
	}

	private void DrawMemoryList(Rect rect, PawnMemoryComp memoryComp)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		cachedEntries.Clear();
		if (showShortTerm)
		{
			foreach (MemoryEntry situationalMemory in memoryComp.SituationalMemories)
			{
				if (!filterType.HasValue || situationalMemory.Type == filterType.Value)
				{
					cachedEntries.Add(new MemoryListEntry
					{
						memory = situationalMemory,
						isShortTerm = true
					});
				}
			}
		}
		if (showLongTerm)
		{
			foreach (MemoryEntry eventLogMemory in memoryComp.EventLogMemories)
			{
				if (!filterType.HasValue || eventLogMemory.Type == filterType.Value)
				{
					cachedEntries.Add(new MemoryListEntry
					{
						memory = eventLogMemory,
						isShortTerm = false
					});
				}
			}
		}
		virtualList.EmptyLabel = (Translator.Translate("RimTalk_Memory_NoMemories"));
		virtualList.SetItems(cachedEntries);
		virtualList.Draw(rect);
	}

	private void DrawMemoryRow(Rect rect, MemoryEntry memory, bool isShortTerm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.2f, 0.2f, 0.2f, 0.5f));
		Widgets.DrawBox(rect, 1, (Texture2D)null);
		Rect val = GenUI.ContractedBy(rect, 5f);
		Rect val2 = new Rect(val.x, val.y, val.width, 20f);
		Text.Font = (GameFont)0;
		string text = (Translator.Translate("RimTalk_MemoryType_" + memory.Type));
		string text2 = "[" + text + "] " + memory.AgeString;
		if (!string.IsNullOrEmpty(memory.relatedPawnName))
		{
			text2 = (text2 + (" - " + Translator.Translate("RimTalk_With") + " " + memory.relatedPawnName));
		}
		Widgets.Label(val2, text2);
		Text.Font = (GameFont)1;
		string text3 = memory.Content;
		if (!string.IsNullOrEmpty(text3) && text3.Length > 80)
		{
			text3 = text3.Substring(0, 77) + "...";
		}
		Rect val3 = new Rect(val.x, val.y + 22f, val.width, 40f);
		Widgets.Label(val3, text3);
		if (Mouse.IsOver(val3))
		{
			TooltipHandler.TipRegion(val3, (memory.Content));
		}
		Widgets.FillableBar(new Rect(val.x, val.y + 64f, val.width, 8f), Mathf.Clamp01(memory.Importance), BaseContent.WhiteTex, (Texture2D)null, false);
		Text.Font = (GameFont)1;
	}
}
