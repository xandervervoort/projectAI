using System.ComponentModel.DataAnnotations;
using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;
using IP.DAL;

namespace IP.BL;

public class Manager : IManager
{
    private readonly IRepository _repository;

    public Manager(IRepository repo)
    {
        _repository = repo;
    }

    #region Project

    public Project GetProjectAndCompanyByName(string companyName, string projectName)
    {
        return _repository.ReadProjectAndCompanyByName(companyName, projectName);
    }

    public Project GetProjectByName(string projectName)
    {
        return _repository.ReadProjectByName(projectName);
    }

    public ICollection<Project> GetAllProjects()
    {
        return _repository.ReadAllProjects();
    }

    public Project GetProjectAndSurveysByName(string projectName)
    {
        return _repository.ReadProjectAndSurveysByName(projectName);
    }

    #endregion

    #region Survey

    public Survey GetSurveyOfProject(string projectName, int surveyId)
    {
        return _repository.ReadSuveyOfProject(projectName, surveyId);
    }

    #endregion

    #region Idea

    public Idea AddIdea(string title, string body, string projectName, Session session,string topic, bool flagged = false, double? qualityScore = null, List<(string url, string altText)> images = null)
    {
        var project = GetProjectByName(projectName);
        
        var selectedTopic = project.Topics
            .SingleOrDefault(t => t.Value == topic);

        if (selectedTopic == null)
            throw new Exception("Invalid topic");
        Idea ideaToCreate = new Idea
        {
            Title = title, 
            Body = body, 
            PostedAt = DateTime.UtcNow, 
            AiFlagged = flagged, 
            Project = project,
            Session = session,
            QualityScoreAi =  qualityScore,
            Images = new List<Image>(),
            Topic = selectedTopic
        };
        
        if (images != null)
        {
            foreach (var img in images)
            {
                ideaToCreate.Images.Add(new Image
                {
                    Url = img.url,
                    AltText = img.altText,
                    Idea =  ideaToCreate
                });
            }
        }

        ValidatorHelper.ValidatorHelper.Validate(ideaToCreate);

        _repository.CreateIdea(ideaToCreate);
        AddEmojiToIdea(ideaToCreate);
        return ideaToCreate;
    }

    public ICollection<Idea> GetAllIdeas(string projectName)
    {
        return _repository.ReadAllIdeas(projectName);
    }

    public ICollection<Idea> GetAllFlaggedIdeas()
    {
        return _repository.ReadAllFlaggedIdeas();
    }

    public Idea GetOneIdeaByIdWithEmoji(int id)
    {
        return _repository.ReadOneIdeaByIdWithEmoji(id);
    }

    public Idea GetOneIdeaById(int id)
    {
        return _repository.ReadOneIdeaById(id);
    }

    public void ApproveIdea(int id)
    {
        var idea = _repository.ReadOneIdeaById(id);
        if (idea == null) throw new KeyNotFoundException($"Idea {id} not found");
        idea.AiFlagged = false;
        idea.Visible = true;
        _repository.UpdateIdea(idea);
    }

    public void DeleteIdea(int id)
    {
        var idea = _repository.ReadOneIdeaById(id);
        if (idea == null) throw new KeyNotFoundException($"Idea {id} not found");
        _repository.DeleteIdea(idea);
    }

    public void AddEmojiToIdea(Idea idea)
    {
        var emojis = new List<Emoji>
        {
            new Emoji { Count = 0, Name = "heart", Idea = idea },
            new Emoji { Count = 0, Name = "fire", Idea = idea },
            new Emoji { Count = 0, Name = "grinning", Idea = idea },
            new Emoji { Count = 0, Name = "thumbs_up", Idea = idea }
        };
        _repository.AddEmojiToIdea(emojis);
    }

    #endregion

    #region Reaction

    public ICollection<Reaction> GetAllReactionsOfIdeaWithEmoji(int id)
    {
        return _repository.ReadAllReactionsOfIdeaWithEmoji(id);
    }

    public Reaction AddReactionToIdea(Idea idea, string title, string body, bool flagged = false)
    {
        var createdReaction = new Reaction
        {
            Title = title,
            Body = body,
            PostedAt = DateTime.UtcNow,
            AiFlagged = flagged,
            Idea = idea
        };

        ValidatorHelper.ValidatorHelper.Validate(createdReaction);

        var re = _repository.CreateReactionToIdea(createdReaction);
        this.AddEmojiToReaction(re);
        return createdReaction;
    }

    public Reaction GetOneReactionByIdWithEmoji(int id)
    {
        return _repository.ReadOneReactionByIdWithEmoji(id);
    }

    #endregion

    #region Emoji

    public void UpdateIdeaEmoji(Idea idea, string emojiName, bool add)
    {
        var emoji = idea.Emojis.Single(e => e.Name == emojiName);
        if (add)
        {
            emoji.Count++;
        }
        else
        {
            emoji.Count--;
        }

        _repository.UpdateEmoji(emoji);
    }

    public void UpdateReactionEmoji(Reaction reaction, string emojiName, bool add)
    {
        var emoji = reaction.Emojis.Single(e => e.Name == emojiName);
        if (add)
        {
            emoji.Count++;
        }
        else
        {
            emoji.Count--;
        }

        _repository.UpdateEmoji(emoji);
    }

    public void HandleIdeaEmoji(Idea idea, string emojiName, string sessionValue)
    {
        var exsits = _repository.ReadSessionEmojiIdea(sessionValue, idea, emojiName);

        if (exsits != null)
        {
            UpdateIdeaEmoji(idea, emojiName, false);
            _repository.RemoveSessionEmoji(exsits);
        }
        else
        {
            UpdateIdeaEmoji(idea, emojiName, true);
            var sessionEmoji = new SessionEmoji
            {
                SessionValue = sessionValue,
                EmojiName = emojiName,
                Idea = idea
            };
            _repository.CreateSessionEmoji(sessionEmoji);
        }
    }

    public void HandleReactionEmoji(Reaction reaction, string emojiName, string sessionValue)
    {
        var exsits = _repository.ReadSessionEmojiReaction(sessionValue, reaction, emojiName);

        if (exsits != null)
        {
            UpdateReactionEmoji(reaction, emojiName, false);
            _repository.RemoveSessionEmoji(exsits);
        }
        else
        {
            UpdateReactionEmoji(reaction, emojiName, true);
            var sessionEmoji = new SessionEmoji
            {
                SessionValue = sessionValue,
                EmojiName = emojiName,
                Reaction = reaction
            };
            _repository.CreateSessionEmoji(sessionEmoji);
        }
    }

    public void AddEmojiToReaction(Reaction reaction)
    {
        var emojis = new List<Emoji>
        {
            new Emoji { Count = 0, Name = "heart", Reaction = reaction },
            new Emoji { Count = 0, Name = "fire", Reaction = reaction },
            new Emoji { Count = 0, Name = "grinning", Reaction = reaction },
            new Emoji { Count = 0, Name = "thumbs_up", Reaction = reaction }
        };
        _repository.AddEmojiToReaction(emojis);
    }

    public Emoji GetEmojiByNameAndIdea(string emojiName, Idea idea)
    {
        return _repository.ReadEmojiByNameAndIdea(emojiName, idea);
    }

    public Emoji GetEmojiByNameAndReaction(string emojiName, Reaction reaction)
    {
        return _repository.ReadEmojiByNameAndReaction(emojiName, reaction);
    }

    #endregion

    #region Awnser

    public void AddAnswer(int questionId, string value)
    {
        var answer = new Answer
        {
            QuestionId = questionId,
            Value = value
        };
        _repository.CreateAnswer(answer);
    }

    #endregion

    #region Sesion

    public void AddSesion(string value, string name, bool isActive = true)
    {
        var session = new Session
        {
            Name = name,
            IsActive = isActive,
            Value = value
        };
        Validator.ValidateObject(session, new ValidationContext(session), validateAllProperties: true);
        _repository.CreateSesion(session);
    }

    #endregion

    #region Platform

    public void AddPlatform(string name, Guid tenantId)
    {
        var platform = new SharedPlatform()
        {
            Name = name,
            TenantId = tenantId
        };
        _repository.CreatePlatform(platform);
    }

    public ICollection<SharedPlatform> GetAllPlatforms()
    {
        return _repository.ReadAllPlatforms();
    }

    #endregion

    #region Tenant

    public Tenant AddTenant(string subdomain, string companyName)
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Subdomain = subdomain.ToLower(),
            CompanyName = companyName,
            IsAdmin = false
        };
        _repository.CreateTenant(tenant);

        return tenant;
    }

    public bool PlatformExists(Guid tenantId)
    {
        return _repository.TenantExists(tenantId);
    }

    public Tenant GetTenantById(Guid tenantId)
    {
        return _repository.ReadTenantById(tenantId);
    }

    public Tenant GetTenantBySubdomain(string subdomain)
    {
        return _repository.ReadTenantBySubdomain(subdomain);
    }

    #endregion
}