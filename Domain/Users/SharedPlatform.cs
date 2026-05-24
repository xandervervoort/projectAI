using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Projects;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Users;

public class SharedPlatform : ITenanted
{
    [Key]
    public int Id { get; set; }
    public String Name { get; set; }
    public Image Logo { get; set; }
    public ICollection<Project> Projects { get; set; }
    [NotMapped] public ICollection<CompanyUser> CompanyUsers { get; set; }

    [NotMapped] public ICollection<SharedPlatformOwner> SharedPlatformOwners { get; set; }
    
    public Guid TenantId { get; set; }
    public Tenant.Tenant Tenant { get; set; }
}