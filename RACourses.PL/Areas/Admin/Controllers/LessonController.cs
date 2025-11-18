using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using System.Security.Claims;

namespace RACourses.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LessonController : ControllerBase
    {
        private readonly ILessonService lessonService;

        public LessonController(ILessonService lessonService)
        {
            this.lessonService = lessonService;
        }
        [HttpPost("")]
        public async Task<IActionResult> CreateLesson([FromForm] LessonRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            var result = await lessonService.CreateLessonAsync(request, userId, role);
            return Ok(result);
        }
        [HttpGet("")]
        public async Task<ActionResult<LessonResponse>> GetAllLessons()
        {
            var result = await lessonService.GetAllLessonsAsync(Request);
            return Ok(result);
        }
       
        [HttpPatch("{lessonId}")]
        public async Task<IActionResult> UpdateLesson([FromRoute] int lessonId,[FromForm]LessonRequest lessonRequest)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            var result = await lessonService.UpdateLessonAsync(Request,lessonId,lessonRequest,userId,role);
            return Ok(result);
        }
        [HttpDelete("{lessonId}")]
        public async Task<IActionResult> DeleteLesson([FromRoute] int lessonId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            var result = await lessonService.DeleteLessonAsync(lessonId,userId,role);
            return Ok(result);
        }
    }
}
