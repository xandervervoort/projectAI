namespace IP.UI.MVC.Models.Dtos;

public class GetIdeaWithEmojiDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Topic { get; set; }
    public string Body { get; set; }
    public List<EmojiDto> Emojis { get; set; }
    public List<ImageDto> Images { get; set; } = new ();
}