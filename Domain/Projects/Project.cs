using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;

namespace IP.BL.Domain.Projects;

public class Project :  ITenanted
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public StateType State { get; set; }
    public string LogoUrl { get; set; }
    public ICollection<Image> Images { get; set; } = new List<Image>();
    public double TotalAiCost { get; set; }
    public string Introduction { get; set; }
    [Required]
    public int MinAge { get; set; }
    [Required]
    public int MaxAge { get; set; }
    
    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
    public DateOnly LastChanged { get; set; }
    public DateOnly CreatedAt { get; set; }
    public DateOnly EndDate { get; set; }
    public ThemeType Theme { get; set; }
    public ICollection<Idea> Ideas { get; set; }
    [NotMapped] public ICollection<SocialMediaPost> SocialMediaPosts { get; set; }
    public ICollection<Survey> Surveys { get; set; }
    public SharedPlatform SharedPlatform { get; set; }
    [Required]
    public Guid TenantId { get; set; }
    public ICollection<ProjectPrompt> ProjectPrompts { get; set; } = new List<ProjectPrompt>();
}