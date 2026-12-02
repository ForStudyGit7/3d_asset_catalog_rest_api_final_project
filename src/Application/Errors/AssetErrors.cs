using Domain.Ids;

namespace Application.Errors;

public abstract record AssetErrors
{
    public sealed record AlreadyExists(string Title) : AssetErrors;
    public sealed record NotFound(AssetId Id) : AssetErrors;
    public sealed record GroupsNotFound(IReadOnlyCollection<CategoryId> MissingIds) : AssetErrors;
    public sealed record Unhandled(Exception Exception) : AssetErrors;
}