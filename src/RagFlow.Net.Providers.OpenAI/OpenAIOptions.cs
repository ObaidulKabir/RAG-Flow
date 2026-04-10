namespace RagFlow.Net.Providers.OpenAI;
public sealed class OpenAIOptions
{
    public required string ApiKey { get; init; }
    public string EmbeddingModel { get; init; } = "text-embedding-3-small";
    public string ChatModel { get; init; } = "gpt-4o-mini";
    public string? BaseUrl { get; init; }
}
