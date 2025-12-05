using Microsoft.EntityFrameworkCore;
using SurveyApi.Domain.Entities;
using SurveyApi.Domain.Repositories;
using SurveyApi.Domain.Exceptions;
using SurveyApi.Infrastructure.Persistence;

namespace SurveyApi.Infrastructure.Repositories;

public class SurveyRepository : ISurveyRepository
{
    private readonly SurveyDbContext _context;

    public SurveyRepository(SurveyDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Survey>> GetAllAsync()
    {
        return await _context.Surveys
            .Include(s => s.Questions)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<Survey?> GetByIdAsync(string id)
    {
        return await _context.Surveys
            .Include(s => s.Questions)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Survey> AddAsync(Survey survey)
    {
        _context.Surveys.Add(survey);
        await _context.SaveChangesAsync();
        return survey;
    }

    public async Task<Survey> UpdateAsync(Survey survey)
    {
        _context.Surveys.Update(survey);
        await _context.SaveChangesAsync();
        return survey;
    }

    public async Task DeleteAsync(string id)
    {
        var survey = await GetByIdAsync(id);
        if (survey == null)
            throw new SurveyNotFoundException(id);

        _context.Surveys.Remove(survey);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _context.Surveys.AnyAsync(s => s.Id == id);
    }
}
