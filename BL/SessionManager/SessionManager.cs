using IP.BL.Domain.Projects.Ideas;
using IP.DAL.SessionRepo;

namespace IP.BL.SessionManager;

public class SessionManager :  ISessionManager
{
    private readonly ISessionRepo _SessionRepo;

    public SessionManager(ISessionRepo sessionRepo)
    {
        _SessionRepo = sessionRepo;
    }

    #region session

    public Session GetSessionByValue(string value)
    {
        return _SessionRepo.ReadSessionByValue(value);
    }

    #endregion
}