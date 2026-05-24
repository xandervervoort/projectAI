using IP.BL.Domain.Projects.Surveys;

namespace IP.BL.OptionManager;

public interface IOptionManager
{
    #region Option

    Option AddOption(string value, int questionId, Guid tenantId);
    Option GetOptionById(int optionId);
    void UpdateOption(Option option);
    void DeleteOption(Option option);

    #endregion
}