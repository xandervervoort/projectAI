using IP.BL.Domain.Tenant;
using IP.DAL;

namespace IP.UI.MVC.Seeders;

public static class TenantSeeder
{
    public static async Task SeedTennants(IpDbContext dbContext)
    {
        var theClub = new Tenant
        {
        
            Subdomain = "the-club",
            CompanyName = "The Club",
            IsAdmin = true,
        };

        var treeCompany = new Tenant
        {
  
            Subdomain = "tree-company",
            CompanyName = "Tree Company",
            IsAdmin = false,
        };

        dbContext.Tenants.AddRange(theClub, treeCompany);
        dbContext.SaveChanges();
    }
}