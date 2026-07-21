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

app.MapPost("/api/chat/{provider}", async (string provider, AiChatRequest request, CompleteChatUseCase useCase, CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(provider, request, ct);
    return Results.Ok(result);
});

app.Run();