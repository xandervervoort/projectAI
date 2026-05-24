using System.Text;
using System.Text.RegularExpressions;
using IP.BL;
using IP.BL.AI;
using IP.BL.AI.Services;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.QuestionManager;
using IP.UI.MVC.AI.Services;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace IP.UI.MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ChatsController : ControllerBase
{
    private readonly ChatService _chat;
    private readonly IManager _manager;
    private readonly IQuestionManager _questionManager;
    private readonly PromptLoader _promptLoader;
    private readonly ConversationHistoryService _history;
    private readonly SurveyAnswerService _answers;

    public ChatsController(ChatService chat, IManager manager, PromptLoader promptLoader, 
        ConversationHistoryService conversationHistory, SurveyAnswerService answers, IQuestionManager questionManager)
    {
        _chat = chat;
        _manager = manager;
        _promptLoader = promptLoader;
        _history = conversationHistory;
        _answers = answers;
        _questionManager = questionManager;
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartSurvey(StartChatDto dto)
    {
        var survey = _manager.GetSurveyOfProject(dto.ProjectName,  dto.SurveyId);
        if (survey == null) return NotFound("Survey not found");
        
        var projectId = survey.Project.Id;
        if (projectId <= 0) return BadRequest("Invalid Project Id");
        
        var existingHistory = _history.GetSurveyHistory(projectId, dto.SurveyId);
        if (existingHistory.Count > 0)
        {
            var lastAiText = existingHistory
                .LastOrDefault(m => m.Role == ChatRole.Assistant)?.Text ?? string.Empty;
            var (restoredReply, restoredQuestionId, _) =  ExtractQuestionId(lastAiText);

            return Ok(new ChatResponseDto
            {
                Reply = restoredReply,
                QuestionId = restoredQuestionId,
                Done = restoredQuestionId == "done",
                Answers = _answers.GetAnswers(projectId, survey.Id)
            });
        }
        
        var systemPrompt = BuildPrompt(survey);

        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemPrompt),
            new ChatMessage(ChatRole.User, "Please start the survey!")
        };
        
        var response = await  _chat.ExecuteAsync(messages, AITask.Chat);
        var rawReply = response.Messages.LastOrDefault()?.Text ?? string.Empty;
        var (cleanReply, questionId, _) = ExtractQuestionId(rawReply);
        
        _history.AppendSurvey(
            projectId, 
            survey.Id, 
            "Please start the survey!",
            rawReply);

        return Ok(new ChatResponseDto
        {
            Reply = cleanReply,
            QuestionId = questionId,
            Done = false,
            Answers = _answers.GetAnswers(projectId, survey.Id)
        });
    }
    
    [HttpPost("message")]
    public async Task<IActionResult> SendMessage(ChatMessageDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.UserMessage)) return BadRequest("UserMessage is required");
        
        var survey = _manager.GetSurveyOfProject(dto.ProjectName,  dto.SurveyId);
        if (survey == null) return NotFound("Survey not found");
        
        var projectId = survey.Project.Id;
        if (projectId <= 0) return BadRequest("Invalid Project Id");
        
        var systemPrompt = BuildPrompt(survey);
        var messages = new List<ChatMessage> { new ChatMessage(ChatRole.System, systemPrompt) };
        messages.AddRange(_history.GetSurveyHistory(projectId, survey.Id));
        messages.Add(new ChatMessage(ChatRole.User, dto.UserMessage));

        var response = await _chat.ExecuteAsync(messages, AITask.Chat);
        var rawReply = response.Messages.LastOrDefault()?.Text ?? string.Empty;
        var (cleanReply, returnedQId, extractedAnswer) = ExtractQuestionId(rawReply);
        
        _history.AppendSurvey(projectId, survey.Id, dto.UserMessage, rawReply);

        // Save answer if question ID provided and AI is not re-asking the same question
        if (!string.IsNullOrWhiteSpace(dto.AnsweredQuestionId) && 
            int.TryParse(dto.AnsweredQuestionId, out var answeredQId) && 
            answeredQId > 0)
        {
            bool extractionSucceeded = !string.IsNullOrWhiteSpace(extractedAnswer);
            var question = _questionManager.GetQuestionById(answeredQId);

            if (question != null && extractionSucceeded && IsValidAnswer(question, extractedAnswer))
            {
                _answers.SetAnswers(
                    projectId,
                    survey.Id,
                    answeredQId.ToString(),
                    extractedAnswer);
            }
        }
        
        var done = returnedQId == "done";
        return Ok(new ChatResponseDto
        {
            Reply = cleanReply,
            QuestionId = returnedQId,
            Done = done,
            Answers = _answers.GetAnswers(projectId, survey.Id)
        });
    }

    [HttpGet("answers")]
    public IActionResult GetAnswers(string projectName, int surveyId)
    {
        var survey = _manager.GetSurveyOfProject(projectName, surveyId);
        if (survey == null) return NotFound("Survey not found");
        
        return Ok(_answers.GetAnswers(survey.Project.Id, survey.Id));
    }
    
    [HttpDelete("session")]
    public IActionResult ClearSession(string projectName, int surveyId)
    {
        var survey = _manager.GetSurveyOfProject(projectName, surveyId);
        if (survey == null) return NotFound("Survey not found");
        
        _history.ClearSurveyHistory(survey.Project.Id, survey.Id);
        _answers.ClearAnswers(survey.Project.Id, survey.Id);
        return NoContent();
    }

    private string BuildPrompt(Survey survey)
    {
        var extension = survey.Project.ProjectPrompts
            .FirstOrDefault(p => p.Service == "survey-chat")
            ?.CompiledExtension as string;
        return _promptLoader.BuildSurveyChatPrompt(survey.Questions, extension);
    }

    private static (string cleanReply, string questionId, string extractedAnswer) ExtractQuestionId(string raw)
    {
        if ( string.IsNullOrWhiteSpace(raw)) return (string.Empty, string.Empty, null);
        
        var options = RegexOptions.IgnoreCase | RegexOptions.Singleline;

        var qRegex = new Regex(@"<q-id>\s*(.*?)\s*</q-id>", options);
        var aRegex = new Regex(@"<answer>\s*(.*?)\s*</answer>", options);
        
        var questionMatches = qRegex.Matches(raw);

        if (questionMatches.Count == 0)
        {
            return (raw.Trim(), string.Empty, null);
        }

        if (questionMatches.Count > 1)
        {
            // take first but still log/ignore extras
        }
        
        var questionMatch = questionMatches[0];
        
        var answerMatch = aRegex.Match(raw);

        var id = questionMatch.Groups[1].Value.Trim();
        var extractedAnswer = answerMatch.Success ? answerMatch.Groups[1].Value.Trim() : null;
        var cleanReply = qRegex.Replace(raw, "");

       cleanReply = aRegex.Replace(cleanReply, "");
       cleanReply = cleanReply.Trim();

        return (cleanReply.Trim(), id, extractedAnswer);
    }

    private bool IsValidAnswer(Question question, string answer)
    {
        if (question == null) return false;
        if (string.IsNullOrWhiteSpace(answer)) return false;

        answer = answer.Trim();

        switch (question.Type)
        {
            case QuestionType.SingleChoice:
                return question.Options.Any(o => string.Equals(o.Value, answer, StringComparison.InvariantCultureIgnoreCase));
            case QuestionType.MultipleChoice:
                var values = answer.Split('|', StringSplitOptions.RemoveEmptyEntries);
                return values.All(v => question.Options.Any(o => string.Equals(o.Value, v.Trim(), StringComparison.InvariantCultureIgnoreCase)));
            case QuestionType.Range:
                if(!int.TryParse(answer, out var num)) return false;
                return num is <= 10 and >= 0;
            case QuestionType.Open:
                return !string.IsNullOrWhiteSpace(answer);
            default:
                return false;
        }
    }
}