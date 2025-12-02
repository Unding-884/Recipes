using Domain.Ids;

namespace Domain.Entities;

public class Category
{
    public CategoryId Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }

    public ICollection<CategoryRecipe> Recipes { get; private set; } = new List<CategoryRecipe>();

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // for EF Core
    private Category()
    {
        Id = null!;
        Name = null!;
    }

    private Category(CategoryId id, string name, string? description) 
    { 
        Id = id;
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Category New(CategoryId id, string name, string? description)
    {
        return new Category(id, name, description);
    }

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
}
