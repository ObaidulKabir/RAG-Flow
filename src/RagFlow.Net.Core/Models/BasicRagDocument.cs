using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Core.Models;
public sealed record BasicRagDocument(
    string Id,
    string Content,
    IReadOnlyDictionary<string, object?> Metadata) : IRagDocument;
