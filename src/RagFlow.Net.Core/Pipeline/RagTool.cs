using RagFlow.Net.Core.Abstractions;
using RagFlow.Net.Core.Models;
namespace RagFlow.Net.Core.Pipeline;
public sealed class RagTool : IRagTool
{
    private readonly IRagPipeline _pipeline;
    public RagTool(IRagPipeline pipeline)
    {
        _pipeline = pipeline;
    }
    public async Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default)
    {
        var response = await _pipeline.RunAsync(new RagRequest { Query = input }, cancellationToken);
        return response.Answer;
    }
}
