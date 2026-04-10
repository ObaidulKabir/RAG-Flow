using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Core.Pipeline;
public sealed class SimpleContextBuilder<TDocument> : IContextBuilder<TDocument> where TDocument : IRagDocument
{
    public string Build(IReadOnlyList<TDocument> documents) =>
        string.Join(Environment.NewLine + Environment.NewLine, documents.Select(d => $"[{d.Id}] {d.Content}"));
}
