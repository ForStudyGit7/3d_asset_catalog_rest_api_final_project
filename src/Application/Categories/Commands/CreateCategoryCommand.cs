using Application.Errors;
using Application.Interfaces;
using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Categories.Commands;

public record CreateCategoryCommand(string Name)
    : IRequest<Either<CategoryErrors, Category>>;

public sealed class CreateCategoryCommandHandler(
    ICategoryRepository categoryRepository)
    : IRequestHandler<CreateCategoryCommand, Either<CategoryErrors, Category>>
{
    public async Task<Either<CategoryErrors, Category>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await categoryRepository.GetByNameAsync(request.Name, cancellationToken);

        return await existing.MatchAsync(
            _ => Task.FromResult<Either<CategoryErrors, Category>>(
                new CategoryErrors.AlreadyExists(request.Name)),
            () => CreateEntityAsync(request.Name, cancellationToken));
    }

    private async Task<Either<CategoryErrors, Category>> CreateEntityAsync(
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            var category = Category.New(name);
            await categoryRepository.AddAsync(category, cancellationToken);
            return category;
        }
        catch (Exception ex)
        {
            return new CategoryErrors.Unhandled(ex);
        }
    }
}