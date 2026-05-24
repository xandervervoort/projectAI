using System.Text.Json;
using Microsoft.Extensions.AI;

namespace IP.UI.MVC.AI.Services;

public class ConversationHistoryService
{
    private readonly IHttpContextAccessor _accessor;

    public ConversationHistoryService(IHttpContextAccessor accessor)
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
    
    // --- Project scoped history ---
    private string ProjectKey(int projectId) => 
        $"ChatHistory_{UserId()}_{projectId}";

    public IList<ChatMessage> GetHistory(int projectId) 
        => LoadMessages(ProjectKey(projectId));

    public void Append(int projectId, string userMessage, string assistantReply) 
        => AppendMessages(ProjectKey(projectId), userMessage, assistantReply);

    public void Clear(int projectId) 
        => Session.Remove(ProjectKey(projectId));

    // --- Survey scoped history ---
    private string SurveyKey(int projectId, int surveyId) =>
        $"ChatHistory_{UserId()}_project_{projectId}_survey_{surveyId}";
    
    public IList<ChatMessage> GetSurveyHistory(int projectId, int surveyId) 
        => LoadMessages(SurveyKey(projectId, surveyId));
    
    public void AppendSurvey(int projectId, int surveyId, string userMessage, string assistantReply) 
        => AppendMessages(SurveyKey(projectId, surveyId), userMessage, assistantReply);
    
    public void ClearSurveyHistory(int projectId, int surveyId)
        => Session.Remove(SurveyKey(projectId, surveyId));
    
    // --- Shared logic ---
    private IList<ChatMessage> LoadMessages(string key)
    {
        var json = Session.GetString(key);
        if(string.IsNullOrWhiteSpace(json)) return new List<ChatMessage>();
        
        return JsonSerializer.Deserialize<List<StoredMessage>>(json)!
               .Select(m => new ChatMessage(
                   m.Role == "assistant" ? ChatRole.Assistant : ChatRole.User,
                   m.Content))
               .ToList();
               
    }
    
    private void AppendMessages(string key, string userMessage, string assistantReply)
    {
        var stored = LoadStored(key);
        
        if(!string.IsNullOrWhiteSpace(userMessage))
            stored.Add(new StoredMessage("user", userMessage));
        
        stored.Add(new StoredMessage("assistant", assistantReply));
        
        Session.SetString(key, JsonSerializer.Serialize(stored));
    }
    
    private List<StoredMessage> LoadStored(string key)
    {
        var json = Session.GetString(key);
        return (string.IsNullOrWhiteSpace(json)
            ? new List<StoredMessage>()
            : JsonSerializer.Deserialize<List<StoredMessage>>(json) 
              ?? new List<StoredMessage>());
    }
    
    private record StoredMessage(string Role, string Content);
}