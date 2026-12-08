namespace TSP_LAB1.DTOs;

public sealed record CategorySummaryResponse(
    int CategoryId,
    string CategoryName,
    long ProductCount);

public sealed record CreateCategoryRequest(
    string Name,
    string Slug,
    int SortOrder,
    int? ParentCategoryId);

public sealed record CategoryResponse(
    int Id,
    string Name,
    string Slug,
    int SortOrder,
    int? ParentCategoryId);