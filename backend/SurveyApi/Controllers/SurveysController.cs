using MediatR;
using Microsoft.AspNetCore.Mvc;
using SurveyApi.Application.Commands;
using SurveyApi.Application.DTOs;
using SurveyApi.Application.Queries;

namespace SurveyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SurveysController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<SurveysController> _logger;

    public SurveysController(IMediator mediator, ILogger<SurveysController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all surveys
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SurveyDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SurveyDto>>> GetAll()
    {
        try
        {
            var surveys = await _mediator.Send(new GetAllSurveysQuery());
            return Ok(surveys);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving surveys");
            return StatusCode(500, "An error occurred while retrieving surveys");
        }
    }

    /// <summary>
    /// Get survey by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SurveyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SurveyDto>> GetById(string id)
    {
        try
        {
            var survey = await _mediator.Send(new GetSurveyByIdQuery(id));
            if (survey == null)
                return NotFound($"Survey with id {id} not found");

            return Ok(survey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving survey {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the survey");
        }
    }

    /// <summary>
    /// Create a new survey
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SurveyDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SurveyDto>> Create([FromBody] CreateSurveyDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var survey = await _mediator.Send(new CreateSurveyCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = survey.Id }, survey);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating survey");
            return StatusCode(500, "An error occurred while creating the survey");
        }
    }

    /// <summary>
    /// Update an existing survey
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SurveyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SurveyDto>> Update(string id, [FromBody] UpdateSurveyDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var survey = await _mediator.Send(new UpdateSurveyCommand(id, dto));
            return Ok(survey);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating survey {Id}", id);
            return StatusCode(500, "An error occurred while updating the survey");
        }
    }

    /// <summary>
    /// Delete a survey
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            await _mediator.Send(new DeleteSurveyCommand(id));
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting survey {Id}", id);
            return StatusCode(500, "An error occurred while deleting the survey");
        }
    }

    /// <summary>
    /// Publish a survey
    /// </summary>
    [HttpPost("{id}/publish")]
    [ProducesResponseType(typeof(SurveyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SurveyDto>> Publish(string id)
    {
        try
        {
            var survey = await _mediator.Send(new PublishSurveyCommand(id));
            return Ok(survey);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing survey {Id}", id);
            return StatusCode(500, "An error occurred while publishing the survey");
        }
    }

    /// <summary>
    /// Archive a survey
    /// </summary>
    [HttpPost("{id}/archive")]
    [ProducesResponseType(typeof(SurveyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SurveyDto>> Archive(string id)
    {
        try
        {
            var survey = await _mediator.Send(new ArchiveSurveyCommand(id));
            return Ok(survey);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error archiving survey {Id}", id);
            return StatusCode(500, "An error occurred while archiving the survey");
        }
    }
}
