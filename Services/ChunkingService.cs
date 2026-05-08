using Microsoft.Extensions.Configuration;
using Npgsql;

namespace EnterpriseAIDemo.Services
{

    public class ChunkingService
    {
        private readonly IConfiguration _configuration;
        private readonly OpenAIEmbeddingService _embeddingService;
        public ChunkingService(
    IConfiguration configuration,
    OpenAIEmbeddingService embeddingService)
        {
            _configuration = configuration;
            _embeddingService = embeddingService;
        }

        public List<string> ChunkText(
            string text,
            int chunkSize = 500,
            int overlap = 100)
        {
            var chunks = new List<string>();

            for (int i = 0; i < text.Length; i += chunkSize - overlap)
            {
                int length = Math.Min(chunkSize, text.Length - i);

                chunks.Add(text.Substring(i, length));
            }

            return chunks;
        }



    }
}
