using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RimTalk.Memory;

public static class KeywordExtractionHelper
{
	public static PawnKeywordInfo ExtractPawnKeywords(List<string> keywords, Pawn pawn)
	{
		PawnKeywordInfo pawnKeywordInfo = new PawnKeywordInfo
		{
			PawnName = (((pawn != null) ? ((Entity)pawn).LabelShort : null) ?? "Unknown")
		};
		if (pawn == null || keywords == null)
		{
			return pawnKeywordInfo;
		}
		try
		{
			ExtractNameKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractAgeKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractGenderKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractRaceKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractIdentityKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractTraitKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractSkillKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractHealthKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractRelationshipKeywords(pawn, keywords, pawnKeywordInfo);
			ExtractBackstoryKeywords(pawn, keywords, pawnKeywordInfo);
			pawnKeywordInfo.TotalCount = pawnKeywordInfo.NameKeywords.Count + pawnKeywordInfo.AgeKeywords.Count + pawnKeywordInfo.GenderKeywords.Count + pawnKeywordInfo.RaceKeywords.Count + pawnKeywordInfo.TraitKeywords.Count + pawnKeywordInfo.SkillKeywords.Count + pawnKeywordInfo.SkillLevelKeywords.Count + pawnKeywordInfo.HealthKeywords.Count + pawnKeywordInfo.RelationshipKeywords.Count + pawnKeywordInfo.BackstoryKeywords.Count + pawnKeywordInfo.ChildhoodKeywords.Count;
		}
		catch (Exception ex)
		{
			Log.Error("[KeywordExtraction] Error extracting pawn keywords: " + ex.Message);
		}
		return pawnKeywordInfo;
	}

	private static void ExtractNameKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		Name name = pawn.Name;
		if (!string.IsNullOrEmpty((name != null) ? name.ToStringShort : null))
		{
			AddAndRecord(pawn.Name.ToStringShort, keywords, info.NameKeywords);
		}
	}

	private static void ExtractAgeKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		if (pawn.RaceProps != null && pawn.RaceProps.Humanlike)
		{
			float ageBiologicalYearsFloat = pawn.ageTracker.AgeBiologicalYearsFloat;
			if (ageBiologicalYearsFloat < 3f)
			{
				AddAndRecord("baby", keywords, info.AgeKeywords);
				AddAndRecord("infant", keywords, info.AgeKeywords);
			}
			else if (ageBiologicalYearsFloat < 13f)
			{
				AddAndRecord("child", keywords, info.AgeKeywords);
				AddAndRecord("kid", keywords, info.AgeKeywords);
			}
			else if (ageBiologicalYearsFloat < 18f)
			{
				AddAndRecord("teenager", keywords, info.AgeKeywords);
			}
			else
			{
				AddAndRecord("adult", keywords, info.AgeKeywords);
			}
		}
	}

	private static void ExtractGenderKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AddAndRecord(GenderUtility.GetLabel(pawn.gender, false), keywords, info.GenderKeywords);
	}

	private static void ExtractRaceKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		if (((Thing)pawn).def == null)
		{
			return;
		}
		AddAndRecord(((Def)((Thing)pawn).def).label, keywords, info.RaceKeywords);
		try
		{
			if (pawn.genes != null && pawn.genes.Xenotype != null)
			{
				string text = ((Def)pawn.genes.Xenotype).label ?? ((Def)pawn.genes.Xenotype).defName;
				if (!string.IsNullOrEmpty(text))
				{
					AddAndRecord(text, keywords, info.RaceKeywords);
				}
			}
		}
		catch
		{
		}
	}

	private static void ExtractIdentityKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		if (pawn.IsColonist)
		{
			AddAndRecord("colonist", keywords, info.IdentityKeywords);
		}
		else if (pawn.IsPrisoner)
		{
			AddAndRecord("prisoner", keywords, info.IdentityKeywords);
		}
		else if (pawn.IsSlaveOfColony)
		{
			AddAndRecord("slave", keywords, info.IdentityKeywords);
		}
		else if (pawn.HostFaction == Faction.OfPlayer)
		{
			AddAndRecord("guest", keywords, info.IdentityKeywords);
		}
		else if (((Thing)pawn).Faction != null && ((Thing)pawn).Faction != Faction.OfPlayer)
		{
			AddAndRecord(((Thing)pawn).Faction.Name, keywords, info.IdentityKeywords);
		}
	}

	private static void ExtractTraitKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		if (pawn.story?.traits == null)
		{
			return;
		}
		foreach (Trait allTrait in pawn.story.traits.allTraits)
		{
			if (allTrait != null && allTrait.def?.label != null)
			{
				AddAndRecord(((Def)allTrait.def).label, keywords, info.TraitKeywords);
			}
		}
	}

	private static void ExtractSkillKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		if (pawn.skills == null)
		{
			return;
		}
		foreach (SkillRecord skill in pawn.skills.skills)
		{
			if (skill.TotallyDisabled || skill.def.label == null)
			{
				continue;
			}
			int level = skill.Level;
			if (level >= 5)
			{
				AddAndRecord(((Def)skill.def).label, keywords, info.SkillKeywords);
				AddAndRecord(((Def)skill.def).label + level, keywords, info.SkillKeywords);
				if (level >= 15)
				{
					AddAndRecord(((Def)skill.def).label + " expert", keywords, info.SkillLevelKeywords);
				}
				else if (level >= 10)
				{
					AddAndRecord(((Def)skill.def).label + " adept", keywords, info.SkillLevelKeywords);
				}
			}
		}
	}

	private static void ExtractHealthKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		if (pawn.health != null)
		{
			if (GenCollection.Any<BodyPartRecord>(pawn.health.hediffSet.GetInjuredParts()))
			{
				AddAndRecord("injured", keywords, info.HealthKeywords);
			}
			else if (!pawn.health.HasHediffsNeedingTend(false))
			{
				AddAndRecord("healthy", keywords, info.HealthKeywords);
			}
		}
	}

	private static void ExtractRelationshipKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		if (pawn.relations == null)
		{
			return;
		}
		foreach (Pawn item in pawn.relations.RelatedPawns.Take(5))
		{
			Name name = item.Name;
			if (!string.IsNullOrEmpty((name != null) ? name.ToStringShort : null))
			{
				AddAndRecord(item.Name.ToStringShort, keywords, info.RelationshipKeywords);
			}
		}
	}

	private static void ExtractBackstoryKeywords(Pawn pawn, List<string> keywords, PawnKeywordInfo info)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Pawn_StoryTracker story = pawn.story;
		if (((story != null) ? story.Adulthood : null) != null)
		{
			string text = pawn.story.Adulthood.TitleFor(pawn.gender);
			if (!string.IsNullOrEmpty(text))
			{
				AddAndRecord(text, keywords, info.BackstoryKeywords);
			}
		}
		Pawn_StoryTracker story2 = pawn.story;
		if (((story2 != null) ? story2.Childhood : null) != null)
		{
			string text2 = pawn.story.Childhood.TitleFor(pawn.gender);
			if (!string.IsNullOrEmpty(text2))
			{
				AddAndRecord(text2, keywords, info.ChildhoodKeywords);
			}
		}
	}

	private static void AddAndRecord(string keyword, List<string> allKeywords, List<string> categoryKeywords)
	{
		if (!string.IsNullOrEmpty(keyword))
		{
			if (!allKeywords.Contains(keyword))
			{
				allKeywords.Add(keyword);
			}
			if (!categoryKeywords.Contains(keyword))
			{
				categoryKeywords.Add(keyword);
			}
		}
	}
}
