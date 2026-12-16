namespace ExpenseTrackerAPI.Domain;

public class Category
{
    public const int NameMaxLength = 100;
    public const int IconMaxLength = 50;
    public const int ColorMaxLength = 20;

    private Category() { } // EF Core

    public Category(string name, CategoryKind kind, string? icon = null, string? color = null)
        => Update(name, kind, icon, color);

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Icon { get; private set; }
    public string? Color { get; private set; }
    public CategoryKind Kind { get; private set; }

    public void Update(string name, CategoryKind kind, string? icon, string? color)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name is required.");
        if (name.Trim().Length > NameMaxLength)
            throw new DomainException($"Category name must be at most {NameMaxLength} characters.");
        if (!Enum.IsDefined(kind))
            throw new DomainException("Unknown category kind.");

        icon = string.IsNullOrWhiteSpace(icon) ? null : icon.Trim();
        color = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
        if (icon is { Length: > IconMaxLength })
            throw new DomainException($"Icon must be at most {IconMaxLength} characters.");
        if (color is { Length: > ColorMaxLength })
            throw new DomainException($"Color must be at most {ColorMaxLength} characters.");

        Name = name.Trim();
        Kind = kind;
        Icon = icon;
        Color = color;
    }

    /// <summary>True when a transaction of this type may use this category.</summary>
    public bool Allows(TransactionType type) => Kind switch
    {
        CategoryKind.Both => true,
        CategoryKind.Income => type == TransactionType.Income,
        CategoryKind.Expense => type == TransactionType.Expense,
        _ => false,
    };

    public void EnsureAllows(TransactionType type)
    {
        if (!Allows(type))
            throw new DomainException(
                $"Category '{Name}' is for {Kind.ToString().ToLowerInvariant()} only and can't be used for an {type.ToString().ToLowerInvariant()}.");
    }
}
