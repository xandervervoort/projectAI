using IP.BL.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace IP.DAL.ProjectRepo;

public class ProjectRepo : IProjectRepo
{
    private readonly IpDbContext _context;

    public ProjectRepo(IpDbContext context)
    {
        _context = context;
    }

    #region Project

    public void PutProject(Project project)
    {
        _context.Project.Update(project);
        _context.SaveChanges();
    }
    //TODO e-hbben wij een topic nodig hier
    public Project GetProjectById(int id)
    {
        return _context.Project
            .Include(p => p.Images)
            .Include(p => p.Topics)
            .SingleOrDefault(p => p.Id == id);
    }

    public void CreateProject(Project project)
    {
        _context.Project.Add(project);
        _context.SaveChanges();
    }
    
    public Project ReadProjectByName(string projectName)
    {
        return _context.Project
            .Include(p => p.Images)
            .Include(p => p.Topics)
            .SingleOrDefault(p => p.Name == projectName);
    }
    //TODO inne waarom tf staat hiet topics
    public Project ReadProjectByNameWithSurveyWithQuestionsWithAnswersAndOptions(string projectName)
    {
        return _context.Project
            .Include(p => p.Surveys)
            .ThenInclude(s => s.Questions)
            .ThenInclude(q => q.Answers)
            .Include(p => p.Topics)
            .Include(p => p.Surveys)
            .ThenInclude(s => s.Questions)
            .ThenInclude(q => q.Options)
            .SingleOrDefault(p => p.Name == projectName);
    }

    #endregion
    
    #region ProjectPrompt

    public ICollection<ProjectPrompt> ReadProjectPromptsByProjectId(int projectId)
    {
        return _context.ProjectPrompt
            .Where(pp => pp.ProjectId == projectId)
            .ToList();
    }
    
    public ProjectPrompt ReadProjectPrompt(int projectId, string service, string promptName)
    {
        return _context.ProjectPrompt.SingleOrDefault(pp => 
            pp.ProjectId == projectId && 
            pp.Service == service && 
            pp.PromptName == promptName);
    }
    
    public void CreateProjectPrompt(ProjectPrompt prompt)
    {
        _context.ProjectPrompt.Add(prompt);
        _context.SaveChanges();
    }

    public void UpdateProjectPrompt(ProjectPrompt prompt)
    {
        _context.ProjectPrompt.Update(prompt);
        _context.SaveChanges();
    }

    public void DeleteProjectPrompt(int id)
    {
        var prompt =  _context.ProjectPrompt.Find(id);
        if (prompt == null) return;
        _context.ProjectPrompt.Remove(prompt);
        _context.SaveChanges();
    }
    
    #endregion
}