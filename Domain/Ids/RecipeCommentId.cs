namespace Domain.Ids;

public record RecipeCommentId(Guid Value)
{
    public static RecipeCommentId Empty() => new(Guid.Empty);
    public static RecipeCommentId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
