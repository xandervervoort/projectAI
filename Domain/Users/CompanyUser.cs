using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Tenant;
using Microsoft.AspNetCore.Identity;

namespace IP.BL.Domain.Users;

public class CompanyUser : IdentityUser, ITenanted
{
    [Key]
    public int Id { get; set; }
    public override string Email { get; set; }
    public override string UserName { get; set; }
    public override string PasswordHash { get; set; }
    public SharedPlatform SharedPlatform { get; set; }
    public Guid TenantId { get; set; }
}