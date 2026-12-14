using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

var llm = builder.Configuration.GetSection("Llm");
var endpoint = llm["Endpoint"] ?? "http://localhost:11434";
var model = llm["Model"]
    ?? throw new InvalidOperationException("Llm:Model is not configured");

builder.Services.AddSingleton<IChatClient>(_ =>
    new OllamaApiClient(new Uri(endpoint), model));

var app = builder.Build();

app.MapPost("/ask", async (AskRequest req, IChatClient chat, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(req.Question) || req.Question.Length > 2000)
        return Results.BadRequest(new { error = "question must be 1-2000 characters" });

    var response = await chat.GetResponseAsync(req.Question, new ChatOptions{MaxOutputTokens=300}, cancellationToken: ct);

    return Results.Ok(new AskResponse(
        response.Text,
        response.Usage?.InputTokenCount,
        response.Usage?.OutputTokenCount));
});

app.Run();

record AskRequest(string Question);
record AskResponse(string Answer, long? InputTokens, long? OutputTokens);

