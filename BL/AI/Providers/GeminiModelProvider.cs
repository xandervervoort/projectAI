using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace IP.BL.AI.Providers;

public class GeminiModelProvider : IAIModelProvider
{
    private readonly IServiceProvider _serviceProvider;

    public GeminiModelProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IChatClient Get(AIModelProfile modelProfile) => modelProfile switch
    {
        AIModelProfile.Cheap =>     _serviceProvider.GetRequiredKeyedService<IChatClient>("flash-lite"),
        AIModelProfile.Fast =>      _serviceProvider.GetRequiredKeyedService<IChatClient>("flash-lite"),
        AIModelProfile.Balanced =>  _serviceProvider.GetRequiredKeyedService<IChatClient>("flash"),
        AIModelProfile.Smart =>     _serviceProvider.GetRequiredKeyedService<IChatClient>("pro"),
        AIModelProfile.Creative =>  _serviceProvider.GetRequiredKeyedService<IChatClient>("pro"),

        _ => throw new ArgumentException(nameof(modelProfile))
    };
}