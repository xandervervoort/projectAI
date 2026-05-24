using IP.BL.Domain.Projects.Ideas;
using IP.DAL.IIdeaRepo;

namespace IP.BL.IdeaManager;

public class IdeaManager :  IIdeaManager
{
    private readonly IIdeaRepo _ideaRepo;

    public IdeaManager(IIdeaRepo ideaRepo)
    {
        _ideaRepo = ideaRepo;
    }

    #region Idea
    public IEnumerable<Idea> GetIdeasOfSessionValue(string sessionValue)
    {
        if (string.IsNullOrWhiteSpace(sessionValue))
            return Enumerable.Empty<Idea>();
 
        return _ideaRepo.ReadIdeasBySessionValue(sessionValue)
               ?? Enumerable.Empty<Idea>();
    }

    #endregion
}