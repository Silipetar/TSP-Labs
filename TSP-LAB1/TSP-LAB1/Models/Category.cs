namespace TSP_LAB1.Models;

public sealed class Category
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Slug { get; set; }

    // U ovoj fazi tekst (stara verzija sheme), u 3.5 prelazi u int.
    public required string SortOrder { get; set; }

    // Opcionalni roditelj (samoreferencirajuća veza 1:N)
    public int? ParentCategoryId { get; set; }

    public Category? ParentCategory { get; set; }

    public ICollection<Category> Children { get; set; } = new List<Category>();

    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}