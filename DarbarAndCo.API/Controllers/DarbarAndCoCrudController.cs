using DarbarAndCo.API.DTOs.CRUDProdOps;
using DarbarAndCo.API.Repositories;
using DarbarAndCo.Application.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DarbarAndCo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DarbarAndCoCrudController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        public DarbarAndCoCrudController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        [HttpPost]
        [Route("addCategory")]
        public async Task<IActionResult> AddCategory([FromBody] CreateCategoryRequestDto categoryDto)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = categoryDto.Name,
                Slug = categoryDto.Slug,
                Description = categoryDto.Description,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _categoryRepository.AddAsync(category);
            return Ok(new
            {
                Message = "Category added successfully!"
            });
        }
    }
}
