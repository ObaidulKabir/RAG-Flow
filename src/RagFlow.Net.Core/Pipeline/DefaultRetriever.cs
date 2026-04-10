using RagFlow.Net.Core.Abstractions;
using RagFlow.Net.Core.Models;
namespace RagFlow.Net.Core.Pipeline;
public sealed class DefaultRetriever<TDocument> : IRetriever<TDocument> where TDocument : IRagDocument
{
    private readonly IEmbeddingProvider _embeddingProvider;
    private readonly IVectorStore<TDocument> _vectorStore;
    public DefaultRetriever(IEmbeddingProvider embeddingProvider, IVectorStore<TDocument> vectorStore)
    {
        _embeddingProvider = embeddingProvider;
        _vectorStore = vectorStore;
    }
    public async Task<IReadOnlyList<TDocument>> RetrieveAsync(RagRetrievalRequest request, CancellationToken cancellationToken = default)
    {
        var queryVector = await _embeddingProvider.EmbedAsync(request.Query, cancellationToken);
        return await _vectorStore.SearchAsync(queryVector, request.TopK, request.Filters, cancellationToken);
    }
}
