using AiGateway.Domain.Abstractions;
using AiGateway.Domain.Models;

namespace AiGateway.UnitTests.Fakes;

public class FakeAiChatProvider : IAiChatProvider
{
    public string ProviderName { get; }
    public AiChatResponse ResponseToReturn { get; set; } = new("resposta fake", "Fake", 10);

    public FakeAiChatProvider(string providerName) => ProviderName = providerName;

    public Task<AiChatResponse> CompleteAsync(AiChatRequest request, CancellationToken ct = default)
        => Task.FromResult(ResponseToReturn);
}