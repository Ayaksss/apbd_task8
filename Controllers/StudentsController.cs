using Microsoft.AspNetCore.Mvc;
using apbd_task8.Exceptions;
using apbd_task8.Services;

namespace apbd_task8.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IDbService _dbService;

    public StudentsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet("{idStudent}/dashboard")]
    public async Task<IActionResult> GetDashboard(int idStudent)
    {
        try
        {
            var result = await _dbService.GetStudentDashboardAsync(idStudent);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}
