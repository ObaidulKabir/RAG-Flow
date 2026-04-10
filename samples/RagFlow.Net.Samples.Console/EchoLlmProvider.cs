using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Samples.Console;
public sealed class EchoLlmProvider : ILLMProvider
{
    public Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var header = "Stub LLM response generated from grounded prompt.";
        return Task.FromResult($"{header}{Environment.NewLine}{Environment.NewLine}{prompt}");
    }
}
