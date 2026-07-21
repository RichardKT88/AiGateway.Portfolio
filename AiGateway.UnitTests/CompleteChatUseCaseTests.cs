using AiGateway.Application.UseCases;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure.Providers;
using AiGateway.UnitTests.Fakes;
using FluentAssertions;
using NSubstitute;

namespace AiGateway.UnitTests;

public class CompleteChatUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_DeveResolverProvedorEDelegarChamada()
    {
        var fakeProvider = new FakeAiChatProvider("OpenAI")
        {
            ResponseToReturn = new AiChatResponse("Olá!", "OpenAI", 5)
        };

        var factory = Substitute.For<IAiChatProviderFactory>();
        factory.GetProvider("OpenAI").Returns(fakeProvider);

        var useCase = new CompleteChatUseCase(factory);
        var request = new AiChatRequest("Diga olá");

        var result = await useCase.ExecuteAsync("OpenAI", request);

        result.Content.Should().Be("Olá!");
        result.ProviderUsed.Should().Be("OpenAI");
        factory.Received(1).GetProvider("OpenAI");
    }
}