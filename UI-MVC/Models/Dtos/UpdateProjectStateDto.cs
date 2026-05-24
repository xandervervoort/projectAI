using IP.BL.Domain.Projects;

namespace IP.UI.MVC.Models.Dtos;

public class UpdateProjectStateDto
{
    public int Id { get; set; }
    public string State { get; set; }
}