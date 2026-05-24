using IP.BL.Domain.Tenant;
using IP.DAL;
using IP.DAL.TenantRepo;

namespace IP.BL.TenantManager;

public class TenantManager : ITenantManager
{
    private readonly ITenantRepository _repository;

    public TenantManager(ITenantRepository repository)
    {
       _repository = repository;
    }

    #region Tenant
    public Tenant GetTenantBySubdomain(string subdomain)
    {
        return _repository.ReadTenantBySubdomain(subdomain);
    }
    #endregion
}