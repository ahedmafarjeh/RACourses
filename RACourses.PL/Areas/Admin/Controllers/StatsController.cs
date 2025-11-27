using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Responses;

namespace RACourses.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class StatsController : ControllerBase
    {
        private readonly IAdminService adminService;

        public StatsController(IAdminService adminService)
        {
            this.adminService = adminService;
        }
        [HttpGet("{limit}")]
        public async Task<ActionResult<AdminStatsDTO>> GetStats([FromRoute] int limit)
        {
            var res = await adminService.GetDashboardStatsAsync(limit, Request);
            return Ok(res);
        }
    }
}
