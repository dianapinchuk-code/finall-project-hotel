using Domain.Categories;

namespace Tests.Data.Categories;

public static class CategoriesData
{
    public static Category MainCategory()
        => Category.New(CategoryId.New(), "Luxury");

    public static Category SecondCategory()
        => Category.New(CategoryId.New(), "Sea View");

    public static Category CustomCategory(string name)
        => Category.New(CategoryId.New(), name);
}