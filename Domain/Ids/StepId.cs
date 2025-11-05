namespace Domain.Ids;

public record StepId(Guid Value)
{
    public static StepId Empty() => new(Guid.Empty);
    public static StepId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
