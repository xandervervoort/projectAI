using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Quic;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Ideas;

public class Idea : ITenanted
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public bool Visible { get; set; }
    public bool AiFlagged { get; set; }
    public DateTime PostedAt { get; set; }
    public double? QualityScoreAi { get; set; }
    public SurveyTypeIdea Type { get; set; }
    public Topic Topic { get; set; }
    public ContactDetail ContactDetail { get; set; }
    public ICollection<Reaction> Reactions { get; set; }
    public Project Project { get; set; }
    public Session Session { get; set; }
    public ICollection<Emoji> Emojis { get; set; }
    public ICollection<SessionEmoji> EmojiSession { get; set; } = new List<SessionEmoji>();
    public Guid TenantId { get; set; }
    
    public ICollection<Image> Images { get; set; } = new List<Image>();
}