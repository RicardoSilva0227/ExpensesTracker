namespace ExpenseTrackerAPI.Domain;

public class Category
{
    private Category() { } // EF Core

    public Category(string name, CategoryKind kind, string? icon = null, string? color = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name is required.");

        Name = name.Trim();
        Kind = kind;
        Icon = icon;
        Color = color;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Icon { get; private set; }
    public string? Color { get; private set; }
    public CategoryKind Kind { get; private set; }
}
