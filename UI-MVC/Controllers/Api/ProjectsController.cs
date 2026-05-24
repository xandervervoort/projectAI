using System.Text.Json;
using IP.BL;
using IP.BL.Domain.Projects;
using IP.BL.ProjectManager;
using IP.BL.TenantManager;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IManager _manager;
    private readonly IProjectManager  _projectManager;
    private readonly ITenantManager _tenantManager;
    private readonly IStorageService _storageService;

    public ProjectsController(IManager manager, ITenantManager tenantManager, IProjectManager projectManager, IStorageService stroageService)
    {
        _manager = manager;
        _tenantManager = tenantManager;
        _projectManager = projectManager;
        _storageService = stroageService;
    }
    
    [HttpGet]
    public IActionResult GetProjects()
    {
        var projects = _manager.GetAllProjects();

        var dto = projects.Select(p => new ProjectCardDto
        {
            Id = p.Id,
            Name = p.Name,
            State = p.State.ToString(),
            CreatedAt = p.CreatedAt,
            IdeasCount = p.Ideas?.Count ?? 0,
            Participants = p.Surveys.Count
        });

        return Ok(dto);
    }

    [HttpGet("{projectName}")]
    public IActionResult GetProject(string projectName)
    {
        var project = _manager.GetProjectByName(projectName);

        if (project == null) return NotFound();

        var dto = new ProjectDto
        {
            Name = project.Name,
            Introduction = project.Introduction,
            LogoUrl = _storageService.GetUrl(project.LogoUrl),
            Theme = project.Theme.ToString().ToLower(),
            Images = project.Images.Select(i => new ImageDto
            {
                Url = _storageService.GetUrl(i.Url),
                AltText = i.AltText
            }).ToList(),
            
            Topics = project.Topics
                .Select(t => t.Value)
                .ToList()
        };

        return Ok(dto);
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] NewProjectDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        string logoUrl = null;
        var imageList = new List<(string url, string altText)>();

        if (dto.Logo != null)
        {
            logoUrl = await _storageService.UploadAsync(dto.Logo);
        }

        if (dto.Images != null)
        {
            foreach (var file in dto.Images)
            {
                var url = await _storageService.UploadAsync(file);
                imageList.Add((url, file.FileName));
            }
        }

        var topics = JsonSerializer.Deserialize<List<string>>(dto.Topics);
        
        var project = _projectManager.AddProjectWithImages(
            dto.Title,
            dto.Introduction,
            dto.MinAge,
            dto.MaxAge,
            logoUrl,
            imageList,
            topics,
            dto.Theme
        );

        var result = new CreatedProjectDto
        {
            Name = project.Name,
            Id = project.Id
        };

        return Created("", result);
    }
    
    [HttpGet("{projectName}/survey")]
    public IActionResult GetProjectAndSurvey(string projectName)
    {
        var project = _manager.GetProjectAndSurveysByName(projectName);
        
        if (project == null) return NotFound();
        
        var dto = new ProjectSurveyDto
        {
            Id = project.Id,
            Name = project.Name,
            State = project.State.ToString(),
            Survey = project.Surveys.Select(s => new SurveyDto
            {
                Id = s.Id,
            })
        };
        
        return Ok(dto);
    }

    [Authorize]
    [HttpPut]
    public IActionResult UpdateProjectState(UpdateProjectStateDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var updatedProject = _projectManager.UpdateProject(dto.Id, dto.State);
        
        if (updatedProject == null) return NotFound();
        
        if (updatedProject.State.ToString() != dto.State) return BadRequest();
        
        return Ok(updatedProject);
    }
}