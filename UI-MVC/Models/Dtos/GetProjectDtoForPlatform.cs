namespace IP.UI.MVC.Models.Dtos;

public class GetProjectDtoForPlatform
{ 
    public int Id { get; set; }
    public string Name { get; set; }
    public String State { get; set; }
    public String LastChanged { get; set; }
    public String CreatedAt { get; set; }
    public String EndDate { get; set; }
    public int IdeasCount { get; set; }
    public int Participants { get; set; }
}