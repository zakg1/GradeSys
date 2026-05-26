using GradeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GradeManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GradesController : ControllerBase
    {
        private readonly GradeService _service;

        public GradesController(GradeService service)
        {
            _service = service;
        }

        [HttpPost("enter")]
        public async Task<IActionResult> EnterGrade([FromBody] EnterGradeDto dto)
        {
            var result = await _service.EnterGradeAsync(dto.StudentId, dto.CourseId, dto.Value, dto.InstructorId);
            return Ok(result);
        }

        [HttpPost("lock/{courseId}")]
        public async Task<IActionResult> LockGrades(string courseId, [FromQuery] string instructorId)
        {
            await _service.LockGradesAsync(courseId, instructorId);
            return Ok("Grades locked successfully");
        }
    }

    public class EnterGradeDto
    {
        public string StudentId { get; set; }
        public string CourseId { get; set; }
        public int Value { get; set; }
        public string InstructorId { get; set; }
    }
}
