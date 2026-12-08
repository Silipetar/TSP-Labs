namespace TSP_LAB1.Exceptions;

public sealed class ParentCategoryNotFoundException(int parentCategoryId)
    : Exception($"Parent category with id {parentCategoryId} does not exist.")
{
    public int ParentCategoryId { get; } = parentCategoryId;
}