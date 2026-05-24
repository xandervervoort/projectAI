using IP.BL.Domain.Tenant;

public class TenantResolver : ITenantResolver
{
    public Task<string?> ResolveAsync(string host, string? tenantQuery)
    {
        if (!string.IsNullOrWhiteSpace(tenantQuery))
            return Task.FromResult<string?>(tenantQuery.ToLower());

        var baseDomains = new[] { "localtest.me", "localhost" };

        foreach (var baseDomain in baseDomains)
        {
            if (host.EndsWith("." + baseDomain))
            {
                var subdomain = host[..^(baseDomain.Length + 1)];
                return Task.FromResult<string?>(subdomain.ToLower());
            }
        }

        return Task.FromResult<string?>(null);
    }
}