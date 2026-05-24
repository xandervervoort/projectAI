using IP.BL.Domain.Projects;

namespace IP.DAL.ProjectRepo;

public interface IProjectRepo
{
    #region Project
    
    Project ReadProjectByName(string projectName);
    void PutProject(Project project);
    Project GetProjectById(int id);
    
    void CreateProject(Project project);

    Project ReadProjectByNameWithSurveyWithQuestionsWithAnswersAndOptions(string projectName);
    
    #endregion
    
    #region ProjectPrompt
    
    ICollection<ProjectPrompt> ReadProjectPromptsByProjectId(int projectId);
    ProjectPrompt ReadProjectPrompt(int projectId, string service, string promptName);
    void CreateProjectPrompt(ProjectPrompt prompt);
    void UpdateProjectPrompt(ProjectPrompt prompt);
    void DeleteProjectPrompt(int  id);
    
    #endregion
}