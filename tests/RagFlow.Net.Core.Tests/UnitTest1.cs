using RagFlow.Net.Core.Abstractions;
using RagFlow.Net.Core.Models;
using RagFlow.Net.Core.Pipeline;

namespace RagFlow.Net.Core.Tests;

public class CorePipelineTests
{
    [Fact]
    public async Task DefaultRetriever_EmbedsQuery_AndSearchesWithRequestValues()
    {
        var embedding = new RecordingEmbeddingProvider([0.1f, 0.2f, 0.3f]);
        var expectedDoc = new BasicRagDocument("doc-1", "content", new Dictionary<string, object?>());
        var store = new RecordingVectorStore([expectedDoc]);
        var retriever = new DefaultRetriever<BasicRagDocument>(embedding, store);

        var filters = new Dictionary<string, object?> { ["projectId"] = "P-001" };
        var result = await retriever.RetrieveAsync(new RagRetrievalRequest
        {
            Query = "estimate cost",
            TopK = 3,
            Filters = filters
        });

        Assert.Single(result);
        Assert.Equal("estimate cost", embedding.LastText);
        Assert.Equal(3, store.LastTopK);
        Assert.Same(filters, store.LastFilters);
        Assert.Equal([0.1f, 0.2f, 0.3f], store.LastQueryVector);
    }

    [Fact]
    public async Task DefaultRagPipeline_UsesTransformedQuery_BuildsContext_AndReturnsSources()
    {
        var documents = new List<BasicRagDocument>
        {
            new("doc-1", "Labor and concrete included.", new Dictionary<string, object?>()),
            new("doc-2", "Schedule baseline is 22 weeks.", new Dictionary<string, object?>())
        };

        var retriever = new RecordingRetriever(documents);
        var llm = new RecordingLlmProvider("final answer");
        var pipeline = new DefaultRagPipeline<BasicRagDocument>(
            new PrefixQueryTransformer("transformed::"),
            retriever,
            new SimpleContextBuilder<BasicRagDocument>(),
            llm);

        var response = await pipeline.RunAsync(new RagRequest { Query = "What is included?", TopK = 2 });

        Assert.Equal("transformed::What is included?", retriever.LastRequest!.Query);
        Assert.Equal("final answer", response.Answer);
        Assert.Equal(["doc-1", "doc-2"], response.Sources);
        Assert.Contains("[doc-1] Labor and concrete included.", response.ContextUsed);
        Assert.Contains("Question:", llm.LastPrompt);
        Assert.Contains("What is included?", llm.LastPrompt);
    }

    [Fact]
    public async Task DefaultRagPipeline_Throws_OnBlankQuery()
    {
        var pipeline = new DefaultRagPipeline<BasicRagDocument>(
            new IdentityQueryTransformer(),
            new RecordingRetriever([]),
            new SimpleContextBuilder<BasicRagDocument>(),
            new RecordingLlmProvider("unused"));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            pipeline.RunAsync(new RagRequest { Query = "  " }));
    }

    [Fact]
    public void RagBuilder_Throws_WhenLlmMissing()
    {
        var builder = new RagBuilder<BasicRagDocument>()
            .WithEmbedding(new RecordingEmbeddingProvider([1f]))
            .WithVectorStore(new RecordingVectorStore([]));

        Assert.Throws<ArgumentNullException>(() => builder.Build());
    }

    [Fact]
    public async Task RagBuilder_BuildsWithDefaults_AndRunsPipeline()
    {
        var docs = new List<BasicRagDocument>
        {
            new("doc-1", "Contingency is 10 percent.", new Dictionary<string, object?>())
        };

        var pipeline = new RagBuilder<BasicRagDocument>()
            .WithEmbedding(new RecordingEmbeddingProvider([0.3f, 0.8f]))
            .WithVectorStore(new RecordingVectorStore(docs))
            .WithLLM(new RecordingLlmProvider("builder answer"))
            .Build();

        var response = await pipeline.RunAsync(new RagRequest { Query = "What is contingency?" });

        Assert.Equal("builder answer", response.Answer);
        Assert.Equal(["doc-1"], response.Sources);
    }

    private sealed class RecordingEmbeddingProvider(float[] vector) : IEmbeddingProvider
    {
        public string? LastText { get; private set; }

        public Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
        {
            LastText = text;
            return Task.FromResult(vector);
        }
    }

    private sealed class RecordingVectorStore(IReadOnlyList<BasicRagDocument> searchResults) : IVectorStore<BasicRagDocument>
    {
        public float[]? LastQueryVector { get; private set; }
        public int LastTopK { get; private set; }
        public IReadOnlyDictionary<string, object?>? LastFilters { get; private set; }

        public Task IndexAsync(BasicRagDocument document, float[] vector, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task<IReadOnlyList<BasicRagDocument>> SearchAsync(float[] queryVector, int topK, IReadOnlyDictionary<string, object?>? filters = null, CancellationToken cancellationToken = default)
        {
            LastQueryVector = queryVector;
            LastTopK = topK;
            LastFilters = filters;
            return Task.FromResult(searchResults);
        }
    }

    private sealed class RecordingRetriever(IReadOnlyList<BasicRagDocument> results) : IRetriever<BasicRagDocument>
    {
        public RagRetrievalRequest? LastRequest { get; private set; }

        public Task<IReadOnlyList<BasicRagDocument>> RetrieveAsync(RagRetrievalRequest request, CancellationToken cancellationToken = default)
        {
            LastRequest = request;
            return Task.FromResult(results);
        }
    }

    private sealed class PrefixQueryTransformer(string prefix) : IQueryTransformer
    {
        public Task<string> TransformAsync(string query, CancellationToken cancellationToken = default)
            => Task.FromResult($"{prefix}{query}");
    }

    private sealed class RecordingLlmProvider(string answer) : ILLMProvider
    {
        public string LastPrompt { get; private set; } = string.Empty;

        public Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default)
        {
            LastPrompt = prompt;
            return Task.FromResult(answer);
        }
    }
}
