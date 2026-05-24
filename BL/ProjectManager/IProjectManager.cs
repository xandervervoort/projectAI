using IP.BL.Domain.Projects;

namespace IP.BL.ProjectManager;

public interface IProjectManager
{
    #region Project
    Project GetProjectByName(string projectName);
    Project UpdateProject(int id, string stateToUpdateTo);
    Project GetProjectByNameWithSurveyWithQuestionsWithAnswersAndOptions(string projectName);

    Project AddProjectWithImages(string title, string intro, int minAge, int maxAge, string logoUrl,
        List<(string url, string altText)> images, List<string> topics, string theme);

    #endregion
    
    #region ProjectPrompt
    ICollection<ProjectPrompt> GetProjectPrompts(int projectId);
    ProjectPrompt GetProjectPrompt(int projectId, string service, string promptName);
    ProjectPrompt AddOrUpdateProjectPrompt(int projectId, string service, string promptName,
        string tone, string audience, PreservationLevel? preservation, string writingStyle, string extra);
    void DeleteProjectPrompt(int id);
    #endregion
}