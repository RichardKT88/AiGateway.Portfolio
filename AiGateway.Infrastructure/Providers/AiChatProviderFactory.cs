using AiGateway.Domain.Abstractions;

namespace AiGateway.Infrastructure.Providers;

public interface IAiChatProviderFactory
{
    IAiChatProvider GetProvider(string providerName);
}

public class AiChatProviderFactory : IAiChatProviderFactory
{
    private readonly IEnumerable<IAiChatProvider> _providers;

    public AiChatProviderFactory(IEnumerable<IAiChatProvider> providers) => _providers = providers;

    public IAiChatProvider GetProvider(string providerName)
    {
        var provider = _providers.FirstOrDefault(p =>
            p.ProviderName.Equals(providerName, StringComparison.OrdinalIgnoreCase));

        return provider ?? throw new InvalidOperationException(
            $"Provedor de IA '{providerName}' não está registrado. Disponíveis: {string.Join(", ", _providers.Select(p => p.ProviderName))}");
    }
}