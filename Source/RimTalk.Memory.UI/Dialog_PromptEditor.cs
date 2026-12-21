using System;
using RimTalk.MemoryPatch;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class Dialog_PromptEditor : Window
{
	private RimTalkMemoryPatchSettings settings;

	private string editDailySummary;

	private string editDeepArchive;

	private int editMaxTokens;

	private const string DEFAULT_DAILY_SUMMARY = "Memory summary for the colonist {0}.\n\nTheir memories, oldest first:\n{1}\n\nSum these up as one short note in plain English, past tense.\nKeep who, where and what happened, and anything that hurt, angered or pleased them; keep names as they are.\nMerge repeated chores into one mention and say how often.\nNo more than 45 words.\nReply with the note only: no heading, no list, no quotes.";

	private const string DEFAULT_DEEP_ARCHIVE = "Long-term memory archive for the colonist {0}.\n\nTheir day summaries, oldest first:\n{1}\n\nBoil these down into one short note in plain English, past tense.\nKeep what defines this person and the milestones: deaths, fights, bonds, grudges, big changes.\nMerge similar days and bring out the long trend.\nNo more than 35 words.\nReply with the note only: no heading, no list, no quotes.";

	private Vector2 scrollPosition = Vector2.zero;

	public override Vector2 InitialSize
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(800f, 650f);
		}
	}

	public Dialog_PromptEditor()
		: base((IWindowDrawing)null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		settings = RimTalkMemoryPatchMod.Settings;
		base.doCloseX = true;
		base.doCloseButton = false;
		base.absorbInputAroundWindow = true;
		base.closeOnClickedOutside = false;
		editDailySummary = (string.IsNullOrEmpty(settings.SummarizePrompt) ? "Memory summary for the colonist {0}.\n\nTheir memories, oldest first:\n{1}\n\nSum these up as one short note in plain English, past tense.\nKeep who, where and what happened, and anything that hurt, angered or pleased them; keep names as they are.\nMerge repeated chores into one mention and say how often.\nNo more than 45 words.\nReply with the note only: no heading, no list, no quotes." : settings.SummarizePrompt);
		editDeepArchive = (string.IsNullOrEmpty(settings.ArchivePrompt) ? "Long-term memory archive for the colonist {0}.\n\nTheir day summaries, oldest first:\n{1}\n\nBoil these down into one short note in plain English, past tense.\nKeep what defines this person and the milestones: deaths, fights, bonds, grudges, big changes.\nMerge similar days and bring out the long trend.\nNo more than 35 words.\nReply with the note only: no heading, no list, no quotes." : settings.ArchivePrompt);
		editMaxTokens = settings.SummaryMaxTokens;
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(0f, 0f, inRect.width, 35f), Translator.Translate("RimTalk_PromptEditor_Title"));
		Text.Font = (GameFont)1;
		GUI.color = Color.gray;
		Widgets.Label(new Rect(0f, 35f, inRect.width, 20f), Translator.Translate("RimTalk_PromptEditor_Desc"));
		GUI.color = Color.white;
		float num = 60f;
		float num2 = inRect.height - num - 50f;
		Rect rect = new Rect(0f, num, inRect.width, num2);
		DrawContent(rect);
		float num3 = inRect.height - 40f;
		float num4 = 120f;
		float num5 = 10f;
		if (Widgets.ButtonText(new Rect(0f, num3, num4, 35f), (Translator.Translate("RimTalk_PromptEditor_ResetDefault")), true, true, true, null))
		{
			Find.WindowStack.Add((Window)(object)Dialog_MessageBox.CreateConfirmation(Translator.Translate("RimTalk_PromptEditor_ResetConfirm"), (Action)(() =>
			{
				editDailySummary = "Memory summary for the colonist {0}.\n\nTheir memories, oldest first:\n{1}\n\nSum these up as one short note in plain English, past tense.\nKeep who, where and what happened, and anything that hurt, angered or pleased them; keep names as they are.\nMerge repeated chores into one mention and say how often.\nNo more than 45 words.\nReply with the note only: no heading, no list, no quotes.";
				editDeepArchive = "Long-term memory archive for the colonist {0}.\n\nTheir day summaries, oldest first:\n{1}\n\nBoil these down into one short note in plain English, past tense.\nKeep what defines this person and the milestones: deaths, fights, bonds, grudges, big changes.\nMerge similar days and bring out the long trend.\nNo more than 35 words.\nReply with the note only: no heading, no list, no quotes.";
				editMaxTokens = 200;
			}), false, (string)null, (WindowLayer)1));
		}
		float num6 = inRect.width - num4;
		if (Widgets.ButtonText(new Rect(num6, num3, num4, 35f), (Translator.Translate("RimTalk_Save")), true, true, true, null))
		{
			SaveAndClose();
		}
		num6 -= num4 + num5;
		if (Widgets.ButtonText(new Rect(num6, num3, num4, 35f), (Translator.Translate("RimTalk_Cancel")), true, true, true, null))
		{
			((Window)this).Close(true);
		}
	}

	private void DrawContent(Rect rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		Listing_Standard val = new Listing_Standard();
		Rect val2 = new Rect(0f, 0f, rect.width - 20f, 900f);
		Widgets.BeginScrollView(rect, ref scrollPosition, val2, true);
		((Listing)val).Begin(val2);
		Text.Font = (GameFont)1;
		GUI.color = new Color(0.8f, 0.9f, 1f);
		val.Label(Translator.Translate("RimTalk_PromptEditor_DailySummary"), -1f, (string)null);
		GUI.color = Color.white;
		GUI.color = Color.gray;
		val.Label(Translator.Translate("RimTalk_PromptEditor_DailySummaryDesc"), -1f, (string)null);
		val.Label(Translator.Translate("RimTalk_PromptEditor_Placeholders"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)val).Gap(4f);
		Rect rect2 = ((Listing)val).GetRect(180f, 1f);
		editDailySummary = Widgets.TextArea(rect2, editDailySummary, false);
		((Listing)val).Gap(15f);
		((Listing)val).GapLine(12f);
		((Listing)val).Gap(10f);
		GUI.color = new Color(0.8f, 0.9f, 1f);
		val.Label(Translator.Translate("RimTalk_PromptEditor_DeepArchive"), -1f, (string)null);
		GUI.color = Color.white;
		GUI.color = Color.gray;
		val.Label(Translator.Translate("RimTalk_PromptEditor_DeepArchiveDesc"), -1f, (string)null);
		val.Label(Translator.Translate("RimTalk_PromptEditor_Placeholders"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)val).Gap(4f);
		Rect rect3 = ((Listing)val).GetRect(180f, 1f);
		editDeepArchive = Widgets.TextArea(rect3, editDeepArchive, false);
		((Listing)val).Gap(15f);
		((Listing)val).GapLine(12f);
		((Listing)val).Gap(10f);
		GUI.color = new Color(0.8f, 0.9f, 1f);
		val.Label(Translator.Translate("RimTalk_PromptEditor_MaxTokens"), -1f, (string)null);
		GUI.color = Color.white;
		GUI.color = Color.gray;
		val.Label(Translator.Translate("RimTalk_PromptEditor_MaxTokensDesc"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)val).Gap(4f);
		val.Label(TranslatorFormattedStringExtensions.Translate("RimTalk_PromptEditor_MaxTokensLabel", (editMaxTokens)), -1f, (string)null);
		editMaxTokens = (int)val.Slider((float)editMaxTokens, 100f, 8000f);
		((Listing)val).Gap(10f);
		GUI.color = new Color(1f, 0.9f, 0.6f);
		val.Label(Translator.Translate("RimTalk_PromptEditor_Tips"), -1f, (string)null);
		GUI.color = Color.gray;
		val.Label(Translator.Translate("RimTalk_PromptEditor_Tip1"), -1f, (string)null);
		val.Label(Translator.Translate("RimTalk_PromptEditor_Tip2"), -1f, (string)null);
		val.Label(Translator.Translate("RimTalk_PromptEditor_Tip3"), -1f, (string)null);
		GUI.color = Color.white;
		((Listing)val).End();
		Widgets.EndScrollView();
	}

	private void SaveAndClose()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		settings.SummarizePrompt = ((editDailySummary == "Memory summary for the colonist {0}.\n\nTheir memories, oldest first:\n{1}\n\nSum these up as one short note in plain English, past tense.\nKeep who, where and what happened, and anything that hurt, angered or pleased them; keep names as they are.\nMerge repeated chores into one mention and say how often.\nNo more than 45 words.\nReply with the note only: no heading, no list, no quotes.") ? "" : editDailySummary);
		settings.ArchivePrompt = ((editDeepArchive == "Long-term memory archive for the colonist {0}.\n\nTheir day summaries, oldest first:\n{1}\n\nBoil these down into one short note in plain English, past tense.\nKeep what defines this person and the milestones: deaths, fights, bonds, grudges, big changes.\nMerge similar days and bring out the long trend.\nNo more than 35 words.\nReply with the note only: no heading, no list, no quotes.") ? "" : editDeepArchive);
		settings.SummaryMaxTokens = editMaxTokens;
		((ModSettings)settings).Write();
		Messages.Message((Translator.Translate("RimTalk_PromptEditor_Saved")), MessageTypeDefOf.PositiveEvent, false);
		((Window)this).Close(true);
	}
}
