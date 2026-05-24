using IP.BL.Domain.Projects.Ideas;

namespace IP.DAL.SessionRepo;

public interface ISessionRepo
{
    #region Session
    
    Session ReadSessionByValue(string value);
    
    #endregion
}