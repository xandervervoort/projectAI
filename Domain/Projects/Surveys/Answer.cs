using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Surveys;

public class Answer : ITenanted
{
    [Key]
    public int Id { get; set; }
    public string Value { get; set; }
    public DateTime Date { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; }
    public int? ContactInfoId { get; set; }
    public ContactDetail? Contact { get; set; }
    public Guid TenantId { get; set; }
}