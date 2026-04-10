namespace RagFlow.Net.Core.Abstractions;
public interface IDocumentLoader<TDocument> where TDocument : IRagDocument
{
    Task<IEnumerable<TDocument>> LoadAsync(CancellationToken cancellationToken = default);
}
