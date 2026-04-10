using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Core.Pipeline;
public sealed class RagBuilder<TDocument> where TDocument : IRagDocument
{
    private IEmbeddingProvider? _embeddingProvider;
    private IVectorStore<TDocument>? _vectorStore;
    private IRetriever<TDocument>? _retriever;
    private IContextBuilder<TDocument>? _contextBuilder;
    private IQueryTransformer? _queryTransformer;
    private ILLMProvider? _llmProvider;
    public RagBuilder<TDocument> WithEmbedding(IEmbeddingProvider embeddingProvider)
    {
        _embeddingProvider = embeddingProvider;
        return this;
    }
    public RagBuilder<TDocument> WithVectorStore(IVectorStore<TDocument> vectorStore)
    {
        _vectorStore = vectorStore;
        return this;
    }
    public RagBuilder<TDocument> WithRetriever(IRetriever<TDocument> retriever)
    {
        _retriever = retriever;
        return this;
    }
    public RagBuilder<TDocument> WithContextBuilder(IContextBuilder<TDocument> contextBuilder)
    {
        _contextBuilder = contextBuilder;
        return this;
    }
    public RagBuilder<TDocument> WithQueryTransformer(IQueryTransformer queryTransformer)
    {
        _queryTransformer = queryTransformer;
        return this;
    }
    public RagBuilder<TDocument> WithLLM(ILLMProvider llmProvider)
    {
        _llmProvider = llmProvider;
        return this;
    }
    public IRagPipeline Build()
    {
        ArgumentNullException.ThrowIfNull(_llmProvider, nameof(_llmProvider));
        _queryTransformer ??= new IdentityQueryTransformer();
        _contextBuilder ??= new SimpleContextBuilder<TDocument>();
        _retriever ??= BuildDefaultRetriever();
        return new DefaultRagPipeline<TDocument>(_queryTransformer, _retriever, _contextBuilder, _llmProvider);
    }
    private IRetriever<TDocument> BuildDefaultRetriever()
    {
        ArgumentNullException.ThrowIfNull(_embeddingProvider, nameof(_embeddingProvider));
        ArgumentNullException.ThrowIfNull(_vectorStore, nameof(_vectorStore));
        return new DefaultRetriever<TDocument>(_embeddingProvider, _vectorStore);
    }
}
