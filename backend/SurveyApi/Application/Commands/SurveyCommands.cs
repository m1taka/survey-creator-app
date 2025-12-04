using MediatR;
using SurveyApi.Application.DTOs;
using SurveyApi.Application.Mappings;
using SurveyApi.Domain.Repositories;

namespace SurveyApi.Application.Commands;

// Create Survey Command
public record CreateSurveyCommand(CreateSurveyDto Dto) : IRequest<SurveyDto>;

public class CreateSurveyCommandHandler : IRequestHandler<CreateSurveyCommand, SurveyDto>
{
    private readonly ISurveyRepository _repository;

    public CreateSurveyCommandHandler(ISurveyRepository repository)
    {
        _repository = repository;
    }

    public async Task<SurveyDto> Handle(CreateSurveyCommand request, CancellationToken cancellationToken)
    {
        var survey = request.Dto.ToEntity();
        var created = await _repository.AddAsync(survey);
        return created.ToDto();
    }
}

// Update Survey Command
public record UpdateSurveyCommand(string Id, UpdateSurveyDto Dto) : IRequest<SurveyDto>;

public class UpdateSurveyCommandHandler : IRequestHandler<UpdateSurveyCommand, SurveyDto>
{
    private readonly ISurveyRepository _repository;

    public UpdateSurveyCommandHandler(ISurveyRepository repository)
    {
        _repository = repository;
    }

    public async Task<SurveyDto> Handle(UpdateSurveyCommand request, CancellationToken cancellationToken)
    {
        var survey = await _repository.GetByIdAsync(request.Id);
        if (survey == null)
            throw new KeyNotFoundException($"Survey with id {request.Id} not found");

        survey.UpdateFromDto(request.Dto);
        var updated = await _repository.UpdateAsync(survey);
        return updated.ToDto();
    }
}

// Delete Survey Command
public record DeleteSurveyCommand(string Id) : IRequest<Unit>;

public class DeleteSurveyCommandHandler : IRequestHandler<DeleteSurveyCommand, Unit>
{
    private readonly ISurveyRepository _repository;

    public DeleteSurveyCommandHandler(ISurveyRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteSurveyCommand request, CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(request.Id);
        return Unit.Value;
    }
}

// Publish Survey Command
public record PublishSurveyCommand(string Id) : IRequest<SurveyDto>;

public class PublishSurveyCommandHandler : IRequestHandler<PublishSurveyCommand, SurveyDto>
{
    private readonly ISurveyRepository _repository;

    public PublishSurveyCommandHandler(ISurveyRepository repository)
    {
        _repository = repository;
    }

    public async Task<SurveyDto> Handle(PublishSurveyCommand request, CancellationToken cancellationToken)
    {
        var survey = await _repository.GetByIdAsync(request.Id);
        if (survey == null)
            throw new KeyNotFoundException($"Survey with id {request.Id} not found");

        survey.Publish();
        var updated = await _repository.UpdateAsync(survey);
        return updated.ToDto();
    }
}

// Archive Survey Command
public record ArchiveSurveyCommand(string Id) : IRequest<SurveyDto>;

public class ArchiveSurveyCommandHandler : IRequestHandler<ArchiveSurveyCommand, SurveyDto>
{
    private readonly ISurveyRepository _repository;

    public ArchiveSurveyCommandHandler(ISurveyRepository repository)
    {
        _repository = repository;
    }

    public async Task<SurveyDto> Handle(ArchiveSurveyCommand request, CancellationToken cancellationToken)
    {
        var survey = await _repository.GetByIdAsync(request.Id);
        if (survey == null)
            throw new KeyNotFoundException($"Survey with id {request.Id} not found");

        survey.Archive();
        var updated = await _repository.UpdateAsync(survey);
        return updated.ToDto();
    }
}
