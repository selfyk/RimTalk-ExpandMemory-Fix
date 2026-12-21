namespace RimTalk.Memory;

public class DynamicWeights
{
	public float TimeDecay { get; set; }

	public float Importance { get; set; }

	public float KeywordMatch { get; set; }

	public float RelationshipBonus { get; set; }

	public int RecencyWindow { get; set; }

	public override string ToString()
	{
		return $"TimeDecay:{TimeDecay:F2} Importance:{Importance:F2} Keyword:{KeywordMatch:F2} " + $"Relationship:{RelationshipBonus:F2} Window:{RecencyWindow / 60000}days";
	}
}
