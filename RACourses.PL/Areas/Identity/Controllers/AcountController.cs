using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;

namespace RACourses.PL.Areas.Identity.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Identity")]
    public class AcountController : ControllerBase
    {
        private readonly IAuthService authService;

        public AcountController(IAuthService authService)
        {
            this.authService = authService;
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserResponse>> Login(LoginRequest loginRequest)
        {
            var Result = await authService.LoginAsync(loginRequest);
            return Ok(Result);
        }


        [HttpPost("Register")]
        public async Task<ActionResult<UserResponse>> Register([FromForm] RegisterRequest registerRequest)
        {
            var Result = await authService.RegisterAsync(registerRequest, Request);
            return Ok(Result);
        }
        [HttpGet("ConfirmEmail")]
        public async Task<ActionResult<string>> ConfirmEmail([FromQuery] string token, [FromQuery] string userId)
        {
            var Result = await authService.ConfirmEmail(token, userId);
            return Ok(Result);
        }
        [HttpPost("ForgetPassword")]
        public async Task<ActionResult<string>> ForgetPassword(ForgetPasswordRequest request)
        {
            var result = await authService.ForgetPasswordAsync(request);
            return Ok(result);
        }
        [HttpPatch("ResetPassword")]
        public async Task<ActionResult<string>> ResetPassword(ResetPasswordRequest request)
        {
            var Result = await authService.ResetPasswordAsync(request);
            return Ok(Result);
        }
    }
}
