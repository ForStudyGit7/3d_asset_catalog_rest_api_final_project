using Application.Errors;
using Application.Interfaces;
using Domain.Entities;
using Domain.Ids;
using Domain.ValueObjects;
using LanguageExt;
using MediatR;

namespace Application.Assets.Commands;

public record CreateAssetCommand(
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    AssetSpecs? Specs)
    : IRequest<Either<AssetErrors, Asset>>;

public sealed class CreateAssetCommandHandler(
    IAssetRepository assetRepository,
    ICategoryRepository categoryRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateAssetCommand, Either<AssetErrors, Asset>>
{
    public async Task<Either<AssetErrors, Asset>> Handle(
        CreateAssetCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await assetRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await existing.MatchAsync(
            _ => Task.FromResult<Either<AssetErrors, Asset>>(
                new AssetErrors.AlreadyExists(request.Title)),
            () => ValidateCategoriesAndCreateAsync(request, cancellationToken));
    }

    private async Task<Either<AssetErrors, Asset>> ValidateCategoriesAndCreateAsync(
        CreateAssetCommand request,
        CancellationToken cancellationToken)
    {
        var distinctIds = request.CategoryIds
            .Distinct()
            .Select(id => new CategoryId(id))
            .ToList();

        var foundCategories = await categoryRepository.GetByIdsAsync(distinctIds, cancellationToken);
        var foundIdSet = foundCategories.Select(c => c.Id).ToHashSet();

        var missingIds = distinctIds
            .Where(id => !foundIdSet.Contains(id))
            .ToList();

        Either<AssetErrors, IReadOnlyList<CategoryId>> validationResult = missingIds.Count > 0
            ? new AssetErrors.GroupsNotFound(missingIds)
            : distinctIds;

        return await validationResult.BindAsync(
            validIds => CreateEntityAsync(request, validIds, cancellationToken));
    }

    private async Task<Either<AssetErrors, Asset>> CreateEntityAsync(
        CreateAssetCommand request,
        IReadOnlyList<CategoryId> categoryIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var asset = Asset.New(request.Title, request.Description, request.Specs);

            foreach (var categoryId in categoryIds)
            {
                asset.Categories.Add(AssetCategory.New(asset.Id, categoryId));
            }

            await assetRepository.AddAsync(asset, cancellationToken);
            await notificationService.NotifyAssetCreatedAsync(asset, cancellationToken);

            return asset;
        }
        catch (Exception ex)
        {
            return new AssetErrors.Unhandled(ex);
        }
    }
}