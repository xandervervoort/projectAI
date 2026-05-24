namespace IP.UI.MVC.Models.Dtos;

public class GetSurveyDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public bool OptIn { get; set; }
    public IEnumerable<QuestionDto> Questions { get; set; }
}