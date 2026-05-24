using IP.BL.AI.Providers;
using Microsoft.Extensions.Configuration;

namespace IP.BL.AI.Services;

public class Embeddingservice
{
    private readonly IEmbeddingProvider _provider;

    public Embeddingservice(IEmbeddingProvider provider)
    {
        _provider = provider;
    }
    
    public Task<double[][]> GetEmbeddingsAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
        => _provider.GetEmbeddingAsync(texts, cancellationToken);
    
    public async Task<int[]> GetTopSimilarIndicesAsync(
        string referenceText,
        IReadOnlyList<string> candidateTexts,
        int topN,
        CancellationToken cancellationToken = default)
    {
        if (candidateTexts.Count == 0) return [];
 
        var allTexts = new List<string>(candidateTexts.Count + 1) { referenceText };
        allTexts.AddRange(candidateTexts);
 
        var embeddings = await _provider.GetEmbeddingAsync(allTexts, cancellationToken);
 
        var refEmbedding = embeddings[0];
 
        return embeddings
            .Skip(1)
            .Select((emb, idx) => (idx, score: CosineSimilarity(refEmbedding, emb)))
            .OrderByDescending(x => x.score)
            .Take(topN)
            .Select(x => x.idx)
            .ToArray();
    }
    
    public static double CosineSimilarity(double[] a, double[] b)
    {
        var dot   = a.Zip(b, (x, y) => x * y).Sum();
        var normA = Math.Sqrt(a.Sum(x => x * x));
        var normB = Math.Sqrt(b.Sum(x => x * x));
        return normA == 0 || normB == 0 ? 0 : dot / (normA * normB);
    }
}