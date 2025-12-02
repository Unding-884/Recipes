using System.ComponentModel;
using Domain.Ids;

namespace Domain.Entities;

public class Ingredient
{
    public IngredientId Id { get; private set; }
    public RecipeId RecipeId { get; private set; }
    public Recipe? Recipe { get; private set; }
    public string Name { get; private set; }
    public string Quantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // for EF Core
    private Ingredient()
    {
        Id = null!;
        RecipeId = null!;
        Name = null!;
        Quantity = null!;
    }

    private Ingredient(IngredientId id, RecipeId recipeId, string name, string quantity)
    {
        Id = id;
        RecipeId = recipeId;
        Name = name;
        Quantity = quantity;
        CreatedAt = DateTime.UtcNow;
    }

    public static Ingredient New(IngredientId id, RecipeId recipeId, string name, string quantity)
    {
        return new Ingredient(id, recipeId, name, quantity);
    }

    public void Update(string name, string quantity)
    {
        Name = name;
        Quantity = quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}