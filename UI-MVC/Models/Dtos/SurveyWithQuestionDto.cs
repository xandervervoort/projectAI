namespace IP.UI.MVC.Models.Dtos;

public class SurveyWithQuestionDto
{
    public int Id { get; set; }
    public IEnumerable<QuestionWithAnswersAndOptionsDto> Questions { get; set; }
}