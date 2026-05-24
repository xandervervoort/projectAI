using IP.BL.Domain.Projects.Surveys;
using Microsoft.EntityFrameworkCore;

namespace IP.DAL.SurveyRepo;

public class SurveyRepo : ISurveyRepo
{
    private readonly IpDbContext _context;

    public SurveyRepo(IpDbContext context)
    {
        _context = context;
    }
    
    #region Survey

    public void CreateSurvey(Survey survey)
    {
        _context.Survey.Add(survey);
        _context.SaveChanges();
    }

    public Survey ReadSurveyById(int surveyId)
    {
        return _context.Survey.Find(surveyId);
    }

    public Survey ReadSurveyByProjectNameWhiteQuestionsAndOptions(string projectName)
    {
        return _context.Survey
            .Include(s => s.Project)
            .Include(s => s.Questions)
            .ThenInclude(q => q.Options)
            .Include(s => s.Questions)
            .ThenInclude(q => q.Images)
            .SingleOrDefault(s => s.Project.Name == projectName);
    }

    public void UpdateSurvey(Survey survey)
    {
        _context.Survey.Update(survey);
        _context.SaveChanges();
    }

    #endregion
    
}