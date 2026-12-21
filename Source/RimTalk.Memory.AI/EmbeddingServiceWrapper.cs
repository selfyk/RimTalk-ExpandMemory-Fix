using System.Threading.Tasks;

namespace RimTalk.Memory.AI;

public class EmbeddingServiceWrapper
{
	public float[] GetEmbedding(string text)
	{
		return EmbeddingService.GetEmbedding(text);
	}

	public async Task<float[]> GetEmbeddingAsync(string text)
	{
		return await EmbeddingService.GetEmbeddingAsync(text);
	}
}
