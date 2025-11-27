using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;

namespace RACourses.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
            this.userService = userService;
        }
        [HttpGet("")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await userService.GetAllAsync();
            return Ok(users);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] string id)
        {
            var user = await userService.GetByIdAsync(id);
            return Ok(user);
        }
        [HttpPatch("block/{userId}")]
        public async Task<IActionResult> BlockUser([FromRoute] string userId, [FromBody] int days)
        {
            var result = await userService.BlockUserAsync(userId, days);
            return Ok(result);
        }
        [HttpPatch("unblock/{userId}")]
        public async Task<IActionResult> UnBlockUser([FromRoute] string userId)
        {
            var result = await userService.UnBlockUserAsync(userId);
            return Ok(result);
        }
        [HttpPatch("isblock/{userId}")]
        public async Task<IActionResult> IsBlockUser([FromRoute] string userId)
        {
            var result = await userService.IsBlockUserAsync(userId);
            return Ok(result);
        }
        [HttpPatch("changeRole/{userId}")]
        public async Task<IActionResult> ChangeRole([FromRoute] string userId, [FromBody] ChangeRoleRequest request)
        {
            var res = await userService.ChangeUserRole(userId, request.RoleName);
            return Ok(new { message = "role changed successfully" });
        }
    }
}
