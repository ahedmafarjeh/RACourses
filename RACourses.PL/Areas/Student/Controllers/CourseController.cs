using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Repositories.Interfaces;
using System.Security.Claims;

namespace RACourses.PL.Areas.Student.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Student")]
    [Authorize(Roles =("Student"))]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService courseService;

        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }

        [HttpGet("")]
        public async Task<ActionResult<CourseController>> GetCourses()
        {
            try
            {
                var courses = await courseService.GetPublishedCoursesAsync(Request);
                return Ok(courses);
            }catch (Exception ex)
            {
                return NotFound(new {message = ex.Message});
            }

        }

        [HttpPost("GetCourseProgress/{courseId}")]
        public async Task<IActionResult> GetCourseProgress(string courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            

            var result = await courseService.GetCourseProgress(courseId,userId);
            return Ok(result);
        }
        [HttpGet("{courseId}/lessons")]
        public async Task<ActionResult<LessonResponse>> GetCourseLessons([FromRoute] string courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var result = await courseService.GetCourseLessonsAsync(Request, courseId, userId, userRole);
            return Ok(result);
        }
        [HttpGet("StudentCourses")]
        public async Task<IActionResult> GetStudentCourses()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await courseService.GetStudentCourses(userId, Request);
            return Ok(result);
        }
    }
}
