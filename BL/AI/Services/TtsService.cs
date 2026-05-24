using Google.Cloud.TextToSpeech.V1;
using IP.BL.AI.Providers;

namespace IP.BL.AI.Services;

public class TtsService
{
    private readonly ITtsProvider _provider;

    public TtsService(ITtsProvider provider)
    {
        _provider = provider;
    }

    public Task<byte[]> SpeakAsync(string text, TtsVoiceProfile profile = TtsVoiceProfile.Neutral,
        CancellationToken cancellationToken = default)
    => _provider.SynthesizeAsync(text, profile, cancellationToken);
   
}