using Domain.Ids;

namespace Domain.Entities;

public class RecipeComment
{
    public RecipeCommentId Id { get; set; }
    public RecipeId RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private RecipeComment(RecipeCommentId id, RecipeId recipeId, string title, string content)
    {
        Id = id;
        RecipeId = recipeId;
        Title = title;
        Content = content;
        CreatedAt = DateTime.UtcNow;
    }

    public static RecipeComment New(RecipeCommentId id, RecipeId recipeId, string title, string content)
    {
        return new RecipeComment(id, recipeId, title, content);
    }

    public void Update(string title, string content)
    {
        Title = title;
        Content = content;
        UpdatedAt = DateTime.UtcNow;
    }
}
