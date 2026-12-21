using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimTalk.MemoryPatch;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class Dialog_CommonKnowledge : Window
{
	private CommonKnowledgeLibrary library;

	private HashSet<CommonKnowledgeEntry> selectedEntries = new HashSet<CommonKnowledgeEntry>();

	private CommonKnowledgeEntry lastSelectedEntry;

	private bool isDragging;

	private bool isMouseDown;

	private Vector2 dragStartPos = Vector2.zero;

	private Vector2 dragCurrentPos = Vector2.zero;

	private Vector2 mouseDownScreenPos = Vector2.zero;

	private const float DRAG_THRESHOLD = 5f;

	private bool isDragReordering;

	private int dragReorderInsertIndex = -1;

	private bool mouseDownOnSelected;

	private Vector2 listScrollPosition = Vector2.zero;

	private Vector2 detailScrollPosition = Vector2.zero;

	private string searchFilter = "";

	private bool editMode;

	private bool showRightPanel = true;

	private KnowledgeCategory currentCategory;

	private bool showAutoGenerateSettings;

	private VirtualListView<CommonKnowledgeEntry> virtualList;

	private string editTag = "";

	private string editContent = "";

	private float editImportance = 0.5f;

	private int editTargetPawnId = -1;

	private KeywordMatchMode editMatchMode;

	private KnowledgeEntryCategory editCategory;

	private const float TOOLBAR_HEIGHT = 45f;

	private const float SIDEBAR_WIDTH = 240f;

	private const float RIGHT_PANEL_WIDTH = 340f;

	private const float SPACING = 10f;

	private const float BUTTON_HEIGHT = 32f;

	private const float ENTRY_HEIGHT = 70f;

	public override Vector2 InitialSize
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(1200f, 800f);
		}
	}

	public Dialog_CommonKnowledge(CommonKnowledgeLibrary library)
		: base((IWindowDrawing)null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		this.library = library;
		base.doCloseX = true;
		base.doCloseButton = false;
		base.closeOnClickedOutside = false;
		base.absorbInputAroundWindow = true;
		base.forcePause = false;
		virtualList = new VirtualListView<CommonKnowledgeEntry>((CommonKnowledgeEntry entry) => 70f, (Rect rect, CommonKnowledgeEntry entry, int index) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			DrawEntryRow(rect, entry);
		});
		virtualList.EmptyLabel = (Translator.Translate("RimTalk_Knowledge_SelectOrCreate"));
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = new Rect(0f, 0f, inRect.width, 45f);
		DrawToolbar(rect);
		float num = 55f;
		float num2 = inRect.height - num;
		Rect rect2 = new Rect(0f, num, 240f, num2);
		DrawSidebar(rect2);
		float num3 = 250f;
		float num4 = (showRightPanel ? (inRect.width - 240f - 340f - 30f) : (inRect.width - 240f - 20f));
		Rect rect3 = new Rect(num3, num, num4, num2);
		DrawCenterList(rect3);
		if (showRightPanel)
		{
			float num5 = num3 + num4 + 10f;
			Rect rect4 = new Rect(num5, num, 340f, num2);
			DrawRightPanel(rect4);
		}
		if ((int)Event.current.type != 1 || Event.current.button != 0)
		{
			return;
		}
		if (isMouseDown && isDragReordering && dragReorderInsertIndex >= 0)
		{
			ExecuteDragReorder();
		}
		else if (isMouseDown && !isDragging)
		{
			float num6 = 250f;
			float num7 = (showRightPanel ? (inRect.width - 240f - 340f - 30f) : (inRect.width - 240f - 20f));
			Rect val = GenUI.ContractedBy(new Rect(num6, num, num7, num2), 5f);
			if (val.Contains(Event.current.mousePosition))
			{
				float num8 = Event.current.mousePosition.y - val.y + listScrollPosition.y;
				List<CommonKnowledgeEntry> filteredEntries = GetFilteredEntries();
				int num9 = (int)(num8 / 70f);
				if (num9 >= 0 && num9 < filteredEntries.Count)
				{
					HandleEntryClick(filteredEntries[num9]);
				}
				else
				{
					selectedEntries.Clear();
					lastSelectedEntry = null;
				}
			}
		}
		isMouseDown = false;
		isDragging = false;
		isDragReordering = false;
		dragReorderInsertIndex = -1;
		mouseDownOnSelected = false;
		Event.current.Use();
	}

	private void DrawToolbar(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		GUI.Box(rect, "");
		Rect val = GenUI.ContractedBy(rect, 5f);
		float x = val.x;
		float num = 300f;
		Rect val2 = new Rect(x, val.y + 5f, num, 30f);
		searchFilter = Widgets.TextField(val2, searchFilter);
		float num2 = 100f;
		float num3 = 5f;
		float num4 = val.xMax - num2;
		if (Widgets.ButtonText(new Rect(num4, val.y + 5f, num2, 32f), (Translator.Translate("RimTalk_Knowledge_ClearAll")), true, true, true, null))
		{
			ClearAllEntries();
		}
		float num5 = num4 - (num2 + num3);
		GUI.enabled = selectedEntries.Count > 0;
		if (Widgets.ButtonText(new Rect(num5, val.y + 5f, num2, 32f), (TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_DeleteCount", (selectedEntries.Count))), true, true, true, null))
		{
			DeleteSelectedEntries();
		}
		GUI.enabled = true;
		float num6 = num5 - (num2 + num3);
		string text = ((selectedEntries.Count > 0) ? TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_ExportCount", (selectedEntries.Count)) : Translator.Translate("RimTalk_Knowledge_ExportAll"));
		if (Widgets.ButtonText(new Rect(num6, val.y + 5f, num2, 32f), text, true, true, true, null))
		{
			ExportToFile();
		}
		float num7 = num6 - (num2 + num3);
		if (Widgets.ButtonText(new Rect(num7, val.y + 5f, num2, 32f), (Translator.Translate("RimTalk_Knowledge_Import")), true, true, true, null))
		{
			ShowImportDialog();
		}
		float num8 = num7 - (num2 + num3);
		if (Widgets.ButtonText(new Rect(num8, val.y + 5f, num2, 32f), (Translator.Translate("RimTalk_Knowledge_New")), true, true, true, null))
		{
			CreateNewEntry();
		}
		float num9 = num8 - (40f + num3);
		string text2 = (showRightPanel ? "◀" : "▶");
		if (Widgets.ButtonText(new Rect(num9, val.y + 5f, 40f, 32f), text2, true, true, true, null))
		{
			showRightPanel = !showRightPanel;
		}
	}

	private void DrawSidebar(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawMenuSection(rect);
		Rect val = GenUI.ContractedBy(rect, 10f);
		float y = val.y;
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(val.x, y, val.width, 30f), Translator.Translate("RimTalk_Knowledge_Categories"));
		Text.Font = (GameFont)1;
		y += 35f;
		float num = 35f;
		foreach (KnowledgeCategory value in Enum.GetValues(typeof(KnowledgeCategory)))
		{
			bool isSelected = currentCategory == value;
			Rect rect2 = new Rect(val.x, y, val.width, num);
			int categoryCount = GetCategoryCount(value);
			if (CommonKnowledgeUIHelpers.DrawCategoryButton(rect2, value, isSelected, categoryCount))
			{
				currentCategory = value;
				selectedEntries.Clear();
			}
			y += num + 5f;
		}
		y += 20f;
		Rect val2 = new Rect(val.x, y, val.width, 30f);
		string arg = (showAutoGenerateSettings ? "▼" : "▶");
		if (Widgets.ButtonText(val2, string.Format("{0} {1}", arg, Translator.Translate("RimTalk_Knowledge_AutoGenerate")), true, true, true, null))
		{
			showAutoGenerateSettings = !showAutoGenerateSettings;
		}
		y += 35f;
		if (showAutoGenerateSettings)
		{
			CommonKnowledgeUIHelpers.DrawAutoGenerateSettings(new Rect(val.x, y, val.width, 120f), GeneratePawnStatusKnowledge, GenerateEventRecordKnowledge);
			y += 125f;
		}
		Rect val3 = new Rect(val.x, y, val.width, 32f);
		GUI.color = new Color(0.4f, 0.8f, 0.4f);
		if (Widgets.ButtonText(val3, ("\ud83d\udd0d " + Translator.Translate("RimTalk_Knowledge_TagTest")), true, true, true, null))
		{
			ShowTagTestDialog();
		}
		GUI.color = Color.white;
		y += 42f;
		float num2 = val.yMax - 100f;
		Rect val4 = new Rect(val.x, num2, val.width, 32f);
		GUI.color = new Color(0.4f, 0.7f, 1f);
		if (Widgets.ButtonText(val4, ("\ud83d\udcd8 " + Translator.Translate("RimTalk_Knowledge_Help")), true, true, true, null))
		{
			ShowHelpDialog();
		}
		GUI.color = Color.white;
		float num3 = val.yMax - 60f;
		Widgets.DrawLineHorizontal(val.x, num3 - 10f, val.width);
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.7f, 0.7f, 0.7f);
		int count = library.Entries.Count;
		int num4 = GenCollection.Count<CommonKnowledgeEntry>(library.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => e.isEnabled));
		int count2 = selectedEntries.Count;
		Widgets.Label(new Rect(val.x, num3, val.width, 20f), TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_Total", (count)));
		Widgets.Label(new Rect(val.x, num3 + 20f, val.width, 20f), TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_Enabled", (num4)));
		Widgets.Label(new Rect(val.x, num3 + 40f, val.width, 20f), TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_Selected", (count2)));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
	}

	private void DrawAutoGenerateSettings(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.1f, 0.1f, 0.1f, 0.3f));
		Rect val = GenUI.ContractedBy(rect, 5f);
		float y = val.y;
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		bool enablePawnStatusKnowledge = settings.enablePawnStatusKnowledge;
		Widgets.CheckboxLabeled(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_PawnStatus")), ref enablePawnStatusKnowledge, false, (Texture2D)null, (Texture2D)null, false, false);
		settings.enablePawnStatusKnowledge = enablePawnStatusKnowledge;
		y += 30f;
		if (Widgets.ButtonText(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_GenerateNow")), true, true, true, null))
		{
			GeneratePawnStatusKnowledge();
		}
		y += 30f;
		bool enableEventRecordKnowledge = settings.enableEventRecordKnowledge;
		Widgets.CheckboxLabeled(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_EventRecord")), ref enableEventRecordKnowledge, false, (Texture2D)null, (Texture2D)null, false, false);
		settings.enableEventRecordKnowledge = enableEventRecordKnowledge;
		y += 30f;
		if (Widgets.ButtonText(new Rect(val.x, y, val.width, 25f), (Translator.Translate("RimTalk_Knowledge_GenerateNow")), true, true, true, null))
		{
			GenerateEventRecordKnowledge();
		}
	}

	private void DrawCenterList(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawMenuSection(rect);
		Rect val = GenUI.ContractedBy(rect, 5f);
		List<CommonKnowledgeEntry> filteredEntries = GetFilteredEntries();
		virtualList.SetItems(filteredEntries);
		virtualList.ScrollPosition = listScrollPosition;
		Rect val2 = new Rect(0f, 0f, val.width - 16f, (float)filteredEntries.Count * 70f);
		HandleDragSelectionEvents(val, val2);
		Widgets.BeginScrollView(val, ref listScrollPosition, val2, true);
		float num = 0f;
		foreach (CommonKnowledgeEntry item in filteredEntries)
		{
			Rect rect2 = new Rect(0f, num, val2.width, 70f);
			DrawEntryRow(rect2, item);
			num += 70f;
		}
		if (isDragging)
		{
			DrawSelectionBox();
		}
		else if (isDragReordering && dragReorderInsertIndex >= 0)
		{
			float num2 = (float)dragReorderInsertIndex * 70f;
			Widgets.DrawBoxSolid(new Rect(0f, num2 - 2f, val2.width, 4f), new Color(0.3f, 0.8f, 1f, 0.8f));
			Widgets.DrawBoxSolid(new Rect(-2f, num2 - 6f, 12f, 12f), new Color(0.3f, 0.8f, 1f, 0.9f));
		}
		Widgets.EndScrollView();
		virtualList.ScrollPosition = listScrollPosition;
		if (!string.IsNullOrEmpty(searchFilter) || currentCategory != KnowledgeCategory.All)
		{
			Rect val3 = new Rect(val.x, val.yMax - 25f, val.width, 20f);
			Text.Font = (GameFont)0;
			GUI.color = new Color(0.7f, 0.7f, 0.7f);
			Widgets.Label(val3, TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_Showing", (filteredEntries.Count), (library.Entries.Count)));
			GUI.color = Color.white;
			Text.Font = (GameFont)1;
		}
	}

	private void DrawEntryRow(Rect rect, CommonKnowledgeEntry entry)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		bool flag = selectedEntries.Contains(entry);
		if (flag)
		{
			Widgets.DrawHighlight(rect);
		}
		else if (Mouse.IsOver(rect))
		{
			Widgets.DrawLightHighlight(rect);
		}
		Rect val = GenUI.ContractedBy(rect, 5f);
		float x = val.x;
		Rect val2 = new Rect(x, val.y + 5f, 24f, 24f);
		_ = entry.isEnabled;
		Widgets.Checkbox(val2.position, ref entry.isEnabled, 24f, false, false, (Texture2D)null, (Texture2D)null);
		x += 30f;
		Rect val3 = new Rect(x, val.y, 150f, 20f);
		Text.Font = (GameFont)1;
		GUI.color = CommonKnowledgeUIHelpers.GetCategoryColor(entry);
		Widgets.Label(val3, "[" + entry.tag + "]");
		GUI.color = Color.white;
		x += 155f;
		Widgets.Label(new Rect(x, val.y, 50f, 20f), entry.importance.ToString("F1"));
		x += 55f;
		Rect val4 = new Rect(val.x + 30f, val.y + 22f, val.width - 95f, 40f);
		Text.Font = (GameFont)0;
		string text = ((entry.content.Length > 120) ? (entry.content.Substring(0, 120) + "...") : entry.content);
		Widgets.Label(val4, text);
		Text.Font = (GameFont)1;
		float num = rect.xMax - 40f - 5f - 10f;
		float num2 = rect.y + (rect.height - 20f) / 2f;
		bool flag2 = ExtendedKnowledgeEntry.CanBeExtracted(entry);
		Rect val5 = new Rect(num, num2, 20f, 20f);
		if (Mouse.IsOver(val5))
		{
			string text2 = (flag2 ? Translator.Translate("RimTalk_CanBeExtractedEnabled") : Translator.Translate("RimTalk_CanBeExtractedDisabled"));
			TooltipHandler.TipRegion(val5, (text2));
		}
		bool flag3 = flag2;
		Widgets.Checkbox(val5.position, ref flag3, 20f, false, false, (Texture2D)null, (Texture2D)null);
		if (flag3 != flag2)
		{
			ExtendedKnowledgeEntry.SetCanBeExtracted(entry, flag3);
		}
		num += 25f;
		bool flag4 = ExtendedKnowledgeEntry.CanBeMatched(entry);
		Rect val6 = new Rect(num, num2, 20f, 20f);
		if (Mouse.IsOver(val6))
		{
			string text3 = (flag4 ? Translator.Translate("RimTalk_CanBeMatchedEnabled") : Translator.Translate("RimTalk_CanBeMatchedDisabled"));
			TooltipHandler.TipRegion(val6, (text3));
		}
		bool flag5 = flag4;
		Widgets.Checkbox(val6.position, ref flag5, 20f, false, false, (Texture2D)null, (Texture2D)null);
		if (flag5 != flag4)
		{
			ExtendedKnowledgeEntry.SetCanBeMatched(entry, flag5);
		}
		if (flag)
		{
			Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, 3f, rect.height), new Color(0.3f, 0.6f, 1f));
		}
	}

	private void HandleEntryClick(CommonKnowledgeEntry entry)
	{
		bool control = Event.current.control;
		bool shift = Event.current.shift;
		if (control)
		{
			if (selectedEntries.Contains(entry))
			{
				selectedEntries.Remove(entry);
			}
			else
			{
				selectedEntries.Add(entry);
			}
			lastSelectedEntry = entry;
		}
		else if (shift && lastSelectedEntry != null)
		{
			List<CommonKnowledgeEntry> filteredEntries = GetFilteredEntries();
			int num = filteredEntries.IndexOf(lastSelectedEntry);
			int num2 = filteredEntries.IndexOf(entry);
			if (num >= 0 && num2 >= 0)
			{
				int num3 = Math.Min(num, num2);
				int num4 = Math.Max(num, num2);
				for (int i = num3; i <= num4; i++)
				{
					selectedEntries.Add(filteredEntries[i]);
				}
			}
			lastSelectedEntry = entry;
		}
		else
		{
			selectedEntries.Clear();
			selectedEntries.Add(entry);
			lastSelectedEntry = entry;
			editMode = false;
		}
	}

	private void ExecuteDragReorder()
	{
		List<CommonKnowledgeEntry> filteredEntries = GetFilteredEntries();
		if (filteredEntries.Count == 0 || selectedEntries.Count == 0)
		{
			return;
		}
		int num;
		if (dragReorderInsertIndex >= filteredEntries.Count)
		{
			CommonKnowledgeEntry item = filteredEntries[filteredEntries.Count - 1];
			num = library.Entries.IndexOf(item) + 1;
		}
		else if (dragReorderInsertIndex <= 0)
		{
			CommonKnowledgeEntry item2 = filteredEntries[0];
			num = library.Entries.IndexOf(item2);
		}
		else
		{
			CommonKnowledgeEntry item3 = filteredEntries[dragReorderInsertIndex];
			num = library.Entries.IndexOf(item3);
		}
		List<CommonKnowledgeEntry> list = new List<CommonKnowledgeEntry>();
		foreach (CommonKnowledgeEntry entry in library.Entries)
		{
			if (selectedEntries.Contains(entry))
			{
				list.Add(entry);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (CommonKnowledgeEntry item5 in list)
		{
			library.Entries.Remove(item5);
		}
		if (dragReorderInsertIndex < filteredEntries.Count)
		{
			CommonKnowledgeEntry item4 = filteredEntries[dragReorderInsertIndex];
			int num2 = library.Entries.IndexOf(item4);
			num = ((num2 < 0) ? library.Entries.Count : num2);
		}
		else
		{
			num = library.Entries.Count;
		}
		num = Mathf.Clamp(num, 0, library.Entries.Count);
		library.Entries.InsertRange(num, list);
	}

	private void DrawSelectionBox()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Rect selectionBox = GetSelectionBox();
		Widgets.DrawBox(selectionBox, 1, (Texture2D)null);
		Widgets.DrawBoxSolid(selectionBox, new Color(0.3f, 0.6f, 1f, 0.2f));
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

	private void HandleDragSelectionEvents(Rect listRect, Rect viewRect)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		if ((int)current.type == 0 && current.button == 0 && listRect.Contains(current.mousePosition))
		{
			isMouseDown = true;
			mouseDownScreenPos = current.mousePosition;
			dragStartPos = current.mousePosition - listRect.position;
			dragCurrentPos = dragStartPos;
			float num = (current.mousePosition - listRect.position).y + listScrollPosition.y;
			List<CommonKnowledgeEntry> filteredEntries = GetFilteredEntries();
			int num2 = (int)(num / 70f);
			mouseDownOnSelected = false;
			if (num2 >= 0 && num2 < filteredEntries.Count)
			{
				mouseDownOnSelected = selectedEntries.Contains(filteredEntries[num2]);
			}
		}
		if (!isMouseDown || (int)current.type != 3 || current.button != 0)
		{
			return;
		}
		float num3 = Vector2.Distance(mouseDownScreenPos, current.mousePosition);
		if (!isDragging && !isDragReordering && num3 >= 5f)
		{
			if (mouseDownOnSelected && selectedEntries.Count > 0)
			{
				isDragReordering = true;
			}
			else
			{
				isDragging = true;
			}
		}
		if (isDragReordering)
		{
			float num4 = (current.mousePosition - listRect.position).y + listScrollPosition.y;
			List<CommonKnowledgeEntry> filteredEntries2 = GetFilteredEntries();
			dragReorderInsertIndex = Mathf.Clamp(Mathf.RoundToInt(num4 / 70f), 0, filteredEntries2.Count);
			current.Use();
		}
		else
		{
			if (!isDragging)
			{
				return;
			}
			dragCurrentPos = current.mousePosition - listRect.position;
			Rect selectionBox = GetSelectionBox();
			Rect val = new Rect(selectionBox.x, selectionBox.y + listScrollPosition.y, selectionBox.width, selectionBox.height);
			List<CommonKnowledgeEntry> filteredEntries3 = GetFilteredEntries();
			if (!Event.current.control)
			{
				selectedEntries.Clear();
			}
			float num5 = 0f;
			foreach (CommonKnowledgeEntry item in filteredEntries3)
			{
				Rect val2 = new Rect(0f, num5, viewRect.width, 70f);
				if (val.Overlaps(val2))
				{
					selectedEntries.Add(item);
				}
				num5 += 70f;
			}
			current.Use();
		}
	}

	private void DrawRightPanel(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawMenuSection(rect);
		Rect rect2 = GenUI.ContractedBy(rect, 10f);
		if (editMode)
		{
			DrawEditPanel(rect2);
		}
		else if (selectedEntries.Count == 0)
		{
			DrawEmptyPanel(rect2);
		}
		else if (selectedEntries.Count == 1)
		{
			DrawDetailPanel(rect2, selectedEntries.First());
		}
		else
		{
			DrawMultiSelectionPanel(rect2);
		}
	}

	private void DrawEmptyPanel(Rect rect)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Text.Anchor = (TextAnchor)4;
		GUI.color = new Color(0.6f, 0.6f, 0.6f);
		Widgets.Label(rect, Translator.Translate("RimTalk_Knowledge_SelectOrCreate"));
		GUI.color = Color.white;
		Text.Anchor = (TextAnchor)0;
	}

	private void DrawMultiSelectionPanel(Rect rect)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		float y = rect.y;
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(rect.x, y, rect.width, 30f), TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_ItemsSelected", (selectedEntries.Count)));
		Text.Font = (GameFont)1;
		y += 40f;
		int num = Enumerable.Count(selectedEntries, (CommonKnowledgeEntry e) => e.isEnabled);
		int num2 = selectedEntries.Count - num;
		float num3 = selectedEntries.Average((CommonKnowledgeEntry e) => e.importance);
		Widgets.Label(new Rect(rect.x, y, rect.width, 25f), TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_EnabledCount", (num)));
		y += 25f;
		Widgets.Label(new Rect(rect.x, y, rect.width, 25f), TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_DisabledCount", (num2)));
		y += 25f;
		Widgets.Label(new Rect(rect.x, y, rect.width, 25f), TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_AvgImportance", (num3.ToString("F2"))));
		y += 40f;
		if (Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (Translator.Translate("RimTalk_Knowledge_EnableAll")), true, true, true, null))
		{
			foreach (CommonKnowledgeEntry selectedEntry in selectedEntries)
			{
				selectedEntry.isEnabled = true;
			}
		}
		y += 37f;
		if (Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (Translator.Translate("RimTalk_Knowledge_DisableAll")), true, true, true, null))
		{
			foreach (CommonKnowledgeEntry selectedEntry2 in selectedEntries)
			{
				selectedEntry2.isEnabled = false;
			}
		}
		y += 37f;
		if (Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_ExportItems", (selectedEntries.Count))), true, true, true, null))
		{
			ExportToFile();
		}
		y += 37f;
		GUI.color = new Color(1f, 0.4f, 0.4f);
		if (Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_DeleteItems", (selectedEntries.Count))), true, true, true, null))
		{
			DeleteSelectedEntries();
		}
		GUI.color = Color.white;
		y += 42f;
		Widgets.DrawLineHorizontal(rect.x, y, rect.width);
		y += 10f;
		if (Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (Translator.Translate("RimTalk_EnableAllExtract")), true, true, true, null))
		{
			foreach (CommonKnowledgeEntry selectedEntry3 in selectedEntries)
			{
				ExtendedKnowledgeEntry.SetCanBeExtracted(selectedEntry3, value: true);
			}
		}
		y += 37f;
		if (Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (Translator.Translate("RimTalk_DisableAllExtract")), true, true, true, null))
		{
			foreach (CommonKnowledgeEntry selectedEntry4 in selectedEntries)
			{
				ExtendedKnowledgeEntry.SetCanBeExtracted(selectedEntry4, value: false);
			}
		}
		y += 37f;
		if (Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (Translator.Translate("RimTalk_EnableAllMatch")), true, true, true, null))
		{
			foreach (CommonKnowledgeEntry selectedEntry5 in selectedEntries)
			{
				ExtendedKnowledgeEntry.SetCanBeMatched(selectedEntry5, value: true);
			}
		}
		y += 37f;
		if (!Widgets.ButtonText(new Rect(rect.x, y, rect.width, 32f), (Translator.Translate("RimTalk_DisableAllMatch")), true, true, true, null))
		{
			return;
		}
		foreach (CommonKnowledgeEntry selectedEntry6 in selectedEntries)
		{
			ExtendedKnowledgeEntry.SetCanBeMatched(selectedEntry6, value: false);
		}
	}

	private void DrawDetailPanel(Rect rect, CommonKnowledgeEntry entry)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		float y = rect.y;
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(rect.x, y, rect.width - 100f, 30f), Translator.Translate("RimTalk_Knowledge_Details"));
		Text.Font = (GameFont)1;
		if (Widgets.ButtonText(new Rect(rect.xMax - 90f, y, 90f, 28f), (Translator.Translate("RimTalk_Knowledge_Edit")), true, true, true, null))
		{
			StartEdit();
		}
		y += 40f;
		Rect val = new Rect(rect.x, y, rect.width, rect.height - y - 50f);
		float num = 500f;
		Rect val2 = new Rect(0f, 0f, rect.width - 16f, num);
		Widgets.BeginScrollView(val, ref detailScrollPosition, val2, true);
		float num2 = 0f;
		CommonKnowledgeUIHelpers.DrawDetailField(new Rect(0f, num2, val2.width, 50f), (Translator.Translate("RimTalk_Knowledge_Tag")), entry.tag);
		num2 += 55f;
		string text = CommonKnowledgeUIHelpers.GetCategoryLabel(CommonKnowledgeUIHelpers.GetEntryCategory(entry));
		if (entry.category == KnowledgeEntryCategory.None)
		{
			text += " (auto)";
		}
		CommonKnowledgeUIHelpers.DrawDetailField(new Rect(0f, num2, val2.width, 25f), "Category", text);
		num2 += 30f;
		CommonKnowledgeUIHelpers.DrawDetailField(new Rect(0f, num2, val2.width, 25f), (Translator.Translate("RimTalk_Knowledge_Importance")), entry.importance.ToString("F1"));
		num2 += 30f;
		string value = (entry.isEnabled ? Translator.Translate("RimTalk_Knowledge_StatusEnabled") : Translator.Translate("RimTalk_Knowledge_StatusDisabled"));
		CommonKnowledgeUIHelpers.DrawDetailField(new Rect(0f, num2, val2.width, 25f), (Translator.Translate("RimTalk_Knowledge_Status")), value);
		num2 += 30f;
		string visibilityText = CommonKnowledgeUIHelpers.GetVisibilityText(entry);
		CommonKnowledgeUIHelpers.DrawDetailField(new Rect(0f, num2, val2.width, 50f), (Translator.Translate("RimTalk_Knowledge_Visibility")), visibilityText);
		num2 += 55f;
		Widgets.Label(new Rect(0f, num2, val2.width, 20f), Translator.Translate("RimTalk_Knowledge_Content") + ":");
		num2 += 22f;
		Rect val3 = new Rect(0f, num2, val2.width, 200f);
		Widgets.DrawBoxSolid(val3, new Color(0.1f, 0.1f, 0.1f, 0.3f));
		Widgets.Label(GenUI.ContractedBy(val3, 5f), entry.content);
		num2 += 205f;
		Widgets.DrawLineHorizontal(0f, num2, val2.width);
		num2 += 10f;
		Text.Font = (GameFont)1;
		GUI.color = new Color(0.8f, 0.8f, 0.8f);
		Widgets.Label(new Rect(0f, num2, val2.width, 25f), Translator.Translate("RimTalk_ExtendedProperties"));
		GUI.color = Color.white;
		num2 += 25f;
		bool value2 = ExtendedKnowledgeEntry.CanBeExtracted(entry);
		DrawPropertyRow(new Rect(0f, num2, val2.width, 25f), (Translator.Translate("RimTalk_CanBeExtracted")), value2);
		num2 += 25f;
		bool value3 = ExtendedKnowledgeEntry.CanBeMatched(entry);
		DrawPropertyRow(new Rect(0f, num2, val2.width, 25f), (Translator.Translate("RimTalk_CanBeMatched")), value3);
		num2 += 25f;
		Widgets.EndScrollView();
		Rect val4 = new Rect(rect.x, rect.yMax - 40f, rect.width, 32f);
		GUI.color = new Color(1f, 0.4f, 0.4f);
		if (Widgets.ButtonText(val4, (Translator.Translate("RimTalk_Knowledge_Delete")), true, true, true, null))
		{
			DeleteSelectedEntries();
		}
		GUI.color = Color.white;
	}

	private void DrawPropertyRow(Rect rect, string label, bool value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.7f, 0.7f, 0.7f);
		Widgets.Label(new Rect(rect.x, rect.y, 120f, rect.height), label);
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		string text = (value ? Translator.Translate("RimTalk_Yes") : Translator.Translate("RimTalk_No"));
		GUI.color = (value ? new Color(0.3f, 0.8f, 0.3f) : new Color(0.8f, 0.3f, 0.3f));
		Widgets.Label(new Rect(rect.x + 120f, rect.y, rect.width - 120f, rect.height), text);
		GUI.color = Color.white;
	}

	private void DrawEditPanel(Rect rect)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Expected Obj, but got Unknown
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Expected Obj, but got Unknown
		float y = rect.y;
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(rect.x, y, rect.width, 30f), (lastSelectedEntry == null) ? Translator.Translate("RimTalk_Knowledge_NewEntry") : Translator.Translate("RimTalk_Knowledge_EditEntry"));
		Text.Font = (GameFont)1;
		y += 40f;
		Widgets.Label(new Rect(rect.x, y, 100f, 25f), CommonKnowledgeUIHelpers.EnsureColon((Translator.Translate("RimTalk_Knowledge_Tag"))));
		editTag = Widgets.TextField(new Rect(rect.x + 100f, y, rect.width - 100f, 25f), editTag);
		y += 30f;
		Widgets.Label(new Rect(rect.x, y, 100f, 25f), "Category:");
		string text = CommonKnowledgeUIHelpers.GetExplicitCategoryLabel(editCategory);
		if (editCategory == KnowledgeEntryCategory.None && !string.IsNullOrEmpty(editTag))
		{
			string categoryLabel = CommonKnowledgeUIHelpers.GetCategoryLabel(CommonKnowledgeUIHelpers.GetEntryCategory(new CommonKnowledgeEntry(editTag, "")
			{
				category = KnowledgeEntryCategory.None
			}));
			text = "Auto-detect → " + categoryLabel;
		}
		if (Widgets.ButtonText(new Rect(rect.x + 100f, y, rect.width - 100f, 25f), text, true, true, true, null))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			foreach (KnowledgeEntryCategory value in Enum.GetValues(typeof(KnowledgeEntryCategory)))
			{
				KnowledgeEntryCategory localCat = value;
				list.Add(new FloatMenuOption(CommonKnowledgeUIHelpers.GetExplicitCategoryLabel(value), (Action)(() =>
				{
					editCategory = localCat;
				}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
			}
			Find.WindowStack.Add((Window)new FloatMenu(list));
		}
		y += 30f;
		Widgets.Label(new Rect(rect.x, y, 100f, 25f), CommonKnowledgeUIHelpers.EnsureColon((Translator.Translate("RimTalk_Knowledge_Importance"))));
		editImportance = Widgets.HorizontalSlider(new Rect(rect.x + 100f, y, rect.width - 150f, 25f), editImportance, 0f, 1f, false, (string)null, (string)null, (string)null, -1f);
		Widgets.Label(new Rect(rect.xMax - 40f, y, 40f, 25f), editImportance.ToString("F1"));
		y += 30f;
		Widgets.Label(new Rect(rect.x, y, 100f, 25f), CommonKnowledgeUIHelpers.EnsureColon((Translator.Translate("RimTalk_Knowledge_Visibility"))));
		string text2 = ((editTargetPawnId == -1) ? ((object)Translator.Translate("RimTalk_Knowledge_Global")/*cast due to constrained. prefix*/).ToString() : $"Pawn #{editTargetPawnId}");
		if (Widgets.ButtonText(new Rect(rect.x + 100f, y, rect.width - 100f, 25f), text2, true, true, true, null))
		{
			CommonKnowledgeUIHelpers.ShowPawnSelectionMenu((int pawnId) =>
			{
				editTargetPawnId = pawnId;
			});
		}
		y += 35f;
		Widgets.Label(new Rect(rect.x, y, 100f, 25f), "Match mode:");
		if (Widgets.ButtonText(new Rect(rect.x + 100f, y, rect.width - 100f, 25f), editMatchMode.ToString(), true, true, true, null))
		{
			List<FloatMenuOption> list2 = new List<FloatMenuOption>();
			foreach (KeywordMatchMode mode in Enum.GetValues(typeof(KeywordMatchMode)))
			{
				list2.Add(new FloatMenuOption(mode.ToString(), (Action)(() =>
				{
					editMatchMode = mode;
				}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
			}
			Find.WindowStack.Add((Window)new FloatMenu(list2));
		}
		y += 35f;
		Widgets.Label(new Rect(rect.x, y, 100f, 25f), CommonKnowledgeUIHelpers.EnsureColon((Translator.Translate("RimTalk_Knowledge_Content"))));
		y += 27f;
		float num = rect.yMax - y - 80f;
		Rect val = new Rect(rect.x, y, rect.width, num);
		Widgets.DrawBoxSolid(val, new Color(0.1f, 0.1f, 0.1f, 0.8f));
		Rect val2 = GenUI.ContractedBy(val, 5f);
		editContent = GUI.TextArea(val2, editContent ?? "");
		y += num + 10f;
		float num2 = rect.yMax - 65f;
		if (Widgets.ButtonText(new Rect(rect.x, num2, (rect.width - 5f) / 2f, 32f), (Translator.Translate("RimTalk_Knowledge_Save")), true, true, true, null))
		{
			SaveEntry();
		}
		if (Widgets.ButtonText(new Rect(rect.x + (rect.width + 5f) / 2f, num2, (rect.width - 5f) / 2f, 32f), (Translator.Translate("RimTalk_Knowledge_Cancel")), true, true, true, null))
		{
			editMode = false;
		}
	}

	private List<CommonKnowledgeEntry> GetFilteredEntries()
	{
		IEnumerable<CommonKnowledgeEntry> source = library.Entries.AsEnumerable();
		if (currentCategory != KnowledgeCategory.All)
		{
			source = source.Where((CommonKnowledgeEntry e) => CommonKnowledgeUIHelpers.GetEntryCategory(e) == currentCategory);
		}
		if (!string.IsNullOrEmpty(searchFilter))
		{
			string lower = searchFilter.ToLower();
			source = source.Where((CommonKnowledgeEntry e) => e.tag.ToLower().Contains(lower) || e.content.ToLower().Contains(lower));
		}
		return source.ToList();
	}

	private KnowledgeCategory GetEntryCategory(CommonKnowledgeEntry entry)
	{
		if (entry.tag.Contains("instruction") || entry.tag.Contains("Instructions"))
		{
			return KnowledgeCategory.Instructions;
		}
		if (entry.tag.Contains("lore") || entry.tag.Contains("Lore"))
		{
			return KnowledgeCategory.Lore;
		}
		if (entry.tag.Contains("colonist status") || entry.tag.Contains("PawnStatus"))
		{
			return KnowledgeCategory.PawnStatus;
		}
		if (entry.tag.Contains("history") || entry.tag.Contains("History"))
		{
			return KnowledgeCategory.History;
		}
		return KnowledgeCategory.Other;
	}

	private string GetCategoryLabel(KnowledgeCategory category)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		return category switch
		{
			KnowledgeCategory.All => (Translator.Translate("RimTalk_Knowledge_CategoryAll")),
			KnowledgeCategory.Instructions => (Translator.Translate("RimTalk_Knowledge_CategoryInstructions")),
			KnowledgeCategory.Lore => (Translator.Translate("RimTalk_Knowledge_CategoryLore")),
			KnowledgeCategory.PawnStatus => (Translator.Translate("RimTalk_Knowledge_CategoryPawnStatus")),
			KnowledgeCategory.History => (Translator.Translate("RimTalk_Knowledge_CategoryHistory")),
			KnowledgeCategory.Other => (Translator.Translate("RimTalk_Knowledge_CategoryOther")),
			_ => (Translator.Translate("RimTalk_Knowledge_CategoryUnknown")),
		};
	}

	private int GetCategoryCount(KnowledgeCategory category)
	{
		if (category == KnowledgeCategory.All)
		{
			return library.Entries.Count;
		}
		return GenCollection.Count<CommonKnowledgeEntry>(library.Entries, (Predicate<CommonKnowledgeEntry>)((CommonKnowledgeEntry e) => CommonKnowledgeUIHelpers.GetEntryCategory(e) == category));
	}

	private Color GetCategoryColor(CommonKnowledgeEntry entry)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		return CommonKnowledgeUIHelpers.GetEntryCategory(entry) switch
		{
			KnowledgeCategory.Instructions => new Color(0.3f, 0.8f, 0.3f),
			KnowledgeCategory.Lore => new Color(0.8f, 0.6f, 0.3f),
			KnowledgeCategory.PawnStatus => new Color(0.3f, 0.6f, 0.9f),
			KnowledgeCategory.History => new Color(0.7f, 0.5f, 0.7f),
			_ => Color.white,
		};
	}

	private void CreateNewEntry()
	{
		editTag = "";
		editContent = "";
		editImportance = 0.5f;
		editTargetPawnId = -1;
		editMatchMode = KeywordMatchMode.Any;
		editCategory = KnowledgeEntryCategory.None;
		lastSelectedEntry = null;
		selectedEntries.Clear();
		editMode = true;
	}

	private void StartEdit()
	{
		if (selectedEntries.Count == 1)
		{
			CommonKnowledgeEntry commonKnowledgeEntry = selectedEntries.First();
			editTag = commonKnowledgeEntry.tag;
			editContent = commonKnowledgeEntry.content;
			editImportance = commonKnowledgeEntry.importance;
			editTargetPawnId = commonKnowledgeEntry.targetPawnId;
			editMatchMode = commonKnowledgeEntry.matchMode;
			editCategory = commonKnowledgeEntry.category;
			lastSelectedEntry = commonKnowledgeEntry;
			editMode = true;
		}
	}

	private void SaveEntry()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(editTag) || string.IsNullOrEmpty(editContent))
		{
			Messages.Message((Translator.Translate("RimTalk_Knowledge_TagContentEmpty")), MessageTypeDefOf.RejectInput, false);
			return;
		}
		if (lastSelectedEntry == null)
		{
			CommonKnowledgeEntry commonKnowledgeEntry = new CommonKnowledgeEntry(editTag, editContent)
			{
				importance = editImportance,
				targetPawnId = editTargetPawnId,
				isUserEdited = true,
				matchMode = editMatchMode,
				category = editCategory
			};
			library.AddEntry(commonKnowledgeEntry);
			selectedEntries.Clear();
			selectedEntries.Add(commonKnowledgeEntry);
			lastSelectedEntry = commonKnowledgeEntry;
		}
		else
		{
			lastSelectedEntry.tag = editTag;
			lastSelectedEntry.content = editContent;
			lastSelectedEntry.importance = editImportance;
			lastSelectedEntry.targetPawnId = editTargetPawnId;
			lastSelectedEntry.matchMode = editMatchMode;
			lastSelectedEntry.category = editCategory;
			lastSelectedEntry.InvalidateCache();
		}
		editMode = false;
		Messages.Message((Translator.Translate("RimTalk_Knowledge_EntrySaved")), MessageTypeDefOf.PositiveEvent, false);
	}

	private void DeleteSelectedEntries()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (selectedEntries.Count == 0)
		{
			return;
		}
		int count = selectedEntries.Count;
		Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_DeleteConfirm", (count)), (Action)(() =>
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			foreach (CommonKnowledgeEntry item in selectedEntries.ToList())
			{
				library.RemoveEntry(item);
			}
			selectedEntries.Clear();
			lastSelectedEntry = null;
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_Deleted", (count))), MessageTypeDefOf.PositiveEvent, false);
		}), false, (string)null, (WindowLayer)1));
	}

	private void ExportToFile()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		string systemCopyBuffer;
		if (selectedEntries.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (CommonKnowledgeEntry selectedEntry in selectedEntries)
			{
				stringBuilder.AppendLine(selectedEntry.FormatForExport());
			}
			systemCopyBuffer = stringBuilder.ToString();
		}
		else
		{
			systemCopyBuffer = library.ExportToText();
		}
		GUIUtility.systemCopyBuffer = systemCopyBuffer;
		int num = ((selectedEntries.Count > 0) ? selectedEntries.Count : library.Entries.Count);
		Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_ExportedToClipboard", (num))), MessageTypeDefOf.PositiveEvent, false);
	}

	private void ShowImportDialog()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Find.WindowStack.Add((Window)(object)new Dialog_TextInput((Translator.Translate("RimTalk_Knowledge_ImportTitle")), (Translator.Translate("RimTalk_Knowledge_ImportDescription")), "", (string text) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			int num = library.ImportFromText(text);
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_Imported", (num))), MessageTypeDefOf.PositiveEvent, false);
		}, null, multiline: true));
	}

	private void ClearAllEntries()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(Translator.Translate("RimTalk_Knowledge_ClearConfirm"), (Action)(() =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			library.Clear();
			selectedEntries.Clear();
			lastSelectedEntry = null;
			Messages.Message((Translator.Translate("RimTalk_Knowledge_AllCleared")), MessageTypeDefOf.PositiveEvent, false);
		}), false, (string)null, (WindowLayer)1));
	}

	private void GeneratePawnStatusKnowledge()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		try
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
				obj = ((mapPawns != null) ? mapPawns.FreeColonists : null);
			}
			List<Pawn> list = (List<Pawn>)obj;
			if (list == null || Enumerable.Count(list) == 0)
			{
				Messages.Message((Translator.Translate("RimTalk_Knowledge_NoColonists")), MessageTypeDefOf.RejectInput, false);
				return;
			}
			int ticksGame = Find.TickManager.TicksGame;
			int num = 0;
			foreach (Pawn item in list)
			{
				try
				{
					PawnStatusKnowledgeGenerator.UpdatePawnStatusKnowledge(item, library, ticksGame);
					num++;
				}
				catch (Exception ex)
				{
					Log.Warning($"[CommonKnowledge] Failed to generate for {item.Name}: {ex.Message}");
				}
			}
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_GeneratedPawnStatus", (num))), MessageTypeDefOf.PositiveEvent, false);
		}
		catch (Exception ex2)
		{
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_GenerationFailed", (ex2.Message))), MessageTypeDefOf.RejectInput, false);
		}
	}

	private void GenerateEventRecordKnowledge()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			EventRecordKnowledgeGenerator.ScanRecentPlayLog();
			Messages.Message((Translator.Translate("RimTalk_Knowledge_EventScanTriggered")), MessageTypeDefOf.PositiveEvent, false);
		}
		catch (Exception ex)
		{
			Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Knowledge_GenerationFailed", (ex.Message))), MessageTypeDefOf.RejectInput, false);
		}
	}

	private void ShowHelpDialog()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		string text = (Translator.Translate("RimTalk_Knowledge_HelpTitle"));
		string text2 = (Translator.Translate("RimTalk_Knowledge_HelpContent"));
		Find.WindowStack.Add((Window)new Dialog_MessageBox((text2), (string)null, (Action)null, (string)null, (Action)null, text, false, (Action)null, (Action)null, (WindowLayer)1));
	}

	private void ShowTagTestDialog()
	{
		Find.WindowStack.Add((Window)(object)new Dialog_TagTest());
	}
}
