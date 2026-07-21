namespace AiGateway.Domain.Models;

public record AiChatRequest(string Prompt, string? Model = null, int MaxTokens = 500);

public record AiChatResponse(string Content, string ProviderUsed, int? TokensUsed);