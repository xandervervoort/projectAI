namespace IP.UI.MVC.Models.Dtos;

public class ProjectSurveyDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string State { get; set; }
    public IEnumerable<SurveyDto> Survey { get; set; }
}