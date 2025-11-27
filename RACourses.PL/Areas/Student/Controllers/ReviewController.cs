using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using Stripe;
using System.Security.Claims;

namespace RACourses.PL.Areas.Student.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService reviewService;

        public ReviewController(IReviewService reviewService)
        {
            this.reviewService = reviewService;
        }

        [HttpPost("")]
        public async Task<IActionResult> AddReview([FromBody] ReviewRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await reviewService.AddReviewAsync(userId,request);
            return Ok(result);
        }
        [HttpGet("{courseId}")]
        public async Task<ActionResult<List<ReviewResponse>>> GetReviews(string courseId)
        {
            var reviews = await reviewService.GetCourseReviewsAsync(courseId);
            return Ok(reviews);
        }
        [HttpDelete("{courseId}")]
        public async Task<IActionResult> DeleteReview([FromRoute]string courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await reviewService.DeleteReview(userId,courseId);
            return result > 0 ? Ok(new {message = "Deleted successfully" }) : BadRequest(new {message = "Deletion failed" });
        }
        [HttpPut("")]
        public async Task<IActionResult> UpdateReview([FromBody]ReviewRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await reviewService.UpdateReview(userId, request);
            return result > 0 ? Ok(new { message = "Update successfully" }) : BadRequest(new { message = "Update failed" });
        }
    }
}
