using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Surveys;

public class Survey : ITenanted
{
    [Key]
    public int Id { get; set; }
    public SurveyType Type { get; set; }
    public ICollection<Question> Questions { get; set; }
    public ICollection<Session> Sessions { get; set; }
    public Project Project { get; set; }
    public Guid TenantId { get; set; }
    public bool OptIn { get; set; }
}