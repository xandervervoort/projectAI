namespace IP.UI.MVC.Models.Dtos;

public class GetReactionWithEmotjiDto
{
    public int Id { get; set; }
    public bool Visible { get; set; }
    public bool AiFlagged { get; set; }
    public string Body { get; set; }
    public string Title { get; set; }
    public DateTime PostedAt { get; set; }
    public ICollection<EmojiDto> Emojis { get; set; }
}