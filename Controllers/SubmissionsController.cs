using Microsoft.AspNetCore.Mvc;
using apbd_task8.DTOs;
using apbd_task8.Exceptions;
using apbd_task8.Services;

namespace apbd_task8.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly IDbService _dbService;

    public SubmissionsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubmission([FromBody] CreateSubmissionDto dto)
    {
        try
        {
            var id = await _dbService.CreateSubmissionAsync(dto);
            return StatusCode(201, new { SubmissionId = id });
        }
        catch (NotFoundException e) { return NotFound(e.Message); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
    }

    [HttpPut("{idSubmission}/grade")]
    public async Task<IActionResult> GradeSubmission(int idSubmission, [FromBody] GradeSubmissionDto dto)
    {
        try
        {
            await _dbService.GradeSubmissionAsync(idSubmission, dto);
            return Ok();
        }
        catch (NotFoundException e) { return NotFound(e.Message); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
    }

    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> DeleteSubmission(int idSubmission)
    {
        try
        {
            await _dbService.DeleteSubmissionAsync(idSubmission);
            return NoContent();
        }
        catch (NotFoundException e) { return NotFound(e.Message); }
        catch (InvalidOperationException e) { return BadRequest(e.Message); }
    }
}
