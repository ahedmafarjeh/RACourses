using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using System.Security.Claims;

namespace RACourses.PL.Areas.Student.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Student")]
    [Authorize(Roles ="Student")]
    public class CheckOutController : ControllerBase
    {
        private readonly ICheckoutService checkoutService;

        public CheckOutController(ICheckoutService checkoutService)
        {
            this.checkoutService = checkoutService;
        }

        [HttpPost("Payment")]
        public async Task<IActionResult> Payment([FromQuery] string courseId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var response = await checkoutService.ProccessPaymentAsync(courseId, userId, Request);
                return Ok(response);
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpGet("Success/{courseId}/{studentId}")]
        [AllowAnonymous]
        public async Task<IActionResult> Success([FromRoute] string courseId, string studentId)
        {
            //return Ok(new { message = "Payment successful! Thank you." });
            var result = await checkoutService.HandlePaymentSuccessAsync(courseId, studentId);
            return Ok(result);
        }
        
        //[AllowAnonymous]
        //[HttpPost("Webhook")]
        //public async Task<IActionResult> StripeWebhook()
        //{
        //    var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        //    var signature = Request.Headers["Stripe-Signature"];

        //    var result = await checkoutService.HandleStripeWebhookAsync(json, signature);

        //    if (!result.Success)
        //        return BadRequest(result.Message);

        //    return Ok();
        //}

    }
}
