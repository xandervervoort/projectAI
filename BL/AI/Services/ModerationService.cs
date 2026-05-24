using System.ComponentModel;
using IP.UI.MVC.AI;
using Microsoft.Extensions.AI;

namespace IP.BL.AI.Services;

public enum ModerationReason
{
    [Description("Your post contains offensive language.")]
    OffensiveLanguage,
    [Description("Your post contains repetitive content.")]
    RepetitiveContent,
    [Description("Your post contains malicious intent.")]
    MaliciousIntent,
    [Description("Your post contains a personal attack.")]
    PersonalAttack,
    [Description("Your post contains Advertisements.")]
    Advertisement,
    [Description("Your post contains hate speech.")]
    HateSpeech,
}

public class ModerationResult
{
    public bool IsFlagged { get; init; }
    public bool HasOriginalIdea { get; init; }
    public int QualityScore { get; init; }
    public string? TitleTip { get; init; }
    public string? BodyTip { get; init; }
    public IReadOnlyList<ModerationReason> TitleReasons { get; init; } = [];
    public IReadOnlyList<ModerationReason> BodyReasons { get; init; } = [];
    public IReadOnlyList<ModerationReason> Reasons =>
    TitleReasons.Concat(BodyReasons).Distinct().ToList();
    public IReadOnlyList<String> FlaggedFields { get; init; } = [];
    
}

public class ModerationService
{
    private readonly IChatClient _client;
    private readonly string _ideaSystemPrompt;
    private readonly string _reactionSystemPrompt;

    public ModerationService(AIStrategyFactory factory, PromptLoader prompts)
    {
        _client = factory.Create(AITask.Moderation, AIComplexity.Simple);
        _ideaSystemPrompt = prompts.Get("moderation", "moderation-idea");
        _reactionSystemPrompt = prompts.Get("moderation", "moderation-reaction");
    }

    public Task<ModerationResult> ModerateIdeaAsync(string title, string body)
        => ModerateAsync(title, body, _ideaSystemPrompt, titleCounts: true);

    // Used for reactions (title is optional and does NOT affect quality score)
    public Task<ModerationResult> ModerateReactionAsync(string? title, string body)
        => ModerateAsync(title ?? string.Empty, body, _reactionSystemPrompt, titleCounts: false);
    
    private async Task<ModerationResult> ModerateAsync(string title, string body, string systemPrompt, bool titleCounts)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, $"TITLE: {title}\nBODY: {body}")
        };

        var result = await _client.GetResponseAsync(messages);
        var text = result.Text.Trim();

        // OK path — no flagged content, but may still have a low quality score
        if (text.StartsWith("OK", StringComparison.OrdinalIgnoreCase))
        {
            var parts = text.Split(';');
            int qualityScore = SafeParseInt(parts.ElementAtOrDefault(1));
            string? titleTip = titleCounts ? ParseTip(parts, "TITLE_TIP") : null;
            string? bodyTip  = ParseTip(parts, "BODY_TIP");

            return new ModerationResult
            {
                IsFlagged       = false,
                HasOriginalIdea = true,
                QualityScore    = qualityScore,
                TitleTip        = titleTip,
                BodyTip         = bodyTip,
            };
        }

        // Flagged path
        if (!text.Contains("FLAGGED_TITLE", StringComparison.OrdinalIgnoreCase))
        {
            // Unexpected response format — fail safe
            return new ModerationResult { IsFlagged = false, HasOriginalIdea = true, QualityScore = 0 };
        }

        var flagParts = text.Split(';');

        bool hasOriginalIdea     = GetSegment(flagParts, "ORIGINAL").Equals("yes", StringComparison.OrdinalIgnoreCase);
        int  qualityScoreFlagged = SafeParseInt(flagParts.ElementAtOrDefault(1));
        string? titleTipFlagged  = titleCounts ? ParseTip(flagParts, "TITLE_TIP") : null;
        string? bodyTipFlagged   = ParseTip(flagParts, "BODY_TIP");
        var titleReasons         = ParseReasons(GetSegment(flagParts, "FLAGGED_TITLE"));
        var bodyReasons          = ParseReasons(GetSegment(flagParts, "FLAGGED_BODY"));

        var flaggedFields = new List<string>();
        if (titleReasons.Any()) flaggedFields.Add("title");
        if (bodyReasons.Any())  flaggedFields.Add("body");

        return new ModerationResult
        {
            IsFlagged       = titleReasons.Any() || bodyReasons.Any(),
            HasOriginalIdea = hasOriginalIdea,
            QualityScore    = qualityScoreFlagged,
            TitleTip        = titleTipFlagged,
            BodyTip         = bodyTipFlagged,
            TitleReasons    = titleReasons,
            BodyReasons     = bodyReasons,
            FlaggedFields   = flaggedFields,
        };
    }
    
    private static string? ParseTip(string[] parts, string key)
    {
        foreach (var part in parts)
        {
            var trimmed = part.Trim();
            if (trimmed.StartsWith(key + ":", StringComparison.OrdinalIgnoreCase))
            {
                var value = trimmed[(key.Length + 1)..].Trim();
                return value.Equals("NONE", StringComparison.OrdinalIgnoreCase) ? null : value;
            }
        }
        return null;
    }
    
    private static string GetSegment(string[] parts, string key)
    {
        foreach (var part in parts)
        {
            var trimmed = part.Trim();
            if (trimmed.StartsWith(key + ":", StringComparison.OrdinalIgnoreCase))
                return trimmed[(key.Length + 1)..].Trim();
        }
        return string.Empty;
    }
    
    private static int SafeParseInt(string? s)
        => int.TryParse(s?.Trim(), out var v) ? v : 0;

    private static List<ModerationReason> ParseReasons(string raw)
    {
        if (raw.Equals("NONE", StringComparison.OrdinalIgnoreCase)) return [];
        return raw.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(r => r.Trim() switch
        {
            "OFFENSIVE_LANGUAGE"    => ModerationReason.OffensiveLanguage,
            "REPETITIVE_CONTENT"    => ModerationReason.RepetitiveContent,
            "MALICIOUS_INTENT"      => ModerationReason.MaliciousIntent,
            "PERSONAL_ATTACK"       => ModerationReason.PersonalAttack,
            "ADVERTISEMENT"         => ModerationReason.Advertisement,
            "HATE_SPEECH"           => ModerationReason.HateSpeech,
            _                       => ModerationReason.OffensiveLanguage
        })
        .Distinct()
        .ToList();
    }
}