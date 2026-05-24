using IP.BL.Domain.Tenant;

namespace IP.BL.TenantManager;

public interface ITenantManager
{
    #region Tenant
    Tenant GetTenantBySubdomain(string subdomain);
    #endregion
}