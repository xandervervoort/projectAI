using IP.BL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers;

[Route("Survey")]
public class SurveyController : Controller
{
    private readonly IManager _manager;
    
    public SurveyController(IManager manager)
    {
        _manager = manager;
    }
    
    [HttpGet("{projectName}")]
    public IActionResult Index(string companyName, string projectName)//als je companyname weg doet macheert die niet meer for some reason
    {
        if (Request.Cookies["survey_completed"] == "true")
        {
            return RedirectToAction("Index", "Project", 
                new
                {
                    projectName = projectName
                });
        }
        
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        ViewBag.Project = projectName;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        ViewData[Constans.JongereViewbag] = true;
        return View();
    }
    
    [Authorize]
    [HttpGet("{projectName}/Create")]
    public IActionResult Create(string projectName)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        return View();
    }

    [Authorize]
    [HttpGet("{projectName}/Answers")]
    public IActionResult Details(string projectName)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        
        return View();
    }
    
    [Authorize]
    [HttpGet("{projectName}/Edit")]
    public IActionResult Edit(string projectName)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        
        return View();
    }
}