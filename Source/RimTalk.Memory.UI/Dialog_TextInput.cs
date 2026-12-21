using System;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class Dialog_TextInput : Window
{
	private string title;

	private string description;

	private string text;

	private Action<string> onAccept;

	private Action onCancel;

	private bool multiline;

	private Vector2 scrollPos = Vector2.zero;

	public override Vector2 InitialSize
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(600f, multiline ? 500f : 250f);
		}
	}

	public Dialog_TextInput(string title, string description, string initialText, Action<string> onAccept, Action onCancel = null, bool multiline = false)
		: base((IWindowDrawing)null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		this.title = title;
		this.description = description;
		text = initialText ?? "";
		this.onAccept = onAccept;
		this.onCancel = onCancel;
		this.multiline = multiline;
		base.doCloseX = true;
		base.closeOnClickedOutside = false;
		base.absorbInputAroundWindow = true;
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(0f, 0f, inRect.width, 35f), title);
		Text.Font = (GameFont)1;
		float num = 40f;
		if (!string.IsNullOrEmpty(description))
		{
			float num2 = Text.CalcHeight(description, inRect.width);
			Widgets.Label(new Rect(0f, num, inRect.width, num2), description);
			num += num2 + 10f;
		}
		Rect val = new Rect(0f, num, inRect.width, inRect.height - num - 50f);
		if (multiline)
		{
			Rect val2 = new Rect(0f, 0f, val.width - 16f, Mathf.Max(Text.CalcHeight(text, val.width - 16f), val.height));
			Widgets.BeginScrollView(val, ref scrollPos, val2, true);
			text = Widgets.TextArea(val2, text, false);
			Widgets.EndScrollView();
		}
		else
		{
			text = Widgets.TextField(val, text);
		}
		Rect val3 = new Rect(inRect.width - 220f, inRect.height - 40f, 100f, 35f);
		if (Widgets.ButtonText(val3, (Translator.Translate("RimTalk_Knowledge_Save")), true, true, true, null))
		{
			onAccept?.Invoke(text);
			((Window)this).Close(true);
		}
		val3.x += 110f;
		if (Widgets.ButtonText(val3, (Translator.Translate("RimTalk_Knowledge_Cancel")), true, true, true, null))
		{
			onCancel?.Invoke();
			((Window)this).Close(true);
		}
	}
}
