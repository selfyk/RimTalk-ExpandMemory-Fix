using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using RimTalk.Memory.Debug;
using RimTalk.MemoryPatch;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class MainTabWindow_Memory : MainTabWindow
{
	private Pawn selectedPawn;

	private FourLayerMemoryComp currentMemoryComp;

	private bool showAllHumanlikes;

	private HashSet<MemoryEntry> selectedMemories = new HashSet<MemoryEntry>();

	private MemoryEntry lastSelectedMemory;

	private bool isDragging;

	private bool isMouseDown;

	private Vector2 dragStartPos = Vector2.zero;

	private Vector2 dragCurrentPos = Vector2.zero;

	private Vector2 mouseDownScreenPos = Vector2.zero;

	private const float DRAG_THRESHOLD = 5f;

	private Vector2 timelineScrollPosition = Vector2.zero;

	private MemoryType? filterType;

	private bool showABM = true;

	private bool showSCM = true;

	private bool showELS = true;

	private bool showCLPA = true;

	private List<MemoryEntry> cachedFilteredMemories;

	private bool filtersDirty = true;

	private const float TOP_BAR_HEIGHT = 50f;

	private const float CONTROL_PANEL_WIDTH = 220f;

	private const float SPACING = 10f;

	private const float CARD_WIDTH_FULL = 600f;

	private const float CARD_SPACING = 8f;

	private List<MemoryEntry> cachedMemories = new List<MemoryEntry>();

	private List<float> cachedCardHeights = new List<float>();

	private List<float> cachedCardYPositions = new List<float>();

	private float cachedTotalHeight;

	private int lastMemoryCount = -1;

	private bool lastShowABM;

	private bool lastShowSCM;

	private bool lastShowELS;

	private bool lastShowCLPA;

	private MemoryType? lastFilterType;

	private Pawn lastSelectedPawn;

	private int lastRefreshTick = -1;

	public override Vector2 RequestedTabSize
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(1200f, 700f);
		}
	}

	public void InvalidateCache()
	{
		lastMemoryCount = -1;
		filtersDirty = true;
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = new Rect(0f, 0f, inRect.width, 50f);
		DrawTopBar(rect);
		float num = 60f;
		float num2 = inRect.height - num;
		if (selectedPawn == null)
		{
			DrawNoPawnSelected(new Rect(0f, num, inRect.width, num2));
			return;
		}
		FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)selectedPawn);
		if (fourLayerMemoryComp == null)
		{
			DrawNoMemoryComponent(new Rect(0f, num, inRect.width, num2));
			return;
		}
		currentMemoryComp = fourLayerMemoryComp;
		CheckAndRefreshCache();
		Rect rect2 = new Rect(0f, num, 220f, num2);
		DrawControlPanel(rect2);
		float num3 = 230f;
		float num4 = inRect.width - num3;
		Rect rect3 = new Rect(num3, num, num4, num2);
		DrawTimeline(rect3);
		if ((int)Event.current.type != 1 || Event.current.button != 0)
		{
			return;
		}
		if (isMouseDown && !isDragging)
		{
			float num5 = 230f;
			float num6 = inRect.width - num5;
			Rect val = GenUI.ContractedBy(new Rect(num5, num, num6, num2), 5f);
			if (val.Contains(Event.current.mousePosition))
			{
				float num7 = Event.current.mousePosition.y - val.y + timelineScrollPosition.y;
				MemoryEntry memoryEntry = null;
				for (int i = 0; i < cachedMemories.Count; i++)
				{
					float num8 = cachedCardYPositions[i];
					float num9 = cachedCardHeights[i];
					if (num7 >= num8 && num7 < num8 + num9)
					{
						memoryEntry = cachedMemories[i];
						break;
					}
				}
				if (memoryEntry != null)
				{
					HandleMemoryClick(memoryEntry);
				}
				else
				{
					selectedMemories.Clear();
					lastSelectedMemory = null;
				}
			}
		}
		isMouseDown = false;
		isDragging = false;
		Event.current.Use();
	}

	private void SummarizeMemories(List<MemoryEntry> targetMemories)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (currentMemoryComp != null && targetMemories != null && targetMemories.Count != 0)
		{
			Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(($"Sum up these {targetMemories.Count} memories now?"), (Action)(() =>
			{
				currentMemoryComp.Summarizer.ManualSummarize(targetMemories);
				selectedMemories.Clear();
				filtersDirty = true;
				Messages.Message("Summary requested - it will show up shortly", MessageTypeDefOf.SilentInput, false);
			}), false, (string)null, (WindowLayer)1));
		}
	}

	private void ArchiveMemories(List<MemoryEntry> targetMemories)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (currentMemoryComp != null && targetMemories != null && targetMemories.Count != 0)
		{
			Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(($"Archive these {targetMemories.Count} memories now?"), (Action)(() =>
			{
				currentMemoryComp.Summarizer.Archive(targetMemories);
				selectedMemories.Clear();
				filtersDirty = true;
				Messages.Message("Archive requested - it will show up shortly", MessageTypeDefOf.SilentInput, false);
			}), false, (string)null, (WindowLayer)1));
		}
	}

	private void DeleteMemories(List<MemoryEntry> targetMemories)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (currentMemoryComp == null || targetMemories == null || targetMemories.Count == 0)
		{
			return;
		}
		int count = targetMemories.Count;
		Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_DeleteConfirm", (count)), (Action)(() =>
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			foreach (MemoryEntry item in targetMemories.ToList())
			{
				currentMemoryComp.Maintainer.Remove(item);
			}
			selectedMemories.Clear();
			filtersDirty = true;
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_DeletedN", (count))), MessageTypeDefOf.PositiveEvent, false);
		}), false, (string)null, (WindowLayer)1));
	}

	private void SummarizeAll()
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		List<Pawn> list = new List<Pawn>();
		foreach (Map map in Find.Maps)
		{
			foreach (Pawn freeColonist in map.mapPawns.FreeColonists)
			{
				PawnMemoryComp pawnMemoryComp = ThingCompUtility.TryGetComp<PawnMemoryComp>((Thing)(object)freeColonist);
				if (pawnMemoryComp != null && pawnMemoryComp.SituationalMemories.Count > 0)
				{
					list.Add(freeColonist);
				}
			}
		}
		if (list.Count > 0)
		{
			foreach (Pawn item in list)
			{
				if (item != null)
				{
					ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)item)?.Summarizer.AutoSummarize();
				}
			}
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_QueuedSummarization", (list.Count))), MessageTypeDefOf.TaskCompletion, false);
		}
		else
		{
			Messages.Message((Translator.Translate("RimTalk_MindStream_NoNeedSummarization")), MessageTypeDefOf.RejectInput, false);
		}
	}

	private void DrawControlPanel(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawMenuSection(rect);
		Rect parentRect = GenUI.ContractedBy(rect, 10f);
		float y = parentRect.y;
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(parentRect.x, y, parentRect.width, 30f), Translator.Translate("RimTalk_MindStream_MemoryFilters"));
		Text.Font = (GameFont)1;
		y += 35f;
		y = DrawLayerFilters(parentRect, y);
		y += 10f;
		y = DrawTypeFilters(parentRect, y);
		y += 10f;
		Widgets.DrawLineHorizontal(parentRect.x, y, parentRect.width);
		y += 15f;
		y = DrawBatchActions(parentRect, y);
		y += 10f;
		DrawGlobalActions(parentRect, y);
	}

	private float DrawLayerFilters(Rect parentRect, float startY)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		float num = startY;
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.8f, 0.8f, 0.8f);
		Widgets.Label(new Rect(parentRect.x, num, parentRect.width, 20f), Translator.Translate("RimTalk_MindStream_Layers"));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		num += 22f;
		float num2 = 24f;
		bool flag = showABM;
		bool flag2 = showSCM;
		bool flag3 = showELS;
		bool flag4 = showCLPA;
		DrawColoredCheckbox(new Rect(parentRect.x, num, parentRect.width, num2), color: new Color(0.3f, 0.8f, 1f), label: (Translator.Translate("RimTalk_MindStream_ABM")), value: ref showABM, rightClickLayer: MemoryLayer.Active);
		num += num2 + 2f;
		DrawColoredCheckbox(new Rect(parentRect.x, num, parentRect.width, num2), color: new Color(0.3f, 1f, 0.5f), label: (Translator.Translate("RimTalk_MindStream_SCM")), value: ref showSCM, rightClickLayer: MemoryLayer.Situational);
		num += num2 + 2f;
		DrawColoredCheckbox(new Rect(parentRect.x, num, parentRect.width, num2), color: new Color(1f, 0.8f, 0.3f), label: (Translator.Translate("RimTalk_MindStream_ELS")), value: ref showELS, rightClickLayer: MemoryLayer.EventLog);
		num += num2 + 2f;
		DrawColoredCheckbox(new Rect(parentRect.x, num, parentRect.width, num2), color: new Color(0.8f, 0.4f, 1f), label: (Translator.Translate("RimTalk_MindStream_CLPA")), value: ref showCLPA, rightClickLayer: MemoryLayer.Archive);
		num += num2;
		if (showABM != flag || showSCM != flag2 || showELS != flag3 || showCLPA != flag4)
		{
			filtersDirty = true;
		}
		return num;
	}

	private void DrawColoredCheckbox(Rect rect, string label, ref bool value, Color color, MemoryLayer? rightClickLayer)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (rightClickLayer.HasValue && (int)Event.current.type == 0 && Event.current.button == 1 && rect.Contains(Event.current.mousePosition))
		{
			ShowCreateMemoryMenu(rightClickLayer.Value);
			Event.current.Use();
			return;
		}
		Widgets.DrawBoxSolid(new Rect(rect.x, rect.y + 2f, 3f, rect.height - 4f), color);
		Widgets.CheckboxLabeled(new Rect(rect.x + 8f, rect.y, rect.width - 8f, rect.height), label, ref value, false, (Texture2D)null, (Texture2D)null, false, false);
		if (rightClickLayer.HasValue && Mouse.IsOver(rect))
		{
			TooltipHandler.TipRegion(rect, (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_RightClickToCreate", (GetLayerLabel(rightClickLayer.Value)))));
		}
	}

	private float DrawTypeFilters(Rect parentRect, float startY)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		float num = startY;
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.8f, 0.8f, 0.8f);
		Widgets.Label(new Rect(parentRect.x, num, parentRect.width, 20f), Translator.Translate("RimTalk_MindStream_Type"));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		num += 22f;
		float num2 = 28f;
		float num3 = 2f;
		if (!filterType.HasValue)
		{
			GUI.color = new Color(0.5f, 0.7f, 1f);
		}
		if (Widgets.ButtonText(new Rect(parentRect.x, num, parentRect.width, num2), (Translator.Translate("RimTalk_MindStream_All")), true, true, true, null) && filterType.HasValue)
		{
			filterType = null;
			selectedMemories.Clear();
			filtersDirty = true;
		}
		GUI.color = Color.white;
		num += num2 + num3;
		if (filterType == MemoryType.Conversation)
		{
			GUI.color = new Color(0.5f, 0.7f, 1f);
		}
		if (Widgets.ButtonText(new Rect(parentRect.x, num, parentRect.width, num2), (Translator.Translate("RimTalk_MindStream_Conversation")), true, true, true, null) && filterType != MemoryType.Conversation)
		{
			filterType = MemoryType.Conversation;
			selectedMemories.Clear();
			filtersDirty = true;
		}
		GUI.color = Color.white;
		num += num2 + num3;
		if (filterType == MemoryType.Action)
		{
			GUI.color = new Color(0.5f, 0.7f, 1f);
		}
		if (Widgets.ButtonText(new Rect(parentRect.x, num, parentRect.width, num2), (Translator.Translate("RimTalk_MindStream_Action")), true, true, true, null) && filterType != MemoryType.Action)
		{
			filterType = MemoryType.Action;
			selectedMemories.Clear();
			filtersDirty = true;
		}
		GUI.color = Color.white;
		return num + num2;
	}

	private float DrawBatchActions(Rect parentRect, float startY)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		float num = startY;
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.8f, 0.8f, 0.8f);
		Widgets.Label(new Rect(parentRect.x, num, parentRect.width, 20f), Translator.Translate("RimTalk_MindStream_BatchActions"));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		num += 22f;
		float num2 = 32f;
		float num3 = 5f;
		bool flag = selectedMemories.Count > 0;
		List<MemoryEntry> list = (flag ? selectedMemories.ToList() : cachedMemories);
		int count = list.Count;
		int num4 = GenCollection.Count<MemoryEntry>(list, (Predicate<MemoryEntry>)((MemoryEntry m) => m.Layer == MemoryLayer.Active));
		int num5 = GenCollection.Count<MemoryEntry>(list, (Predicate<MemoryEntry>)((MemoryEntry m) => m.Layer == MemoryLayer.Situational));
		GUI.enabled = num4 + num5 > 0;
		string text;
		if (flag)
		{
			if (num4 > 0 && num5 > 0)
			{
				text = (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_SummarizeSelectedBoth", (num4), (num5)));
			}
			else
			{
				text = ((num4 <= 0) ? (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_SummarizeSelectedSCM", (num5))) : (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_SummarizeSelectedABM", (num4))));
			}
		}
		else if (num4 > 0 && num5 > 0)
		{
			text = (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_SummarizeAllBoth", (num4), (num5)));
		}
		else
		{
			text = ((num4 <= 0) ? (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_SummarizeAllSCM", (num5))) : (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_SummarizeAllABM", (num4))));
		}
		if (Widgets.ButtonText(new Rect(parentRect.x, num, parentRect.width, num2), text, true, true, true, null))
		{
			SummarizeMemories(list);
		}
		GUI.enabled = true;
		num += num2 + num3;
		int num6 = GenCollection.Count<MemoryEntry>(list, (Predicate<MemoryEntry>)((MemoryEntry m) => m.Layer == MemoryLayer.EventLog));
		GUI.enabled = num6 > 0;
		string text2 = ((!flag) ? (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_ArchiveAllCount", (num6))) : ((object)TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_ArchiveN", (count))/*cast due to constrained. prefix*/).ToString());
		if (Widgets.ButtonText(new Rect(parentRect.x, num, parentRect.width, num2), text2, true, true, true, null))
		{
			ArchiveMemories(list);
		}
		GUI.enabled = true;
		num += num2 + num3;
		GUI.enabled = count > 0;
		GUI.color = (Color)((count > 0) ? new Color(1f, 0.4f, 0.4f) : Color.white);
		string text3 = ((!flag) ? (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_DeleteAllCount", (count))) : ((object)TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_DeleteN", (count))/*cast due to constrained. prefix*/).ToString());
		if (Widgets.ButtonText(new Rect(parentRect.x, num, parentRect.width, num2), text3, true, true, true, null))
		{
			DeleteMemories(list);
		}
		GUI.color = Color.white;
		GUI.enabled = true;
		return num + num2;
	}

	private void DrawGlobalActions(Rect parentRect, float startY)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		float num = startY;
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.8f, 0.8f, 0.8f);
		Widgets.Label(new Rect(parentRect.x, num, parentRect.width, 20f), Translator.Translate("RimTalk_MindStream_GlobalActions"));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		num += 22f;
		float num2 = 32f;
		float num3 = 5f;
		if (Widgets.ButtonText(new Rect(parentRect.x, num, parentRect.width, num2), (Translator.Translate("RimTalk_MindStream_SummarizeAll")), true, true, true, null))
		{
			SummarizeAll();
		}
		num += num2 + num3;
		float num4 = (parentRect.width - num3) / 2f;
		GUI.color = new Color(0.5f, 0.8f, 1f);
		if (Widgets.ButtonText(new Rect(parentRect.x, num, num4, num2), (Translator.Translate("RimTalk_Memory_Export")), true, true, true, null))
		{
			ExportMemories();
		}
		GUI.color = new Color(0.8f, 1f, 0.5f);
		if (Widgets.ButtonText(new Rect(parentRect.x + num4 + num3, num, num4, num2), (Translator.Translate("RimTalk_Memory_Import")), true, true, true, null))
		{
			ImportMemories();
		}
		GUI.color = Color.white;
	}

	private void ShowCreateMemoryMenu(MemoryLayer layer)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		if (selectedPawn == null || currentMemoryComp == null)
		{
			Messages.Message((Translator.Translate("RimTalk_MindStream_PleaseSelectColonist")), MessageTypeDefOf.RejectInput, false);
			return;
		}
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		string layerLabel = GetLayerLabel(layer);
		list.Add(new FloatMenuOption((TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_AddConversationTo", (layerLabel))), (Action)(() =>
		{
			Find.WindowStack.Add((Window)(object)new Dialog_CreateMemory(selectedPawn, currentMemoryComp, layer, MemoryType.Conversation));
		}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		list.Add(new FloatMenuOption((TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_AddActionTo", (layerLabel))), (Action)(() =>
		{
			Find.WindowStack.Add((Window)(object)new Dialog_CreateMemory(selectedPawn, currentMemoryComp, layer, MemoryType.Action));
		}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		Find.WindowStack.Add((Window)new FloatMenu(list));
	}

	private void ExportMemories()
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		if (selectedPawn == null || currentMemoryComp == null)
		{
			Messages.Message((Translator.Translate("RimTalk_Memory_ExportNoPawn")), MessageTypeDefOf.RejectInput, false);
			return;
		}
		try
		{
			string text = $"{selectedPawn.Name.ToStringShort}_Memories_{Find.TickManager.TicksGame}.xml";
			string savePath = Path.Combine(GenFilePaths.SaveDataFolderPath, "MemoryExports");
			if (!Directory.Exists(savePath))
			{
				Directory.CreateDirectory(savePath);
			}
			string text2 = Path.Combine(savePath, text);
			List<MemoryEntry> list = new List<MemoryEntry>();
			list.AddRange(currentMemoryComp.ActiveMemories);
			list.AddRange(currentMemoryComp.SituationalMemories);
			list.AddRange(currentMemoryComp.EventLogMemories);
			list.AddRange(currentMemoryComp.ArchiveMemories);
			string thingID = ((Thing)selectedPawn).ThingID;
			string toStringShort = selectedPawn.Name.ToStringShort;
			Scribe.saver.InitSaving(text2, "MemoryExport");
			Scribe_Values.Look<string>(ref thingID, "pawnId", (string)null, false);
			Scribe_Values.Look<string>(ref toStringShort, "pawnName", (string)null, false);
			Scribe_Collections.Look<MemoryEntry>(ref list, "memories", (LookMode)2, Array.Empty<object>());
			Scribe.saver.FinalizeSaving();
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_ExportSuccess", (list.Count), (text))), MessageTypeDefOf.PositiveEvent, false);
			Log.Message($"[RimTalk] Exported {list.Count} memories to: {text2}");
			Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(Translator.Translate("RimTalk_Memory_OpenExportFolder"), (Action)(() =>
			{
				Process.Start(savePath);
			}), true, (Translator.Translate("RimTalk_Memory_ExportSuccessTitle")), (WindowLayer)1));
		}
		catch (Exception ex)
		{
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_ExportFailed", (ex.Message))), MessageTypeDefOf.RejectInput, false);
			Log.Error($"[RimTalk] Memory export failed: {ex}");
		}
	}

	private void ImportMemories()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected Obj, but got Unknown
		if (selectedPawn == null || currentMemoryComp == null)
		{
			Messages.Message((Translator.Translate("RimTalk_Memory_ImportNoPawn")), MessageTypeDefOf.RejectInput, false);
			return;
		}
		string savePath = Path.Combine(GenFilePaths.SaveDataFolderPath, "MemoryExports");
		if (!Directory.Exists(savePath))
		{
			Messages.Message((Translator.Translate("RimTalk_Memory_ImportNoFolder")), MessageTypeDefOf.RejectInput, false);
			return;
		}
		string[] files = Directory.GetFiles(savePath, "*.xml");
		if (files.Length == 0)
		{
			Messages.Message((Translator.Translate("RimTalk_Memory_ImportNoFiles")), MessageTypeDefOf.RejectInput, false);
			return;
		}
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		list.Add(new FloatMenuOption((Translator.Translate("RimTalk_Memory_OpenFolder")), (Action)(() =>
		{
			Process.Start(savePath);
		}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		list.Add(new FloatMenuOption("─────────────────────", (Action)null, (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		foreach (string file in files.OrderByDescending((string f) => File.GetLastWriteTime(f)))
		{
			string fileName = Path.GetFileName(file);
			FileInfo fileInfo = new FileInfo(file);
			string text = $"{fileName} ({fileInfo.Length / 1024}KB - {fileInfo.LastWriteTime:yyyy-MM-dd HH:mm})";
			list.Add(new FloatMenuOption(text, (Action)(() =>
			{
				ImportFromFile(file);
			}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		}
		Find.WindowStack.Add((Window)new FloatMenu(list));
	}

	private void ImportFromFile(string filePath)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			List<MemoryEntry> importedMemories = new List<MemoryEntry>();
			string text = "";
			string text2 = "";
			Scribe.loader.InitLoading(filePath);
			Scribe_Values.Look<string>(ref text, "pawnId", (string)null, false);
			Scribe_Values.Look<string>(ref text2, "pawnName", (string)null, false);
			Scribe_Collections.Look<MemoryEntry>(ref importedMemories, "memories", (LookMode)2, Array.Empty<object>());
			Scribe.loader.FinalizeLoading();
			if (importedMemories == null || importedMemories.Count == 0)
			{
				Messages.Message((Translator.Translate("RimTalk_Memory_ImportEmpty")), MessageTypeDefOf.RejectInput, false);
				return;
			}
			Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_ImportConfirm", (text2), (importedMemories.Count), (selectedPawn.Name.ToStringShort)), (Action)(() =>
			{
				//IL_0142: Unknown result type (might be due to invalid IL or missing references)
				//IL_0152: Unknown result type (might be due to invalid IL or missing references)
				//IL_0157: Unknown result type (might be due to invalid IL or missing references)
				int num = 0;
				foreach (MemoryEntry item in importedMemories)
				{
					switch (item.Layer)
					{
						case MemoryLayer.Active:
							currentMemoryComp.ActiveMemories.Add(item);
							num++;
							break;
						case MemoryLayer.Situational:
							if (currentMemoryComp.SituationalMemories.Count < RimTalkMemoryPatchMod.Settings.maxSituationalMemories)
							{
								currentMemoryComp.SituationalMemories.Add(item);
								num++;
							}
							break;
						case MemoryLayer.EventLog:
							if (currentMemoryComp.EventLogMemories.Count < RimTalkMemoryPatchMod.Settings.maxEventLogMemories)
							{
								currentMemoryComp.EventLogMemories.Add(item);
								num++;
							}
							break;
						case MemoryLayer.Archive:
							if (currentMemoryComp.ArchiveMemories.Count < RimTalkMemoryPatchMod.Settings.maxArchiveMemories)
							{
								currentMemoryComp.ArchiveMemories.Add(item);
								num++;
							}
							break;
					}
				}
				filtersDirty = true;
				Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_ImportSuccess", (num), (importedMemories.Count))), MessageTypeDefOf.PositiveEvent, false);
				Log.Message($"[RimTalk] Imported {num}/{importedMemories.Count} memories from: {filePath}");
			}), false, (string)null, (WindowLayer)1));
		}
		catch (Exception ex)
		{
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_ImportFailed", (ex.Message))), MessageTypeDefOf.RejectInput, false);
			Log.Error($"[RimTalk] Memory import failed: {ex}");
		}
	}

	private void DrawTimeline(Rect rect)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		if (currentMemoryComp == null)
		{
			return;
		}
		Widgets.DrawMenuSection(rect);
		Rect val = GenUI.ContractedBy(rect, 5f);
		List<MemoryEntry> list = cachedMemories;
		float num = cachedTotalHeight;
		Rect val2 = new Rect(0f, 0f, val.width - 16f, num);
		HandleDragSelection(val, val2);
		Widgets.BeginScrollView(val, ref timelineScrollPosition, val2, true);
		float item = timelineScrollPosition.y - 200f;
		float num2 = timelineScrollPosition.y + val.height + 200f;
		int num3 = 0;
		if (cachedCardYPositions.Count > 0)
		{
			int num4 = cachedCardYPositions.BinarySearch(item);
			num3 = ((num4 < 0) ? Mathf.Max(0, ~num4 - 1) : num4);
		}
		for (int i = num3; i < list.Count; i++)
		{
			float num5 = cachedCardYPositions[i];
			if (num5 > num2)
			{
				break;
			}
			MemoryEntry memory = list[i];
			float num6 = cachedCardHeights[i];
			Rect rect2 = new Rect(0f, num5, val2.width, num6);
			DrawMemoryCard(rect2, memory);
		}
		if (isDragging)
		{
			DrawSelectionBox();
		}
		Widgets.EndScrollView();
		if (filterType.HasValue || !showABM || !showSCM || !showELS || !showCLPA)
		{
			Rect val3 = new Rect(val.x, val.yMax - 25f, val.width, 20f);
			Text.Font = (GameFont)0;
			GUI.color = new Color(0.7f, 0.7f, 0.7f);
			Widgets.Label(val3, TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_ShowingN", (list.Count)));
			GUI.color = Color.white;
			Text.Font = (GameFont)1;
		}
	}

	private void CheckAndRefreshCache()
	{
		if (currentMemoryComp != null)
		{
			int num = currentMemoryComp.ActiveMemories.Count + currentMemoryComp.SituationalMemories.Count + currentMemoryComp.EventLogMemories.Count + currentMemoryComp.ArchiveMemories.Count;
			int ticksGame = Find.TickManager.TicksGame;
			bool flag = false;
			if (selectedPawn != lastSelectedPawn)
			{
				flag = true;
			}
			else if (num != lastMemoryCount)
			{
				flag = true;
			}
			else if (showABM != lastShowABM)
			{
				flag = true;
			}
			else if (showSCM != lastShowSCM)
			{
				flag = true;
			}
			else if (showELS != lastShowELS)
			{
				flag = true;
			}
			else if (showCLPA != lastShowCLPA)
			{
				flag = true;
			}
			else if (filterType != lastFilterType)
			{
				flag = true;
			}
			else if (ticksGame - lastRefreshTick > 60)
			{
				flag = true;
			}
			if (flag)
			{
				RefreshCache(num, ticksGame);
			}
		}
	}

	private void RefreshCache(int currentCount, int currentTick)
	{
		lastSelectedPawn = selectedPawn;
		lastMemoryCount = currentCount;
		lastShowABM = showABM;
		lastShowSCM = showSCM;
		lastShowELS = showELS;
		lastShowCLPA = showCLPA;
		lastFilterType = filterType;
		lastRefreshTick = currentTick;
		cachedMemories = GetFilteredMemories();
		cachedCardHeights.Clear();
		cachedCardYPositions.Clear();
		cachedTotalHeight = 0f;
		foreach (MemoryEntry cachedMemory in cachedMemories)
		{
			cachedCardYPositions.Add(cachedTotalHeight);
			float cardHeight = GetCardHeight(cachedMemory.Layer);
			cachedCardHeights.Add(cardHeight);
			cachedTotalHeight += cardHeight + 8f;
		}
	}

	private void DrawMemoryCard(Rect rect, MemoryEntry memory)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		bool flag = selectedMemories.Contains(memory);
		Color layerColor = GetLayerColor(memory.Layer);
		if (memory.IsPinned)
		{
			Widgets.DrawBoxSolid(rect, new Color(0.25f, 0.2f, 0.1f, 0.5f));
		}
		else
		{
			Widgets.DrawBoxSolid(rect, new Color(0.15f, 0.15f, 0.15f, 0.9f));
		}
		if (flag)
		{
			Widgets.DrawBox(rect, 2, (Texture2D)null);
			Rect val = GenUI.ContractedBy(rect, 1f);
			GUI.color = new Color(1f, 0.8f, 0.3f);
			Widgets.DrawBox(val, 2, (Texture2D)null);
			GUI.color = Color.white;
		}
		else
		{
			GUI.color = layerColor;
			Widgets.DrawBox(rect, 1, (Texture2D)null);
			GUI.color = Color.white;
		}
		FourLayerMemoryComp fourLayerMemoryComp = currentMemoryComp;
		if (fourLayerMemoryComp != null && fourLayerMemoryComp.Summarizer.CheckSummarizing(memory))
		{
			float num = (Mathf.Sin(Time.realtimeSinceStartup * 4f) + 1f) * 0.5f;
			GUI.color = Color.Lerp(new Color(0.48f, 0.2f, 0.68f, 0.65f), new Color(0.86f, 0.5f, 1f), num);
			Widgets.DrawBox(GenUI.ContractedBy(rect, 4f), 2, (Texture2D)null);
			GUI.color = Color.white;
		}
		else
		{
			FourLayerMemoryComp fourLayerMemoryComp2 = currentMemoryComp;
			if (fourLayerMemoryComp2 != null && fourLayerMemoryComp2.Summarizer.CheckSummarized(memory))
			{
				GUI.color = new Color(0.68f, 0.4f, 0.88f, 0.55f);
				Widgets.DrawBox(GenUI.ContractedBy(rect, 4f), 1, (Texture2D)null);
				GUI.color = Color.white;
			}
		}
		if (Mouse.IsOver(rect) && !isDragging)
		{
			Widgets.DrawLightHighlight(rect);
		}
		Rect val2 = GenUI.ContractedBy(rect, 8f);
		float num2 = 24f;
		float num3 = 4f;
		float num4 = val2.xMax - num2;
		float y = val2.y;
		Rect val3 = new Rect(num4, y, num2, num2);
		if (Mouse.IsOver(val3))
		{
			Widgets.DrawHighlight(val3);
		}
		if (Widgets.ButtonImage(val3, memory.IsPinned ? TexButton.ReorderUp : TexButton.ReorderDown, true, (string)null))
		{
			bool isPinned = !memory.IsPinned;
			if (currentMemoryComp != null)
			{
				currentMemoryComp.Maintainer.PinMemory(memory, isPinned);
				InvalidateCache();
			}
			Event.current.Use();
		}
		TooltipHandler.TipRegion(val3, (memory.IsPinned ? Translator.Translate("RimTalk_MindStream_Unpin") : Translator.Translate("RimTalk_MindStream_Pin")));
		num4 -= num2 + num3;
		Rect val4 = new Rect(num4, y, num2, num2);
		if (Mouse.IsOver(val4))
		{
			Widgets.DrawHighlight(val4);
		}
		if (Widgets.ButtonImage(val4, TexButton.Rename, true, (string)null))
		{
			if (currentMemoryComp != null)
			{
				Find.WindowStack.Add((Window)(object)new Dialog_EditMemory(memory, currentMemoryComp));
				filtersDirty = true;
			}
			Event.current.Use();
		}
		TooltipHandler.TipRegion(val4, (Translator.Translate("RimTalk_MindStream_Edit")));
		Rect val5 = new Rect(val2.x, val2.y, val2.width - (num2 * 2f + num3 + 8f), val2.height);
		Text.Font = (GameFont)0;
		string layerLabel = GetLayerLabel(memory.Layer);
		string text = memory.Type.ToString();
		string ageString = memory.AgeString;
		string text2 = "[" + layerLabel + "] " + text + " - " + ageString;
		if (!string.IsNullOrEmpty(memory.relatedPawnName))
		{
			text2 += string.Format(" - {0} {1}", Translator.Translate("RimTalk_MindStream_With"), memory.relatedPawnName);
		}
		GUI.color = new Color(0.8f, 0.8f, 0.8f);
		Widgets.Label(new Rect(val5.x, val5.y, val5.width, 18f), text2);
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		float num5 = val5.y + 20f;
		float num6 = val5.height - 40f;
		Rect val6 = new Rect(val5.x, num5, val5.width, num6);
		string text3 = memory.Content;
		int contentMaxLength = GetContentMaxLength(memory.Layer);
		if (text3.Length > contentMaxLength)
		{
			text3 = text3.Substring(0, contentMaxLength) + "...";
		}
		Widgets.Label(val6, text3);
		if (memory.Content.Length > contentMaxLength && Mouse.IsOver(val6))
		{
			TooltipHandler.TipRegion(val6, (memory.Content));
		}
		float num7 = val5.yMax - 12f;
		float num8 = (val5.width - 4f) / 2f;
		Rect val7 = new Rect(val5.x, num7, num8, 8f);
		Widgets.FillableBar(val7, Mathf.Clamp01(memory.Importance), Texture2D.whiteTexture, BaseContent.ClearTex, false);
		TooltipHandler.TipRegion(val7, (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_ImportanceLabel", (memory.Importance.ToString("F2")))));
		Rect val8 = new Rect(val5.x + num8 + 4f, num7, num8, 8f);
		Widgets.FillableBar(val8, Mathf.Clamp01(memory.Activity), Texture2D.whiteTexture, BaseContent.ClearTex, false);
		TooltipHandler.TipRegion(val8, (TranslatorFormattedStringExtensions.Translate("RimTalk_MindStream_ActivityLabel", (memory.Activity.ToString("F2")))));
		Text.Font = (GameFont)1;
	}

	private void HandleMemoryClick(MemoryEntry memory)
	{
		bool control = Event.current.control;
		bool shift = Event.current.shift;
		if (control)
		{
			if (selectedMemories.Contains(memory))
			{
				selectedMemories.Remove(memory);
			}
			else
			{
				selectedMemories.Add(memory);
			}
			lastSelectedMemory = memory;
		}
		else if (shift && lastSelectedMemory != null)
		{
			List<MemoryEntry> filteredMemories = GetFilteredMemories();
			int num = filteredMemories.IndexOf(lastSelectedMemory);
			int num2 = filteredMemories.IndexOf(memory);
			if (num >= 0 && num2 >= 0)
			{
				int num3 = Math.Min(num, num2);
				int num4 = Math.Max(num, num2);
				for (int i = num3; i <= num4; i++)
				{
					selectedMemories.Add(filteredMemories[i]);
				}
			}
			lastSelectedMemory = memory;
		}
		else
		{
			selectedMemories.Clear();
			selectedMemories.Add(memory);
			lastSelectedMemory = memory;
		}
	}

	private void HandleDragSelection(Rect listRect, Rect viewRect)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		if ((int)current.type == 0 && current.button == 0 && listRect.Contains(current.mousePosition))
		{
			isMouseDown = true;
			mouseDownScreenPos = current.mousePosition;
			dragStartPos = current.mousePosition - listRect.position;
			dragCurrentPos = dragStartPos;
		}
		if (!isMouseDown || (int)current.type != 3 || current.button != 0)
		{
			return;
		}
		float num = Vector2.Distance(mouseDownScreenPos, current.mousePosition);
		if (!isDragging && num >= 5f)
		{
			isDragging = true;
		}
		if (!isDragging)
		{
			return;
		}
		dragCurrentPos = current.mousePosition - listRect.position;
		Rect selectionBox = GetSelectionBox();
		Rect val = new Rect(selectionBox.x, selectionBox.y + timelineScrollPosition.y, selectionBox.width, selectionBox.height);
		List<MemoryEntry> filteredMemories = GetFilteredMemories();
		if (!Event.current.control)
		{
			selectedMemories.Clear();
		}
		float num2 = 0f;
		foreach (MemoryEntry item in filteredMemories)
		{
			float cardHeight = GetCardHeight(item.Layer);
			Rect val2 = new Rect(0f, num2, viewRect.width, cardHeight);
			if (val.Overlaps(val2))
			{
				selectedMemories.Add(item);
			}
			num2 += cardHeight + 8f;
		}
		current.Use();
	}

	private void DrawSelectionBox()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Rect selectionBox = GetSelectionBox();
		Widgets.DrawBox(selectionBox, 1, (Texture2D)null);
		Widgets.DrawBoxSolid(selectionBox, new Color(1f, 0.8f, 0.3f, 0.2f));
	}

	private Rect GetSelectionBox()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Min(dragStartPos.x, dragCurrentPos.x);
		float num2 = Mathf.Min(dragStartPos.y, dragCurrentPos.y);
		float num3 = Mathf.Max(dragStartPos.x, dragCurrentPos.x);
		float num4 = Mathf.Max(dragStartPos.y, dragCurrentPos.y);
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	private void DrawTopBar(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawMenuSection(rect);
		Rect val = GenUI.ContractedBy(rect, 5f);
		Rect rect2 = new Rect(val.x, val.y + 5f, 250f, 35f);
		DrawPawnSelector(rect2);
		Widgets.CheckboxLabeled(new Rect(val.x + 260f, val.y + 10f, 180f, 25f), (Translator.Translate("RimTalk_ShowAllHumanlikes")), ref showAllHumanlikes, false, (Texture2D)null, (Texture2D)null, false, false);
		if (currentMemoryComp != null)
		{
			Rect rect3 = new Rect(val.x + 450f, val.y + 8f, 350f, 30f);
			DrawTopBarStats(rect3);
		}
		float num = 120f;
		float num2 = 5f;
		float num3 = val.xMax - num;
		if (Widgets.ButtonText(new Rect(num3, val.y + 5f, num, 35f), (Translator.Translate("RimTalk_MindStream_Preview")), true, true, true, null))
		{
			Find.WindowStack.Add((Window)(object)new Dialog_InjectionPreview());
		}
		float num4 = num3 - (num + num2);
		if (Widgets.ButtonText(new Rect(num4, val.y + 5f, num, 35f), (Translator.Translate("RimTalk_MindStream_SummaryPrompt")), true, true, true, null))
		{
			Find.WindowStack.Add((Window)(object)new Dialog_PromptEditor());
		}
		float num5 = num4 - (num + num2);
		if (Widgets.ButtonText(new Rect(num5, val.y + 5f, num, 35f), (Translator.Translate("RimTalk_MindStream_Knowledge")), true, true, true, null))
		{
			OpenCommonKnowledgeDialog();
		}
		if (Widgets.ButtonText(new Rect(num5 - (num + num2), val.y + 5f, num, 35f), (Translator.Translate("RimTalk_MindStream_OperationGuide")), true, true, true, null))
		{
			ShowOperationGuide();
		}
	}

	private void DrawTopBarStats(Rect rect)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (currentMemoryComp != null)
		{
			int count = currentMemoryComp.ActiveMemories.Count;
			int count2 = currentMemoryComp.SituationalMemories.Count;
			int count3 = currentMemoryComp.EventLogMemories.Count;
			int count4 = currentMemoryComp.ArchiveMemories.Count;
			Text.Font = (GameFont)1;
			string text = $"Fresh {count}  Recent {count2}  Daily {count3}  Long-term {count4}";
			GUI.color = new Color(0.7f, 0.9f, 1f);
			Widgets.Label(new Rect(rect.x, rect.y, rect.width, rect.height), text);
			GUI.color = Color.white;
			Text.Font = (GameFont)1;
		}
	}

	private void DrawPawnSelector(Rect rect)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		List<Pawn> list;
		if (showAllHumanlikes)
		{
			Map currentMap = Find.CurrentMap;
			object obj;
			if (currentMap == null)
			{
				obj = null;
			}
			else
			{
				MapPawns mapPawns = currentMap.mapPawns;
				obj = ((mapPawns == null) ? null : mapPawns.AllPawnsSpawned?.Where((Pawn val) => val.RaceProps.Humanlike)?.ToList());
			}
			list = (List<Pawn>)obj;
		}
		else
		{
			Map currentMap2 = Find.CurrentMap;
			object obj2;
			if (currentMap2 == null)
			{
				obj2 = null;
			}
			else
			{
				MapPawns mapPawns2 = currentMap2.mapPawns;
				obj2 = ((mapPawns2 == null) ? null : mapPawns2.FreeColonists?.ToList());
			}
			list = (List<Pawn>)obj2;
		}
		if (list == null || list.Count == 0)
		{
			Widgets.Label(rect, Translator.Translate("RimTalk_MindStream_NoColonists"));
			return;
		}
		string text = ((selectedPawn != null) ? ((Entity)selectedPawn).LabelShort : ((object)Translator.Translate("RimTalk_SelectColonist")/*cast due to constrained. prefix*/).ToString());
		if (Widgets.ButtonText(rect, text, true, true, true, null))
		{
			List<FloatMenuOption> list2 = new List<FloatMenuOption>();
			foreach (Pawn item in list)
			{
				Pawn p = item;
				string text2 = ((Entity)p).LabelShort;
				if (!p.IsColonist)
				{
					if (((Thing)p).Faction != null && ((Thing)p).Faction != Faction.OfPlayer)
					{
						text2 = text2 + " (" + ((Thing)p).Faction.Name + ")";
					}
					else if (p.IsPrisoner)
					{
						text2 += " (Prisoner)";
					}
					else if (p.IsSlaveOfColony)
					{
						text2 += " (Slave)";
					}
				}
				list2.Add(new FloatMenuOption(text2, (Action)(() =>
				{
					selectedPawn = p;
					selectedMemories.Clear();
					filtersDirty = true;
				}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
			}
			Find.WindowStack.Add((Window)new FloatMenu(list2));
		}
		if (selectedPawn == null && list.Count > 0)
		{
			selectedPawn = list[0];
			filtersDirty = true;
		}
	}

	private List<MemoryEntry> GetFilteredMemories()
	{
		if (filtersDirty || cachedFilteredMemories == null)
		{
			RebuildFilteredMemories();
			filtersDirty = false;
		}
		return cachedFilteredMemories;
	}

	private void RebuildFilteredMemories()
	{
		if (currentMemoryComp == null)
		{
			cachedFilteredMemories = new List<MemoryEntry>();
			return;
		}
		List<MemoryEntry> list = new List<MemoryEntry>();
		if (showABM)
		{
			list.AddRange(currentMemoryComp.ActiveMemories.Where((MemoryEntry m) => !filterType.HasValue || m.Type == filterType.Value));
		}
		if (showSCM)
		{
			list.AddRange(currentMemoryComp.SituationalMemories.Where((MemoryEntry m) => !filterType.HasValue || m.Type == filterType.Value));
		}
		if (showELS)
		{
			list.AddRange(currentMemoryComp.EventLogMemories.Where((MemoryEntry m) => !filterType.HasValue || m.Type == filterType.Value));
		}
		if (showCLPA)
		{
			list.AddRange(currentMemoryComp.ArchiveMemories.Where((MemoryEntry m) => !filterType.HasValue || m.Type == filterType.Value));
		}
		cachedFilteredMemories = list.OrderByDescending((MemoryEntry m) => m.GameTick).ToList();
	}

	private float GetCardHeight(MemoryLayer layer)
	{
		return layer switch
		{
			MemoryLayer.Active => 80f,
			MemoryLayer.Situational => 100f,
			MemoryLayer.EventLog => 130f,
			MemoryLayer.Archive => 160f,
			_ => 100f,
		};
	}

	private int GetContentMaxLength(MemoryLayer layer)
	{
		return layer switch
		{
			MemoryLayer.Active => 80,
			MemoryLayer.Situational => 120,
			MemoryLayer.EventLog => 200,
			MemoryLayer.Archive => 300,
			_ => 120,
		};
	}

	private Color GetLayerColor(MemoryLayer layer)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		return layer switch
		{
			MemoryLayer.Active => new Color(0.3f, 0.8f, 1f),
			MemoryLayer.Situational => new Color(0.3f, 1f, 0.5f),
			MemoryLayer.EventLog => new Color(1f, 0.8f, 0.3f),
			MemoryLayer.Archive => new Color(0.8f, 0.4f, 1f),
			_ => Color.white,
		};
	}

	private string GetLayerLabel(MemoryLayer layer)
	{
		return layer switch
		{
			MemoryLayer.Active => "Fresh",
			MemoryLayer.Situational => "Recent",
			MemoryLayer.EventLog => "Day summary",
			MemoryLayer.Archive => "Long-term",
			_ => "Unknown",
		};
	}

	private void DrawNoPawnSelected(Rect rect)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Text.Anchor = (TextAnchor)4;
		Text.Font = (GameFont)2;
		Widgets.Label(rect, Translator.Translate("RimTalk_MindStream_SelectColonist"));
		Text.Anchor = (TextAnchor)0;
		Text.Font = (GameFont)1;
	}

	private void DrawNoMemoryComponent(Rect rect)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Text.Anchor = (TextAnchor)4;
		Widgets.Label(rect, Translator.Translate("RimTalk_NoMemoryComponent"));
		Text.Anchor = (TextAnchor)0;
	}

	private void OpenCommonKnowledgeDialog()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (Current.Game == null)
		{
			Messages.Message((Translator.Translate("RimTalk_MindStream_MustEnterGame")), MessageTypeDefOf.RejectInput, false);
			return;
		}
		MemoryManager component = Find.World.GetComponent<MemoryManager>();
		if (component == null)
		{
			Messages.Message((Translator.Translate("RimTalk_MindStream_CannotFindManager")), MessageTypeDefOf.RejectInput, false);
		}
		else
		{
			Find.WindowStack.Add((Window)(object)new Dialog_CommonKnowledge(component.CommonKnowledge));
		}
	}

	private void ShowOperationGuide()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		string text = (Translator.Translate("RimTalk_MindStream_GuideContent"));
		Find.WindowStack.Add((Window)new Dialog_MessageBox((text), (Translator.Translate("RimTalk_Close")), (Action)null, (Translator.Translate("RimTalk_MindStream_OperationGuide")), (Action)null, (string)null, false, (Action)null, (Action)null, (WindowLayer)1));
	}

	public MainTabWindow_Memory()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
