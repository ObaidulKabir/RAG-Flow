using RagFlow.Net.Core.Abstractions;
using RagFlow.Net.Core.Models;
namespace RagFlow.Net.Core.Pipeline;
public sealed class KnowledgeIndexer<TSourceDocument> where TSourceDocument : IRagDocument
{
    private readonly IChunker _chunker;
    private readonly IEmbeddingProvider _embeddingProvider;
    private readonly IVectorStore<RagChunkDocument> _vectorStore;
    public KnowledgeIndexer(
        IChunker chunker,
        IEmbeddingProvider embeddingProvider,
        IVectorStore<RagChunkDocument> vectorStore)
    {
        _chunker = chunker;
        _embeddingProvider = embeddingProvider;
        _vectorStore = vectorStore;
    }
    public async Task IndexAsync(IEnumerable<TSourceDocument> documents, CancellationToken cancellationToken = default)
    {
        foreach (var source in documents)
        {
            var i = 0;
            foreach (var chunk in _chunker.Chunk(source.Content))
            {
                var chunkDocument = new RagChunkDocument(
                    Id: $"{source.Id}::chunk::{i}",
                    Content: chunk,
                    SourceDocumentId: source.Id,
                    Metadata: source.Metadata);
                var vector = await _embeddingProvider.EmbedAsync(chunk, cancellationToken);
                await _vectorStore.IndexAsync(chunkDocument, vector, cancellationToken);
                i++;
            }
        }
    }
}
