using IP.BL.Domain.Tenant;
using IP.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace IP.UI.MVC.Middleware;

public class TenantMiddleware : IMiddleware
{
    private readonly TenantContext _tenantContext;
    private readonly IpDbContext _db;
    private readonly ITenantResolver _resolver;

    public TenantMiddleware(
        TenantContext tenantContext,
        IpDbContext db,
        ITenantResolver resolver)
    {
        _tenantContext = tenantContext;
        _db = db;
        _resolver = resolver;
    }


    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var host = context.Request.Host.Host.ToLower();
        var tenantQuery = context.Request.Query["tenant"].ToString();
        
        if (string.IsNullOrWhiteSpace(tenantQuery))
        {
            tenantQuery = context.Request.Cookies["tenant"];
        }

        var subdomain = await _resolver.ResolveAsync(host, tenantQuery);
        if (!string.IsNullOrWhiteSpace(subdomain))
        {
            context.Response.Cookies.Append("tenant", subdomain, new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                IsEssential = true
            });
        }
        
        if (string.IsNullOrWhiteSpace(subdomain))
        {
            await next(context);
            return;
        }
        
        subdomain = subdomain.Split('.')[0];

        var tenant = await _db.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Subdomain.ToLower() == subdomain);

        if (tenant == null)
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync($"Tenant '{subdomain}' not found");
            return;
        }

        _tenantContext.Tenant = tenant;
        
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userTenant = context.User.FindFirst("subdomain")?.Value?.ToLower();

            if (!string.IsNullOrEmpty(userTenant) &&
                userTenant != subdomain)
            {
                context.Response.Redirect("/Identity/Account/Login");
                return;
            }
        }

        await next(context);
    }

}