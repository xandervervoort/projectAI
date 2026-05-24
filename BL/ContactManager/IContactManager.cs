using IP.BL.Domain.Projects.Ideas;

namespace IP.BL.ContactManager;

public interface IContactManager
{
    #region contact

    ContactDetail AddContact(string mail, Guid tennant);

    #endregion
}