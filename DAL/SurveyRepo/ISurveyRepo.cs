using IP.BL.Domain.Projects.Surveys;

namespace IP.DAL.SurveyRepo;

public interface ISurveyRepo
{
    #region Survey

    void CreateSurvey(Survey survey);
    Survey ReadSurveyById(int surveyId);
    Survey ReadSurveyByProjectNameWhiteQuestionsAndOptions(string projectName);
    void UpdateSurvey(Survey survey);

    #endregion
}