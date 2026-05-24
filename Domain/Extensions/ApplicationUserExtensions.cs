using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Extensions;

public static class ApplicationUserExtensions
{
    public static string GetSubdomain(this ApplicationUser user) => user.Tenant?.Subdomain;
}