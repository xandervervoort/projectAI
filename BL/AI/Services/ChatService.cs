using IP.BL.AI.Providers;
using Microsoft.Extensions.AI;

namespace IP.BL.AI.Services;

public class ChatService
{
    private readonly AIStrategyResolver _resolver;
    private readonly IAIModelProvider _provider;
    private readonly ComplexityAnalyser _analyser;

    public ChatService(AIStrategyResolver resolver, IAIModelProvider provider,  ComplexityAnalyser analyser)
    {
        _resolver = resolver;
        _provider = provider;
        _analyser = analyser;
    }

    public async Task<ChatResponse> ExecuteAsync(IEnumerable<ChatMessage> messages, AITask task)
    {
        var userMessage = messages.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? string.Empty;
        AIComplexity complexity = await _analyser.AnalyseAsync(userMessage);
        
        var profile = _resolver.Resolve(task, complexity);
        var client = _provider.Get(profile);
        
        return await client.GetResponseAsync(messages);
    }
}