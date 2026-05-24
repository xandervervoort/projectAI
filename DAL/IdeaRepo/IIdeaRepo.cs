using IP.BL.Domain.Projects.Ideas;

namespace IP.DAL.IIdeaRepo;

public interface IIdeaRepo
{
    #region Idea
    
    IEnumerable<Idea> ReadIdeasBySessionValue(string sessionValue);
    
    #endregion
}