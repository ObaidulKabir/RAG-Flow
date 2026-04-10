namespace RagFlow.Net.Core.Abstractions;
public interface IRagTool
{
    Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default);
}
