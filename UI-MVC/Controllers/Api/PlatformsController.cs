using IP.BL;
using IP.BL.Domain.Extensions;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class PlatformsController : ControllerBase
{
    private readonly IManager _manager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly TenantContext _tenantContext;

    public PlatformsController(IManager manager, UserManager<ApplicationUser> userManager, TenantContext tenantContext)
    {
        _manager = manager;
        _userManager = userManager;
        _tenantContext = tenantContext;
    }
    
    [Authorize]
    [HttpGet("projects")]
    public IActionResult GetProjects()
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var projects = _manager.GetAllProjects();

        if (projects == null || !projects.Any()) return NotFound();

        return Ok(projects.Select(p => new GetProjectDtoForPlatform
        {
            Id = p.Id,
            Name = p.Name,
            State = p.State.ToString(),
            LastChanged = p.LastChanged.ToString("yyyy-MM-dd"),
            CreatedAt = p.CreatedAt.ToString("yyyy-MM-dd"),
            EndDate = p.EndDate.ToString("yyyy-MM-dd"),
            IdeasCount = p.Ideas.Count,
            Participants = p.Surveys.Sum(s => s.Sessions.Count) 
        }
        ));
    }

    [Authorize]
    [HttpPost("Create")]
    public IActionResult Create([FromBody] NewPlatformDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        
        if (!_tenantContext.IsAdminTenant)
            return Unauthorized();

        if (_manager.GetTenantBySubdomain(dto.Subdomain) != null)
            return BadRequest("Subdomain already exists");

        var tenant = _manager.AddTenant(dto.Subdomain, dto.Name);

        _manager.AddPlatform(dto.Name, tenant.Id);

        return Ok(new
        {
            tenantId = tenant.Id,
            subdomain = tenant.Subdomain
        });
    }

    [Authorize]
    [HttpGet("flagged-ideas")]
    public IActionResult GetFlaggedIdeas()
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var ideas = _manager.GetAllFlaggedIdeas();
        return Ok(ideas.Select(i => new GetIdeaDto
        {
            Id = i.Id,
            Title = i.Title,
            Body = i.Body,
            AiFlagged =  i.AiFlagged,
            PostedAt =  i.PostedAt,
            Topic = i.Topic.Value,
            Visible =  i.Visible,
            Type = i.Type,
            QualityScoreAi = i.QualityScoreAi
        }));
    }

    [Authorize]
    [HttpPut("ideas/{id}/approve")]
    public IActionResult ApproveIdea(int id)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        try
        {
            _manager.ApproveIdea(id);
            return NoContent();
        }
        catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [Authorize]
    [HttpDelete("ideas/{id}/delete")]
    public IActionResult DeleteIdea(int id)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        try
        {
            _manager.DeleteIdea(id);
            return NoContent();
        } catch (KeyNotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}