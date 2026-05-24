using Google.Cloud.AIPlatform.V1;
using Microsoft.Extensions.AI;

namespace IP.BL.AI.Clients;

public class GeminiFlash : GeminiChatClientBase
{
    public GeminiFlash(PredictionServiceClient client, string  endpoint) : base(client, endpoint) {}
    
    protected override GenerationConfig CreateConfig(ChatOptions options)
    {
        return new GenerationConfig
        {
            Temperature = options?.Temperature ?? 0.7f,
            MaxOutputTokens = options?.MaxOutputTokens ?? 2048,
            TopP = options?.TopP ?? 0.9f
        };
    }
    
    protected override IEnumerable<SafetySetting> CreateSafety()
    {
        return new[]
        {
            new SafetySetting { Category = HarmCategory.HateSpeech, Threshold = SafetySetting.Types.HarmBlockThreshold.BlockOnlyHigh },
            new SafetySetting { Category = HarmCategory.DangerousContent, Threshold = SafetySetting.Types.HarmBlockThreshold.BlockOnlyHigh }
        };
    }
}