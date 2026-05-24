namespace IP.BL.AI.Providers;

public interface ITtsProvider
{
    Task<byte[]> SynthesizeAsync(string text, TtsVoiceProfile profile, CancellationToken cancellationToken = default);
}