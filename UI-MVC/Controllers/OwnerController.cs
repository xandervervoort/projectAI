using IP.BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers;

[Route("Owner")]
public class OwnerController : Controller
{
    private readonly IManager _manager;

    public OwnerController(IManager manager)
    {
        _manager = manager;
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