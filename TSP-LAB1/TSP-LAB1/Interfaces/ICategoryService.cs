using TSP_LAB1.DTOs;

namespace TSP_LAB1.Interfaces;

public interface ICategoryService
{
    Task<List<CategorySummaryResponse>> GetSummaryAsync(CancellationToken ct = default);

    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default);
}