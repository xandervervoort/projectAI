using IP.BL.Domain.Projects.Ideas;

namespace IP.DAL.SessionRepo;

public class SessionRepo : ISessionRepo
{
    private readonly IpDbContext _context;

    public SessionRepo(IpDbContext context)
    {
        _context = context;
    }

    #region Session

    public Session ReadSessionByValue(string value)
    {
        return _context.Session.SingleOrDefault(s => s.Value == value);
    }

    #endregion
}