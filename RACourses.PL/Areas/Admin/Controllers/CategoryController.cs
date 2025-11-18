using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using System.Threading.Tasks;

namespace RACourses.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }
        [HttpGet("")]
        public async Task<IActionResult> Get() 
        {
            var result = await categoryService.GetAllAsync();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var result = await categoryService.GetByIdAsync(id);
            return Ok(result);
        }
        [HttpPost("")]
        public async Task<IActionResult> Create(CategoryRequest request)
        {
            var categoryResponse = await categoryService.CreateAsync(request);
            //var category = categoryService.GetById(categoryResponse.Id);
            return CreatedAtAction(nameof(Get),new { categoryResponse.Id },new
            {
                message = "Created Successfully",
                data = categoryResponse
            });
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id ,[FromBody] CategoryRequest request)
        {
            var result = await categoryService.UpdateAsync(id,request);
            return result > 0 ? Ok(new {message = "Category Updated"}):NotFound();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await categoryService.DeleteAsync(id);

            return result > 0? Ok(new { message="Category Deleted"}):NotFound();
        }
    }
}
