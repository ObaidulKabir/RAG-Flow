namespace RagFlow.Net.Core.Models;
public sealed class RagResponse
{
    public required string Answer { get; init; }
    public required string ContextUsed { get; init; }
    public required IReadOnlyList<string> Sources { get; init; }
}
