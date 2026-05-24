using IP.BL.ContactManager;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Tenant;
using IP.BL.TenantManager;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class ContactsInfoController : ControllerBase
{
    private readonly IContactManager _contact;
    private readonly ITenantManager _tenantManager;
    private readonly TenantContext _tenantContext;

    public ContactsInfoController(IContactManager manager, ITenantManager tenantManager, TenantContext tenantContext)
    {
        _contact = manager;
        _tenantManager = tenantManager;
        _tenantContext = tenantContext;
    }

    [HttpPost]
    public IActionResult AddContact(NewContactDto dto)
    {
        var host = Request.Host.Host;
        var subdomain = host.Split('.')[0];

        var tenant = _tenantContext.Tenant ?? _tenantManager.GetTenantBySubdomain(subdomain);
        if (tenant == null) return BadRequest("Tenant not found");

        var contact = _contact.AddContact(dto.Email, tenant.Id);

        if (contact == null) return BadRequest();

        var createdContact = new CreatedContact
        {
            Id = contact.Id,
        };

        return Created(uri: String.Empty, createdContact);
    }
}