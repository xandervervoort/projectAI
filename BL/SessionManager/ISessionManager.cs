using IP.BL.Domain.Projects.Ideas;

namespace IP.BL.SessionManager;

public interface ISessionManager
{
    #region session

    Session GetSessionByValue(string value);

    #endregion
}