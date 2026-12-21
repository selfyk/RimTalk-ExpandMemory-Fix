using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class Dialog_CreateMemory : Window
{
	private readonly Pawn pawn;

	private readonly FourLayerMemoryComp memoryComp;

	private readonly MemoryLayer targetLayer;

	private readonly MemoryType memoryType;

	private string contentText = "";

	private string notesText = "";

	private string tagsText = "";

	private float importance = 0.7f;

	private bool isPinned;

	private Vector2 scrollPosition = Vector2.zero;

	public override Vector2 InitialSize
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(600f, 450f);
		}
	}

	public Dialog_CreateMemory(Pawn pawn, FourLayerMemoryComp memoryComp, MemoryLayer targetLayer, MemoryType memoryType)
		: base((IWindowDrawing)null)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		this.pawn = pawn;
		this.memoryComp = memoryComp;
		this.targetLayer = targetLayer;
		this.memoryType = memoryType;
		base.doCloseButton = false;
		base.doCloseX = true;
		base.forcePause = true;
		base.absorbInputAroundWindow = true;
		base.closeOnClickedOutside = false;
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		Text.Font = (GameFont)2;
		string layerDisplayName = GetLayerDisplayName(targetLayer);
		string typeDisplayName = GetTypeDisplayName(memoryType);
		Widgets.Label(new Rect(0f, num, inRect.width, 35f), TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_AddToLayer", (typeDisplayName), (layerDisplayName), (((Entity)pawn).LabelShort)));
		Text.Font = (GameFont)1;
		num += 40f;
		Widgets.DrawLineHorizontal(0f, num, inRect.width);
		num += 10f;
		Widgets.Label(new Rect(0f, num, inRect.width, 24f), Translator.Translate("RimTalk_Memory_Content"));
		num += 26f;
		Rect val = new Rect(0f, num, inRect.width, 100f);
		contentText = GUI.TextArea(val, contentText);
		num += 105f;
		Widgets.Label(new Rect(0f, num, inRect.width, 24f), Translator.Translate("RimTalk_Memory_TagsOptional"));
		num += 26f;
		Rect val2 = new Rect(0f, num, inRect.width, 30f);
		tagsText = Widgets.TextField(val2, tagsText);
		num += 35f;
		Widgets.Label(new Rect(0f, num, inRect.width, 24f), Translator.Translate("RimTalk_Memory_NotesOptional"));
		num += 26f;
		Rect val3 = new Rect(0f, num, inRect.width, 30f);
		notesText = Widgets.TextField(val3, notesText);
		num += 35f;
		Widgets.Label(new Rect(0f, num, inRect.width, 24f), TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_ImportanceLabel", (importance.ToString("F2"))));
		num += 26f;
		Rect val4 = new Rect(0f, num, inRect.width, 25f);
		importance = Widgets.HorizontalSlider(val4, importance, 0.1f, 1f, true, (string)null, (string)null, (string)null, -1f);
		num += 30f;
		Widgets.CheckboxLabeled(new Rect(0f, num, inRect.width, 30f), (Translator.Translate("RimTalk_Memory_PinMemory")), ref isPinned, false, (Texture2D)null, (Texture2D)null, false, false);
		num += 35f;
		Widgets.DrawLineHorizontal(0f, num, inRect.width);
		num += 10f;
		float num2 = (inRect.width - 10f) / 2f;
		float num3 = inRect.height - 40f;
		if (Widgets.ButtonText(new Rect(0f, num3, num2, 35f), (Translator.Translate("RimTalk_Knowledge_Save")), true, true, true, null))
		{
			if (string.IsNullOrWhiteSpace(contentText))
			{
				Messages.Message((Translator.Translate("RimTalk_Memory_ContentRequired")), MessageTypeDefOf.RejectInput, true);
			}
			else
			{
				SaveMemory();
				((Window)this).Close(true);
			}
		}
		if (Widgets.ButtonText(new Rect(num2 + 10f, num3, num2, 35f), (Translator.Translate("RimTalk_Knowledge_Cancel")), true, true, true, null))
		{
			((Window)this).Close(true);
		}
	}

	private void SaveMemory()
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		if (memoryComp == null)
		{
			return;
		}
		MemoryEntry memoryEntry = new MemoryEntry(contentText.Trim(), memoryType, targetLayer, importance);
		if (!string.IsNullOrWhiteSpace(tagsText))
		{
			string[] array = tagsText.Split(',', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					memoryEntry.AddTag(text);
				}
			}
		}
		if (!string.IsNullOrWhiteSpace(notesText))
		{
			memoryEntry.Notes = notesText.Trim();
		}
		memoryEntry.IsPinned = isPinned;
		memoryEntry.AddTag("added by hand");
		switch (targetLayer)
		{
			case MemoryLayer.Active:
				memoryComp.ActiveMemories.Insert(0, memoryEntry);
				Messages.Message("Added to " + ((Entity)pawn).LabelShort + "'s fresh memories (ABM)", MessageTypeDefOf.TaskCompletion, true);
				break;
			case MemoryLayer.Situational:
				memoryComp.SituationalMemories.Insert(0, memoryEntry);
				Messages.Message("Added to " + ((Entity)pawn).LabelShort + "'s recent memories (SCM)", MessageTypeDefOf.TaskCompletion, true);
				break;
			case MemoryLayer.EventLog:
				memoryComp.EventLogMemories.Insert(0, memoryEntry);
				Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_AddedToELS", (((Entity)pawn).LabelShort))), MessageTypeDefOf.TaskCompletion, true);
				break;
			case MemoryLayer.Archive:
				memoryComp.ArchiveMemories.Insert(0, memoryEntry);
				Messages.Message((TranslatorFormattedStringExtensions.Translate("RimTalk_Memory_AddedToCLPA", (((Entity)pawn).LabelShort))), MessageTypeDefOf.TaskCompletion, true);
				break;
			default:
				Log.Warning($"[RimTalk Memory] Adding a memory by hand to the {targetLayer} layer is not supported");
				break;
		}
	}

	private string GetLayerDisplayName(MemoryLayer layer)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		return layer switch
		{
			MemoryLayer.Active => "Fresh (ABM)",
			MemoryLayer.Situational => "Recent (SCM)",
			MemoryLayer.EventLog => (Translator.Translate("RimTalk_Layer_ELS")),
			MemoryLayer.Archive => (Translator.Translate("RimTalk_Layer_CLPA")),
			_ => layer.ToString(),
		};
	}

	private string GetTypeDisplayName(MemoryType type)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return type switch
		{
			MemoryType.Action => (Translator.Translate("RimTalk_Type_Action")),
			MemoryType.Conversation => (Translator.Translate("RimTalk_Type_Conversation")),
			_ => type.ToString(),
		};
	}
}
