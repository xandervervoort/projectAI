using System.ComponentModel.DataAnnotations;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Surveys;

public class Question : ITenanted
{
    [Key]
    public int Id { get; set; }
    public QuestionType Type { get; set; }
    public string QuestionTitle { get; set; }
    public bool IsRequired { get; set; }
    
    public ICollection<Image> Images { get; set; } = new List<Image>();
    public ICollection<Answer> Answers { get; set; }
    public ICollection<Option> Options { get; set; }
    public Survey Survey { get; set; }
    public Guid TenantId { get; set; }
}