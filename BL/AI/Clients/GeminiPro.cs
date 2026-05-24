using Google.Cloud.AIPlatform.V1;
using Microsoft.Extensions.AI;

namespace IP.BL.AI.Clients;

public class GeminiPro : GeminiChatClientBase
{
    public GeminiPro(PredictionServiceClient client, string  endpoint) : base(client, endpoint) {}
    
    protected override GenerationConfig CreateConfig(ChatOptions options)
    {
        return new GenerationConfig
        {
            Temperature = options?.Temperature ?? 0.5f,
            MaxOutputTokens = options?.MaxOutputTokens ?? 4096,
            TopP = options?.TopP ?? 0.8f
        };
    }
    
    protected override IEnumerable<SafetySetting> CreateSafety()
    {
        return new[]
        {
            new SafetySetting { Category = HarmCategory.HateSpeech, Threshold = SafetySetting.Types.HarmBlockThreshold.BlockOnlyHigh },
            new SafetySetting { Category = HarmCategory.DangerousContent, Threshold = SafetySetting.Types.HarmBlockThreshold.BlockOnlyHigh },
            new SafetySetting {Category = HarmCategory.Harassment, Threshold = SafetySetting.Types.HarmBlockThreshold.BlockOnlyHigh }
        };
    } 
}