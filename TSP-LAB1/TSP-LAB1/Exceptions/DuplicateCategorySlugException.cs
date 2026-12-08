namespace TSP_LAB1.Exceptions;

public sealed class DuplicateCategorySlugException(string slug)
    : Exception($"A category with slug '{slug}' already exists.")
{
    public string Slug { get; } = slug;
}