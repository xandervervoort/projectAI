using IP.BL.Domain.Projects.Surveys;

namespace IP.UI.MVC.Models.Dtos;

public class GetQuestionDto
{
    public int Id { get; set; }
    public QuestionType Type { get; set; }
    public string QuestionTitle { get; set; }
    public bool IsRequired { get; set; }
    public ICollection<QuestionOptionDto> Options { get; set; }
    public int SurveyId { get; set; }
    public bool OptIn { get; set; }
    public List<ImageDto> Images { get; set; } = new();
}