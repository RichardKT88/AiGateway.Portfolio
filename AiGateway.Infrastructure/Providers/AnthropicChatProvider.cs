using System.Net.Http.Json;
using AiGateway.Domain.Abstractions;
using AiGateway.Domain.Models;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Providers;

public class AnthropicOptions
{
    public string ApiKey { get; set; } = default!;
    public string DefaultModel { get; set; } = "claude-sonnet-4-6";
}

public class AnthropicChatProvider : IAiChatProvider
{
    private readonly HttpClient _httpClient;
    private readonly AnthropicOptions _options;

    public string ProviderName => "Anthropic";

    public AnthropicChatProvider(HttpClient httpClient, IOptions<AnthropicOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _httpClient.BaseAddress = new Uri("https://api.anthropic.com/v1/");
        _httpClient.DefaultRequestHeaders.Add("x-api-key", _options.ApiKey);
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public async Task<AiChatResponse> CompleteAsync(AiChatRequest request, CancellationToken ct = default)
    {
        var payload = new
        {
            model = request.Model ?? _options.DefaultModel,
            max_tokens = request.MaxTokens,
            messages = new[] { new { role = "user", content = request.Prompt } }
        };

        var response = await _httpClient.PostAsJsonAsync("messages", payload, ct);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<AnthropicCompletionResponse>(cancellationToken: ct);
        var content = body?.Content.FirstOrDefault()?.Text ?? string.Empty;

        return new AiChatResponse(content, ProviderName, body?.Usage?.OutputTokens);
    }

    private record AnthropicCompletionResponse(List<ContentBlock> Content, Usage? Usage);
    private record ContentBlock(string Text);
    private record Usage(int OutputTokens);
}