using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.CategoryDtos.InDto;
using Shared.Dtos.CategoryDtos.OutDto;
using Shared.Dtos.ChatmessageDtos;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IQueryable<CategoryOutDto>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            var categories = _categoryService.GetAllCategories();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CategoryOutDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(uint id)
        {
            var result = await _categoryService.GetCategoryById(id);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Insert([FromBody] InsertCategoryInDto categoryDto)
        {
            var result = await _categoryService.InsertCategory(categoryDto);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Update([FromBody] UpdateCategoryInDto categoryDto)
        {
            var result = await _categoryService.UpdateCategory(categoryDto);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _categoryService.DeleteCategory(id);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}


