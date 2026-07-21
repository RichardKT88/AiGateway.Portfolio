using AiGateway.Infrastructure.Providers;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;

namespace AiGateway.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var openAiKey = config["AiProviders:OpenAI:ApiKey"]!;
        var openAiModel = config["AiProviders:OpenAI:DefaultModel"] ?? "gpt-4o-mini";

        services.AddKeyedChatClient("OpenAI", _ =>
            new OpenAIClient(openAiKey)
                .GetChatClient(openAiModel)
                .AsIChatClient());

        services.AddHttpClient();
        services.AddKeyedSingleton<IChatClient>("Anthropic", (sp, _) =>
            new AnthropicChatClient(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient(),
                config["AiProviders:Anthropic:ApiKey"]!,
                config["AiProviders:Anthropic:DefaultModel"] ?? "claude-sonnet-4-6"));

        return services;
    }
}