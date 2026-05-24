using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects;

public class SocialMediaPost : ITenanted
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; }
    public DateOnly DatePosted { get; set; }
    public string Body { get; set; }
    public PlatformType Platform { get; set; }
    [NotMapped] public Project Project { get; set; }
    public Guid TenantId { get; set; }
}