using ExpenseTrackerAPI.Domain;

namespace ExpenseTracker.Tests.Domain;

public class CategoryTests
{
    [Theory]
    [InlineData(CategoryKind.Expense, TransactionType.Expense, true)]
    [InlineData(CategoryKind.Expense, TransactionType.Income, false)]
    [InlineData(CategoryKind.Income, TransactionType.Income, true)]
    [InlineData(CategoryKind.Income, TransactionType.Expense, false)]
    [InlineData(CategoryKind.Both, TransactionType.Income, true)]
    [InlineData(CategoryKind.Both, TransactionType.Expense, true)]
    public void Allows_matches_kind_to_type(CategoryKind kind, TransactionType type, bool expected)
    {
        Assert.Equal(expected, new Category("Test", kind).Allows(type));
    }

    [Fact]
    public void EnsureAllows_throws_on_mismatch()
    {
        Assert.Throws<DomainException>(() => new Category("Salary", CategoryKind.Income).EnsureAllows(TransactionType.Expense));
    }

    [Fact]
    public void Blank_icon_and_color_are_stored_as_null()
    {
        var category = new Category("  Food ", CategoryKind.Expense, " ", "");
        Assert.Equal("Food", category.Name);
        Assert.Null(category.Icon);
        Assert.Null(category.Color);
    }

    [Fact]
    public void Name_is_required()
    {
        Assert.Throws<DomainException>(() => new Category(" ", CategoryKind.Expense));
    }
}
