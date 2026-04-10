namespace RagFlow.Net.Core.Abstractions;
public interface IChunker
{
    IEnumerable<string> Chunk(string text);
}
