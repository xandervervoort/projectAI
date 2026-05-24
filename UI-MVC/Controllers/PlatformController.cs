using IP.BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers;

[Authorize]
[Route("Platform")]
public class PlatformController : Controller
{
    private readonly IManager _manager;

    public PlatformController(IManager manager)
    {
        _manager = manager;
    }

    [Authorize]
    [HttpGet]
    public IActionResult Index()
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole)) 
        {
            return Unauthorized();
        }
        
        return View();
    }
    
    [Authorize]
    [HttpGet("MarkedIdeas")]
    public IActionResult MarkedIdeas()
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        return View();
    }
    
    [Authorize]
    [HttpGet("Create")]
    public IActionResult Create()
    {
        if (!User.IsInRole(Constans.TheClubRole))
        {
            return Unauthorized();
        }
        return View();
    }
}