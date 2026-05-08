using OpenAI.Chat;

namespace EnterpriseAIDemo.Services;

public class OpenAIChatService
{
    private readonly string _apiKey;

    public OpenAIChatService(IConfiguration configuration)
    {
        _apiKey = configuration["OpenAI:ApiKey"];
    }

    public async Task<string> AskQuestion(
        string context,
        string question)
    {
        var client = new ChatClient(
            model: "gpt-4.1-mini",
            apiKey: _apiKey);

        string prompt = $@"
You are a banking AI assistant.

RULES:
- Only answer using provided context
- If answer not found, say 'I don't know'
- Never make up information

CONTEXT:
{context}

QUESTION:
{question}
";

        var result = await client.CompleteChatAsync(prompt);

        return result.Value.Content[0].Text;
    }
}