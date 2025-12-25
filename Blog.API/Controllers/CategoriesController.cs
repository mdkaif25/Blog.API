using Blog.API.Data;
using Blog.API.Models.Domain;
using Blog.API.Models.DTOs;
using Blog.API.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    //          https://localhost:5001/api/categories


    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }


        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequestDTO request)
        {
            // Map DTO to Domain Model
            var category = new Category
            {
                Name = request.Name,
                UrlHandle = request.UrlHandle
            };

            await categoryRepository.CreateAsync(category);


            // Map Domain Model to DTO

            var response = new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            };
            return Ok(response);

        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await categoryRepository.GetAllAsync();

            var response = new List<CategoryResponseDTO>();
            foreach (var category in categories)
            {
                response.Add(new CategoryResponseDTO
                {
                    Id = category.Id,
                    Name = category.Name,
                    UrlHandle = category.UrlHandle
                });
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] Guid id)
        { 
            var category = await categoryRepository.getCategoryById(id);

            if (category == null)
            {
                return NotFound($"Data Not Available for {id}");
            }
            var response = new CategoryResponseDTO
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            };
            
            return Ok(response);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> EditCategory([FromRoute] Guid id, UpdateCategoryRequestDTO request)
        {
            // Convert DTO to Domain Model
            var category = new Category
            {
                Id = id,
                Name = request.Name,
                UrlHandle = request.UrlHandle
            };
            var result = await categoryRepository.UpdateAsync(category);
            
            if(result == null)
            {
                return NotFound($"Data Not Available for {id}");
            }

            var response = new CategoryResponseDTO
            {
                Id = result.Id,
                Name = result.Name,
                UrlHandle = result.UrlHandle
            };

            return Ok(response);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
        {
            var result = await categoryRepository.DeleteCategoryById(id);

            if(result == null)
            {
                return NotFound($"Data Not Available for {id}");
            }

            var response  =  new CategoryResponseDTO
            {
                Id = result.Id,
                Name = result.Name,
                UrlHandle = result.UrlHandle
            };

            return Ok(response);


        }
    }
}
