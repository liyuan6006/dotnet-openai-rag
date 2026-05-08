using OpenAI.Chat;

namespace EnterpriseAIDemo.Services;

public class OpenAIService
{
    private readonly IConfiguration _configuration;

    public OpenAIService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> AskQuestion(string question, string context)
    {
        string apiKey = _configuration["OpenAI:ApiKey"];

        ChatClient client = new(model: "gpt-4.1-mini", apiKey: apiKey);

        string prompt = $@"
You are a banking AI assistant.

RULES:
- Only answer using provided context
- If answer not found, say 'I don't know'
- Never make up policies

CONTEXT:
{context}

QUESTION:
{question}
";

        var result = await client.CompleteChatAsync(prompt);

        return result.Value.Content[0].Text;
    }
}
