namespace IP.UI.MVC.Models.Dtos;

public class StartChatDto
{
    public string ProjectName { get; set; } = string.Empty;
    public int SurveyId { get; set; }
}

public class ChatMessageDto
{
    public string ProjectName { get; set; } = string.Empty;
    public int SurveyId { get; set; }
    
    public string UserMessage { get; set; } = string.Empty;
    public string? AnsweredQuestionId { get; set; }
}

public class ChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
    public string QuestionId { get; set; } = string.Empty;
    public bool Done { get; set; }
    public Dictionary<string, string> Answers { get; set; } = new();
}