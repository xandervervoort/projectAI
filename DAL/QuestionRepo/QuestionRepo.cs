using IP.BL.Domain.Projects.Surveys;
using Microsoft.EntityFrameworkCore;

namespace IP.DAL.QuestionRepo;

public class QuestionRepo : IQuestionRepo
{
    private readonly IpDbContext _context;

    public QuestionRepo(IpDbContext context)
    {
        _context = context;
    }
    
    #region Question

    public void CreateQuestion(Question question)
    {
        _context.Question.Add(question);
        _context.SaveChanges();
    }

    public Question ReadQuestionById(int questionId)
    {
        return _context.Question
            .Include(q => q.Images)
            .SingleOrDefault(q => q.Id == questionId);
    }

    public void UpdateQuestion(Question question)
    {
        _context.Question.Update(question);
        _context.SaveChanges();
    }

    public void DeleteQuestion(Question question)
    {
        _context.Question.Remove(question);
        _context.SaveChanges();
    }

    #endregion
}