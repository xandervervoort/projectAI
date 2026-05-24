using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IP.BL.Domain.Users;

public class SharedPlatformOwner
{
    [Key]
    public int Id { get; set; }
    [NotMapped] public Owner Owner { get; set; }
    [NotMapped] public SharedPlatform SharedPlatform { get; set; }
}