using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Providers.OpenAI;
public sealed class OpenAILlmProvider : ILLMProvider
{
    private readonly OpenAIOptions _options;
    public OpenAILlmProvider(OpenAIOptions options)
    {
        _options = options;
    }
    public Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default)
    {
        _ = _options;
        throw new NotImplementedException("Integrate your preferred OpenAI SDK or HTTP client in OpenAILlmProvider.");
    }
}
