using IP.BL.Domain.Projects.Surveys;

namespace IP.UI.MVC.Models.Dtos;

public class QuestionWithAnswersAndOptionsDto
{
    public int Id { get; set; }
    public string QuestionTitle { get; set; }
    public QuestionType Type { get; set; }
    public IEnumerable<QuestionOptionDto> Options { get; set; }
    public IEnumerable<AnswerDto> Answers { get; set; }
}