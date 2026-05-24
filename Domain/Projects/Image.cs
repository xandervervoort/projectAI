using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;

namespace IP.BL.Domain.Projects;

public class Image
{
    [Key]
    public int Id { get; set; }
    public String Url { get; set; }
    public String AltText { get; set; }
    public Project? Project { get; set; }
    public Idea? Idea { get; set; }
    public Question? Question { get; set; }
}