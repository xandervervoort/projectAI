using IP.BL.AI;
using IP.BL.AI.Providers;
using Microsoft.Extensions.AI;

namespace IP.UI.MVC.AI;

public class AIStrategyFactory
{
     private readonly AIStrategyResolver _resolver;
     private readonly IAIModelProvider _provider;

     public AIStrategyFactory(AIStrategyResolver resolver, IAIModelProvider provider)
     {
         _resolver = resolver;
         _provider = provider;
     }

     public IChatClient Create(AITask task, AIComplexity complexity)
     {
         var profile = _resolver.Resolve(task, complexity);
         return _provider.Get(profile);
     }
}