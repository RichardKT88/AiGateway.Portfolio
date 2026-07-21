using Microsoft.Extensions.AI;

namespace AiGateway.UnitTests.Fakes;


public class FakeChatClient : IChatClient
{
    public string ResponseText { get; set; } = "resposta fake";
    public IEnumerable<ChatMessage>? LastMessagesReceived { get; private set; }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default)
    {
        LastMessagesReceived = messages;
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, ResponseText)));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken ct = default)
        => throw new NotSupportedException("Não usado nestes testes.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose() { }
}