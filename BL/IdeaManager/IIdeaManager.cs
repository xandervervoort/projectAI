using IP.BL.Domain.Projects.Ideas;

namespace IP.BL.IdeaManager;

public interface IIdeaManager
{
    #region Idea

    IEnumerable<Idea> GetIdeasOfSessionValue(string sessionValue);

    #endregion
}