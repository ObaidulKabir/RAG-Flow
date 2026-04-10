using RagFlow.Net.Core.Models;
namespace RagFlow.Net.Core.Abstractions;
public interface IRetriever<TDocument> where TDocument : IRagDocument
{
    Task<IReadOnlyList<TDocument>> RetrieveAsync(RagRetrievalRequest request, CancellationToken cancellationToken = default);
}
