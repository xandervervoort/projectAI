using IP.BL;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;
using IP.BL.ProjectManager;
using IP.BL.QuestionManager;
using IP.BL.TenantManager;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class SurveysController : ControllerBase
{
    private readonly IManager _manager;
    private readonly ISurveyManager _surveyManager;
    private readonly IQuestionManager _questionManager;
    private readonly ITenantManager _tenantManager;
    private readonly IProjectManager _projectManager;
    private readonly TenantContext _tenantContext;
    private readonly IStorageService _storageService;

    public SurveysController(IManager manager, ISurveyManager surveyManager, ITenantManager tenantManager,
        IProjectManager projectManager, TenantContext tenantContext, IQuestionManager questionManager,
         IStorageService storageService)
    {
        _manager = manager;
        _surveyManager = surveyManager;
        _tenantManager = tenantManager;
        _projectManager = projectManager;
        _tenantContext = tenantContext;
        _questionManager = questionManager;
        _storageService = storageService;
    }

    [HttpGet("{projectName}/survey")]
    public ActionResult GetSurvey(string projectName)
    {
        var survey = _surveyManager.GetSurveyByProjectNameWhiteQuestionsAndOptions(projectName);

        if (survey == null) return NotFound();

        var dto = new GetSurveyDto
        {
            Id = survey.Id,
            Type = survey.Type.ToString(),
            OptIn = survey.OptIn,
            Questions = survey.Questions.Select(q => new QuestionDto
            {
                Id = q.Id,
                Type = q.Type.ToString(),
                QuestionTitle = q.QuestionTitle,
                Options = q.Options.Select(o => new QuestionOptionDto
                {
                    Id = o.Id,
                    Value = o.Value,
                }),
                Images = q.Images?.Select(i => new ImageDto
                {
                    Url = _storageService.GetUrl(i.Url),
                    AltText = i.AltText
                }).ToList() ?? new()
            })
        };

        return Ok(dto);
    }


    [HttpGet("{projectName}/{surveyId}")]
    public ActionResult<Survey> GetQuestions(string projectName, int surveyId)
    {
        var survey = _manager.GetSurveyOfProject(projectName, surveyId);

        if (survey == null) return NotFound();
        

        return Ok(new GetSurveyForQuestionsDto
        {
            Id = survey.Id,
            Type = survey.Type.ToString(),
            ProjectPrompt = survey.Project.ProjectPrompts
                .SingleOrDefault(p => p.Service == "survey-chat")
                ?.CompiledExtension,
            Questions = survey.Questions.Select(q => new GetQuestionDto
            {
                Id = q.Id,
                QuestionTitle = q.QuestionTitle,
                Type = q.Type,
                IsRequired = q.IsRequired,
                OptIn = q.Survey.OptIn,
                Options = q.Options.Select(o => new QuestionOptionDto
                {
                    Id = o.Id,
                    Value = o.Value,
                }).ToList(),
                Images = q.Images?.Select(i => new ImageDto
                {
                    Url = _storageService.GetUrl(i.Url),
                    AltText = i.AltText
                }).ToList() ?? new()
            }),
        });
    }

    [HttpPost("submit")]
    public ActionResult SubmitSurvey(AnswerListDto dto)
    {
        foreach (var answer in dto.Answers)
        {
            var question = _questionManager.GetQuestionById(answer.QuestionId);

            if (question?.Type == QuestionType.MultipleChoice)
            {
                var values =  answer.Value.Split('|', StringSplitOptions.RemoveEmptyEntries);
                foreach (var value in values)
                {
                    _manager.AddAnswer(answer.QuestionId, value.Trim());
                }
            }
            else
            {
                _manager.AddAnswer(answer.QuestionId, answer.Value);
            }
        }

        return Created();
    }

    [Authorize]
    [HttpPost]
    public ActionResult CreateSurvey(NewSurveyDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var host = Request.Host.Host;
        var subdomain = host.Split('.')[0];

        var tenant = _tenantContext.Tenant ?? _tenantManager.GetTenantBySubdomain(subdomain);
        if (tenant == null) return BadRequest("Unknown Tenant");

        var survey = _surveyManager.AddSurvey(dto.Type, dto.ProjectName, tenant.Id, dto.OptIn);

        if (survey == null) return BadRequest();

        return Created(string.Empty, new CreatedSurveyDto
        {
            Id = survey.Id,
            ProjectName = survey.Project.Name,
            Type = survey.Type,
            OptIn = survey.OptIn,
            Tennant = survey.TenantId
        });
    }
    
    [Authorize]
    [HttpGet("{projectName}")]
    public ActionResult GetProjectWithEverything(string projectName)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var project = _projectManager.GetProjectByNameWithSurveyWithQuestionsWithAnswersAndOptions(projectName);

        if (project == null) return NotFound();

        var dto = new ProjectWithSurveyDto
        {
            Id = project.Id,
            Survey = project.Surveys.Select(survey => new SurveyWithQuestionDto
            {
                Id = survey.Id,
                Questions = survey.Questions.Select(question => new QuestionWithAnswersAndOptionsDto
                {
                    Id = question.Id,
                    QuestionTitle = question.QuestionTitle,
                    Type = question.Type,
                    Answers = question.Answers.Select(answer => new AnswerDto
                    {
                        Value = answer.Value,
                    }),
                    Options = question.Options.Select(option => new QuestionOptionDto
                    {
                        Id = option.Id,
                        Value = option.Value,
                    })
                })
            })
        };

        return Ok(dto);
    }

    [Authorize]
    [HttpPut("{id}")]
    public ActionResult UpdateSurvey(int id, PutSurveyDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var survey = _surveyManager.GetSurveyById(id);

        if (survey == null) return NotFound();

        switch (dto.Type)
        {
            case "chat":
                survey.Type = SurveyType.Chat;
                break;
            case "scroll":
                survey.Type = SurveyType.Scroll;
                break;
            default:
                return BadRequest();
        }
        survey.OptIn = dto.OptIn;
        _surveyManager.UpdateSurvey(survey);

        return NoContent();
    }
}