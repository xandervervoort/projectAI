using IP.BL.Domain.Tenant;
using IP.BL.OptionManager;
using IP.BL.TenantManager;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class OptionsController : ControllerBase
{
    private readonly IOptionManager _optionManager;
    private readonly ITenantManager _tenantManager;
    private readonly TenantContext _tenantContext;

    public OptionsController(IOptionManager optionManager, ITenantManager tenantManager, TenantContext tenantContext)
    {
        _optionManager = optionManager;
        _tenantManager = tenantManager;
        _tenantContext = tenantContext;
    }

    [Authorize]
    [HttpPost]
    public IActionResult CreateOptions(NewOptionListDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var host = Request.Host.Host;
        var subdomain = host.Split('.')[0];

        var tenant = _tenantContext.Tenant ?? _tenantManager.GetTenantBySubdomain(subdomain);
        if (tenant == null) return BadRequest("Tenant not found");

        var result = new List<CreatedOptionDto>();
        
        foreach (var option in dto.Options)
        {
            var createdOption = _optionManager.AddOption(option.Value, option.QuestionId, tenant.Id);
            
            if (createdOption == null) return BadRequest();
            
            result.Add(new CreatedOptionDto
            {
                Id = createdOption.Id,
            });
        }

        return Created(uri: String.Empty, result);
    }

    [Authorize]
    [HttpPut]
    public IActionResult UpdateOptions(PutOptionListDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        foreach (var option in dto.Options)
        {
            var optionToUpdate = _optionManager.GetOptionById(option.Id);
            
            if (optionToUpdate == null) return NotFound();
            
            optionToUpdate.Value = option.Value;
            
            _optionManager.UpdateOption(optionToUpdate);
        }
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public IActionResult DeleteOption(int id)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var option = _optionManager.GetOptionById(id);
        
        if (option == null) return NotFound();
        
        _optionManager.DeleteOption(option);
        
        return NoContent();
    }
}