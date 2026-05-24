using IP.BL.Domain.Projects.Ideas;
using IP.DAL.ContactRepo;

namespace IP.BL.ContactManager;

public class ContactManager : IContactManager
{
    private readonly IContactRepo _contactRepo;

    public ContactManager(IContactRepo contactRepo)
    {
        _contactRepo = contactRepo;
    }

    #region contact

    public ContactDetail AddContact(string mail, Guid tennant)
    {
        var contact = new ContactDetail
        {
            Email = mail,
            TenantId = tennant
        };
        
        ValidatorHelper.ValidatorHelper.Validate(contact);
        _contactRepo.CreateContact(contact);
        return contact;
    }

    #endregion
}