namespace EnterpriseAIDemo.Services
{
    public class PipelineService
    {
        //private readonly ChunkingService _chunkingService;
        private readonly LangChainChunkingService _chunkingService;
        private readonly DocumentService _documentService;

        public PipelineService(
            //ChunkingService chunkingService,
            LangChainChunkingService chunkingService,
            DocumentService documentService)
        {
            _chunkingService = chunkingService;
            _documentService = documentService;
        }

        public async Task ProcessDocument(
            string documentName,
            string content)
        {
            var chunks = _chunkingService.ChunkText(content);

            int index = 0;

            foreach (var chunk in chunks)
            {
                await _documentService.InsertChunk(
                    documentName,
                    index,
                    chunk);

                index++;
                Console.WriteLine("==== CHUNK ====");
                Console.WriteLine(chunk);
            }
        }
    }
}
