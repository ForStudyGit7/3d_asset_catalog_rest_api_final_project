namespace Domain.Ids;

public record CategoryId(Guid Value)
{
    public static CategoryId New() => new(Guid.NewGuid());
    public static CategoryId Empty() => new(Guid.Empty);
}