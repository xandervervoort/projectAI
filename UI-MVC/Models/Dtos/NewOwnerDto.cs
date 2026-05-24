namespace IP.UI.MVC.Models.Dtos;

public class NewOwnerDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public Guid TenantId { get; set; }
}