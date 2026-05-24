namespace IP.BL.Domain.Tenant;

public interface ITenanted
{
    Guid TenantId { get; set; }
}