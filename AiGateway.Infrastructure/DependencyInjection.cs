using AiGateway.Domain.Abstractions;
using AiGateway.Infrastructure.Providers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<OpenAiOptions>(config.GetSection("AiProviders:OpenAI"));
        services.Configure<AnthropicOptions>(config.GetSection("AiProviders:Anthropic"));

        services.AddHttpClient<IAiChatProvider, OpenAiChatProvider>();
        services.AddHttpClient<IAiChatProvider, AnthropicChatProvider>();

        services.AddSingleton<IAiChatProviderFactory, AiChatProviderFactory>();

        return services;
    }
}