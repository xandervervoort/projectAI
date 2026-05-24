using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Surveys;
using IP.DAL;
using IP.DAL.QuestionRepo;
using IP.DAL.SurveyRepo;

namespace IP.BL.QuestionManager;

public class QuestionManager : IQuestionManager
{
    private readonly IQuestionRepo _questionRepo;
    private readonly ISurveyRepo _surveyRepo;

    public QuestionManager(IQuestionRepo repo, ISurveyRepo surveyRepo)
    {
        _questionRepo = repo;
        _surveyRepo = surveyRepo;
    }

    #region Question

    public Question AddQuestion(string type, string questionTitle, bool isRequired, int surveyId, Guid tenantId)
    {
        var questionType = QuestionType.Open;
        switch (type)
        {
            case "SingleChoice": questionType = QuestionType.SingleChoice; break;
            case "MultipleChoice": questionType = QuestionType.MultipleChoice; break;
            case "Range": questionType = QuestionType.Range; break;
            case "Open": questionType = QuestionType.Open; break;
        }
        
        var survey = _surveyRepo.ReadSurveyById(surveyId);

        var question = new Question
        {
            QuestionTitle = questionTitle,
            IsRequired = isRequired,
            Type = questionType,
            Survey = survey,
            TenantId = tenantId
        };
        
        ValidatorHelper.ValidatorHelper.Validate(question);
        _questionRepo.CreateQuestion(question);
        return question;
    }

    public void UpdateQuestion(Question question)
    {
        ValidatorHelper.ValidatorHelper.Validate(question);
        _questionRepo.UpdateQuestion(question);
    }

    public Question GetQuestionById(int id)
    {
        return _questionRepo.ReadQuestionById(id);
    }

    public void DeleteQuestion(Question question)
    {
        _questionRepo.DeleteQuestion(question);
    }
    
    public void AddImagesToQuestion(Question question, List<(string url, string altText)> images)
    {
        foreach (var img in images)
        {
            question.Images.Add(new Image
            {
                Url = img.url,
                AltText = img.altText,
                Question = question
            });
        }
        _questionRepo.UpdateQuestion(question);
    }
    

    #endregion
}