using IP.BL.Domain.Projects.Surveys;

namespace IP.UI.MVC.Models.Dtos;

public class GetSurveyForQuestionsDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string ProjectPrompt {get; set;}
    public IEnumerable<GetQuestionDto> Questions { get; set; }
}