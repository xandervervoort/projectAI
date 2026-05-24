using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Extensions;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects;

public class ProjectPrompt : ITenanted
{
    [Key] public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; }

    [Required, MaxLength(100)] public string Service { get; set; }
    [Required, MaxLength(100)] public string PromptName { get; set; }

    [MaxLength(200)] public string Tone { get; set; }
    [MaxLength(500)] public string Audience { get; set; }
    public PreservationLevel? Preservation { get; set; }
    [MaxLength(200)] public string WritingStyle { get; set; }
    [MaxLength(1000)] public string Extra { get; set; }

    public Guid TenantId { get; set; }

    [NotMapped]
    public string CompiledExtension
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Tone))
                parts.Add($"Tone: Write in a {Tone} tone.");
            if (!string.IsNullOrWhiteSpace(Audience))
                parts.Add($"Audience: Target Audience {Audience}.");
            if (Preservation.HasValue)
                parts.Add($"Idea Preservation: {Preservation.Value.GetDescription()}.");
            if (!string.IsNullOrWhiteSpace(WritingStyle))
                parts.Add($"Writing Style: {WritingStyle}.");
            if (!string.IsNullOrWhiteSpace(Extra))
                parts.Add($"Extra: {Extra}.");

            return parts.Any() ? string.Join("\n", parts) : null;
        }
    }
}