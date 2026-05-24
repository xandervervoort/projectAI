using IP.BL.Domain.Tenant;

namespace IP.DAL.TenantRepo;

public class TenantRepository :  ITenantRepository
{
    private readonly IpDbContext _context;

    public TenantRepository(IpDbContext context)
    {
        _context = context;
    }
    
    public Tenant ReadTenantBySubdomain(string subdomain)
    {
        return _context.Tenants.SingleOrDefault(t => t.Subdomain == subdomain);
    }
}