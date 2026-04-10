namespace RagFlow.Net.Core.Abstractions;
public interface IReranker<TDocument> where TDocument : IRagDocument
{
    Task<IReadOnlyList<TDocument>> RerankAsync(string query, IReadOnlyList<TDocument> documents, CancellationToken cancellationToken = default);
}
