namespace RagFlow.Net.Core.Models;
public sealed class RagRetrievalRequest
{
    public required string Query { get; init; }
    public int TopK { get; init; } = 5;
    public IReadOnlyDictionary<string, object?>? Filters { get; init; }
}
