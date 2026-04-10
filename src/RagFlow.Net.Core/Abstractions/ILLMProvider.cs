namespace RagFlow.Net.Core.Abstractions;
public interface ILLMProvider
{
    Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default);
}
