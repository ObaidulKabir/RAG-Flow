# RagFlow.Net
RagFlow.Net is a modular, provider-agnostic RAG skeleton for .NET. It separates ingestion and query-time reasoning into interchangeable components so teams can swap embedding providers, vector stores, retrievers, context builders, and LLM generators.
## Projects
- `src/RagFlow.Net.Core`: Core interfaces, models, and default pipeline components.
- `src/RagFlow.Net.Extensions`: DI extension methods for service registration.
- `src/RagFlow.Net.VectorStores.InMemory`: Reference in-memory vector store implementation.
- `src/RagFlow.Net.Providers.OpenAI`: OpenAI provider placeholders to wire to an SDK or HTTP client.
- `samples/RagFlow.Net.Samples.Console`: End-to-end runnable sample with deterministic embeddings and a stub LLM.
## Quick start
```csharp
var rag = new RagBuilder<BasicRagDocument>()
    .WithEmbedding(new DeterministicEmbeddingProvider())
    .WithVectorStore(new InMemoryVectorStore<BasicRagDocument>())
    .WithContextBuilder(new SimpleContextBuilder<BasicRagDocument>())
    .WithLLM(new EchoLlmProvider())
    .Build();

var response = await rag.RunAsync(new RagRequest
{
    Query = "Estimate building cost",
    TopK = 3
});
```
## Build and pack
```powershell
dotnet restore RagFlow.Net.sln
dotnet build RagFlow.Net.sln -c Release
dotnet pack src/RagFlow.Net.Core/RagFlow.Net.Core.csproj -c Release -o ./.artifacts
dotnet pack src/RagFlow.Net.Extensions/RagFlow.Net.Extensions.csproj -c Release -o ./.artifacts
dotnet pack src/RagFlow.Net.VectorStores.InMemory/RagFlow.Net.VectorStores.InMemory.csproj -c Release -o ./.artifacts
dotnet pack src/RagFlow.Net.Providers.OpenAI/RagFlow.Net.Providers.OpenAI.csproj -c Release -o ./.artifacts
```
## Notes
- `OpenAIEmbeddingProvider` and `OpenAILlmProvider` are intentionally left as integration stubs.
- Replace repository metadata in `Directory.Build.props` before publishing packages.
