using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Projects.Ideas;

public class SessionEmoji : ITenanted
{
    public int Id { get; set; }
    public string SessionValue { get; set; }
    public string EmojiName { get; set; }
    public int? IdeaId { get; set; }
    public Idea Idea { get; set; }
    public int? ReactionId { get; set; }
    public Reaction Reaction { get; set; }
    public Guid TenantId { get; set; }
}