using AiGateway.Application.UseCases;
using AiGateway.Domain.Models;
using AiGateway.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<CompleteChatUseCase>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/api/chat/{provider}", async (string provider, ChatRequestDto request, CompleteChatUseCase useCase, CancellationToken ct) =>
{
    var content = await useCase.ExecuteAsync(provider, request.Prompt, ct);
    return Results.Ok(new { content, providerUsed = provider });
});

app.Run();

public record ChatRequestDto(string Prompt);