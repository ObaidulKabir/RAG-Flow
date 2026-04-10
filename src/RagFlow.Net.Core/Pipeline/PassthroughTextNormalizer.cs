using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Core.Pipeline;
public sealed class PassthroughTextNormalizer : ITextNormalizer
{
    public string Normalize(string text) => text;
}
