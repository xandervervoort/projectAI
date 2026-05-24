using IP.BL;
using IP.BL.IdeaManager;
using IP.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace IP.UI.MVC.Controllers;

[Route("Idea")]
public class IdeaController : Controller
{
    private readonly IIdeaManager _ideaManager;
    private readonly IManager _manager;
    
    public IdeaController(IIdeaManager ideaManager,  IManager manager)
    {
        _ideaManager = ideaManager;
        _manager = manager;
    }


    [HttpGet]
    public IActionResult Index(string projectName)
    {
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        ViewBag.Project = projectName;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        ViewData[Constans.JongereViewbag] = true;
        return View();
    }

    [HttpGet("{projectname}/Create")]
    public IActionResult Create(string projectName)
    {
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();

        ViewBag.Project = project.Name;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        ViewData[Constans.JongereViewbag] = true;
        return View();
    }
    
    [HttpGet("{projectname}/{id}")]
    public IActionResult Details(int id, string projectName)
    {
        var project = _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();

        ViewBag.Project = project.Name;
        ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
        ViewData[Constans.JongereViewbag] = true;
        return View();
    }

    [HttpGet("MyIdeas")]
    public IActionResult MyIdeas(string projectName)
    {
        var activeProject = HttpContext.Session.GetString("ActiveProjectName");
    
        if (!string.IsNullOrEmpty(activeProject))
        { 
            var project = _manager.GetProjectByName(activeProject);
            if (project != null)
            {
                ViewBag.Project = project.Name;
                ViewData["ProjectTheme"] = project.Theme.ToString().ToLower();
            }
        }
        ViewData[Constans.JongereViewbag] = true;
        return View();
    }
}