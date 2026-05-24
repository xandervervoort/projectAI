using IP.BL.Domain.Projects.Ideas;

namespace IP.DAL.ContactRepo;

public class ContactRepo : IContactRepo
{
    private readonly IpDbContext _context;

    public ContactRepo(IpDbContext context)
    {
        _context = context;
    }

    #region contact

    public void CreateContact(ContactDetail contact)
    {
        _context.ContactDetail.Add(contact);
        _context.SaveChanges();
    }

    #endregion
}