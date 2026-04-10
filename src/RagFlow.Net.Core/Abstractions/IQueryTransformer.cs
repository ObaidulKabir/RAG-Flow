namespace RagFlow.Net.Core.Abstractions;
public interface IQueryTransformer
{
    Task<string> TransformAsync(string query, CancellationToken cancellationToken = default);
}
