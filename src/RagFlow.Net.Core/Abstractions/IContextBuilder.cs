namespace RagFlow.Net.Core.Abstractions;
public interface IContextBuilder<TDocument> where TDocument : IRagDocument
{
    string Build(IReadOnlyList<TDocument> documents);
}
