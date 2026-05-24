namespace IP.BL.Domain.Tenant;

public interface ITenantResolver
{
    Task<string?> ResolveAsync(string host, string? tenantQuery);
}