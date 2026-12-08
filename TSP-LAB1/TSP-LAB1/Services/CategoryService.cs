using Microsoft.EntityFrameworkCore;
using Npgsql;
using TSP_LAB1.Data;
using TSP_LAB1.DTOs;
using TSP_LAB1.Exceptions;
using TSP_LAB1.Interfaces;
using TSP_LAB1.Models;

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

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        // Ako je roditelj zadan, mora postojati (provjera prije spremanja).
        if (request.ParentCategoryId is int parentId)
        {
            var parentExists = await db.Categories.AnyAsync(c => c.Id == parentId, ct);
            if (!parentExists)
                throw new ParentCategoryNotFoundException(parentId);
        }

        var category = new Category
        {
            Name = request.Name.Trim(),
            Slug = request.Slug,
            SortOrder = request.SortOrder!.Value,
            ParentCategoryId = request.ParentCategoryId
        };

        db.Categories.Add(category);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_Categories_Slug"
            })
        {
            // Jedinstveni indeks na Slug je konačni sudac, pa nema utrke između provjere i upisa.
            throw new DuplicateCategorySlugException(request.Slug);
        }

        return new CategoryResponse(
            category.Id, category.Name, category.Slug, category.SortOrder, category.ParentCategoryId);
    }
}