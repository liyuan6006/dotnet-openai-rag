using LangChain.Splitters.Text;

namespace EnterpriseAIDemo.Services;

public class LangChainChunkingService
{
    public List<string> ChunkText(string text)
    {
        var splitter =
            new RecursiveCharacterTextSplitter(
                chunkSize: 500,
                chunkOverlap: 100);

        return splitter.SplitText(text).ToList();
    }
}
