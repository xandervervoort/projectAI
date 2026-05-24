using IP.BL.Domain.Projects.Surveys;

namespace IP.DAL.OptionRepo;

public class OptionRepository: IOptionRepository
{
    private readonly IpDbContext _context;

    public OptionRepository(IpDbContext context)
    {
        _context = context;
    }

    #region Option

    public void CreateOption(Option option)
    {
        _context.Option.Add(option);
        _context.SaveChanges();
    }

    public Option ReadOptionById(int optionId)
    {
        return _context.Option.Find(optionId);
    }

    public void UpdateOption(Option option)
    {
        _context.Option.Update(option);
        _context.SaveChanges();
    }

    public void DeleteOption(Option option)
    {
        _context.Option.Remove(option);
        _context.SaveChanges();
    }

    #endregion
}
