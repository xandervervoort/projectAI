using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;

namespace IP.DAL;

public interface IRepository
{
    #region Project
    Project ReadProjectAndCompanyByName(string companyName, string projectName);
    Project ReadProjectByName(string projectName);
    
    ICollection<Project> ReadAllProjects();
    void CreateProject(Project project);
    Project ReadProjectAndSurveysByName(string projectName);
    #endregion
    
    #region Survey
    Survey ReadSuveyOfProject(string projectName, int surveyId);
    #endregion
    
    #region Idea

    void CreateIdea(Idea idea);
    ICollection<Idea>ReadAllIdeas(string projectName);
    ICollection<Idea> ReadAllFlaggedIdeas();
    Idea ReadOneIdeaByIdWithEmoji(int id);
    Idea ReadOneIdeaById(int id);
    void UpdateIdea(Idea idea);
    public void DeleteIdea(Idea idea);
    void  AddEmojiToIdea(ICollection<Emoji> emojis);
    #endregion
    
    #region Reaction

    ICollection<Reaction> ReadAllReactionsOfIdeaWithEmoji(int id);
    Reaction CreateReactionToIdea(Reaction reaction);
    Reaction ReadOneReactionByIdWithEmoji(int id);

    #endregion
    
    #region Emoji
    void UpdateEmoji(Emoji emoji);
    void  AddEmojiToReaction(ICollection<Emoji> emojis);
    Emoji ReadEmojiByNameAndIdea(string emojiName, Idea idea);
    Emoji ReadEmojiByNameAndReaction(string emojiName, Reaction reaction);
    #endregion
    
    #region Awnser
    
    void CreateAnswer(Answer answer);
    
    #endregion
    
    #region Sesion
    
    void CreateSesion(Session session);

    #endregion
    
    #region SessionEmoji
    
    SessionEmoji ReadSessionEmojiIdea(string sessionValue, Idea idea, string emojiName);
    SessionEmoji ReadSessionEmojiReaction(string sessionValue, Reaction reaction, string emojiName);
    void RemoveSessionEmoji(SessionEmoji sessionEmoji);
    void CreateSessionEmoji(SessionEmoji sessionEmoji);
    
    #endregion

    #region Platform

    void CreatePlatform(SharedPlatform platform);
    ICollection<SharedPlatform> ReadAllPlatforms();

    #endregion

    #region Tenant

    void CreateTenant(Tenant tenant);

    bool TenantExists(Guid tenantId);

    Tenant? ReadTenantById(Guid tenantId);
    Tenant? ReadTenantBySubdomain(string subdomain);

    #endregion
}