using System.Net.Http.Json;
using AiGateway.Domain.Abstractions;
using AiGateway.Domain.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace AiGateway.Infrastructure.Providers;

public class AnthropicChatClient : IChatClient
{
    private readonly HttpClient _httpClient;
    private readonly string _defaultModel;

    public AnthropicChatClient(HttpClient httpClient, string apiKey, string defaultModel)
    {
        _httpClient = httpClient;
        _defaultModel = defaultModel;
        _httpClient.BaseAddress = new Uri("https://api.anthropic.com/v1/");
        _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default)
    {
        var payload = new
        {
            model = options?.ModelId ?? _defaultModel,
            max_tokens = options?.MaxOutputTokens ?? 500,
            messages = messages.Select(m => new { role = m.Role.Value, content = m.Text })
        };

        var response = await _httpClient.PostAsJsonAsync("messages", payload, ct);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<AnthropicApiResponse>(cancellationToken: ct);
        var text = body?.Content.FirstOrDefault()?.Text ?? string.Empty;

        return new ChatResponse(new ChatMessage(ChatRole.Assistant, text));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default)
        => throw new NotSupportedException("Streaming fora do escopo deste projeto de portfólio.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose() => _httpClient.Dispose();

    private record AnthropicApiResponse(List<ContentBlock> Content);
    private record ContentBlock(string Text);
}