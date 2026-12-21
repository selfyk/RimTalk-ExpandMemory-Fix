using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class Dialog_EditMemory : Window
{
	private MemoryEntry memory;

	private FourLayerMemoryComp memoryComp;

	private string editedContent;

	private string editedNotes;

	private Vector2 scrollPosition;

	private Vector2 contentScrollPosition;

	private List<string> availableTags;

	private string newTagInput = "";

	public override Vector2 InitialSize
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(600f, 650f);
		}
	}

	public Dialog_EditMemory(MemoryEntry memory, FourLayerMemoryComp comp)
		: base((IWindowDrawing)null)
	{
		this.memory = memory;
		memoryComp = comp;
		editedContent = memory.Content;
		editedNotes = memory.Notes ?? "";
		availableTags = new List<string>
		{
			"happy", "sad", "angry", "anxious", "calm", "combat", "raid", "injured", "death", "task done",
			"small talk", "deep talk", "argument", "friendly", "hostile", "cooking", "building", "growing", "mining", "research",
			"medical", "important", "urgent"
		};
		base.doCloseButton = false;
		base.doCloseX = true;
		base.forcePause = true;
		base.absorbInputAroundWindow = true;
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(0f, 0f, inRect.width, 35f), "Edit memory");
		Text.Font = (GameFont)1;
		float num = 45f;
		Rect val = new Rect(0f, num, inRect.width, 60f);
		GUI.color = Color.gray;
		Widgets.Label(new Rect(val.x, val.y, val.width, 25f), "Type: " + memory.TypeName + "  |  Layer: " + memory.LayerName + "  |  When: " + memory.AgeString);
		Widgets.Label(new Rect(val.x, val.y + 25f, val.width, 25f), $"Importance: {memory.Importance:F2}  |  Activity: {memory.Activity:F2}");
		GUI.color = Color.white;
		num += 65f;
		Widgets.Label(new Rect(0f, num, inRect.width, 25f), "Content:");
		num += 25f;
		Rect val2 = new Rect(0f, num, inRect.width, 150f);
		float num2 = Mathf.Max(val2.height, Text.CalcHeight(editedContent, val2.width - 20f) + 10f);
		Rect val3 = new Rect(0f, 0f, val2.width - 20f, num2);
		Widgets.BeginScrollView(val2, ref contentScrollPosition, val3, true);
		editedContent = Widgets.TextArea(val3, editedContent, false);
		Widgets.EndScrollView();
		num += 155f;
		Widgets.Label(new Rect(0f, num, inRect.width, 25f), "Notes:");
		num += 25f;
		Rect val4 = new Rect(0f, num, inRect.width, 60f);
		editedNotes = Widgets.TextArea(val4, editedNotes, false);
		num += 65f;
		Widgets.Label(new Rect(0f, num, inRect.width, 25f), "Tags:");
		num += 25f;
		DrawTagsSection(new Rect(0f, num, inRect.width, 100f));
		num += 105f;
		Rect val5 = new Rect(0f, num, inRect.width, 30f);
		bool isPinned = memory.IsPinned;
		Widgets.CheckboxLabeled(val5, "Pin this memory (it is never deleted and never fades)", ref memory.IsPinned, false, (Texture2D)null, (Texture2D)null, false, false);
		if (memory.IsPinned != isPinned && memory.IsPinned)
		{
			memory.AddTag("important");
		}
		num += 35f;
		float num3 = 120f;
		float num4 = inRect.height - 40f;
		if (Widgets.ButtonText(new Rect(inRect.width - num3 * 2f - 10f, num4, num3, 35f), "Save", true, true, true, null))
		{
			SaveChanges();
			((Window)this).Close(true);
		}
		if (Widgets.ButtonText(new Rect(inRect.width - num3, num4, num3, 35f), "Cancel", true, true, true, null))
		{
			((Window)this).Close(true);
		}
	}

	private void DrawTagsSection(Rect rect)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(0f, 0f, rect.width - 20f, (float)availableTags.Count * 25f + 40f);
		Widgets.BeginScrollView(rect, ref scrollPosition, val, true);
		float num = 0f;
		if (memory.tags != null && GenCollection.Any<string>(memory.tags))
		{
			foreach (string item in memory.tags.ToList())
			{
				Rect val2 = new Rect(0f, num, val.width, 22f);
				Widgets.Label(new Rect(val2.x + 5f, val2.y, val2.width - 70f, val2.height), "✓ " + item);
				if (Widgets.ButtonText(new Rect(val2.xMax - 60f, val2.y, 55f, 22f), "Remove", true, true, true, null))
				{
					memory.RemoveTag(item);
				}
				num += 25f;
			}
			num += 5f;
			Widgets.DrawLineHorizontal(0f, num, val.width);
			num += 10f;
		}
		foreach (string availableTag in availableTags)
		{
			if (memory.tags == null || !memory.tags.Contains(availableTag))
			{
				Rect val3 = new Rect(0f, num, val.width, 22f);
				Rect val4 = new Rect(val3.x + 5f, val3.y, val3.width - 70f, val3.height);
				GUI.color = Color.gray;
				Widgets.Label(val4, availableTag);
				GUI.color = Color.white;
				if (Widgets.ButtonText(new Rect(val3.xMax - 60f, val3.y, 55f, 22f), "Add", true, true, true, null))
				{
					memory.AddTag(availableTag);
				}
				num += 25f;
			}
		}
		num += 5f;
		Widgets.DrawLineHorizontal(0f, num, val.width);
		num += 10f;
		Widgets.Label(new Rect(0f, num, val.width, 22f), "Your own tag:");
		num += 25f;
		Rect val5 = new Rect(0f, num, val.width - 70f, 22f);
		newTagInput = Widgets.TextField(val5, newTagInput);
		if (Widgets.ButtonText(new Rect(val.width - 60f, num, 55f, 22f), "Add", true, true, true, null) && !string.IsNullOrWhiteSpace(newTagInput))
		{
			memory.AddTag(newTagInput.Trim());
			newTagInput = "";
		}
		Widgets.EndScrollView();
	}

	private void SaveChanges()
	{
		EditMemory(memory, editedContent, editedNotes);
		if (!memory.tags.Contains("user edited"))
		{
			memory.AddTag("user edited");
		}
		Messages.Message("Memory updated", MessageTypeDefOf.TaskCompletion, true);
	}

	private void EditMemory(MemoryEntry memory, string newContent, string notes = null)
	{
		if (memory != null)
		{
			memory.Content = newContent;
			memory.IsUserEdited = true;
			if (notes != null)
			{
				memory.Notes = notes;
			}
		}
	}
}
