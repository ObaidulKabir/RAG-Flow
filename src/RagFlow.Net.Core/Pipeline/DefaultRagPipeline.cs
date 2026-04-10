using RagFlow.Net.Core.Abstractions;
using RagFlow.Net.Core.Models;
namespace RagFlow.Net.Core.Pipeline;
public sealed class DefaultRagPipeline<TDocument> : IRagPipeline where TDocument : IRagDocument
{
    private readonly IQueryTransformer _queryTransformer;
    private readonly IRetriever<TDocument> _retriever;
    private readonly IContextBuilder<TDocument> _contextBuilder;
    private readonly ILLMProvider _llmProvider;
    public DefaultRagPipeline(
        IQueryTransformer queryTransformer,
        IRetriever<TDocument> retriever,
        IContextBuilder<TDocument> contextBuilder,
        ILLMProvider llmProvider)
    {
        _queryTransformer = queryTransformer;
        _retriever = retriever;
        _contextBuilder = contextBuilder;
        _llmProvider = llmProvider;
    }
    public async Task<RagResponse> RunAsync(RagRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            throw new ArgumentException("Query is required.", nameof(request));
        }
        var transformedQuery = await _queryTransformer.TransformAsync(request.Query, cancellationToken);
        var documents = await _retriever.RetrieveAsync(
            new RagRetrievalRequest
            {
                Query = transformedQuery,
                TopK = request.TopK,
                Filters = request.Filters
            },
            cancellationToken);
        var context = _contextBuilder.Build(documents);
        var prompt = PromptTemplates.BuildGroundedAnswerPrompt(context, request.Query);
        var answer = await _llmProvider.GenerateAsync(prompt, cancellationToken);
        return new RagResponse
        {
            Answer = answer,
            ContextUsed = context,
            Sources = documents.Select(d => d.Id).ToList()
        };
    }
}
