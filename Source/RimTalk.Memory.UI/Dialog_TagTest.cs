using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI;

public class Dialog_TagTest : Window
{
	private string testTag = "";

	private string testContext = "";

	private Pawn testPawn;

	private bool testResult;

	private string testMatchText = "";

	private bool testExecuted;

	private Vector2 scrollPosition = Vector2.zero;

	public override Vector2 InitialSize
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(650f, 600f);
		}
	}

	public Dialog_TagTest()
		: base((IWindowDrawing)null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		base.doCloseX = true;
		base.doCloseButton = false;
		base.closeOnClickedOutside = false;
		base.absorbInputAroundWindow = true;
		base.forcePause = false;
	}

	public override void DoWindowContents(Rect inRect)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(0f, num, inRect.width, 35f), Translator.Translate("RimTalk_Knowledge_TagTestTitle"));
		Text.Font = (GameFont)1;
		num += 40f;
		Widgets.Label(new Rect(0f, num, inRect.width, 22f), Translator.Translate("RimTalk_Knowledge_TagTestInputTag"));
		num += 22f;
		testTag = Widgets.TextField(new Rect(0f, num, inRect.width, 28f), testTag);
		num += 32f;
		Widgets.Label(new Rect(0f, num, inRect.width, 22f), Translator.Translate("RimTalk_Knowledge_TagTestInputContext"));
		num += 22f;
		testContext = Widgets.TextArea(new Rect(0f, num, inRect.width, 50f), testContext, false);
		num += 54f;
		Widgets.Label(new Rect(0f, num, inRect.width, 22f), Translator.Translate("RimTalk_Knowledge_TagTestSelectPawn"));
		num += 22f;
		string text = ((testPawn == null) ? ((object)Translator.Translate("RimTalk_Knowledge_TagTestNoPawn")/*cast due to constrained. prefix*/).ToString() : ((Entity)testPawn).LabelShort);
		if (Widgets.ButtonText(new Rect(0f, num, inRect.width, 28f), text, true, true, true, null))
		{
			ShowPawnSelectionMenu();
		}
		num += 32f;
		float num2 = (inRect.width - 10f) / 2f;
		if (Widgets.ButtonText(new Rect(0f, num, num2, 32f), "Test", true, true, true, null))
		{
			ExecuteTagTest();
		}
		if (Widgets.ButtonText(new Rect(num2 + 10f, num, num2, 32f), (Translator.Translate("RimTalk_Knowledge_TagTestClear")), true, true, true, null))
		{
			testTag = "";
			testContext = "";
			testPawn = null;
			testExecuted = false;
		}
		num += 40f;
		Widgets.DrawLineHorizontal(0f, num, inRect.width);
		num += 15f;
		float num3 = inRect.height - num;
		Rect rect = new Rect(0f, num, inRect.width, num3);
		if (testExecuted)
		{
			DrawResultArea(rect);
		}
		else
		{
			DrawEmptyResultArea(rect);
		}
	}

	private void DrawEmptyResultArea(Rect rect)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Text.Anchor = (TextAnchor)4;
		GUI.color = new Color(0.6f, 0.6f, 0.6f);
		Widgets.Label(rect, "Click the Test button to run the test");
		GUI.color = Color.white;
		Text.Anchor = (TextAnchor)0;
	}

	private void DrawResultArea(Rect rect)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		float y = rect.y;
		Text.Font = (GameFont)1;
		Widgets.Label(new Rect(rect.x, y, rect.width, 25f), Translator.Translate("RimTalk_Knowledge_TagTestResult"));
		y += 25f;
		Text.Font = (GameFont)2;
		if (testResult)
		{
			GUI.color = new Color(0.3f, 0.9f, 0.3f);
			Widgets.Label(new Rect(rect.x, y, rect.width, 30f), Translator.Translate("RimTalk_Knowledge_TagTestMatched"));
		}
		else
		{
			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			Widgets.Label(new Rect(rect.x, y, rect.width, 30f), Translator.Translate("RimTalk_Knowledge_TagTestNotMatched"));
		}
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		y += 35f;
		Widgets.Label(new Rect(rect.x, y, rect.width, 25f), Translator.Translate("RimTalk_Knowledge_TagTestMatchText"));
		y += 25f;
		float num = rect.yMax - y;
		Rect val = new Rect(rect.x, y, rect.width, num);
		Text.Font = (GameFont)0;
		float num2 = Text.CalcHeight(testMatchText, rect.width - 20f);
		Text.Font = (GameFont)1;
		Rect val2 = new Rect(0f, 0f, rect.width - 16f, Mathf.Max(num2 + 20f, num));
		Widgets.BeginScrollView(val, ref scrollPosition, val2, true);
		Rect val3 = new Rect(5f, 5f, val2.width - 10f, num2 + 10f);
		Widgets.DrawBoxSolid(val3, new Color(0.1f, 0.1f, 0.1f, 0.8f));
		Rect val4 = GenUI.ContractedBy(val3, 5f);
		Text.Font = (GameFont)0;
		GUI.color = new Color(0.9f, 0.9f, 0.9f);
		Widgets.Label(val4, testMatchText);
		GUI.color = Color.white;
		Text.Font = (GameFont)1;
		Widgets.EndScrollView();
	}

	private void ShowPawnSelectionMenu()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		list.Add(new FloatMenuOption((Translator.Translate("RimTalk_Knowledge_TagTestNoPawn")), (Action)(() =>
		{
			testPawn = null;
		}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		if (Find.CurrentMap != null)
		{
			foreach (Pawn item in from p in Find.CurrentMap.mapPawns.AllPawns
								  where p.RaceProps.Humanlike
								  orderby ((Thing)p).Faction != Faction.OfPlayer, ((Entity)p).LabelShort
								  select p)
			{
				string text = ((Entity)item).LabelShort ?? "";
				if (((Thing)item).Faction != null)
				{
					text = text + " (" + ((Thing)item).Faction.Name + ")";
				}
				Pawn localPawn = item;
				list.Add(new FloatMenuOption(text, (Action)(() =>
				{
					testPawn = localPawn;
				}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
			}
		}
		Find.WindowStack.Add((Window)new FloatMenu(list));
	}

	private void ExecuteTagTest()
	{
		if (string.IsNullOrWhiteSpace(testTag))
		{
			Messages.Message("Enter a tag first", MessageTypeDefOf.RejectInput, false);
			return;
		}
		CommonKnowledgeEntry entry = new CommonKnowledgeEntry(testTag, "test content")
		{
			matchMode = KeywordMatchMode.Any
		};
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(testContext);
		if (testPawn != null)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(BuildPawnInfoText(testPawn));
		}
		testMatchText = stringBuilder.ToString();
		testResult = TestTagMatch(testMatchText, entry);
		testExecuted = true;
		Log.Message("[Tag test] Tag: " + testTag);
		Log.Message("[Tag test] Dialogue: " + testContext);
		Log.Message("[Tag test] Pawn: " + ((testPawn != null) ? ((Entity)testPawn).LabelShort : "none"));
		Log.Message("[Tag test] Text it was matched against: " + testMatchText);
		Log.Message("[Tag test] Result: " + (testResult ? "matched" : "no match"));
	}

	private string BuildPawnInfoText(Pawn pawn)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		if (pawn == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			Name name = pawn.Name;
			if (!string.IsNullOrEmpty((name != null) ? name.ToStringShort : null))
			{
				stringBuilder.Append(pawn.Name.ToStringShort);
				stringBuilder.Append(" ");
			}
			if (pawn.RaceProps != null && pawn.RaceProps.Humanlike)
			{
				float ageBiologicalYearsFloat = pawn.ageTracker.AgeBiologicalYearsFloat;
				if (ageBiologicalYearsFloat < 3f)
				{
					stringBuilder.Append("baby infant ");
				}
				else if (ageBiologicalYearsFloat < 13f)
				{
					stringBuilder.Append("child kid ");
				}
				else if (ageBiologicalYearsFloat < 18f)
				{
					stringBuilder.Append("teenager ");
				}
				else
				{
					stringBuilder.Append("adult ");
				}
			}
			stringBuilder.Append(GenderUtility.GetLabel(pawn.gender, false));
			stringBuilder.Append(" ");
			if (((Thing)pawn).def != null)
			{
				stringBuilder.Append(((Def)((Thing)pawn).def).label);
				stringBuilder.Append(" ");
				try
				{
					if (pawn.genes != null && pawn.genes.Xenotype != null)
					{
						string value = ((Def)pawn.genes.Xenotype).label ?? ((Def)pawn.genes.Xenotype).defName;
						if (!string.IsNullOrEmpty(value))
						{
							stringBuilder.Append(value);
							stringBuilder.Append(" ");
						}
					}
				}
				catch
				{
				}
			}
			if (pawn.IsColonist)
			{
				stringBuilder.Append("colonist ");
			}
			else if (pawn.IsPrisoner)
			{
				stringBuilder.Append("prisoner ");
			}
			else if (pawn.IsSlaveOfColony)
			{
				stringBuilder.Append("slave ");
			}
			else if (pawn.HostFaction == Faction.OfPlayer)
			{
				stringBuilder.Append("guest visitor ");
			}
			else if (((Thing)pawn).Faction != null && ((Thing)pawn).Faction != Faction.OfPlayer)
			{
				stringBuilder.Append(((Thing)pawn).Faction.Name);
				stringBuilder.Append(" ");
			}
			if (pawn.story?.traits != null)
			{
				foreach (Trait allTrait in pawn.story.traits.allTraits)
				{
					if (allTrait != null && allTrait.def?.label != null)
					{
						stringBuilder.Append((allTrait.def).label);
						stringBuilder.Append(" ");
					}
				}
			}
			if (pawn.skills != null)
			{
				foreach (SkillRecord skill in pawn.skills.skills)
				{
					if (skill.TotallyDisabled || (skill.def?.label == null))
					{
						continue;
					}
					int level = skill.Level;
					if (level >= 5)
					{
						stringBuilder.Append(((Def)skill.def).label);
						stringBuilder.Append(level);
						stringBuilder.Append(" ");
						if (level >= 15)
						{
							stringBuilder.Append(((Def)skill.def).label);
							stringBuilder.Append(" expert ");
						}
						else if (level >= 10)
						{
							stringBuilder.Append(((Def)skill.def).label);
							stringBuilder.Append(" adept ");
						}
					}
				}
			}
			if (pawn.health != null)
			{
				if (GenCollection.Any<BodyPartRecord>(pawn.health.hediffSet.GetInjuredParts()))
				{
					stringBuilder.Append("injured ");
				}
				else if (!pawn.health.HasHediffsNeedingTend(false))
				{
					stringBuilder.Append("healthy ");
				}
			}
			if (pawn.relations != null)
			{
				foreach (Pawn item in pawn.relations.RelatedPawns.Take(5))
				{
					Name name2 = item.Name;
					if (!string.IsNullOrEmpty((name2 != null) ? name2.ToStringShort : null))
					{
						stringBuilder.Append(item.Name.ToStringShort);
						stringBuilder.Append(" ");
					}
				}
			}
			Pawn_StoryTracker story = pawn.story;
			if (((story != null) ? story.Adulthood : null) != null)
			{
				string value2 = pawn.story.Adulthood.TitleFor(pawn.gender);
				if (!string.IsNullOrEmpty(value2))
				{
					stringBuilder.Append(value2);
					stringBuilder.Append(" ");
				}
			}
			Pawn_StoryTracker story2 = pawn.story;
			if (((story2 != null) ? story2.Childhood : null) != null)
			{
				string value3 = pawn.story.Childhood.TitleFor(pawn.gender);
				if (!string.IsNullOrEmpty(value3))
				{
					stringBuilder.Append(value3);
					stringBuilder.Append(" ");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[Tag test] Error while building the pawn info: " + ex.Message);
		}
		return stringBuilder.ToString().Trim();
	}

	private bool TestTagMatch(string text, CommonKnowledgeEntry entry)
	{
		List<string> tags = entry.GetTags();
		if (tags == null || tags.Count == 0)
		{
			return false;
		}
		switch (entry.matchMode)
		{
			case KeywordMatchMode.Any:
				foreach (string item in tags)
				{
					if (!string.IsNullOrWhiteSpace(item) && text.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
				return false;
			case KeywordMatchMode.All:
				foreach (string item2 in tags)
				{
					if (!string.IsNullOrWhiteSpace(item2) && text.IndexOf(item2, StringComparison.OrdinalIgnoreCase) < 0)
					{
						return false;
					}
				}
				return true;
			default:
				return false;
		}
	}
}
