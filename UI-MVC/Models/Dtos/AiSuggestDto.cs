namespace IP.UI.MVC.Models.Dtos;

public class AiSuggestDto
{
    public string Title { get; set; }
    public string Body { get; set; }
    public List<string> FlaggedFields { get; set; } = new();
}