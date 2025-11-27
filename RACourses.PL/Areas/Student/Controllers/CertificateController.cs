using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Classes;
using RACourses.BLL.Services.Interfaces;
using System.Security.Claims;

namespace RACourses.PL.Areas.Student.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class CertificateController : ControllerBase
    {
        private readonly ICertificateService certificateService;

        public CertificateController(ICertificateService certificateService)
        {
            this.certificateService = certificateService;
        }
        [HttpPost("generate/{courseId}")]
        public async Task<IActionResult> GenerateCertificate(string courseId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var studentName = User.FindFirstValue(ClaimTypes.Name);
            var certificate = await certificateService.GenerateCertificateAsync(userId, studentName, courseId, Request);
            return Ok(new { certificate.CertificateUrl });
        }
    }
}
