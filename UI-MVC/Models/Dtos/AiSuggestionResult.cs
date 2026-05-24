using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace IP.UI.MVC.Models.Dtos;

public class AiSuggestionResult
{
    [JsonPropertyName("title")] public string Title { get; set; }
    [JsonPropertyName("body")] public string Body { get; set; }
}