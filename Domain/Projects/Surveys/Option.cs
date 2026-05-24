using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Surveys;

public class Option : ITenanted
{
    [Key]
    public int Id { get; set; }
    public string Value { get; set; }
    public Question Question { get; set; }
    public Guid TenantId { get; set; }
}