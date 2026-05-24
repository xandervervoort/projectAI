using IP.BL.Domain.Tenant;

namespace IP.DAL.TenantRepo;

public interface ITenantRepository
{
    Tenant ReadTenantBySubdomain(string subdomain);
}