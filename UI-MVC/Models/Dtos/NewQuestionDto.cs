using System.ComponentModel.DataAnnotations;

namespace IP.UI.MVC.Models.Dtos;

public class NewQuestionDto
{
    [Required]
    public string Type { get; set; }
    [Required]
    public string QuestionTitle { get; set; }
    public bool IsRequired { get; set; }
    [Required]
    public int SurveyId { get; set; }

    public string ClientId { get; set; }
}