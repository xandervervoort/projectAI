using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Ideas;

public class ContactDetail : ITenanted
{
    [Key]
    public int Id { get; set; }
    [Required]
    public String Email {get; set; }
    public ICollection<Idea> Ideas { get; set; }
    public ICollection<Reaction> Reactions { get; set; }

    public Answer? Answer { get; set; }
    [Required]
    public Guid TenantId { get; set; }
}