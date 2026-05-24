using System.ComponentModel.DataAnnotations;

namespace IP.UI.MVC.Models.Dtos;

public class PutOptionsDto
{
    [Required] public int Id { get; set; }
    [Required] public string Value { get; set; }
}