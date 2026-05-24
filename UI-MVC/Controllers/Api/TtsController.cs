using IP.BL;
using IP.BL.AI.Services;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class TtsController : ControllerBase
{
    private readonly TtsService _ttsService;
    private readonly IManager _manager;

    public TtsController(IManager manager, TtsService ttsService)
    {
        _ttsService = ttsService;
        _manager = manager;
    }

    [HttpGet("idea/{id:int}/speak")]
    public async Task<IActionResult> SpeakIdea(int id, CancellationToken cancellationToken = default)
    {
        var idea = _manager.GetOneIdeaById(id);
        if (idea == null) return NotFound();
        
        var text = string.IsNullOrWhiteSpace(idea.Title) ? idea.Body : $"{idea.Title}. {idea.Body}";

        try
        {
            var audioBytes = await _ttsService.SpeakAsync(text, cancellationToken: cancellationToken);
            return File(audioBytes, "audio/mpeg");
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
}