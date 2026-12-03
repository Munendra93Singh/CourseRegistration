
using CourseRegistration.Api.Data;
using CourseRegistration.Api.Models;
using CourseRegistration.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseRegistration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentController : ControllerBase
{
    private readonly EnrollmentService _service;
    private readonly InMemoryDataStore _store;

    public EnrollmentController(
        EnrollmentService service,
        InMemoryDataStore store)
    {
        _service = service;
        _store = store;
    }

    [HttpPost("enroll")]
    public IActionResult Enroll([FromBody] EnrollmentRequest request)
    {
        var result = _service.Enroll(request.LearnerId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("drop")]
    public IActionResult Drop([FromBody] EnrollmentRequest request)
    {
        var result = _service.Drop(request.LearnerId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Course = _store.Offering.CourseName,
            Capacity = _store.Offering.Capacity,
            EnrolledCount = _store.Enrollments.Count,
            EnrolledLearners = _store.Enrollments,
            Waitlist = _store.Waitlist
                .OrderBy(x => x.QueueNumber)
                .ToList()
        });
    }
}
