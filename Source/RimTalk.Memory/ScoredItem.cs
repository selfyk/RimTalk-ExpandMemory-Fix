namespace RimTalk.Memory;

public class ScoredItem<T> where T : class
{
	public T Item;

	public float Score;

	public ScoreBreakdown Breakdown;
}
