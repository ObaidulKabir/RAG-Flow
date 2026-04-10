using Microsoft.Extensions.DependencyInjection;
using RagFlow.Net.Core.Abstractions;
using RagFlow.Net.Core.Pipeline;
namespace RagFlow.Net.Extensions.DependencyInjection;
public static class RagServiceCollectionExtensions
{
    public static IServiceCollection AddRagPipeline<TDocument>(this IServiceCollection services)
        where TDocument : class, IRagDocument
    {
        services.AddSingleton<IQueryTransformer, IdentityQueryTransformer>();
        services.AddSingleton<IContextBuilder<TDocument>, SimpleContextBuilder<TDocument>>();
        services.AddSingleton<IRetriever<TDocument>, DefaultRetriever<TDocument>>();
        services.AddSingleton<IRagPipeline, DefaultRagPipeline<TDocument>>();
        return services;
    }
}
