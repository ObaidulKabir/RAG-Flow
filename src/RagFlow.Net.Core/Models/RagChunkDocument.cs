using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Core.Models;
public sealed record RagChunkDocument(
    string Id,
    string Content,
    string SourceDocumentId,
    IReadOnlyDictionary<string, object?> Metadata) : IRagDocument;
