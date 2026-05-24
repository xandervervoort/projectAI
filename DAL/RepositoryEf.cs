using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace IP.DAL;

public class RepositoryEf : IRepository
{
    private readonly IpDbContext _context;

    public RepositoryEf(IpDbContext context)
    {
        _context = context;
    }

    #region Project

    public Project ReadProjectAndCompanyByName(string companyName, string projectName)
    {
        return _context.Project
            .Include(p => p.SharedPlatform)
            .Include(p => p.Topics)
            .SingleOrDefault(p => p.Name == projectName && p.SharedPlatform.Name == companyName);
    }

    public Project ReadProjectByName(string projectName)
    {
        return _context.Project
            .Include(p => p.Images)
            .Include(p => p.Topics)
            .SingleOrDefault(p => p.Name == projectName);
    }
    
    public ICollection<Project> ReadAllProjects()
    {
        return _context.Project
            .Where(p => p.TenantId == _context.TenantId)
            .Include(p => p.Ideas)
            .Include(p => p.Surveys)
            .ThenInclude(s => s.Sessions)
            .Include(p => p.Topics)
            .Include(p => p.Surveys)
            .ThenInclude(s => s.Questions)
            .ThenInclude(q => q.Answers)
            .Include(p => p.SharedPlatform)
            .ToList();
    }

    public void CreateProject(Project project)
    {
        _context.Project.Add(project);
        _context.SaveChanges();
    }

    public Project ReadProjectAndSurveysByName(string projectName)
    {
        return _context.Project.
            Include(p => p.Surveys)
            .Include(p => p.Topics)
            .SingleOrDefault(p => p.Name == projectName);
    }

    #endregion

    #region Survey

    public Survey ReadSuveyOfProject(string projectName, int surveyId)
    {
        return _context.Survey
            .Include(s => s.Questions)
            .ThenInclude(q => q.Options)
            .Include(s => s.Questions)
            .ThenInclude(q => q.Images)
            .Include(s => s.Project)
            .ThenInclude(p => p.ProjectPrompts)
            .SingleOrDefault(s => s.Project.Name == projectName && s.Id == surveyId);
    }

    #endregion

    #region Idea

    public void CreateIdea(Idea idea)
    {
        _context.Idea.Add(idea);
        _context.SaveChanges();
        
    }

    public ICollection<Idea> ReadAllIdeas(string projectName)
    {
        return _context.Idea
            .Include(i => i.Project)
            .ThenInclude(p => p.SharedPlatform)
            .Include(i => i.Images)
            .Include(i => i.Topic)
            .Where(i => i.Project.Name == projectName)
            .ToList();
    }

    public ICollection<Idea> ReadAllFlaggedIdeas()
    {
        return _context.Idea
            .Include(i => i.Project)
            .Include(i => i.Topic)
            .Where(i => i.AiFlagged)
            .OrderByDescending(i => i.PostedAt)
            .ToList();
    }

    public Idea ReadOneIdeaByIdWithEmoji(int id)
    {
        return _context.Idea
            .Include(i => i.Emojis)
            .Include(i => i.Images)
            .Include(i => i.Topic)
            .Single(i => i.Id == id);
    }

    public Idea ReadOneIdeaById(int id)
    {
        return _context.Idea.Find(id);
    }

    public void UpdateIdea(Idea idea)
    {
        _context.Idea.Update(idea);
        _context.SaveChanges();
    }

    public void DeleteIdea(Idea idea)
    {
        _context.Idea.Remove(idea);
        _context.SaveChanges();
    }

    public void AddEmojiToIdea(ICollection<Emoji> emojis)
    {
        _context.Emoji.AddRange(emojis);
        _context.SaveChanges();
    }

    #endregion

    #region Reaction

    public ICollection<Reaction> ReadAllReactionsOfIdeaWithEmoji(int id)
    {
        return _context.Reaction
            .Include(r => r.Idea)
            .Include(r => r.Emojis)
            .Where(r => r.Idea.Id == id)
            .ToList();
    }

    public Reaction CreateReactionToIdea(Reaction reaction)
    {
        _context.Reaction.Add(reaction);
        _context.SaveChanges();
        return reaction;
    }

    public Reaction ReadOneReactionByIdWithEmoji(int id)
    {
        return _context.Reaction
            .Include(r => r.Emojis)
            .Single(r => r.Id == id);
    }

    #endregion

    #region Emoji

    public void UpdateEmoji(Emoji emoji)
    {
        _context.Update(emoji);
        _context.SaveChanges();
    }

    public void AddEmojiToReaction(ICollection<Emoji> emojis)
    {
        _context.Emoji.AddRange(emojis);
        _context.SaveChanges();
    }

    public Emoji ReadEmojiByNameAndIdea(string emojiName, Idea idea)
    {
        return _context.Emoji
            .Where(e => e.Name ==  emojiName && e.Idea == idea)
            .SingleOrDefault();
    }

    public Emoji ReadEmojiByNameAndReaction(string emojiName, Reaction reaction)
    {
        return _context.Emoji
            .Where(e => e.Name == emojiName && e.Reaction == reaction)
            .SingleOrDefault();
    }

    #endregion

    #region Awnser

    public void CreateAnswer(Answer answer)
    {
        _context.Answer.Add(answer);
        _context.SaveChanges();
    }

    #endregion
    
    #region Sesion

    public void CreateSesion(Session session)
    {
        _context.Session.Add(session);
        _context.SaveChanges();
    }

    #endregion
    
    #region SessionEmoji

    public SessionEmoji ReadSessionEmojiIdea(string sessionValue, Idea idea, string emojiName)
    {
        return _context.SessionEmoji
            .SingleOrDefault(s => 
                s.SessionValue == sessionValue &&
                s.Idea == idea &&
                s.EmojiName == emojiName
            );
    }
    
    public SessionEmoji ReadSessionEmojiReaction(string sessionValue, Reaction reaction, string emojiName)
    {
        return _context.SessionEmoji
            .SingleOrDefault(s => 
                s.SessionValue == sessionValue &&
                s.Reaction == reaction &&
                s.EmojiName == emojiName
            );
    }

    public void RemoveSessionEmoji(SessionEmoji sessionEmoji)
    {
        _context.SessionEmoji.Remove(sessionEmoji);
        _context.SaveChanges();
    }

    public void CreateSessionEmoji(SessionEmoji sessionEmoji)
    {
        _context.SessionEmoji.Add(sessionEmoji);
        _context.SaveChanges();
    }

    #endregion

    #region Platform

    public void CreatePlatform(SharedPlatform platform)
    {
        _context.SharedPlatform.Add(platform);
        _context.SaveChanges();
    }

    public ICollection<SharedPlatform> ReadAllPlatforms()
    {
        return _context.SharedPlatform
            .IgnoreQueryFilters()
            .Include(p => p.Tenant)
            .Where(p => !p.Tenant.IsAdmin)
            .ToList();
    }
    
    #endregion

    #region Tenant

    public void CreateTenant(Tenant tenant)
    {
        _context.Tenants.Add(tenant);
        _context.SaveChanges();
    }

    public bool TenantExists(Guid tenantId)
    {
        return _context.Tenants.Any(t => t.Id == tenantId);
    }
    
    public Tenant? ReadTenantById(Guid tenantId)
    {
        return _context.Tenants
            .FirstOrDefault(t => t.Id == tenantId);
    }

    public Tenant ReadTenantBySubdomain(string subdomain)
    {
        return _context.Tenants
            .FirstOrDefault(t => t.Subdomain == subdomain);
    }

    #endregion
}