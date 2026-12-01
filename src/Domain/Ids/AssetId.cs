namespace Domain.Ids;

public record AssetId(Guid Value)
{
    public static AssetId New() => new(Guid.NewGuid());
    public static AssetId Empty() => new(Guid.Empty);
}