using Domain.Ids;

namespace Application.Errors;

public abstract record CategoryErrors
{
    public sealed record AlreadyExists(string Name) : CategoryErrors;
    public sealed record NotFound(CategoryId Id) : CategoryErrors;
    public sealed record Unhandled(Exception Exception) : CategoryErrors;
}