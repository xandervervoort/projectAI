using System.Runtime.CompilerServices;
using Google.Cloud.AIPlatform.V1;
using Microsoft.Extensions.AI;
using Type = System.Type;

namespace IP.BL.AI.Clients;

public abstract class GeminiChatClientBase : IChatClient
{
    protected readonly PredictionServiceClient _client;
    protected readonly string _endpoint;

    public GeminiChatClientBase(PredictionServiceClient client,  string endpoint)
    {
        _client = client; 
        _endpoint = endpoint;
    }
    
    public ChatClientMetadata Metadata { get; } = new ChatClientMetadata("Gemini", null, "Google");
    
    protected abstract GenerationConfig CreateConfig(ChatOptions options);
    protected abstract IEnumerable<SafetySetting> CreateSafety();

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions options = null,
        CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(messages, options);
        var response = await _client.GenerateContentAsync(request, cancellationToken: cancellationToken);
        var text = response.Candidates[0].Content.Parts[0].Text;

        return new ChatResponse(new ChatMessage(ChatRole.Assistant, text));
    }
    protected GenerateContentRequest BuildRequest(IEnumerable<ChatMessage> messages, ChatOptions options)
    {
        var request = new GenerateContentRequest
        {
            Model = _endpoint,
            GenerationConfig = CreateConfig(options),
        };
        
        request.SafetySettings.AddRange(CreateSafety());

        foreach (var msg in messages)
        {
            if (msg.Role == ChatRole.System)
            {
                request.SystemInstruction = new Content { Parts = { new Part { Text = msg.Text ?? "" } } };
                continue;
            }
            
            request.Contents.Add(new Content
            {
                Role = msg.Role == ChatRole.Assistant ? "model" : "user",
                Parts = { new Part { Text = msg.Text ?? ""} }
            });
        }
        
        return request;
    }
    
    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var request = BuildRequest(messages, options);
        var stream = _client.StreamGenerateContent(request);

        await foreach (var response in stream.GetResponseStream().WithCancellation(cancellationToken))
        {
            var text = response.Candidates[0].Content.Parts[0].Text;
            yield return new ChatResponseUpdate(ChatRole.Assistant, text);
        }
    }

    public object GetService(Type serviceType, object serviceKey = null) =>
        serviceType.IsInstanceOfType(this) ? this : null;
    
    public void Dispose() {}
}