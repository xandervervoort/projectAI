using System.ComponentModel.DataAnnotations;
using IP.BL.Domain.Projects.Ideas;

namespace IP.UI.MVC.Models.Dtos;

public class NewIdeaViewModelDto
{
    [Required] public string Title { get; set; }
    [Required] public string Body { get; set; }
    public string ProjectName { get; set; }
    public double? QualityScore { get; set; }
    public string Topic { get; set; }
    public List<IFormFile>? Images { get; set; }
}