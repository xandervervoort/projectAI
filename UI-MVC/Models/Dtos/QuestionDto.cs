namespace IP.UI.MVC.Models.Dtos;

public class QuestionDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string QuestionTitle { get; set; }
    public IEnumerable<QuestionOptionDto> Options { get; set; }
    public List<ImageDto> Images { get; set; } = new();
}