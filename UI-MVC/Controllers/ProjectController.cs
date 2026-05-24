using IP.BL;
using IP.BL.Domain.Projects;
using IP.BL.ProjectManager;
using IP.BL.SessionManager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers;

[Route("Project")]
public class ProjectController : Controller
{
    private readonly IManager _manager;
    private readonly ISessionManager _sessionManager;
    private readonly IProjectManager _projectManager;

    public ProjectController(IManager manager,  IProjectManager projectManager, ISessionManager sessionManager)
    {
        _manager = manager;
        _projectManager = projectManager;
        _sessionManager = sessionManager;
    }
    
    [HttpGet("{projectName}")]
    public IActionResult Index(string projectName)
    {
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();

        var cookieValue = Request.Cookies.TryGetValue(Constans.JongereCoekie, out var existing)
            ? existing : null;

        var session = cookieValue != null ? _sessionManager.GetSessionByValue(cookieValue) : null;

        if (session == null)  // no cookie OR stale cookie pointing to deleted session
        {
            var value = Guid.NewGuid().ToString();
            Response.Cookies.Append(Constans.JongereCoekie, value, new CookieOptions
            {
                Expires     = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly    = true,
                IsEssential = true,
            });
            _manager.AddSesion(value, Constans.JongereCoekie);
        }

        //zorgen dat thema behouden blijft voor heel het project
        HttpContext.Session.SetString("ActiveProjectName", projectName);
        
        ViewBag.Project = projectName;
        ViewData[Constans.JongereViewbag] = true;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        return View();
    }

    [Authorize]
    [HttpGet("Create")]
    public IActionResult Create()
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        return View();
    }
    
    [Authorize]
    [HttpGet("Admin/{projectName}")]
    public IActionResult Admin(string projectName)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var project = _manager.GetProjectByName(projectName);
        
        if (project == null) return NotFound();

        ViewBag.ProjectName = projectName;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        return View();
    }

    [Authorize]
    [HttpGet("Admin/{projectName}/Prompts")]
    public IActionResult PromptSettings(string projectName)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var project = _projectManager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        var prompts = _projectManager.GetProjectPrompts(project.Id);

        ViewBag.ProjectName = projectName;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        return View(prompts);
    }

    [Authorize]
    [HttpGet("Admin/{projectName}/Prompts/Edit")]
    public IActionResult PromptEdit(string projectName, string service, string promptName)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var project = _projectManager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        var existing = _projectManager.GetProjectPrompt(project.Id, service, promptName)
            ?? new ProjectPrompt
            {
                ProjectId = project.Id,
                Service = service,
                PromptName = promptName
            };
        
        ViewBag.ProjectName = projectName;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        return View(existing);
    }

    [Authorize]
    [HttpPost("Admin/{projectName}/Prompts/Edit")]
    public IActionResult PromptEdit(string projectName, string service, string promptName, string tone,
        string audience, PreservationLevel preservation, string writingStyle, string extra)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var project = _projectManager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        _projectManager.AddOrUpdateProjectPrompt(project.Id, service, promptName, tone, audience, 
            preservation, writingStyle, extra);
        
        return RedirectToAction(nameof(PromptSettings), new { projectName });
    }

    [Authorize]
    [HttpPost("Admin/{projectName}/Prompts/Delete/{id:int}")]
    public IActionResult PromptDelete(string projectName, int id)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        _projectManager.DeleteProjectPrompt(id);
        return RedirectToAction(nameof(PromptSettings), new { projectName });
    }
}