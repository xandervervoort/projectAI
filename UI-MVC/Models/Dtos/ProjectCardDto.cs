namespace IP.UI.MVC.Models.Dtos;

public class ProjectCardDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string State { get; set; }
    public DateOnly CreatedAt { get; set; }
    public int IdeasCount { get; set; }
    public int Participants { get; set; }
}