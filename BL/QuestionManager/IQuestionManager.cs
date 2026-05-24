using IP.BL.Domain.Projects.Surveys;

namespace IP.BL.QuestionManager;

public interface IQuestionManager
{
    #region Question

    Question AddQuestion(string type, string questionTitle, bool isRequired, int surveyId, Guid tenantId);
    void UpdateQuestion(Question question);
    Question GetQuestionById(int id);
    void DeleteQuestion(Question question);
    void AddImagesToQuestion(Question question, List<(string url, string altText)> images);
    
    #endregion
}