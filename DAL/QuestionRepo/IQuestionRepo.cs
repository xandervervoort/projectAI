using IP.BL.Domain.Projects.Surveys;

namespace IP.DAL.QuestionRepo;

public interface IQuestionRepo
{
    #region Question

    void CreateQuestion(Question question);
    Question ReadQuestionById(int questionId);
    void UpdateQuestion(Question question);
    void DeleteQuestion(Question question);

    #endregion
}