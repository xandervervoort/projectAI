using IP.BL.Domain.Projects.Ideas;
using IP.UI.MVC.Models.Dtos;

namespace IP.UI.MVC.Models.Dtos;

public class ProjectDto
{
    public string Name { get; set; }
    public string Introduction { get; set; }
    public string LogoUrl { get; set; }
    public string Theme { get; set; }
    public List<ImageDto> Images { get; set; }
    public List<String> Topics { get; set; }
}