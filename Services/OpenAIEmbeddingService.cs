using OpenAI;
using OpenAI.Embeddings;

namespace EnterpriseAIDemo.Services;

public class OpenAIEmbeddingService
{
    private readonly string _apiKey;

    public OpenAIEmbeddingService(IConfiguration configuration)
    {
        _apiKey = configuration["OpenAI:ApiKey"];
    }

    public async Task<float[]> GenerateEmbedding(string text)
    {
        var client = new EmbeddingClient(
            model: "text-embedding-3-small",
            apiKey: _apiKey);

        var result = await client.GenerateEmbeddingAsync(text);

        return result.Value.ToFloats().ToArray();
    }
}