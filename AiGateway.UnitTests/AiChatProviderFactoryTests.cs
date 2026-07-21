using AiGateway.Infrastructure.Providers;
using AiGateway.UnitTests.Fakes;
using FluentAssertions;

namespace AiGateway.UnitTests;

public class AiChatProviderFactoryTests
{
    [Theory]
    [InlineData("OpenAI")]
    [InlineData("openai")]
    [InlineData("OPENAI")]
    public void GetProvider_ComNomeValidoIgnorandoCase_DeveRetornarProvedorCorreto(string requestedName)
    {
        var providers = new[] { new FakeAiChatProvider("OpenAI"), new FakeAiChatProvider("Anthropic") };
        var factory = new AiChatProviderFactory(providers);

        var result = factory.GetProvider(requestedName);

        result.ProviderName.Should().Be("OpenAI");
    }

    [Fact]
    public void GetProvider_ComNomeInexistente_DeveLancarExcecaoComListaDeDisponiveis()
    {
        var providers = new[] { new FakeAiChatProvider("OpenAI"), new FakeAiChatProvider("Anthropic") };
        var factory = new AiChatProviderFactory(providers);

        var act = () => factory.GetProvider("Gemini");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*OpenAI*Anthropic*");
    }
}