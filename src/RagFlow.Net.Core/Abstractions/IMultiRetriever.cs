using RagFlow.Net.Core.Models;
namespace RagFlow.Net.Core.Abstractions;
public interface IMultiRetriever<TDocument> where TDocument : IRagDocument
{
    Task<IReadOnlyList<TDocument>> RetrieveFromAllAsync(RagRetrievalRequest request, CancellationToken cancellationToken = default);
}
