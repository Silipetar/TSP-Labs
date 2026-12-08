namespace TSP_LAB1.DTOs;

public sealed record CategorySummaryResponse(
    int CategoryId,
    string CategoryName,
    long ProductCount);