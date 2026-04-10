using RagFlow.Net.Core.Models;
namespace RagFlow.Net.Core.Abstractions;
public interface IRagPipeline
{
    Task<RagResponse> RunAsync(RagRequest request, CancellationToken cancellationToken = default);
}
