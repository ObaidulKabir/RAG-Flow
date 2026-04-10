using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.VectorStores.InMemory;
public sealed class InMemoryVectorStore<TDocument> : IVectorStore<TDocument> where TDocument : IRagDocument
{
    private readonly List<(TDocument Document, float[] Vector)> _entries = [];
    private readonly object _sync = new();
    public Task IndexAsync(TDocument document, float[] vector, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(vector);
        lock (_sync)
        {
            _entries.Add((document, vector));
        }
        return Task.CompletedTask;
    }
    public Task<IReadOnlyList<TDocument>> SearchAsync(float[] queryVector, int topK, IReadOnlyDictionary<string, object?>? filters = null, CancellationToken cancellationToken = default)
    {
        if (topK <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(topK));
        }
        List<(TDocument Document, float Score)> scored;
        lock (_sync)
        {
            scored = _entries
                .Where(e => MatchesFilters(e.Document, filters))
                .Select(e => (e.Document, Score: CosineSimilarity(queryVector, e.Vector)))
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .ToList();
        }
        return Task.FromResult<IReadOnlyList<TDocument>>(scored.Select(x => x.Document).ToList());
    }
    private static bool MatchesFilters(TDocument document, IReadOnlyDictionary<string, object?>? filters)
    {
        if (filters is null || filters.Count == 0)
        {
            return true;
        }
        foreach (var (key, expectedValue) in filters)
        {
            if (!document.Metadata.TryGetValue(key, out var actualValue))
            {
                return false;
            }
            if (!Equals(actualValue, expectedValue))
            {
                return false;
            }
        }
        return true;
    }
    private static float CosineSimilarity(float[] left, float[] right)
    {
        if (left.Length != right.Length)
        {
            throw new InvalidOperationException("Embedding dimensions must match.");
        }
        var dot = 0f;
        var leftNorm = 0f;
        var rightNorm = 0f;
        for (var i = 0; i < left.Length; i++)
        {
            dot += left[i] * right[i];
            leftNorm += left[i] * left[i];
            rightNorm += right[i] * right[i];
        }
        if (leftNorm == 0f || rightNorm == 0f)
        {
            return 0f;
        }
        return dot / (float)(Math.Sqrt(leftNorm) * Math.Sqrt(rightNorm));
    }
}
