using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Providers;

namespace AiGateway.Application.UseCases;

public class CompleteChatUseCase
{
    private readonly IAiChatProviderFactory _factory;

    public CompleteChatUseCase(IAiChatProviderFactory factory) => _factory = factory;

    public async Task<AiChatResponse> ExecuteAsync(string providerName, AiChatRequest request, CancellationToken ct = default)
    {
        var provider = _factory.GetProvider(providerName);
        return await provider.CompleteAsync(request, ct);
    }
}