using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Providers.OpenAI;
public sealed class OpenAIEmbeddingProvider : IEmbeddingProvider
{
    private readonly OpenAIOptions _options;
    public OpenAIEmbeddingProvider(OpenAIOptions options)
    {
        _options = options;
    }
    public Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
    {
        _ = _options;
        throw new NotImplementedException("Integrate your preferred OpenAI SDK or HTTP client in OpenAIEmbeddingProvider.");
    }
}
