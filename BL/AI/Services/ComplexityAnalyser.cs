using IP.UI.MVC.AI;
using Microsoft.Extensions.AI;

namespace IP.BL.AI.Services;

public class ComplexityAnalyser
{
    private readonly IChatClient _client;
    private readonly string _systemPrompt;

    public ComplexityAnalyser(AIStrategyFactory factory, PromptLoader promptLoader)
    {
        _client = factory.Create(AITask.Chat, AIComplexity.Simple);
        _systemPrompt = promptLoader.Get("complexity-clasifier", "system");
    }

    public async Task<AIComplexity> AnalyseAsync(string prompt)
    {
        var wordCount = prompt.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        if (wordCount <= 5 && !prompt.Contains("?")) return AIComplexity.Simple; // Simple greeting

        bool hasCode = prompt.Contains("```");
        bool hasMultipleParts = prompt.Count(c => c == '?') > 1;
        bool isLong = wordCount > 200;

        if (hasCode || (hasMultipleParts && isLong)) return AIComplexity.Complex;
        if (hasMultipleParts || isLong) return AIComplexity.Medium;

        var systemprompt = _systemPrompt;

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemprompt),
            new(ChatRole.User, prompt)
        };
        var response = await _client.GetResponseAsync(messages);
        return response.Text.Trim().ToLower() switch
        {
            "simple"    => AIComplexity.Simple,
            "complex"   => AIComplexity.Complex,
            _           => AIComplexity.Medium
        };
    }
}