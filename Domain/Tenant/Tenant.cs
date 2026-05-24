using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace IP.BL.Domain.Tenant;

public class Tenant
{
    public Guid Id { get; set; }
    
    public string Subdomain { get; set; }
    public string CompanyName { get; set; }
    public string ColorScheme { get; set; } //Note this if for the pallet chosen by the company

    public string Logo { get; set; }
    //can add more if needed from tenants
    public bool IsAdmin { get; set; }
}

public class AvailableTennants
{
    public const string SectionName = nameof(AvailableTennants);
    public Tenant[] Tenants { get; set; }
}

public class AvailableTenantsSetup(IConfiguration configuration) : IConfigureOptions<AvailableTennants>
{
    public void Configure(AvailableTennants options)
    {
        //TODO problem met bind
        //configuration.GetSection(AvailableTennants.SectionName).Bind(options);
    }
}

public class TenantContext
{
    public Tenant Tenant { get; set; } = null;

    public bool IsAdminTenant =>
        Tenant?.IsAdmin == true;
}

public static class TenantExtensions
{
    public static IServiceCollection AddTenantContext(this IServiceCollection services)
    {
        services.AddScoped<TenantContext>();
        //services.AddTransient<Tenant>(s => s.GetRequiredService<TenantContext>().Tenant);
        services.AddSingleton<IConfigureOptions<AvailableTennants>, AvailableTenantsSetup>();
        return services;
    }
}