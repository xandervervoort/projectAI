using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.DAL;
using IP.DAL.SurveyRepo;

namespace IP.BL;

public class SurveyManager : ISurveyManager
{
    private readonly ISurveyRepo _surveyRepo;
    private readonly IRepository _repository;
    

    public SurveyManager(ISurveyRepo surveyRepo,  IRepository repository)
    {
        _surveyRepo = surveyRepo;
        _repository = repository;
    }
    
    #region Survey

    public Survey AddSurvey(string surveyType, string projectName, Guid tennant, bool optIn)
    {
        var type = SurveyType.Scroll;
        switch (surveyType)
        {
            case "chat": type = SurveyType.Chat; break;
            case "scroll": type = SurveyType.Scroll; break;
        }

        var project = _repository.ReadProjectByName(projectName);
        
        var survey = new Survey
        {
            Type = type,
            Questions = new List<Question>(),
            Sessions = new List<Session>(),
            Project = project,
            TenantId = tennant,
            OptIn = optIn
        };

        ValidatorHelper.ValidatorHelper.Validate(survey);
        
        _surveyRepo.CreateSurvey(survey);
        return survey;
    }

    public Survey GetSurveyByProjectNameWhiteQuestionsAndOptions(string projectName)
    {
        return _surveyRepo.ReadSurveyByProjectNameWhiteQuestionsAndOptions(projectName);
    }

    public Survey GetSurveyById(int surveyId)
    {
        return _surveyRepo.ReadSurveyById(surveyId);
    }

    public void UpdateSurvey(Survey survey)
    {
        ValidatorHelper.ValidatorHelper.Validate(survey);
        _surveyRepo.UpdateSurvey(survey);
    }

    #endregion
}