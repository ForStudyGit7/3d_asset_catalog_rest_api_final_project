namespace Domain.Ids;

public record PreviewImageId(Guid Value)
{
    public static PreviewImageId New() => new(Guid.NewGuid());
    public static PreviewImageId Empty() => new(Guid.Empty);
}