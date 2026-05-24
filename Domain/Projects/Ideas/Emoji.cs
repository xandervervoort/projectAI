using System.ComponentModel.DataAnnotations;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Ideas;

public class Emoji : ITenanted
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public int Count { get; set; }
    public Idea Idea { get; set; }
    public Reaction Reaction { get; set; }
    public Session Session { get; set; }
    public Guid TenantId { get; set; }
}