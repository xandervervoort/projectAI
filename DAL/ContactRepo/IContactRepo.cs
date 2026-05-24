using IP.BL.Domain.Projects.Ideas;

namespace IP.DAL.ContactRepo;

public interface IContactRepo
{
    #region contact

    void CreateContact(ContactDetail contact);

    #endregion
}