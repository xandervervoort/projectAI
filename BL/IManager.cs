using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;

namespace IP.BL;

public interface IManager
{
    #region Project
    Project GetProjectAndCompanyByName(string companyName, string projectName);
    Project GetProjectByName(string projectName);
    
    ICollection<Project> GetAllProjects();
    Project GetProjectAndSurveysByName(string projectName);
    #endregion
    
    #region Survey
    Survey GetSurveyOfProject(string projectName,  int surveyId);
    #endregion
    
    #region Idea
    Idea AddIdea(string title, string body, string projectName, Session session,string topic, bool flagged = false, double? qualityScore = null,List<(string url, string altText)> images = null);
    ICollection<Idea> GetAllIdeas(string projectName);
    ICollection<Idea> GetAllFlaggedIdeas();
    Idea GetOneIdeaByIdWithEmoji(int id);
    Idea GetOneIdeaById(int id);
    void ApproveIdea(int id);
    void DeleteIdea(int id);
    #endregion

    #region Reaction

    ICollection<Reaction> GetAllReactionsOfIdeaWithEmoji(int id);
    Reaction AddReactionToIdea(Idea idea, string title, string body, bool flagged = false);
    Reaction GetOneReactionByIdWithEmoji(int id);
    
    #endregion
    
    #region Emoji
    //void UpdateIdeaEmoji(Idea idea, string emojiName, bool add = true);
    //void UpdateReactionEmoji(Reaction reaction, string emojiName, bool add = true);
    void HandleIdeaEmoji(Idea idea, string emojiName, string sessionValue);
    void HandleReactionEmoji(Reaction reaction, string emojiName, string sessionValue);
    //void AddEmojiToReaction(Reaction reaction);
    Emoji GetEmojiByNameAndIdea(string emojiName, Idea idea);
    Emoji GetEmojiByNameAndReaction(string emojiName, Reaction reaction);
    
    #endregion
    
    #region Awnser
    
    void AddAnswer(int questionId, string value);
    
    #endregion
    
    #region Sesion
    
    void AddSesion(string value, string name, bool isActive = true);

    #endregion
    
    #region Platfom

    void AddPlatform(string name, Guid tenantId);

    ICollection<SharedPlatform> GetAllPlatforms();

    #endregion

    #region Tenant

    Tenant AddTenant(string subdomain, string companyName);

    bool PlatformExists(Guid tenantId);

    Tenant GetTenantById(Guid tenantId);
    
    Tenant GetTenantBySubdomain(string subdomain);

    #endregion
}