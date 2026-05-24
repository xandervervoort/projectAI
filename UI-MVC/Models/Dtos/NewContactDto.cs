using System.ComponentModel.DataAnnotations;

namespace IP.UI.MVC.Models.Dtos;

public class NewContactDto
{
    [Required]
    public string Email { get; set; }
}