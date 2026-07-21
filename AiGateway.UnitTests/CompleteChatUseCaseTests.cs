using AiGateway.Application.UseCases;
using AiGateway.UnitTests.Fakes;
using FluentAssertions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace AiGateway.UnitTests;

public class CompleteChatUseCaseTests
{
    private static IServiceProvider BuildServiceProvider(params (string Key, FakeChatClient Client)[] registrations)
    {
        var services = new ServiceCollection();

        foreach (var (key, client) in registrations)
            services.AddKeyedSingleton<IChatClient>(key, client);

        return services.BuildServiceProvider();
    }

    [Theory]
    [InlineData("OpenAI")]
    [InlineData("Anthropic")]
    public async Task ExecuteAsync_ComProvedorRegistrado_DeveRetornarRespostaDoProvedorCorreto(string providerName)
    {
        var expectedClient = new FakeChatClient { ResponseText = $"resposta de {providerName}" };
        var otherClient = new FakeChatClient { ResponseText = "não deveria vir daqui" };

        var provider = providerName == "OpenAI"
            ? BuildServiceProvider(("OpenAI", expectedClient), ("Anthropic", otherClient))
            : BuildServiceProvider(("OpenAI", otherClient), ("Anthropic", expectedClient));

        var useCase = new CompleteChatUseCase(provider);

        var result = await useCase.ExecuteAsync(providerName, "Diga olá");

        result.Should().Be($"resposta de {providerName}");
    }

    [Fact]
    public async Task ExecuteAsync_DeveEnviarOPromptComoMensagemDeUsuario()
    {
        var fakeClient = new FakeChatClient();
        var provider = BuildServiceProvider(("OpenAI", fakeClient));
        var useCase = new CompleteChatUseCase(provider);

        await useCase.ExecuteAsync("OpenAI", "Explique CQRS em uma frase");

        fakeClient.LastMessagesReceived.Should().ContainSingle(m =>
            m.Role == ChatRole.User && m.Text == "Explique CQRS em uma frase");
    }

    [Fact]
    public async Task ExecuteAsync_ComProvedorNaoRegistrado_DeveLancarExcecaoComMensagemClara()
    {
        var provider = BuildServiceProvider(("OpenAI", new FakeChatClient()));
        var useCase = new CompleteChatUseCase(provider);

        var act = async () => await useCase.ExecuteAsync("Gemini", "Diga olá");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Gemini*OpenAI*Anthropic*");
    }
}