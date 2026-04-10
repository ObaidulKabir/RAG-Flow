using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Samples.Console;
public sealed class DeterministicEmbeddingProvider : IEmbeddingProvider
{
    private const int Dimensions = 64;
    public Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
    {
        var vector = new float[Dimensions];
        foreach (var ch in text)
        {
            var index = ch % Dimensions;
            vector[index] += 1f;
        }
        return Task.FromResult(vector);
    }
}
