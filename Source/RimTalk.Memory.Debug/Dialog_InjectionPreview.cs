using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using RimTalk.Memory.API;
using RimTalk.MemoryPatch;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.Debug;

public class Dialog_InjectionPreview : Window
{
	private Pawn selectedPawn;

	private Pawn targetPawn;

	private Vector2 scrollPositionLeft;

	private Vector2 scrollPositionRight;

	private Vector2 scrollPositionMatchSource;

	private Vector2 scrollPositionParsedText;

	private List<(string name, string description, bool isPawnProperty)> availableMatchingSources;

	private string parsedMatchText = "";

	private List<KnowledgeScore> matchedKnowledge = new List<KnowledgeScore>();

	private string memoryPreviewText = "";

	private int cachedMemoryCount;

	private bool showMatchSourcePanel = true;

	private bool showKnowledgePanel = true;

	private bool showMemoryPanel = true;

	private static Type _scribanParserType;

	private static Type _promptContextType;

	private static Type _promptManagerType;

	private static MethodInfo _renderMethod;

	private static PropertyInfo _lastContextProperty;

	private static bool _rimTalkTypesResolved;

	public override Vector2 InitialSize
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(1200f, 800f);
		}
	}

	public Dialog_InjectionPreview()
		: base((IWindowDrawing)null)
	{
		base.doCloseX = true;
		base.doCloseButton = true;
		base.closeOnClickedOutside = false;
		base.absorbInputAroundWindow = true;
		if (Find.CurrentMap != null)
		{
			selectedPawn = Find.CurrentMap.mapPawns.FreeColonists.FirstOrDefault();
		}
		LoadAvailableMatchingSources();
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		Text.Font = (GameFont)2;
		GUI.color = new Color(1f, 0.9f, 0.7f);
		Widgets.Label(new Rect(0f, num, 600f, 35f), Translator.Translate("RimTalk_Preview_Title"));
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		num += 40f;
		DrawPawnSelectors(new Rect(0f, num, inRect.width, 80f));
		num += 85f;
		if (selectedPawn == null)
		{
			Text.Anchor = (TextAnchor)4;
			GUI.color = Color.gray;
			Widgets.Label(new Rect(0f, inRect.height / 2f - 20f, inRect.width, 40f), Translator.Translate("RimTalk_Preview_NoColonist"));
			GUI.color = Color.white;
			Text.Anchor = (TextAnchor)0;
			return;
		}
		if (Widgets.ButtonText(new Rect(inRect.width - 240f, num, 110f, 30f), (Translator.Translate("RimTalk_Preview_Help")), true, true, true, null))
		{
			ShowHelpDialog();
		}
		if (Widgets.ButtonText(new Rect(inRect.width - 120f, num, 110f, 30f), (Translator.Translate("RimTalk_Preview_Refresh")), true, true, true, null))
		{
			RefreshPreview();
		}
		num += 35f;
		float num2 = inRect.height - num - 50f;
		float num3 = (inRect.width - 15f) / 2f;
		Rect rect = new Rect(0f, num, num3, num2);
		DrawKnowledgePanel(rect);
		Rect rect2 = new Rect(num3 + 15f, num, num3, num2);
		DrawMemoryPanel(rect2);
	}

	private void DrawPawnSelectors(Rect rect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		GUI.color = new Color(0.8f, 0.9f, 1f);
		Widgets.Label(new Rect(rect.x, rect.y, 120f, 30f), Translator.Translate("RimTalk_Preview_CurrentPawn"));
		GUI.color = Color.white;
		Rect val = new Rect(rect.x + 130f, rect.y, 200f, 30f);
		string text = ((selectedPawn != null) ? ((Entity)selectedPawn).LabelShort : (Translator.Translate("RimTalk_Preview_None")));
		if (Widgets.ButtonText(val, text, true, true, true, null))
		{
			ShowPawnSelectionMenu(isPrimary: true);
		}
		if (selectedPawn != null)
		{
			GUI.color = Color.gray;
			string text2 = ((Def)((Thing)selectedPawn).def).label + " | " + GenderUtility.GetLabel(selectedPawn.gender, false);
			Widgets.Label(new Rect(rect.x + 340f, rect.y + 5f, 300f, 30f), text2);
			GUI.color = Color.white;
		}
		float num = rect.y + 35f;
		GUI.color = new Color(1f, 0.9f, 0.8f);
		Widgets.Label(new Rect(rect.x, num, 120f, 30f), Translator.Translate("RimTalk_Preview_TargetPawn"));
		GUI.color = Color.white;
		Rect val2 = new Rect(rect.x + 130f, num, 200f, 30f);
		string text3 = ((targetPawn != null) ? ((Entity)targetPawn).LabelShort : (Translator.Translate("RimTalk_Preview_NoneClickToSelect")));
		if (Widgets.ButtonText(val2, text3, true, true, true, null))
		{
			ShowPawnSelectionMenu(isPrimary: false);
		}
		if (targetPawn != null)
		{
			GUI.color = Color.gray;
			string text4 = ((Def)((Thing)targetPawn).def).label + " | " + GenderUtility.GetLabel(targetPawn.gender, false);
			Widgets.Label(new Rect(rect.x + 340f, num + 5f, 250f, 30f), text4);
			GUI.color = Color.white;
			if (Widgets.ButtonText(new Rect(rect.x + 600f, num, 80f, 30f), (Translator.Translate("RimTalk_Preview_Clear")), true, true, true, null))
			{
				targetPawn = null;
				RefreshPreview();
			}
		}
	}

	private void ShowPawnSelectionMenu(bool isPrimary)
	{
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		if (Find.CurrentMap != null)
		{
			foreach (Pawn item in Find.CurrentMap.mapPawns.AllPawnsSpawned.Where((Pawn p) => p.RaceProps.Humanlike).OrderBy((Pawn p) =>
			{
				if (p.IsColonist)
				{
					return 1;
				}
				if (p.IsPrisoner)
				{
					return 2;
				}
				if (p.IsSlaveOfColony)
				{
					return 3;
				}
				return (p.HostFaction == Faction.OfPlayer) ? 4 : 5;
			}).ThenBy((Pawn p) => ((Entity)p).LabelShort))
			{
				Pawn localPawn = item;
				string text = ((Entity)item).LabelShort;
				if (item.IsColonist)
				{
					text = (text + (" " + Translator.Translate("RimTalk_Preview_Colonist")));
				}
				else if (item.IsPrisoner)
				{
					text = (text + (" " + Translator.Translate("RimTalk_Preview_Prisoner")));
				}
				else if (item.IsSlaveOfColony)
				{
					text = (text + (" " + Translator.Translate("RimTalk_Preview_Slave")));
				}
				else if (item.HostFaction == Faction.OfPlayer)
				{
					text = (text + (" " + Translator.Translate("RimTalk_Preview_Guest")));
				}
				else if (((Thing)item).Faction != null && ((Thing)item).Faction != Faction.OfPlayer)
				{
					text = text + " (" + ((Thing)item).Faction.Name + ")";
				}
				if (!isPrimary && selectedPawn != null && item == selectedPawn)
				{
					text = (text + (" " + Translator.Translate("RimTalk_Preview_SameAsCurrent")));
				}
				list.Add(new FloatMenuOption(text, (Action)(() =>
				{
					if (isPrimary)
					{
						selectedPawn = localPawn;
						if (targetPawn == localPawn)
						{
							targetPawn = null;
						}
					}
					else
					{
						targetPawn = localPawn;
					}
					RefreshPreview();
				}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
			}
		}
		if (list.Count > 0)
		{
			Find.WindowStack.Add((Window)new FloatMenu(list));
		}
		else
		{
			Messages.Message((Translator.Translate("RimTalk_Preview_NoHumanlikes")), MessageTypeDefOf.RejectInput, false);
		}
	}

	private void DrawKnowledgePanel(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.15f, 0.15f, 0.15f, 0.8f));
		Rect val = new Rect(rect.x + 5f, rect.y + 5f, rect.width - 10f, 25f);
		Text.Font = (GameFont)2;
		GUI.color = new Color(1f, 1f, 0.8f);
		string text = (showKnowledgePanel ? "▼ " : "▶ ");
		text = (text + Translator.Translate("RimTalk_Preview_KnowledgeSection"));
		if (Widgets.ButtonText(val, text, false, true, true, null))
		{
			showKnowledgePanel = !showKnowledgePanel;
		}
		Text.Font = (GameFont)1;
		GUI.color = Color.white;
		if (showKnowledgePanel)
		{
			float num = rect.y + 35f;
			float num2 = rect.width - 10f;
			Rect val2 = new Rect(rect.x + 5f, num, num2, 25f);
			GUI.color = new Color(0.8f, 0.9f, 1f);
			string text2 = (showMatchSourcePanel ? "▼ " : "▶ ");
			text2 = (text2 + Translator.Translate("RimTalk_Preview_MatchingSource"));
			if (Widgets.ButtonText(val2, text2, false, true, true, null))
			{
				showMatchSourcePanel = !showMatchSourcePanel;
			}
			GUI.color = Color.white;
			num += 28f;
			if (showMatchSourcePanel)
			{
				float num3 = 150f;
				Rect rect2 = new Rect(rect.x + 5f, num, num2, num3);
				DrawMatchingSourceSelector(rect2);
				num += num3 + 5f;
			}
			Rect val3 = new Rect(rect.x + 5f, num, num2, 25f);
			GUI.color = new Color(0.9f, 1f, 0.8f);
			Widgets.Label(val3, Translator.Translate("RimTalk_Preview_ParsedMatchText"));
			GUI.color = Color.white;
			num += 28f;
			float num4 = 180f;
			Rect val4 = new Rect(rect.x + 5f, num, num2, num4);
			Widgets.DrawBoxSolid(val4, new Color(0.1f, 0.1f, 0.1f, 0.5f));
			if (string.IsNullOrEmpty(parsedMatchText))
			{
				GUI.color = Color.gray;
				Text.Anchor = (TextAnchor)4;
				Widgets.Label(val4, Translator.Translate("RimTalk_Preview_NoParsedText"));
				Text.Anchor = (TextAnchor)0;
				GUI.color = Color.white;
			}
			else
			{
				Rect val5 = GenUI.ContractedBy(val4, 5f);
				float num5 = Text.CalcHeight(parsedMatchText, val5.width - 20f);
				Rect val6 = new Rect(0f, 0f, val5.width - 20f, Mathf.Max(num5 + 10f, val5.height));
				Widgets.BeginScrollView(val5, ref scrollPositionParsedText, val6, true);
				GUI.color = new Color(0.85f, 0.85f, 0.85f);
				Widgets.Label(new Rect(0f, 0f, val6.width, num5), parsedMatchText);
				GUI.color = Color.white;
				Widgets.EndScrollView();
			}
			num += num4 + 5f;
			Rect val7 = new Rect(rect.x + 5f, num, num2, 25f);
			GUI.color = new Color(1f, 0.9f, 0.7f);
			string text3 = (TranslatorFormattedStringExtensions.Translate("RimTalk_Preview_MatchedKnowledge", (matchedKnowledge.Count)));
			Widgets.Label(val7, text3);
			GUI.color = Color.white;
			num += 28f;
			Rect rect3 = new Rect(rect.x + 5f, num, num2, rect.yMax - num - 10f);
			DrawMatchedKnowledgeList(rect3);
		}
	}

	private void DrawMatchingSourceSelector(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.12f, 0.12f, 0.12f, 0.6f));
		if (availableMatchingSources == null || availableMatchingSources.Count == 0)
		{
			GUI.color = Color.gray;
			Widgets.Label(GenUI.ContractedBy(rect, 5f), Translator.Translate("RimTalk_Preview_NoMatchingSources"));
			GUI.color = Color.white;
			return;
		}
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		if (settings == null)
		{
			return;
		}
		Rect val = GenUI.ContractedBy(rect, 5f);
		float num = 22f;
		int num2 = 3;
		float num3 = val.width / (float)num2;
		float num4 = Mathf.Ceil((float)availableMatchingSources.Count / (float)num2) * num;
		Rect val2 = new Rect(0f, 0f, val.width - 20f, num4);
		Widgets.BeginScrollView(val, ref scrollPositionMatchSource, val2, true);
		int num5 = 0;
		foreach (var availableMatchingSource in availableMatchingSources)
		{
			int num6 = num5 % num2;
			int num7 = num5 / num2;
			Rect val3 = new Rect((float)num6 * num3, (float)num7 * num, num3 - 5f, num);
			bool flag = settings.knowledgeMatchingSources.Contains(availableMatchingSource.name);
			string text;
			if (!availableMatchingSource.isPawnProperty)
			{
				(text, _, _) = availableMatchingSource;
			}
			else
			{
				text = "[P] " + availableMatchingSource.name;
			}
			string text2 = text;
			TooltipHandler.TipRegion(val3, (availableMatchingSource.description));
			bool flag2 = flag;
			Widgets.CheckboxLabeled(val3, text2, ref flag2, false, (Texture2D)null, (Texture2D)null, false, false);
			if (flag2 != flag)
			{
				if (flag2)
				{
					if (!settings.knowledgeMatchingSources.Contains(availableMatchingSource.name))
					{
						settings.knowledgeMatchingSources.Add(availableMatchingSource.name);
					}
				}
				else
				{
					settings.knowledgeMatchingSources.Remove(availableMatchingSource.name);
				}
				RefreshParsedMatchText();
			}
			num5++;
		}
		Widgets.EndScrollView();
	}

	private void DrawMatchedKnowledgeList(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.1f, 0.1f, 0.1f, 0.5f));
		if (matchedKnowledge.Count == 0)
		{
			GUI.color = Color.gray;
			Text.Anchor = (TextAnchor)4;
			Widgets.Label(rect, Translator.Translate("RimTalk_Preview_NoMatchedKnowledge"));
			Text.Anchor = (TextAnchor)0;
			GUI.color = Color.white;
			return;
		}
		Rect val = GenUI.ContractedBy(rect, 5f);
		float num = 60f;
		float num2 = (float)matchedKnowledge.Count * num;
		Rect val2 = new Rect(0f, 0f, val.width - 20f, num2);
		Widgets.BeginScrollView(val, ref scrollPositionLeft, val2, true);
		for (int i = 0; i < matchedKnowledge.Count; i++)
		{
			KnowledgeScore knowledgeScore = matchedKnowledge[i];
			Rect val3 = new Rect(0f, (float)i * num, val2.width, num - 5f);
			Widgets.DrawBoxSolid(val3, new Color(0.15f, 0.18f, 0.15f, 0.4f));
			GUI.color = new Color(0.9f, 0.9f, 0.6f);
			string text = ($"[{i + 1}] [{knowledgeScore.Entry.tag}] " + TranslatorFormattedStringExtensions.Translate("RimTalk_Preview_Score", (knowledgeScore.Score.ToString("F2"))));
			Widgets.Label(new Rect(val3.x + 5f, val3.y + 2f, val3.width - 10f, 20f), text);
			GUI.color = Color.white;
			GUI.color = new Color(0.85f, 0.85f, 0.85f);
			string text2 = ((knowledgeScore.Entry.content.Length > 100) ? (knowledgeScore.Entry.content.Substring(0, 100) + "...") : knowledgeScore.Entry.content);
			Widgets.Label(new Rect(val3.x + 5f, val3.y + 22f, val3.width - 10f, 35f), text2);
			GUI.color = Color.white;
		}
		Widgets.EndScrollView();
	}

	private void DrawMemoryPanel(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.15f, 0.15f, 0.18f, 0.8f));
		Rect val = new Rect(rect.x + 5f, rect.y + 5f, rect.width - 10f, 25f);
		Text.Font = (GameFont)2;
		GUI.color = new Color(0.8f, 0.9f, 1f);
		string text = (showMemoryPanel ? "▼ " : "▶ ");
		text = (text + TranslatorFormattedStringExtensions.Translate("RimTalk_Preview_MemorySection", (cachedMemoryCount)));
		if (Widgets.ButtonText(val, text, false, true, true, null))
		{
			showMemoryPanel = !showMemoryPanel;
		}
		Text.Font = (GameFont)1;
		GUI.color = Color.white;
		if (!showMemoryPanel)
		{
			return;
		}
		float num = rect.y + 35f;
		if (selectedPawn != null)
		{
			FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)selectedPawn);
			if (fourLayerMemoryComp != null)
			{
				Rect rect2 = new Rect(rect.x + 5f, num, rect.width - 10f, 50f);
				DrawMemoryStats(rect2, fourLayerMemoryComp);
				num += 55f;
			}
		}
		Rect rect3 = new Rect(rect.x + 5f, num, rect.width - 10f, rect.yMax - num - 10f);
		DrawMemoryPreviewContent(rect3);
	}

	private void DrawMemoryStats(Rect rect, FourLayerMemoryComp memoryComp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.1f, 0.1f, 0.12f, 0.5f));
		float num = rect.x + 5f;
		float num2 = 22f;
		GUI.color = new Color(0.7f, 0.7f, 1f);
		Widgets.Label(new Rect(num, rect.y + 3f, 100f, num2), Translator.Translate("RimTalk_Preview_MemoryLayers"));
		GUI.color = Color.white;
		float num3 = num + 100f;
		Widgets.Label(new Rect(num3, rect.y + 3f, 120f, num2), $"ABM: {memoryComp.ActiveMemories.Count}");
		float num4 = num3 + 100f;
		Widgets.Label(new Rect(num4, rect.y + 3f, 120f, num2), $"SCM: {memoryComp.SituationalMemories.Count}");
		float num5 = num4 + 100f;
		Widgets.Label(new Rect(num5, rect.y + 3f, 120f, num2), $"ELS: {memoryComp.EventLogMemories.Count}");
		Widgets.Label(new Rect(num5 + 100f, rect.y + 3f, 120f, num2), $"CLPA: {memoryComp.ArchiveMemories.Count}");
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		if (settings != null)
		{
			float num6 = rect.x + 5f;
			GUI.color = new Color(0.8f, 0.8f, 1f);
			string text = (TranslatorFormattedStringExtensions.Translate("RimTalk_Preview_InjectionConfig", (settings.maxInjectedMemories), (settings.maxABMInjectionRounds)));
			Widgets.Label(new Rect(num6, rect.y + 25f, rect.width - 10f, num2), text);
			GUI.color = Color.white;
		}
	}

	private void DrawMemoryPreviewContent(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Widgets.DrawBoxSolid(rect, new Color(0.08f, 0.08f, 0.1f, 0.6f));
		if (string.IsNullOrEmpty(memoryPreviewText))
		{
			GUI.color = Color.gray;
			Text.Anchor = (TextAnchor)4;
			Widgets.Label(rect, Translator.Translate("RimTalk_Preview_ClickRefresh"));
			Text.Anchor = (TextAnchor)0;
			GUI.color = Color.white;
		}
		else
		{
			Rect val = GenUI.ContractedBy(rect, 5f);
			float num = Text.CalcHeight(memoryPreviewText, val.width - 20f);
			Rect val2 = new Rect(0f, 0f, val.width - 20f, num + 20f);
			Widgets.BeginScrollView(val, ref scrollPositionRight, val2, true);
			GUI.color = new Color(0.9f, 0.9f, 0.9f);
			Widgets.Label(new Rect(0f, 0f, val2.width, num), memoryPreviewText);
			GUI.color = Color.white;
			Widgets.EndScrollView();
		}
	}

	private void LoadAvailableMatchingSources()
	{
		availableMatchingSources = MustacheVariableHelper.GetMatchingPropertyCategories();
		if (availableMatchingSources == null || availableMatchingSources.Count == 0)
		{
			availableMatchingSources = new List<(string, string, bool)>
			{
				("prompt", "Dialogue prompt", false),
				("fullname", "Pawn full name", true),
				("role", "Pawn role", true),
				("age", "Pawn age", true),
				("gender", "Pawn gender", true),
				("backstory", "Pawn backstory", true),
				("traits", "Pawn traits", true),
				("skills", "Skills", true),
				("relations", "Relations", true)
			};
		}
		ResolveRimTalkTypes();
	}

	private void ResolveRimTalkTypes()
	{
		if (_rimTalkTypesResolved)
		{
			return;
		}
		_rimTalkTypesResolved = true;
		try
		{
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == "RimTalk");
			if (!(assembly == null))
			{
				_scribanParserType = assembly.GetType("RimTalk.Prompt.ScribanParser");
				_promptContextType = assembly.GetType("RimTalk.Prompt.PromptContext");
				_promptManagerType = assembly.GetType("RimTalk.Prompt.PromptManager");
				if (_scribanParserType != null)
				{
					_renderMethod = _scribanParserType.GetMethod("Render", BindingFlags.Static | BindingFlags.Public);
				}
				if (_promptManagerType != null)
				{
					_lastContextProperty = _promptManagerType.GetProperty("LastContext", BindingFlags.Static | BindingFlags.Public);
				}
			}
		}
		catch
		{
		}
	}

	private void RefreshPreview()
	{
		RefreshParsedMatchText();
		RefreshMatchedKnowledge();
		RefreshMemoryPreview();
	}

	private void RefreshParsedMatchText()
	{
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		if (selectedPawn == null || settings == null || settings.knowledgeMatchingSources.Count == 0)
		{
			parsedMatchText = "";
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<Pawn> list = new List<Pawn> { selectedPawn };
		if (targetPawn != null && targetPawn != selectedPawn)
		{
			list.Add(targetPawn);
		}
		foreach (string sourceName in settings.knowledgeMatchingSources)
		{
			try
			{
				if (GenCollection.Any<(string, string, bool)>(availableMatchingSources, (Predicate<(string, string, bool)>)(((string name, string description, bool isPawnProperty) s) => s.name == sourceName && s.isPawnProperty)))
				{
					List<string> list2 = new List<string>();
					List<string> list3 = new List<string>();
					foreach (Pawn item in list)
					{
						string text = RenderWithScriban("{{ pawn." + sourceName + " }}", item, null);
						if (!string.IsNullOrEmpty(text) && !text.Contains("{{"))
						{
							list2.Add(text);
							list3.Add("@" + ((Entity)item).LabelShort);
						}
					}
					if (list2.Count > 0)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.AppendLine();
						}
						stringBuilder.AppendLine("[" + sourceName + " " + string.Join(" ", list3) + "]");
						stringBuilder.Append(string.Join(",\n", list2));
					}
					continue;
				}
				string text2 = RenderWithScriban("{{ " + sourceName + " }}", selectedPawn, targetPawn, isPawnProperty: false);
				if (!string.IsNullOrEmpty(text2) && !text2.Contains("{{"))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.AppendLine();
					}
					stringBuilder.AppendLine("[" + sourceName + "]");
					stringBuilder.Append(text2);
				}
			}
			catch
			{
			}
		}
		parsedMatchText = stringBuilder.ToString();
	}

	private string RenderWithScriban(string template, Pawn pawn, Pawn recipient, bool isPawnProperty = true)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_scribanParserType == null || _renderMethod == null)
		{
			return template;
		}
		try
		{
			object obj;
			if (isPawnProperty)
			{
				if (_promptContextType == null)
				{
					return template;
				}
				obj = Activator.CreateInstance(_promptContextType, pawn, null);
				if (obj == null)
				{
					return template;
				}
				if (recipient != null)
				{
					PropertyInfo property = _promptContextType.GetProperty("AllPawns");
					if (property != null)
					{
						List<Pawn> value = new List<Pawn> { pawn, recipient };
						property.SetValue(obj, value);
					}
				}
				PropertyInfo property2 = _promptContextType.GetProperty("IsPreview");
				if (property2 != null)
				{
					property2.SetValue(obj, true);
				}
			}
			else
			{
				if (_lastContextProperty == null)
				{
					return template;
				}
				obj = _lastContextProperty.GetValue(null);
				if (obj == null)
				{
					return (Translator.Translate("RimTalk_Preview_NoContext"));
				}
				PropertyInfo propertyInfo = _promptContextType?.GetProperty("IsPreview");
				if (propertyInfo != null)
				{
					propertyInfo.SetValue(obj, true);
				}
			}
			return (_renderMethod.Invoke(null, new object[3] { template, obj, false }) as string) ?? template;
		}
		catch
		{
			return template;
		}
	}

	private void RefreshMatchedKnowledge()
	{
		matchedKnowledge.Clear();
		if (selectedPawn == null || string.IsNullOrEmpty(parsedMatchText))
		{
			return;
		}
		World world = Find.World;
		MemoryManager memoryManager = ((world != null) ? world.GetComponent<MemoryManager>() : null);
		if (memoryManager?.CommonKnowledge == null)
		{
			return;
		}
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		if (settings == null)
		{
			return;
		}
		try
		{
			memoryManager.CommonKnowledge.InjectKnowledgeWithDetails(parsedMatchText, settings.maxInjectedKnowledge, out var scores, selectedPawn, targetPawn);
			if (scores != null)
			{
				matchedKnowledge = scores;
			}
		}
		catch
		{
		}
	}

	private void RefreshMemoryPreview()
	{
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		memoryPreviewText = "";
		cachedMemoryCount = 0;
		if (selectedPawn == null)
		{
			return;
		}
		FourLayerMemoryComp fourLayerMemoryComp = ThingCompUtility.TryGetComp<FourLayerMemoryComp>((Thing)(object)selectedPawn);
		if (fourLayerMemoryComp == null)
		{
			memoryPreviewText = (Translator.Translate("RimTalk_Preview_NoMemoryComp"));
			return;
		}
		RimTalkMemoryPatchSettings settings = RimTalkMemoryPatchMod.Settings;
		if (settings == null)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (settings.useDynamicInjection)
			{
				DynamicMemoryInjection.InjectMemoriesWithDetails(fourLayerMemoryComp, parsedMatchText, settings.maxInjectedMemories, out var scores);
				if (scores != null && scores.Count > 0)
				{
					cachedMemoryCount = scores.Count;
					stringBuilder.AppendLine((TranslatorFormattedStringExtensions.Translate("RimTalk_Preview_SelectedMemories", (scores.Count))));
					stringBuilder.AppendLine();
					for (int i = 0; i < scores.Count; i++)
					{
						DynamicMemoryInjection.MemoryScore memoryScore = scores[i];
						MemoryEntry memory = memoryScore.Memory;
						string layerTag = GetLayerTag(memory.Layer);
						stringBuilder.AppendLine($"[{i + 1}] {layerTag} {GetTypeTag(memory.Type)}");
						stringBuilder.AppendLine(("    " + TranslatorFormattedStringExtensions.Translate("RimTalk_Preview_ScoreDetail", (memoryScore.TotalScore.ToString("F3")))));
						stringBuilder.AppendLine("    " + memory.Content);
						stringBuilder.AppendLine();
					}
				}
				else
				{
					stringBuilder.AppendLine((Translator.Translate("RimTalk_Preview_NoMemoriesAboveThreshold")));
				}
			}
			else
			{
				stringBuilder.AppendLine((Translator.Translate("RimTalk_Preview_StaticMode")));
				stringBuilder.AppendLine();
				int num = 0;
				foreach (MemoryEntry item in fourLayerMemoryComp.EventLogMemories.Take(5))
				{
					num++;
					stringBuilder.AppendLine($"[ELS-{num}] {item.Content}");
				}
				foreach (MemoryEntry item2 in fourLayerMemoryComp.ArchiveMemories.Take(5))
				{
					num++;
					stringBuilder.AppendLine($"[CLPA-{num}] {item2.Content}");
				}
				cachedMemoryCount = num;
			}
			memoryPreviewText = stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			memoryPreviewText = (TranslatorFormattedStringExtensions.Translate("RimTalk_Preview_Error", (ex.Message)));
		}
	}

	private string GetLayerTag(MemoryLayer layer)
	{
		return layer switch
		{
			MemoryLayer.Active => "[ABM]",
			MemoryLayer.Situational => "[SCM]",
			MemoryLayer.EventLog => "[ELS]",
			MemoryLayer.Archive => "[CLPA]",
			_ => "[???]",
		};
	}

	private string GetTypeTag(MemoryType type)
	{
		return type switch
		{
			MemoryType.Conversation => "\ud83d\udcac",
			MemoryType.Action => "⚡",
			_ => "\ud83d\udcdd",
		};
	}

	private void ShowHelpDialog()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		string text = (Translator.Translate("RimTalk_Preview_HelpContent"));
		Find.WindowStack.Add((Window)new Dialog_MessageBox((text), (Translator.Translate("RimTalk_Close")), (Action)null, (string)null, (Action)null, (string)null, false, (Action)null, (Action)null, (WindowLayer)1));
	}
}
