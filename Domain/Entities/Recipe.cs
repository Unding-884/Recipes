using Domain.Ids;

namespace Domain.Entities;

public class Recipe
{
    public RecipeId Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DifficultyLevel Difficulty { get; private set; }
    public int PreparationTime { get; private set; }

    public ICollection<CategoryRecipe> Categories { get; private set; } = new List<CategoryRecipe>();
    public ICollection<Ingredient> Ingredients { get; private set; } = new List<Ingredient>();
    public ICollection<Step> Steps { get; private set; } = new List<Step>();
    public ICollection<RecipeComment> Comments { get; private set; } = new List<RecipeComment>();

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // for EF Core
    private Recipe()
    {
        Id = null!;
        Title = null!;
        Description = null!;
    }

    private Recipe(RecipeId id, string title, string description, DifficultyLevel difficulty, int preparationTime)
    {
        Id = id;
        Title = title;
        Description = description;
        Difficulty = difficulty;
        PreparationTime = preparationTime;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Recipe New(RecipeId id, string title, string description, DifficultyLevel difficulty, int preparationTime, IReadOnlyList<CategoryRecipe> categories)
    {
        var recipe = new Recipe(id, title, description, difficulty, preparationTime);
        
        foreach (var category in categories)
        {
            recipe.Categories.Add(category);
        }

        return recipe;
    }

    public void UpdateDetails(string title, string description, DifficultyLevel difficulty, int preparationTime)
    {
        Title = title;
        Description = description;
        Difficulty = difficulty;
        PreparationTime = preparationTime;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum DifficultyLevel
{
    Easy,
    Medium,
    Hard
}
