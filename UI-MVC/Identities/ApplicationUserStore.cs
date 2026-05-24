using IP.BL.Domain.Tenant;
using IP.DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace IP.UI.MVC.Identities;

public class ApplicationUserStore(IpDbContext context, TenantContext tenantContext, IdentityErrorDescriber? describer = null)
    : UserStore<ApplicationUser>(context, describer);