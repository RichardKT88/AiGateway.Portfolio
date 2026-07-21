using AiGateway.Domain.Models;

namespace AiGateway.Domain.Abstractions;

public interface IAiChatProvider
{
    string ProviderName { get; }
    Task<AiChatResponse> CompleteAsync(AiChatRequest request, CancellationToken ct = default);
}