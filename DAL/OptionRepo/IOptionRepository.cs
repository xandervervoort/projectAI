using IP.BL.Domain.Projects.Surveys;

namespace IP.DAL.OptionRepo;

public interface IOptionRepository
{
    #region Option

    void CreateOption(Option option);
    Option ReadOptionById(int optionId);
    void UpdateOption(Option option);
    void DeleteOption(Option option);

    #endregion
}