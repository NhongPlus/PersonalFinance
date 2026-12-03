using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.DTOs.Category;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoryController : BaseController
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // GET: api/Category
    [HttpGet]
    public async Task<IActionResult> GetAllCategory()
    {
        var userId = GetCurrentUserId();

        var categories = await _categoryService.GetAllCategory(userId);

        return Ok(categories);
    }

    // GET: api/Category/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var userId = GetCurrentUserId();

        var category = await _categoryService.GetCategoryAsync(id, userId);

        if (category is null)
            return NotFound("Category not found");

        return Ok(category);
    }

    // POST: api/Category
    [HttpPost]
    public async Task<IActionResult> CreateCategoryAsync([FromBody] CreateCategoryDto category)
    {
        var userId = GetCurrentUserId();

        var result = await _categoryService.CreateCategoryAsync(category, userId);

        return CreatedAtAction(
            nameof(GetCategoryById),
            new { id = result.Id },
            result
        );
    }

    // PUT: api/Category/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto category)
    {
        var userId = GetCurrentUserId();

        var result = await _categoryService.UpdateCategory(id, category, userId);

        if (result is null)
            return NotFound("Category not found");

        return Ok(result);
    }

    // DELETE: api/Category/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _categoryService.DeleteCategory(id, userId);

        if (!deleted)
            return NotFound("Category not found");

        return NoContent();
    }
}
