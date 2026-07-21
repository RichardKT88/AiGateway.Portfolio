using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Application.UseCases;

public class CompleteChatUseCase
{
    private readonly IServiceProvider _serviceProvider;

    public CompleteChatUseCase(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task<string> ExecuteAsync(string providerName, string prompt, CancellationToken ct = default)
    {
        var chatClient = _serviceProvider.GetKeyedService<IChatClient>(providerName)
                         ?? throw new InvalidOperationException(
                             $"Provedor de IA '{providerName}' não está registrado. Disponíveis: OpenAI, Anthropic");

        var response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, prompt)], cancellationToken: ct);

        return response.Text;
    }
}