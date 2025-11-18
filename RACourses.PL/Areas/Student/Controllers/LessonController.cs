using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Responses;
using System.Security.Claims;

namespace RACourses.PL.Areas.Student.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class LessonController : ControllerBase
    {
        private readonly ILessonService lessonService;

        public LessonController(ILessonService lessonService)
        {
            this.lessonService = lessonService;
        }

        [HttpPost("MarkLessonCompleted/{lessonId}")]
        public async Task<IActionResult> AddLessonCompleted([FromRoute]int lessonId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await lessonService.MarkLessonCompleted(lessonId,userId);
            return Ok(result);
        }
        
    }
}
