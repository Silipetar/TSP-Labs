using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TSP_LAB1.DTOs;
using TSP_LAB1.Interfaces;

namespace TSP_LAB1.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/categories")]
public sealed class CategoriesController(ICategoryService categories) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<List<CategorySummaryResponse>>> GetSummary(CancellationToken ct)
    {
        var result = await categories.GetSummaryAsync(ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CreateCategoryRequest request, CancellationToken ct)
    {
        var created = await categories.CreateAsync(request, ct);
        return Created($"/api/categories/{created.Id}", created);
    }
}