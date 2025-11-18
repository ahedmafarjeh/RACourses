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

        [HttpPost("{courseId}")]
        public async Task<IActionResult> AddReview([FromRoute]int courseId, [FromForm] ReviewRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await reviewService.AddReviewAsync(userId, request);
            return Ok(result);
        }
        [HttpGet("{courseId}")]
        public async Task<ActionResult<List<ReviewResponse>>> GetReviews(int courseId)
        {
            var reviews = await reviewService.GetCourseReviewsAsync(courseId);
            return Ok(reviews);
        }
    }
}
