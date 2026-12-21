using System.Collections.Generic;

namespace RimTalk.Memory;

public class SceneAnalysisResult
{
	public SceneType PrimaryScene { get; set; }

	public Dictionary<SceneType, float> SceneScores { get; set; }

	public float Confidence { get; set; }

	public override string ToString()
	{
		return $"{SceneAnalyzer.GetSceneDisplayName(PrimaryScene)} (confidence: {Confidence:P0})";
	}
}
