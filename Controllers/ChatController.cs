using EnterpriseAIDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseAIDemo.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly DocumentService_old _documentService;
    private readonly OpenAIService _openAIService;

    public ChatController(
        DocumentService_old documentService,
        OpenAIService openAIService)
    {
        _documentService = documentService;
        _openAIService = openAIService;
    }

    [HttpGet]
    public async Task<IActionResult> Ask(string question)
    {
        // Step 1 - Retrieve docs
        string docs = await _documentService.SearchDocuments(question);

        // Step 2 - Ask AI
        string response = await _openAIService.AskQuestion(question, docs);

        return Ok(response);
    }
}