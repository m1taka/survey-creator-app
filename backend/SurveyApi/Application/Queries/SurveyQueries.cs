using MediatR;
using SurveyApi.Application.DTOs;
using SurveyApi.Application.Mappings;
using SurveyApi.Domain.Repositories;

namespace SurveyApi.Application.Queries;

// Get All Surveys Query
public record GetAllSurveysQuery : IRequest<IEnumerable<SurveyDto>>;

public class GetAllSurveysQueryHandler : IRequestHandler<GetAllSurveysQuery, IEnumerable<SurveyDto>>
{
    private readonly ISurveyRepository _repository;

    public GetAllSurveysQueryHandler(ISurveyRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<SurveyDto>> Handle(GetAllSurveysQuery request, CancellationToken cancellationToken)
    {
        var surveys = await _repository.GetAllAsync();
        return surveys.Select(s => s.ToDto());
    }
}

// Get Survey By Id Query
public record GetSurveyByIdQuery(string Id) : IRequest<SurveyDto?>;

public class GetSurveyByIdQueryHandler : IRequestHandler<GetSurveyByIdQuery, SurveyDto?>
{
    private readonly ISurveyRepository _repository;

    public GetSurveyByIdQueryHandler(ISurveyRepository repository)
    {
        _repository = repository;
    }

    public async Task<SurveyDto?> Handle(GetSurveyByIdQuery request, CancellationToken cancellationToken)
    {
        var survey = await _repository.GetByIdAsync(request.Id);
        return survey?.ToDto();
    }
}
