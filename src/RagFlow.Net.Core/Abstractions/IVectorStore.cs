namespace RagFlow.Net.Core.Abstractions;
public interface IVectorStore<TDocument> where TDocument : IRagDocument
{
    Task IndexAsync(TDocument document, float[] vector, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TDocument>> SearchAsync(float[] queryVector, int topK, IReadOnlyDictionary<string, object?>? filters = null, CancellationToken cancellationToken = default);
}
