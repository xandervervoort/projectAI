using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Ideas;

public class Session : ITenanted
    
{
    [Key]
    public int Id { get; set; }
    public bool IsActive { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Value { get; set; }
    public ICollection<Reaction> Reactions { get; set; }
    public ICollection<Idea> Ideas { get; set; }
    public Survey Survey { get; set; }
    public ICollection<Emoji> Emojis { get; set; }
    public Guid TenantId { get; set; }
}