using System.Text.Json;

namespace IP.UI.MVC.AI.Services;

public class SurveyAnswerService
{
    private readonly IHttpContextAccessor _accessor;

    public SurveyAnswerService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }
    
    private ISession Session => _accessor.HttpContext?.Session ??
                                 throw new InvalidOperationException("No active http session");
    
    private string UserId()
    {
        var ctx = _accessor.HttpContext!;
        var name = ctx.User?.Identity?.Name;
        if (!string.IsNullOrWhiteSpace(name)) return name;

        const string key = "AnonUserId";
        var anon = ctx.Session.GetString(key);
        if (anon is null)
        {
            anon = Guid.NewGuid().ToString();
            ctx.Session.SetString(key, anon);
        }

        return anon;
    }
    
    private string SurveyKey(int projectId, int surveyId) =>
        $"SurveyAnswers_{UserId()}_project_{projectId}_survey_{surveyId}";

    public Dictionary<string, string> GetAnswers(int projectId, int surveyId)
    {
        var json = Session.GetString(SurveyKey(projectId, surveyId));
        if (string.IsNullOrWhiteSpace(json)) return [];
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
    }
    
    public void SetAnswers(int projectId, int surveyId, string questionId, string value)
    {
        var answers =  GetAnswers(projectId, surveyId);
        answers[questionId.ToString()] = value;
        Session.SetString(SurveyKey(projectId, surveyId), JsonSerializer.Serialize(answers));
    }
    
    public void RemoveAnswer(int projectId, int surveyId,  string questionId)
    {
        var answers =  GetAnswers(projectId, surveyId);
        if (answers.Remove(questionId.ToString()))
            Session.SetString(SurveyKey(projectId, surveyId), JsonSerializer.Serialize(answers));
    }
    
    public void ClearAnswers(int projectId, int surveyId) =>
            Session.Remove(SurveyKey(projectId, surveyId));
}