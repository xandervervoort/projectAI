using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using IP.BL;
using IP.BL.AI;
using IP.BL.AI.Services;
using IP.BL.Domain.Extensions;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.IdeaManager;
using IP.BL.ProjectManager;
using IP.BL.SessionManager;
using IP.UI.MVC.AI.Services;
using IP.UI.MVC.Models.Dtos;
using Microsoft.Extensions.AI;
using Microsoft.Identity.Client;

namespace IP.UI.MVC.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class IdeasController : ControllerBase
{
    private const int Qualitytreshold = 35;
    private readonly IManager _manager;
    private readonly IProjectManager _projectManager;
    private readonly Embeddingservice _embeddingService;
    private readonly IIdeaManager _ideaManager;
    private readonly ModerationService _moderation;
    private readonly ChatService _chatService;
    private readonly ConversationHistoryService _history;
    private readonly AiRateLimitService _rateLimiter;
    private readonly string _aiSuggestPrompt;
    private readonly ISessionManager _sessionManager;
    private readonly IStorageService _storageService;

    public IdeasController(IManager manager, ModerationService moderation, ChatService chatService
        , PromptLoader promptLoader, IProjectManager projectManager, ConversationHistoryService conversationHistoryService,
        AiRateLimitService rateLimiter, ISessionManager sessionManager,IStorageService stroageService, IIdeaManager ideaManager, Embeddingservice embeddingService)
    {
        _manager = manager;
        _projectManager = projectManager;
        _chatService = chatService;
        _moderation = moderation;
        _aiSuggestPrompt = promptLoader.Get("ai-suggest", "system");
        _history = conversationHistoryService;
        _rateLimiter = rateLimiter;
        _sessionManager = sessionManager;
        _storageService = stroageService;
        _ideaManager = ideaManager;
        _embeddingService = embeddingService;
    }
    
    private string GetUserId()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId)) return userId;

        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
    
    private IEnumerable<GetIdeaDto> MapToDto(IEnumerable<Idea> ideas) =>
        ideas.Select(i => new GetIdeaDto
        {
            Id               = i.Id,
            AiFlagged        = i.AiFlagged,
            Body             = i.Body,
            QualityScoreAi   = i.QualityScoreAi,
            PostedAt         = i.PostedAt,
            Title            = i.Title,
            Topic = i.Topic.Value,
            Visible          = i.Visible,
            Type             = i.Type,
            Images = i.Images?.Select(img => new ImageDto
            {
                Url = _storageService.GetUrl(img.Url),
                AltText = img.AltText
            }).ToList() ?? new()
        });

    [HttpGet("{projectName}/GetAllIdeas")]
    public IActionResult GetIdeas(string projectName)
    {
        var ideas = _manager.GetAllIdeas(projectName);
        if (ideas == null) return NotFound();
        return Ok(MapToDto(ideas));
    }
        
    [HttpGet("{projectName}/GetSortedIdeas")]
    public async Task<IActionResult> GetSortedIdeas(string projectName)
    {
        var allIdeas = _manager.GetAllIdeas(projectName);
        if (allIdeas == null) return NotFound();
 
        var visibleIdeas = allIdeas.Where(i => !i.AiFlagged).ToList();
        
        IEnumerable<Idea> userIdeas = Enumerable.Empty<Idea>();
        if (Request.Cookies.TryGetValue(Constans.JongereCoekie, out var cookieValue)
            && !string.IsNullOrWhiteSpace(cookieValue))
        {
            userIdeas = _ideaManager.GetIdeasOfSessionValue(cookieValue).ToList();
        }
 
        var rng = new Random();
 
        if (!userIdeas.Any())
            return Ok(MapToDto(visibleIdeas.OrderBy(_ => rng.Next())));
 
        var lastUserIdea  = userIdeas.OrderByDescending(i => i.PostedAt).First();
        var referenceText = $"{lastUserIdea.Title} {lastUserIdea.Body}";
 
        // Remove own ideas from the public feed
        var otherIdeas = visibleIdeas
            .Where(i => userIdeas.All(u => u.Id != i.Id))
            .ToList();
 
        if (otherIdeas.Count <= 3)
            return Ok(MapToDto(otherIdeas.OrderBy(_ => rng.Next())));
 
        try
        {
            var candidateTexts = otherIdeas.Select(i => $"{i.Title} {i.Body}").ToList();
 
            var topIndices = await _embeddingService.GetTopSimilarIndicesAsync(
                referenceText, candidateTexts, topN: 3);
 
            var top3     = topIndices.Select(idx => otherIdeas[idx]).ToList();
            var topIdSet = topIndices.ToHashSet();
            var rest     = otherIdeas
                .Where((_, idx) => !topIdSet.Contains(idx))
                .OrderBy(_ => rng.Next());
 
            return Ok(MapToDto(top3.Concat(rest)));
        }
        catch
        {
            return Ok(MapToDto(otherIdeas.OrderBy(_ => rng.Next())));
        }
    }
    [HttpGet("{projectName}/GetMyIdeas")]
    public IActionResult GetMyIdeas(string projectName)
    {
        if (!Request.Cookies.TryGetValue(Constans.JongereCoekie, out var cookieValue)
            || string.IsNullOrWhiteSpace(cookieValue))
        {
            return Unauthorized();
        }
 
        var userIdeas = _ideaManager
            .GetIdeasOfSessionValue(cookieValue)
            .Where(i => string.Equals(i.Project.Name, projectName, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(i => i.PostedAt)
            .ToList();
 
        return Ok(MapToDto(userIdeas));
    }
    
    [HttpGet("{projectName}/GetControversialIdeas")]
    public async Task<IActionResult> GetControversialIdeas(string projectName)
    {
        var allIdeas = _manager.GetAllIdeas(projectName);
        if (allIdeas == null) return NotFound();
 
        var visibleIdeas = allIdeas.Where(i => !i.AiFlagged).ToList();
 
        IEnumerable<Idea> userIdeas = Enumerable.Empty<Idea>();
        if (Request.Cookies.TryGetValue(Constans.JongereCoekie, out var cookieValue)
            && !string.IsNullOrWhiteSpace(cookieValue))
        {
            userIdeas = _ideaManager.GetIdeasOfSessionValue(cookieValue).ToList();
        }
 
        var rng = new Random();
 
        // No user ideas → fall back to random (nothing to be "controversial" against)
        if (!userIdeas.Any())
            return Ok(MapToDto(visibleIdeas.OrderBy(_ => rng.Next())));
 
        var lastUserIdea  = userIdeas.OrderByDescending(i => i.PostedAt).First();
        var referenceText = $"{lastUserIdea.Title} {lastUserIdea.Body}";
 
        // Remove own ideas from the public feed
        var otherIdeas = visibleIdeas
            .Where(i => userIdeas.All(u => u.Id != i.Id))
            .ToList();
 
        if (otherIdeas.Count <= 3)
            return Ok(MapToDto(otherIdeas.OrderBy(_ => rng.Next())));
 
        try
        {
            var candidateTexts = otherIdeas.Select(i => $"{i.Title} {i.Body}").ToList();
 
            // GetTopSimilarIndicesAsync returns indices sorted highest → lowest similarity.
            // We want the OPPOSITE: least similar ideas first (controversial).
            // So we get ALL indices sorted by similarity and reverse them.
            var topIndices = await _embeddingService.GetTopSimilarIndicesAsync(
                referenceText, candidateTexts, topN: otherIdeas.Count);
 
            // Reverse so least-similar comes first
            var controversialOrder = topIndices.Reverse().ToList();
 
            var ordered = controversialOrder.Select(idx => otherIdeas[idx]);
            return Ok(MapToDto(ordered));
        }
        catch
        {
            return Ok(MapToDto(otherIdeas.OrderBy(_ => rng.Next())));
        }
    }

    [HttpGet("{id}/idea")]
    public IActionResult GetOneIdea(int id)
    {
        var idea = _manager.GetOneIdeaByIdWithEmoji(id);
        if (idea == null) return NotFound();

        var dto = new GetIdeaWithEmojiDto
        {
            Id = idea.Id,
            Body = idea.Body,
            Title = idea.Title,
            Topic = idea.Topic.Value,
            Emojis = idea.Emojis.Select(e => new EmojiDto
            {
                Id = e.Id,
                Name = e.Name,
                Count = e.Count,
            }).ToList(),
            Images = idea.Images?.Select(i => new ImageDto
            {
                Url = _storageService.GetUrl(i.Url),
                AltText = i.AltText
            }).ToList ()
        };
        return Ok(dto);
    }

    [HttpGet("{id}/reaction")]
    public IActionResult GetAllReactionOfIdea(int id)
    {
        ICollection<Reaction> reactions = _manager.GetAllReactionsOfIdeaWithEmoji(id);
        
        if (reactions == null) return NotFound();

        return Ok(reactions
            .Where(r => !r.AiFlagged)
            .Select(r => new GetReactionWithEmotjiDto
            {
                Id = r.Id, Body = r.Body,
                Title = r.Title, AiFlagged = r.AiFlagged,
                PostedAt = r.PostedAt, Visible = r.Visible,
                Emojis = r.Emojis.Select(e => new EmojiDto
                {
                    Count = e.Count, Id = e.Id, Name = e.Name,
                }).ToList()
                
            }));
    }

    [HttpPost("{id}/reaction")]
    public async Task<IActionResult> AddReaction(int id, [FromBody] ReactionDto dto)
    {
        var idea = _manager.GetOneIdeaByIdWithEmoji(id);
        if (idea == null) return NotFound();

        var modelResult = await _moderation.ModerateReactionAsync(dto.Title, dto.Body);
        if (modelResult.IsFlagged || modelResult.QualityScore < Qualitytreshold)
            return Ok(new
            {
                flagged = modelResult.IsFlagged,
                belowQuality = modelResult.QualityScore < Qualitytreshold,
                original = modelResult.HasOriginalIdea,
                qualityScore = modelResult.QualityScore,
                bodyTip = modelResult.BodyTip,
                flaggedFields = modelResult.FlaggedFields,
                titleReasons = modelResult.TitleReasons.Select(r => r.GetDescription()),
                bodyReasons = modelResult.BodyReasons.Select(r => r.GetDescription()),
            });

        var createdReaction = _manager.AddReactionToIdea(idea, dto.Title, dto.Body);
        if (createdReaction == null) return BadRequest("Could not create reaction");
        return Created("", new
        {
            flagged = false,
            belowQuality = false,
            reaction = new GetReactionWithEmotjiDto
            {
                Id = createdReaction.Id,
                AiFlagged = createdReaction.AiFlagged,
                Body = createdReaction.Body,
                Title = createdReaction.Title,
                PostedAt = createdReaction.PostedAt
            }
        });
    }

    [HttpPut("{id}/idea/emoji")]
    public IActionResult AddEmojiToIdea(int id, [FromBody] EmojiDto dto)
    {
        var idea = _manager.GetOneIdeaByIdWithEmoji(id);
        if (idea == null) return NotFound();
       
        var sessionValue = Request.Cookies[Constans.JongereCoekie];
        if (sessionValue == null) return Unauthorized();

        _manager.HandleIdeaEmoji(idea, dto.Name, sessionValue);
        var emoji = _manager.GetEmojiByNameAndIdea(dto.Name, idea);
        return Ok(emoji.Count);
    }

    [HttpPut("{id}/reaction/emoji")]
    public IActionResult AddEmojiToReaction(int id, [FromBody] EmojiDto dto)
    {
        var reaction = _manager.GetOneReactionByIdWithEmoji(id);
        if (reaction == null) return NotFound();

        var sessionValue = Request.Cookies[Constans.JongereCoekie];
        if (sessionValue == null) return Unauthorized();
        
        _manager.HandleReactionEmoji(reaction, dto.Name, sessionValue);
        var emoji = _manager.GetEmojiByNameAndReaction(dto.Name, reaction);
        return Ok(emoji.Count);
    }

    [HttpPost("{id}/reaction/flagged")]
    public IActionResult AddReactionFlagged(int id, [FromBody] ReactionDto dto)
    {
        var idea = _manager.GetOneIdeaById(id);
        if (idea == null) return NotFound();

        var createdReaction = _manager.AddReactionToIdea(idea, dto.Title, dto.Body, true);
        if(createdReaction == null) return BadRequest("Could not create reaction");
        return Created("", new
        {
            flagged = false, reaction = new GetReactionWithEmotjiDto
            {
                Id = createdReaction.Id,
                AiFlagged = createdReaction.AiFlagged,
                Body = createdReaction.Body,
                Title = createdReaction.Title,
                PostedAt = createdReaction.PostedAt
            }
        });
    }

    [HttpGet("{projectName}/topics")]
    public IActionResult GetTopics(string projectName)
    {
        var project = _manager.GetProjectByName(projectName);

        if (project == null)
            return NotFound();

        var topics = project.Topics.Select(t => new
        {
            value = t.Value
        });

        return Ok(topics);
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromForm] NewIdeaViewModelDto dto)
    {
        if (!Request.Cookies.ContainsKey(Constans.JongereCoekie)) return BadRequest("No Session Detected");
        
        var userId = GetUserId();
        if (await _rateLimiter.IsLimitReachedAsync(userId))
        {
            return StatusCode(429, new
            {
                error = "Te veel AI-aanvragen. Probeer het later opnieuw.",
                remainingCalls = 0
            });
        }

        await _rateLimiter.RegisterCallAsync(userId);
        var modelResult = await _moderation.ModerateIdeaAsync(dto.Title, dto.Body);
        if (modelResult.IsFlagged || modelResult.QualityScore < Qualitytreshold)
        {
            return Ok(new
            {
                flagged = modelResult.IsFlagged, 
                original = modelResult.HasOriginalIdea,
                qualityScore = modelResult.QualityScore,
                titleTip = modelResult.TitleTip,
                bodyTip = modelResult.BodyTip,
                flaggedFields = modelResult.FlaggedFields,
                titleReasons = modelResult.TitleReasons.Select(r => r.GetDescription()),
                bodyReasons = modelResult.BodyReasons.Select(r => r.GetDescription()),
            });
        }
        
        var cookieValue = Request.Cookies[Constans.JongereCoekie];
        var session = _sessionManager.GetSessionByValue(cookieValue);
        
        var imageList = new List<(string url, string altText)>();
        if (dto.Images != null)
        {
            foreach (var file in dto.Images)
            {
                var url = await _storageService.UploadAsync(file);
                imageList.Add((url, file.FileName));
            }
        }

        var createdIdea = _manager.AddIdea(dto.Title, dto.Body, dto.ProjectName, session ,dto.Topic, qualityScore: modelResult.QualityScore, images: imageList);
        if (createdIdea == null) return BadRequest("Could not create idea");
        
        return Created("",  new NewIdeaViewModelDto { Title = createdIdea.Title, Body = createdIdea.Body, });
    }

    [HttpPost("{projectName}/AiSuggest")]
    public async Task<IActionResult> AiSuggest(string projectName, [FromBody] AiSuggestDto vm)
    {
        var userId = GetUserId();
        if (await _rateLimiter.IsLimitReachedAsync(userId))
        {
            return StatusCode(429, new
            {
                error = "Te veel AI-aanvragen. Probeer het later opnieuw.",
                remainingCalls = 0
            });
        }

        await _rateLimiter.RegisterCallAsync(userId);
        var project =  _manager.GetProjectByName(projectName);
        if (project == null) return NotFound();
        
        var extension = _projectManager.GetProjectPrompt(project.Id, "ai-suggest", "system");
        var systemPrompt = extension?.CompiledExtension is not null 
            ? $"{_aiSuggestPrompt}\n{extension.CompiledExtension}"
            : _aiSuggestPrompt;
        
        var userMessage = 
            $"Flagged fields: {string.Join(",", vm.FlaggedFields)}\n" +
            $"TITLE: {vm.Title}\n" +
            $"BODY: {vm.Body}";
        
        var history = _history.GetHistory(project.Id);

        var messages = new List<ChatMessage>() { new (ChatRole.System, systemPrompt) };
        messages.AddRange(history);
        messages.Add(new ChatMessage(ChatRole.User, userMessage));
        
        var response = await _chatService.ExecuteAsync(messages, AITask.Chat);
        var raw = response.Text;

        try
        {
            var clean = raw.Trim().TrimStart('`').TrimEnd('`');
            if (clean.StartsWith("json")) clean = clean[4..].Trim();
            var suggestion = JsonSerializer.Deserialize<AiSuggestionResult>(clean);
            return Ok(suggestion);
        }
        catch
        {
            return Ok(new AiSuggestionResult {Title = vm.Title, Body = raw});
        }
    }

    [HttpPost("CreateFlagged")]
    public async Task<IActionResult> CreateFlagged([FromForm] NewIdeaViewModelDto vm)
    {
        if (!Request.Cookies.ContainsKey(Constans.JongereCoekie)) return BadRequest("No Session Detected");
        
        var cookieValue = Request.Cookies[Constans.JongereCoekie];

        var session = _sessionManager.GetSessionByValue(cookieValue);
        
        var imageList = new List<(string url, string altText)>();
        if (vm.Images != null)
        {
            foreach (var file in vm.Images)
            {
                var url = await _storageService.UploadAsync(file);
                imageList.Add((url, file.FileName));
            }
        }
        
        var createdIdea = _manager.AddIdea(vm.Title, vm.Body, vm.ProjectName, session, vm.Topic, flagged: true, vm.QualityScore, images: imageList);
        if (createdIdea == null) return BadRequest("Could not create idea");
        return Created("",  new NewIdeaViewModelDto
        {
            Title = createdIdea.Title,
            Body = createdIdea.Body,
        });
    }
}