using IP.BL.Domain.Projects.Surveys;

namespace IP.BL;

public interface  ISurveyManager
{
    #region Survey

    Survey AddSurvey(string surveyType, string projectName, Guid tennant, bool optIn);
    Survey GetSurveyByProjectNameWhiteQuestionsAndOptions(string projectName);
    Survey GetSurveyById(int surveyId);
    void UpdateSurvey(Survey survey);

    #endregion
}