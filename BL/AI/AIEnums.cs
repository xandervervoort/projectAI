using System.Resources;

namespace IP.BL.AI;

public enum AITask
{
    Chat,
    Summarization,
    Reasoning,
    Moderation
}

public enum AIComplexity
{
    Simple,
    Medium,
    Complex
}

public enum AIModelProfile
{
    Cheap,
    Fast,
    Balanced,
    Smart,
    Creative
}

public enum TtsVoiceProfile 
{
    Standard,
    Neutral,
    Studio
}