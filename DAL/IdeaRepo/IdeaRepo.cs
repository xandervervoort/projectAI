using IP.BL.Domain.Projects.Ideas;
using Microsoft.EntityFrameworkCore;

namespace IP.DAL.IIdeaRepo;

public class IdeaRepo :  IIdeaRepo
{
    private readonly IpDbContext _context;
    
    public IdeaRepo(IpDbContext context)
    {
        _context = context;
    }
    
    #region Idea
    public IEnumerable<Idea> ReadIdeasBySessionValue(string sessionValue)
    {
        return _context.Idea
            .Include(i => i.Session)
            .Include(i => i.Project)
            .Include(i => i.Images)
            .Include(i => i.Topic)
            .Where(i => i.Session != null && i.Session.Value == sessionValue)
            .ToList();
    }

    #endregion
}