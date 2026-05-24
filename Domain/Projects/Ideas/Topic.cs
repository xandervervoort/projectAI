using System.ComponentModel;

namespace IP.BL.Domain.Projects.Ideas;

public class Topic
{
    public int Id { get; set; }
    public string Value { get; set; }
    public Project? Project { get; set; }
    public ICollection<Idea>? Ideas { get; set; }
}