using IP.BL.Domain.Projects.Surveys;

namespace IP.UI.MVC.Models.Dtos;

public class CreatedSurveyDto
{
    public int Id { get; set; }
    public Guid Tennant { get; set; }
    public string ProjectName { get; set; }
    public SurveyType Type { get; set; }
    public bool OptIn { get; set; }
}