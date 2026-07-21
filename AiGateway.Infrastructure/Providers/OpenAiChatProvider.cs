using System.Net.Http.Json;
using AiGateway.Domain.Abstractions;
using AiGateway.Domain.Models;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Providers;

public class OpenAiOptions
{
    public string ApiKey { get; set; } = default!;
    public string DefaultModel { get; set; } = "gpt-4o-mini";
}

public class OpenAiChatProvider : IAiChatProvider
{
    private readonly HttpClient _httpClient;
    private readonly OpenAiOptions _options;

    public string ProviderName => "OpenAI";

    public OpenAiChatProvider(HttpClient httpClient, IOptions<OpenAiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
        _httpClient.DefaultRequestHeaders.Authorization = new("Bearer", _options.ApiKey);
    }

    public async Task<AiChatResponse> CompleteAsync(AiChatRequest request, CancellationToken ct = default)
    {
        var payload = new
        {
            model = request.Model ?? _options.DefaultModel,
            messages = new[] { new { role = "user", content = request.Prompt } },
            max_tokens = request.MaxTokens
        };

        var response = await _httpClient.PostAsJsonAsync("chat/completions", payload, ct);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<OpenAiCompletionResponse>(cancellationToken: ct);
        var content = body?.Choices.FirstOrDefault()?.Message.Content ?? string.Empty;

        return new AiChatResponse(content, ProviderName, body?.Usage?.TotalTokens);
    }

    private record OpenAiCompletionResponse(List<Choice> Choices, Usage? Usage);
    private record Choice(Message Message);
    private record Message(string Content);
    private record Usage(int TotalTokens);
}