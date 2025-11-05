using Domain.Ids;

namespace Domain.Entities;

public class Recipe
{
    public RecipeId Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DifficultyLevel Difficulty { get; private set; }
    public int PreparationTime { get; private set; } // in minutes
    public CategoryId CategoryId { get; private set; }
    public Category? Category { get; private set; }

    public ICollection<Ingredient> Ingredients { get; private set; } = new List<Ingredient>();
    public ICollection<Step> Steps { get; private set; } = new List<Step>();

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Recipe(RecipeId id, string title, string description, DifficultyLevel difficulty, int preparationTime, CategoryId categoryId)
    {
        Id = id;
        Title = title;
        Description = description;
        Difficulty = difficulty;
        PreparationTime = preparationTime;
        CategoryId = categoryId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Recipe New(RecipeId id, string title, string description, DifficultyLevel difficulty, int preparationTime, CategoryId categoryId)
    {
        return new Recipe(id, title, description, difficulty, preparationTime, categoryId);
    }

    public void Update(string title, string description, DifficultyLevel difficulty, int preparationTime, CategoryId categoryId)
    {
        Title = title;
        Description = description;
        Difficulty = difficulty;
        PreparationTime = preparationTime;
        CategoryId = categoryId;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum DifficultyLevel
{
    Easy,
    Medium,
    Hard
}
