using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TSP_LAB1.DTOs;

public sealed record CategorySummaryResponse(
    int CategoryId,
    string CategoryName,
    long ProductCount);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]   // nepoznata polja se odbijaju
[JsonNumberHandling(JsonNumberHandling.Strict)]                     // "15" kao tekst se NE pretvara u 15
public sealed record CreateCategoryRequest(
    [Required, StringLength(80)]
    string Name,

    [Required, StringLength(80)]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Slug may contain only lowercase latin letters, digits and single hyphens between groups.")]
    string Slug,

    [Required, Range(0, 9999)]
    int? SortOrder,

    [Range(1, int.MaxValue, ErrorMessage = "ParentCategoryId must be a positive integer.")]
    int? ParentCategoryId);

public sealed record CategoryResponse(
    int Id,
    string Name,
    string Slug,
    int SortOrder,
    int? ParentCategoryId);