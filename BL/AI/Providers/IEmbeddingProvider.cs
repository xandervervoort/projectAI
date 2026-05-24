namespace IP.BL.AI.Providers;

public interface IEmbeddingProvider
{
    Task<Double[][]> GetEmbeddingAsync(IReadOnlyList<string> input, CancellationToken cancellationToken = default);
}