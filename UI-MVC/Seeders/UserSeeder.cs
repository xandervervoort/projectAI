using IP.BL.Domain.Tenant;
using IP.BL.TenantManager;
using Microsoft.AspNetCore.Identity;

namespace IP.UI.MVC.Seeders;

public static class UserSeeder
{
    public static async Task SeedUsers(UserManager<ApplicationUser> userManager, ITenantManager tenantManager)
    {
        var treeCompany = tenantManager.GetTenantBySubdomain("tree-company");
        var theClub = tenantManager.GetTenantBySubdomain("the-club");

        #region Users
        
        var theClubUser = new ApplicationUser
        {
            Email = "admin@theclub.com",
            UserName = "admin@theclub.com",
            TenantId = theClub.Id,
            EmailConfirmed = true,
        };
        userManager.CreateAsync(theClubUser, "Admin123!").Wait();
        
        var treeCompanyUser = new ApplicationUser
        {
            Email = "admin@tree-company.com",
            UserName = "admin@tree-company.com",
            TenantId = treeCompany.Id,
            EmailConfirmed = true,
        };
        userManager.CreateAsync(treeCompanyUser, "Treecompany123!").Wait();

        #endregion
        
        userManager.AddToRoleAsync(theClubUser, Constans.TheClubRole).Wait();
        userManager.AddToRoleAsync(treeCompanyUser, Constans.CompanyRole).Wait();
    }

    public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
    {
        var theClubRole = new IdentityRole
        {
            Name = Constans.TheClubRole
        };
        roleManager.CreateAsync(theClubRole).Wait();

        var companyRole = new IdentityRole
        {
            Name = Constans.CompanyRole
        };
        roleManager.CreateAsync(companyRole).Wait();
    }
}