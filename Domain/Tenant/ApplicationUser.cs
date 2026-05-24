using Microsoft.AspNetCore.Identity;

namespace IP.BL.Domain.Tenant;

public class ApplicationUser : IdentityUser, ITenanted
{
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; }
    public string Name { get; set; }
}