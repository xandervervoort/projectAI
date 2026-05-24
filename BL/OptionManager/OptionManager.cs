using IP.BL.Domain.Projects.Surveys;
using IP.DAL.OptionRepo;
using IP.DAL.QuestionRepo;

namespace IP.BL.OptionManager;

public class OptionManager : IOptionManager
{
    private readonly IOptionRepository _optionRepository;
    private readonly IQuestionRepo _questionRepository;

    public OptionManager(IOptionRepository optionRepository, IQuestionRepo questionRepository)
    {
        _optionRepository = optionRepository;
        _questionRepository = questionRepository;
    }

    #region Option

    public Option AddOption(string value, int questionId, Guid tenantId)
    {
        var question = _questionRepository.ReadQuestionById(questionId);
        
        var option = new Option
        {
            Value = value,
            TenantId = tenantId,
            Question = question
        };

        ValidatorHelper.ValidatorHelper.Validate(option);
        _optionRepository.CreateOption(option);
        return option;
    }

    public Option GetOptionById(int optionId)
    {
        return _optionRepository.ReadOptionById(optionId);
    }

    public void UpdateOption(Option option)
    {
        ValidatorHelper.ValidatorHelper.Validate(option);
        _optionRepository.UpdateOption(option);
    }

    public void DeleteOption(Option option)
    {
        _optionRepository.DeleteOption(option);
    }

    #endregion
}