using IP.BL;
using IP.BL.Domain.Tenant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class HomesController : ControllerBase
{
    private readonly IManager _manager;
    private readonly UserManager<ApplicationUser> _userManager;
    
    public HomesController(IManager manager, UserManager<ApplicationUser> userManager)
    {
        _manager = manager;
        _userManager = userManager;
    }
    
    [HttpGet("GetAllPlatforms")]
    public IActionResult GetPlatforms()
    {
        var platforms = _manager.GetAllPlatforms();

        if (platforms == null || !platforms.Any()) return NotFound();

        return Ok(platforms.Select(p => new
        {
            id = p.Id,
            name = p.Name,
            companyName = p.Tenant.CompanyName,
            subdomain = p.Tenant.Subdomain
        }));
    }
}