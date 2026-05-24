using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Ideas;
using IP.DAL.ProjectRepo;

namespace IP.BL.ProjectManager;

public class ProjectManager : IProjectManager
{
    private readonly IProjectRepo _projectRepo;

    public ProjectManager(IProjectRepo projectRepo)
    {
        _projectRepo = projectRepo;
    }

    #region Project

    public Project GetProjectByName(string projectName)
    {
        return _projectRepo.ReadProjectByName(projectName);
    }
    
    public Project UpdateProject(int id, string stateToUpdateTo)
    {
        var project = _projectRepo.GetProjectById(id);
        
        switch (stateToUpdateTo)
        {
            case "Archived":
                project.State = StateType.Archived;
                break;
            case "Active":
                project.State = StateType.Active;
                break;
            case "Draft":
                project.State = StateType.Draft;
                break;
        }
        
        _projectRepo.PutProject(project);
        return project;
    }

    public Project AddProjectWithImages(string title, string intro, int minAge, int maxAge, string logoUrl, List<(string url, string altText)> images, List<string> topics, string theme)
    {
        if (!Enum.TryParse<ThemeType>(theme, true, out var parsedTheme))
        {
            parsedTheme = ThemeType.Light;
        }
        var project = new Project
        {
            Name = title,
            Introduction = intro,
            MinAge = minAge,
            MaxAge = maxAge,
            CreatedAt = DateOnly.FromDateTime(DateTime.Now),
            LastChanged = DateOnly.FromDateTime(DateTime.Now),
            LogoUrl = logoUrl,
            Theme = parsedTheme,
            Images = new List<Image>(),
            Topics = new List<Topic>()
        };
        
        if (images != null)
        {
            foreach (var img in images)
            {
                project.Images.Add(new Image
                {
                    Url = img.url,
                    AltText = img.altText,
                    Project = project
                });
            }
        }
        
        if (topics != null)
        {
            foreach (var topic in topics)
            {
                project.Topics.Add(new Topic
                {
                    Value = topic
                });
            }
        }
        
        _projectRepo.CreateProject(project);

        return project;
    }

    public Project GetProjectByNameWithSurveyWithQuestionsWithAnswersAndOptions(string projectName)
    {
        return _projectRepo.ReadProjectByNameWithSurveyWithQuestionsWithAnswersAndOptions(projectName);
    }

    #endregion
    
    #region ProjectPrompt

    public ICollection<ProjectPrompt> GetProjectPrompts(int projectId)
    {
        return _projectRepo.ReadProjectPromptsByProjectId(projectId);
    }

    public ProjectPrompt GetProjectPrompt(int projectId, string service, string promptName)
    {
        return _projectRepo.ReadProjectPrompt(projectId, service, promptName);
    }

    public ProjectPrompt AddOrUpdateProjectPrompt(int projectId, string service, string promptName,
        string tone, string audience, PreservationLevel? preservation, string writingStyle, string extra)
    {
        var existingPrompt = _projectRepo.ReadProjectPrompt(projectId, service, promptName);

        if (existingPrompt != null)
        {
            existingPrompt.Tone = tone;
            existingPrompt.Audience = audience;
            existingPrompt.Preservation = preservation;
            existingPrompt.WritingStyle = writingStyle;
            existingPrompt.Extra = extra;
            ValidatorHelper.ValidatorHelper.Validate(existingPrompt);
            _projectRepo.UpdateProjectPrompt(existingPrompt);
            return existingPrompt;
        }

        var projectPromptToCreate = new ProjectPrompt
        {
            ProjectId = projectId,
            Service = service,
            PromptName = promptName,
            Tone = tone,
            Audience = audience,
            Preservation = preservation,
            WritingStyle = writingStyle,
            Extra = extra
        };
        
        ValidatorHelper.ValidatorHelper.Validate(projectPromptToCreate);
        
        _projectRepo.CreateProjectPrompt(projectPromptToCreate);
        return projectPromptToCreate;
    }

    public void DeleteProjectPrompt(int id)
    {
        _projectRepo.DeleteProjectPrompt(id);
    }
    #endregion
}