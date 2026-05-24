using IP.BL;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class OwnersController : ControllerBase
{
    private readonly IManager _manager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly TenantContext _tenantContext;

    public OwnersController(IManager manager, UserManager<ApplicationUser> userManager, IEmailSender emailSender, TenantContext tenantContext)
    {
        _manager = manager;
        _userManager = userManager;
        _emailSender = emailSender;
        _tenantContext = tenantContext;
    }
    
    [Authorize]
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] NewOwnerDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole))
        {
            return Unauthorized();
        }
        
        if (_tenantContext.Tenant == null)
        {
            return Forbid();
        }
        
        var tenant = _manager.GetTenantById(dto.TenantId);

        if (tenant == null) return BadRequest("Tenant not found");
        
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Name = dto.Name,
            TenantId = dto.TenantId
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        
        _userManager.AddToRoleAsync(user, Constans.CompanyRole).Wait();
        
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationLink = Url.Action("ConfirmEmail", "Account",
            new { userId = user.Id, token }, Request.Scheme);
        
        await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
            $"Click here to confirm: <a href='{confirmationLink}'>link</a>");
        
        return Ok(new {user.Name, user.Email});
    }
}