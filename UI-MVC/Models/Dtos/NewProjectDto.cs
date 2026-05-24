using Microsoft.AspNetCore.Http;

namespace IP.UI.MVC.Models.Dtos;

public class NewProjectDto
{
    public string Title { get; set; }
    public string Introduction { get; set; }
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    
    public string Topics { get; set; }
    
    public IFormFile Logo { get; set; }
    public List<IFormFile> Images { get; set; }
    public string Theme { get; set; }
}