namespace RagFlow.Net.Core.Abstractions;
public interface IEmbeddingProvider
{
    Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default);
}
