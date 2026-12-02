using Domain.Ids;

namespace Application.Errors;

public abstract record PreviewImageErrors
{
    public sealed record AssetNotFound(AssetId AssetId) : PreviewImageErrors;
    public sealed record Unhandled(Exception Exception) : PreviewImageErrors;
}