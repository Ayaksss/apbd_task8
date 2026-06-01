using Microsoft.AspNetCore.Mvc;
using apbd_task8.Exceptions;
using apbd_task8.Services;

namespace apbd_task8.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly IDbService _dbService;

    public CoursesController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] bool activeOnly = false)
    {
        var result = await _dbService.GetCoursesAsync(activeOnly);
        return Ok(result);
    }

    [HttpGet("{idCourse}/assignments")]
    public async Task<IActionResult> GetAssignments(int idCourse, [FromQuery] bool publishedOnly = false)
    {
        try
        {
            var result = await _dbService.GetCourseAssignmentsAsync(idCourse, publishedOnly);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}
