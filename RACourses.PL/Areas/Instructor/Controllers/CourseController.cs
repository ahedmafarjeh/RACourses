using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using System.Security.Claims;

namespace RACourses.PL.Areas.Instructor.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Instructor")]
    [Authorize(Roles = "Instructor")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService courseService;

        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }
        [HttpPost("")]
        public async Task<ActionResult> CreateCourse([FromForm] CourseRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await courseService.CreateCourseAsync(request, userId);
            return result > 0 ? Ok(new { message = "Course added successfuly" }) : BadRequest();

        }
        [HttpGet("{instructorId}")]
        public async Task<IActionResult> GetInstructorCourses([FromRoute] string instructorId)
        {
            var courses = await courseService.GetInstructorCoursesAsync(instructorId, Request);
            return courses == null ? NotFound(new { message = "No courses for this instructor" }) : Ok(courses);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse([FromRoute] string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            var result = await courseService.RemoveCourseAsync(id, userId, role);
            if (result == 0) return NotFound(new { message = "Course not found" });
            else if (result == -1) return NotFound(new { message = "You can't delete this course" });
            else return Ok(new {message = "Course deleted successfully"});
        }
        [HttpGet("{courseId}/lessons")]
        public async Task<ActionResult<LessonResponse>> GetCourseLessons([FromRoute] string courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var result = await courseService.GetCourseLessonsAsync(Request, courseId, userId, userRole);
            return Ok(result);
        }
        [HttpGet("CheckCourseIsPulished/{courseId}")]
        public async Task<IActionResult> CheckCourseIsPublished([FromRoute] string courseId)
        {
            var result = await courseService.CheckCourseIsPublished(courseId);
            return result ? Ok(new { message = "Course is published" }) : Ok(new { message = "Course is not published" });
        }
    }
}
