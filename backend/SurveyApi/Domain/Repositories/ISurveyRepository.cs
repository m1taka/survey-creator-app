using SurveyApi.Domain.Entities;

namespace SurveyApi.Domain.Repositories;

public interface ISurveyRepository
{
    Task<IEnumerable<Survey>> GetAllAsync();
    Task<Survey?> GetByIdAsync(string id);
    Task<Survey> AddAsync(Survey survey);
    Task<Survey> UpdateAsync(Survey survey);
    Task DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}
