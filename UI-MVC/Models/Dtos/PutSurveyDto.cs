using System.ComponentModel.DataAnnotations;

namespace IP.UI.MVC.Models.Dtos;

public class PutSurveyDto
{
    [Required]
    public string Type { get; set; }
    public bool OptIn { get; set; }
}