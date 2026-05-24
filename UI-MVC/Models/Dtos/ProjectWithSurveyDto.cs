namespace IP.UI.MVC.Models.Dtos;

public class ProjectWithSurveyDto
{
    public int Id { get; set; }
    public IEnumerable<SurveyWithQuestionDto> Survey { get; set; }
}