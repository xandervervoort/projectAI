using Google.Cloud.TextToSpeech.V1;

namespace IP.BL.AI.Providers;

public class GoogleTtsProvider : ITtsProvider
{
    private readonly TextToSpeechClient _client;
    
    private static readonly Dictionary<TtsVoiceProfile, string> VoiceNames = new()
    {
        { TtsVoiceProfile.Standard, "en-US-Standard-C" },
        { TtsVoiceProfile.Neutral, "en-US-Standard-C" },
        { TtsVoiceProfile.Studio, "en-US-Studio-O" }
    };

    public GoogleTtsProvider(TextToSpeechClient client)
    {
        _client = client;
    }

    public async Task<byte[]> SynthesizeAsync(string text, TtsVoiceProfile profile,
        CancellationToken cancellationToken = default)
    {
        var voiceName = VoiceNames[profile];
        var languageCode = voiceName[..5];

        var request = new SynthesizeSpeechRequest()
        {
            Input = new SynthesisInput() { Text = text },
            Voice = new VoiceSelectionParams()
            {
                LanguageCode = languageCode,
                Name = voiceName,
            },
            AudioConfig = new AudioConfig()
            {
                AudioEncoding = AudioEncoding.Mp3
            }
        };

        var response = await _client.SynthesizeSpeechAsync(request, cancellationToken);
        return response.AudioContent.ToByteArray();
    }
}