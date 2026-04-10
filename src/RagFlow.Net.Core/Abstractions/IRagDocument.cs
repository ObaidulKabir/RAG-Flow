namespace RagFlow.Net.Core.Abstractions;
public interface IRagDocument
{
    string Id { get; }
    string Content { get; }
    IReadOnlyDictionary<string, object?> Metadata { get; }
}
