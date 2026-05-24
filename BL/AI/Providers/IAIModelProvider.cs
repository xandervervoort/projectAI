using Microsoft.Extensions.AI;

namespace IP.BL.AI.Providers;

public interface IAIModelProvider
{
    IChatClient Get(AIModelProfile modelProfile);
}