using EnterpriseAIDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddScoped<OpenAIEmbeddingService>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<OpenAIChatService>();
builder.Services.AddScoped<ChunkingService>();
builder.Services.AddScoped<PipelineService>();
builder.Services.AddScoped<LangChainChunkingService>();


builder.Services.AddScoped<DocumentService_old>();
builder.Services.AddScoped<OpenAIService>();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.MapGet("/weatherforecast", () =>
{
    var summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool",
        "Mild", "Warm", "Balmy", "Hot",
        "Sweltering", "Scorching"
    };

    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
});


//app.MapGet("/ask", async (
//    string question,
//    DocumentService documentService,
//    OpenAIChatService chatService) =>
//{
//    var context =
//        await documentService.SearchDocuments(question);

//    var answer =
//        await chatService.AskQuestion(context, question);

//    return answer;
//});

app.MapGet("/ask", async (
    string question,
    DocumentService documentService,
    OpenAIChatService chatService) =>
{
    
    var context =
        await documentService.SearchChunks(question);

    var answer =
        await chatService.AskQuestion(
            context,
            question);

    return Results.Ok(new
    {
        question,
        context,
        answer
    });
});


app.MapPost("/upload", async (
    IFormFile file,
    PipelineService pipelineService) =>
{
    using var reader =
        new StreamReader(file.OpenReadStream());

    var content =
        await reader.ReadToEndAsync();

    await pipelineService.ProcessDocument(
        file.FileName,
        content);

    return Results.Ok(new
    {
        message = "Document processed",
        fileName = file.FileName
    });
})
.DisableAntiforgery();

//app.MapGet("/test", async (DocumentService service) =>
//{
//    //await service.InsertDocument(
//    //    "Reset your password by clicking forgot password");
//    //await service.InsertDocument(
//    //"You can update your billing information in settings");

//    //await service.InsertDocument(
//    //    "Contact support if your account is locked");
//    await service.InsertDocument(
//    "Users can change email preferences from profile page");
//    return "Inserted";
//});
app.MapGet("/search", async (
    string question,
    DocumentService service) =>
{
    var result = await service.SearchDocuments(question);

    return result;
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}