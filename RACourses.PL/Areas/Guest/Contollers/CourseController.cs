using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;

namespace RACourses.PL.Areas.Guest.Contollers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Guest")]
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
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
    }
}
