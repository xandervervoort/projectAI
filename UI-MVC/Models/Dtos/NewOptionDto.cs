using System.ComponentModel.DataAnnotations;

namespace IP.UI.MVC.Models.Dtos;

public class NewOptionDto
{
    [Required]
    public string Value { get; set; }
    [Required]
    public int QuestionId { get; set; }
}