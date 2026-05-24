using IP.BL;
using IP.BL.Domain.Tenant;
using IP.BL.QuestionManager;
using IP.BL.TenantManager;
using IP.UI.MVC.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IP.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionManager _questionManager;
    private readonly ITenantManager _tenantManager;
    private readonly TenantContext _tenantContext;
    private readonly IStorageService _storageService;

    public QuestionsController(IQuestionManager questionManager, ITenantManager tenantManager,
        TenantContext tenantContext, IStorageService storageService)
    {
        _questionManager = questionManager;
        _tenantManager = tenantManager;
        _tenantContext = tenantContext;
        _storageService = storageService;
    }

    [Authorize]
    [HttpPost]
    public ActionResult CreateQuestion(NewQuestionListDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var host = Request.Host.Host;
        var subdomain = host.Split('.')[0];

        var tenant = _tenantContext.Tenant ?? _tenantManager.GetTenantBySubdomain(subdomain);
        if (tenant == null) return BadRequest("Tenant not found");

        var result = new List<CreatedQuestionDto>();
        
        foreach (var question in dto.Questions)
        {
            var created =
                _questionManager.AddQuestion(question.Type, question.QuestionTitle, question.IsRequired, question.SurveyId, tenant.Id);

            if (created == null) return BadRequest();

            result.Add(new CreatedQuestionDto
            {
                Id = created.Id,
                ClientId = question.ClientId,
            });
        }

        return Created(uri: String.Empty, result);
    }

    [Authorize]
    [HttpPut]
    public ActionResult UpdateQuestion(PutQuestionListDto dto)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        foreach (var question in dto.Questions)
        {
            var questionToUpdate = _questionManager.GetQuestionById(question.Id);
            
            if (questionToUpdate == null) return NotFound();
            
            questionToUpdate.QuestionTitle =  question.QuestionTitle;
            
            _questionManager.UpdateQuestion(questionToUpdate);
        }
        
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public ActionResult DeleteQuestion(int id)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
        {
            return Unauthorized();
        }
        var question = _questionManager.GetQuestionById(id);
        
        if (question == null) return NotFound();
        
        _questionManager.DeleteQuestion(question);
        
        return NoContent();
    }
    
    [Authorize]
    [HttpPost("{id}/images")]
    public async Task<ActionResult> AddImagesToQuestion(int id, [FromForm] List<IFormFile> images)
    {
        if (!User.IsInRole(Constans.TheClubRole) &&
            !User.IsInRole(Constans.CompanyRole))
            return Unauthorized();

        var question = _questionManager.GetQuestionById(id);
        if (question == null) return NotFound();

        var imageList = new List<(string url, string altText)>();
        foreach (var file in images)
        {
            var url = await _storageService.UploadAsync(file);
            imageList.Add((url, file.FileName));
        }

        _questionManager.AddImagesToQuestion(question, imageList);
        return NoContent();
    }
}