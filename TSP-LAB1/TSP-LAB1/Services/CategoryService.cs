using Microsoft.EntityFrameworkCore;
using TSP_LAB1.Data;
using TSP_LAB1.DTOs;
using TSP_LAB1.Interfaces;

namespace TSP_LAB1.Services;

/// <summary>
/// Business Layer for operations on category resource.
/// </summary>
public sealed class CategoryService(ShopDbContext db) : ICategoryService
{
    public async Task<List<CategorySummaryResponse>> GetSummaryAsync(CancellationToken ct = default)
    {
        return await db.CategoryProductCounts
            .AsNoTracking()
            .OrderBy(x => x.CategoryName)
            .Select(x => new CategorySummaryResponse(x.CategoryId, x.CategoryName, x.ProductCount))
            .ToListAsync(ct);
    }
}