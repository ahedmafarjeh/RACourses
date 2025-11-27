using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Responses;
using System.Security.Claims;

namespace RACourses.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService reviewService;

        public ReviewController(IReviewService reviewService)
        {
            this.reviewService = reviewService;
        }



        [HttpGet("{courseId}")]
        public async Task<ActionResult<List<ReviewResponse>>> GetReviews(string courseId)
        {
            var reviews = await reviewService.GetCourseReviewsAsync(courseId);
            return Ok(reviews);
        }

        [HttpDelete("{courseId}")]
        public async Task<IActionResult> DeleteReview(string studentId,[FromRoute] string courseId)
        {
            var result = await reviewService.DeleteReview(studentId, courseId);
            return result > 0 ? Ok(new { message = "Deleted successfully" }) : BadRequest(new { message = "Deletion failed" });
        }
    }
}
