using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Core.Pipeline;
public sealed class IdentityQueryTransformer : IQueryTransformer
{
    public Task<string> TransformAsync(string query, CancellationToken cancellationToken = default)
        => Task.FromResult(query);
}
