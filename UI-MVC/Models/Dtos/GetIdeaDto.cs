using IP.BL.Domain.Projects.Ideas;

namespace IP.UI.MVC.Models.Dtos;

public class GetIdeaDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public string Topic { get; set; }
    public string TopicDescription { get; set; }
    public bool AiFlagged { get; set; }
    public DateTime PostedAt { get; set; }
    public bool Visible { get; set; }
    public double? QualityScoreAi { get; set; }
    public SurveyTypeIdea Type { get; set; }
    public List<ImageDto> Images { get; set; } = new();
}