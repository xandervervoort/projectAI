using System.ComponentModel;
using Google.Cloud.AIPlatform.V1;
using Microsoft.Extensions.Configuration;

namespace IP.BL.AI.Providers;

public class GeminiEmbeddingProvider : IEmbeddingProvider
{
    private readonly PredictionServiceClient _client;
    private readonly string _endpoint;

    public GeminiEmbeddingProvider(PredictionServiceClient client, IConfiguration configuration)
    {
        _client = client;
        
        var project = configuration["Google:ProjectId"] 
                      ?? throw new InvalidEnumArgumentException("Gemini:ProjectId is not configured");
        var location = configuration["Google:EmbeddingLocation"] ?? "us-central1";
        var model = configuration["Google:Models:EmbeddingModel"] ?? "text-embedding-004";
        _endpoint = $"projects/{project}/locations/{location}/publishers/google/models/{model}";
    }


    public async Task<double[][]> GetEmbeddingAsync(IReadOnlyList<string> input, CancellationToken cancellationToken = default)
    {
        var instances = input
            .Select(t => Google.Protobuf.WellKnownTypes.Value.ForStruct(
                new Google.Protobuf.WellKnownTypes.Struct
            {
                Fields = { { "content", Google.Protobuf.WellKnownTypes.Value.ForString(t) } }
            }))
            .ToList();
        
        var response = await _client.PredictAsync(_endpoint, instances, null, cancellationToken);
        
        return response.Predictions
            .Select(p => p.StructValue
                .Fields["embeddings"]
                .StructValue.Fields["values"]
                .ListValue.Values
                .Select(v => v.NumberValue)
                .ToArray())
            .ToArray();
    }
}