using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Ideas;

public class Reaction : ITenanted
{
    [Key]
    public int Id { get; set; }
    public bool Visible { get; set; }
    public bool AiFlagged { get; set; }
    public string Body { get; set; }
    public string Title { get; set; }
    public DateTime PostedAt { get; set; }
    public ContactDetail ContactDetail { get; set; }
    public Session Session { get; set; }
    public Idea Idea { get; set; }
    public ICollection<Emoji> Emojis { get; set; }
    public ICollection<SessionEmoji> EmojiSession { get; set; } = new List<SessionEmoji>();
    public Guid TenantId { get; set; }
}