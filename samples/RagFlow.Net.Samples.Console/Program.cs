using RagFlow.Net.Core.Models;
using RagFlow.Net.Core.Pipeline;
using RagFlow.Net.Samples.Console;
using RagFlow.Net.VectorStores.InMemory;
var vectorStore = new InMemoryVectorStore<BasicRagDocument>();
var embeddingProvider = new DeterministicEmbeddingProvider();
await SeedAsync(vectorStore, embeddingProvider);
var pipeline = new RagBuilder<BasicRagDocument>()
    .WithEmbedding(embeddingProvider)
    .WithVectorStore(vectorStore)
    .WithContextBuilder(new SimpleContextBuilder<BasicRagDocument>())
    .WithLLM(new EchoLlmProvider())
    .Build();
var response = await pipeline.RunAsync(new RagRequest
{
    Query = "What does the project estimate include?",
    TopK = 2
});
Console.WriteLine("Answer:");
Console.WriteLine(response.Answer);
Console.WriteLine();
Console.WriteLine("Sources:");
Console.WriteLine(string.Join(", ", response.Sources));
static async Task SeedAsync(InMemoryVectorStore<BasicRagDocument> vectorStore, DeterministicEmbeddingProvider embeddingProvider)
{
    var docs = new[]
    {
        new BasicRagDocument(
            Id: "doc-1",
            Content: "The building estimate includes labor, concrete, steel, and contingency.",
            Metadata: new Dictionary<string, object?> { ["source"] = "txt", ["projectId"] = "P-001" }),
        new BasicRagDocument(
            Id: "doc-2",
            Content: "The schedule baseline is 22 weeks with a 2-week weather buffer.",
            Metadata: new Dictionary<string, object?> { ["source"] = "txt", ["projectId"] = "P-001" })
    };
    foreach (var doc in docs)
    {
        var embedding = await embeddingProvider.EmbedAsync(doc.Content);
        await vectorStore.IndexAsync(doc, embedding);
    }
}
