using System.ComponentModel.DataAnnotations;

namespace IP.UI.MVC.Models.Dtos;

public class AnswerDto
{
    public int QuestionId { get; set; }
    [Required]
    public string Value { get; set; }
}