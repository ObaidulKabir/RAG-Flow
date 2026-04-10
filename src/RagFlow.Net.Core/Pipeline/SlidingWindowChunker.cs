using RagFlow.Net.Core.Abstractions;
namespace RagFlow.Net.Core.Pipeline;
public sealed class SlidingWindowChunker : IChunker
{
    private readonly int _chunkSize;
    private readonly int _overlap;
    public SlidingWindowChunker(int chunkSize = 800, int overlap = 120)
    {
        if (chunkSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(chunkSize));
        }
        if (overlap < 0 || overlap >= chunkSize)
        {
            throw new ArgumentOutOfRangeException(nameof(overlap));
        }
        _chunkSize = chunkSize;
        _overlap = overlap;
    }
    public IEnumerable<string> Chunk(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            yield break;
        }
        var step = _chunkSize - _overlap;
        for (var index = 0; index < text.Length; index += step)
        {
            var length = Math.Min(_chunkSize, text.Length - index);
            yield return text.Substring(index, length);
            if (index + length >= text.Length)
            {
                yield break;
            }
        }
    }
}
