using System.ComponentModel.DataAnnotations;
using ExpenseTrackerAPI.Domain;

namespace ExpenseTrackerAPI.Features.Categories;

public sealed record CategoryRequest
{
    [Required, StringLength(Category.NameMaxLength, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Optional icon name or emoji.</summary>
    [StringLength(Category.IconMaxLength)]
    public string? Icon { get; init; }

    /// <summary>Optional colour, e.g. #08d9d6.</summary>
    [StringLength(Category.ColorMaxLength)]
    public string? Color { get; init; }

    [Required, EnumDataType(typeof(CategoryKind))]
    public CategoryKind? Kind { get; init; }
}

public sealed record CategoryResponse(int Id, string Name, string? Icon, string? Color, CategoryKind Kind);

public static class CategoryMappings
{
    public static CategoryResponse ToDto(this Category c) => new(c.Id, c.Name, c.Icon, c.Color, c.Kind);
}
