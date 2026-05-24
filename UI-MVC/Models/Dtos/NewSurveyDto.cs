using System.ComponentModel.DataAnnotations;
using IP.BL.Domain.Projects.Surveys;

namespace IP.UI.MVC.Models.Dtos;

public class NewSurveyDto
{
    [Required]
    public string Type { get; set; }
    [Required]
    public string ProjectName { get; set; }
    public bool OptIn { get; set; }
}