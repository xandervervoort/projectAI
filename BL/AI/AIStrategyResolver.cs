namespace IP.BL.AI;

public class AIStrategyResolver
{
    public AIModelProfile Resolve(AITask task, AIComplexity complexity) => (task, complexity) switch
    {
        (AITask.Chat, AIComplexity.Simple) => AIModelProfile.Cheap,
        (AITask.Chat, AIComplexity.Medium) => AIModelProfile.Balanced,
        (AITask.Chat, AIComplexity.Complex) => AIModelProfile.Smart,

        (AITask.Summarization, AIComplexity.Simple) => AIModelProfile.Cheap,
        (AITask.Summarization, _) => AIModelProfile.Balanced,

        (AITask.Reasoning, AIComplexity.Complex) => AIModelProfile.Balanced,
        (AITask.Reasoning, _) => AIModelProfile.Cheap,

        (AITask.Moderation, _) => AIModelProfile.Fast,

        _ => throw new ArgumentException(nameof(task))
    };
}