using IP.BL.Domain.Tenant;

namespace IP.BL.Domain.Users;

public class Owner
{
    public int Id { get; set; }

    public string ApplicationUserId { get; set; }
    public ApplicationUser ApplicationUser { get; set; }

    public Guid TenantId { get; set; }
}